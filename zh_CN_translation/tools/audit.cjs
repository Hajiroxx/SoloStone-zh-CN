// Hajiroxx · SoloStone Chinese patch. Run with Node 20+; no external packages.
const fs=require('node:fs'),path=require('node:path'),assert=require('node:assert/strict');
const base=path.resolve(__dirname,'..'),up=path.resolve(process.argv[2]||'../upstream081'),next=process.argv[3]&&path.resolve(process.argv[3]);
const read=f=>fs.readFileSync(f,'utf8').replace(/^\ufeff/,'').replace(/\r\n/g,'\n'),json=f=>JSON.parse(read(f));
const out=path.join(base,'build','audit');fs.mkdirSync(out,{recursive:true});
function output(f,d){fs.writeFileSync(path.join(out,f),JSON.stringify(d,null,2)+'\n')}
function files(folder,ext){return fs.readdirSync(folder,{withFileTypes:true}).flatMap(e=>e.isDirectory()?(['obj','bin'].includes(e.name)?[]:files(path.join(folder,e.name),ext)):e.name.endsWith(ext)?[path.join(folder,e.name)]:[])}
const src=f=>read(path.join(base,'plugin',f+'.cs'));
const series=[['shop/recipes','recipes',['name','archetype','preview','guide.strategy','guide.mulligan']],['shop/catalog','Products',['Description']],...['arena-classic-decks','arena-decks','casual-decks','classic-decks','decks','wild-decks'].map(n=>['npc/'+n,'decks',['name']]),['npc/notables','notables',['bio']],['npc/personalities','archetypes',['blurb','label']]];
const id=r=>r.id??r.Id,lookup=(o,k)=>k.split('.').reduce((a,n)=>a?.[n],o),set=(o,k,v)=>{let parts=k.split('.'),last=parts.pop();parts.reduce((a,n)=>a[n],o)[last]=v};
const han=v=>typeof v==='string'&&/[\u3400-\u9fff]/.test(v);
const marks=s=>(String(s).match(/\{\d+(?:[^{}]+)?\}|<\/?(?:b|i|color|size)(?:=[^>]*)?>/gi)||[]).sort();
const changes=[],missing=[],terms=[],reuse=[],todo=[],candidates=[],language=json(path.join(base,'terms.json'));
let fields=0;
for(const [n,key,keys] of series){
 const file='data/'+n+'-v1.json',translated=json(path.join(base,file)),original=json(path.join(up,file));
 const byId=new Map(translated[key].map(z=>[id(z),z]));
 assert.equal(byId.size,original[key].length,file);
 for(const e of original[key]){
  const z=byId.get(id(e));assert.ok(z,id(e));const clean=structuredClone(z);
  for(const k of keys){
   const eng=lookup(e,k),zh=lookup(z,k);if(eng===undefined&&zh===undefined)continue;
   assert.ok(zh&&eng,file+'/'+id(e)+'/'+k);fields++;
   assert.deepEqual(marks(eng),marks(zh),id(e)+'/'+k);
   if(!han(zh))missing.push([file,id(e),k,eng,zh]);
   for(const word of language.review)if(zh.includes(word))terms.push([file,id(e),k,word,zh]);
   set(clean,k,eng);
  }
  assert.deepEqual(clean,e,'Non-display data changed: '+id(e));
 }
 if(next){
  const incoming=path.join(next,file);if(!fs.existsSync(incoming)){todo.push([file,'missing file']);continue}
  const upgraded=json(incoming),old=new Map(original[key].map(x=>[id(x),x]));
  for(const e of upgraded[key])for(const k of keys){
   const v=lookup(e,k),before=old.get(id(e));if(v===undefined)continue;
   if(before&&v===lookup(before,k)&&lookup(byId.get(id(e)),k)){
    set(e,k,lookup(byId.get(id(e)),k));reuse.push([file,id(e),k])
   }else todo.push([file,id(e),k,lookup(before,k),v]);
  }
  output(n.replaceAll('/','-')+'-draft.json',upgraded);
 }
}
const recipes=json(path.join(base,'data/shop/recipes-v1.json')).recipes,shop=json(path.join(base,'data/shop/catalog-v1.json')).Products;
assert.equal(recipes.length,141); const book=read(path.join(base,'../GUIDES.md')),profile=src('LocalProfile');
for(const r of recipes){
 assert.notEqual(r.preview,r.guide.strategy);assert.ok(r.preview.length<=32,r.id);
 assert.equal(shop.find(t=>t.RecipeId===r.id&&t.Kind==='Recipe')?.Description,r.preview);
 assert.ok(profile.includes('case "'+r.id+'":'),r.id);
 for(const s of [r.guide.strategy,r.guide.mulligan])assert.ok(book.includes(s),r.id);
}
const names=new Map(read(path.join(base,'data/card-names.tsv')).trim().split('\n').map(x=>x.split('\t')));
const unknown=new Set();
for(const deck of recipes)for(const c of [...deck.cards,...(deck.sideboards||[]).flatMap(x=>x.cards)])if(!names.has(c.id))unknown.add(c.id);
for(const [id,name] of Object.entries(json(path.join(base,'data/tombs-zh.json'))))assert.equal(names.get(id),name,id);
const cash=src('NativeCashInRank');
assert.ok(cash.includes('string rank = profile.LadderRank(format);')&&cash.includes('profile.LadderRank(format) == rank')&&cash.includes(' + RankLabel(rank) + '));
const lang=json(path.join(base,'data/ui-strings/zhCN.json')),official=json(path.join(up,'data/ui-strings/zhCN.json'));
for(const [k,s] of Object.entries(official))assert.deepEqual(marks(lang[k]),marks(s),k);
for(const [k,s] of Object.entries(json(path.join(base,'launcher-zh.json'))))assert.deepEqual(marks(k),marks(s),k);
const literals=s=>[...s.matchAll(/"((?:[^"\\\n]|\\.)*)"/g)].map(m=>m[1]);
for(const f of files(path.join(up,'plugin'),'.cs')){
 const name=path.relative(path.join(up,'plugin'),f),overlay=path.join(base,'plugin',name);
 const text=read(fs.existsSync(overlay)?overlay:f);
 text.split('\n').forEach((line,i)=>{
  if(/^\s*\/\/|Log(?:Info|Error|Warning)|Exception\(|nameof\(|Diagnostics|\.Patch\(/.test(line))return;
  for(const s of literals(line)){
   if(/\b[A-Za-z]{3,} [a-zA-Z]{2,}/.test(s)&&!han(s)&&s.length<280)candidates.push([name,i+1,s]);
  }
 });
 if(next){
  const nf=path.join(next,'plugin',name);
  if(!fs.existsSync(nf)){changes.push([name,'removed']);continue}
  const prev=new Set(literals(read(f)));
  for(const t of new Set(literals(read(nf))))if(!prev.has(t)&&/[a-z]{2}/i.test(t))changes.push([name,t]);
 }
}
if(next)for(const nf of files(path.join(next,'plugin'),'.cs')){
 const n=path.relative(path.join(next,'plugin'),nf);
 if(!fs.existsSync(path.join(up,'plugin',n)))changes.push([n,'new file',literals(read(nf))]);
}
output('review.json',{missing,terms,unmappedRecipeCards:[...unknown],candidates});
if(next)output('migration.json',{changes,todo,reuse});
console.log({fields,previews:recipes.length,cardNames:names.size,missing:missing.length,terms:terms.length,unmappedRecipeCards:unknown.size,candidates:candidates.length,changed:changes.length,todo:todo.length,reused:reuse.length});

