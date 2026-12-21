'use strict'
// Maintainer tool. Inputs stay local. The only literal regions are new mod
// instructions, added symbol metadata and new strings. Never ship input files.
const fs = require('node:fs')
const assert = require('node:assert/strict')
const crypto = require('node:crypto')
const gzip = require('node:zlib').gzipSync
const digest = bytes => crypto.createHash('sha256').update(bytes).digest()

function parse(file) {
  const b=fs.readFileSync(file), u=i=>b.readUInt32LE(i), c={}
  assert.equal(u(4)+8,b.length)
  for(let i=8;i<b.length;i+=8+u(i+4)) c[b.toString('ascii',i,i+4)]=i+8
  const code=Array.from({length:u(c.CODE)},(_,n)=>{
    const i=u(c.CODE+4+n*4)
    return {start:i+12+b.readInt32LE(i+12),length:u(i+4)}
  })
  const pool=c.STRG+4+4*u(c.STRG), last=u(pool-4), end=last+5+u(last)
  const locals=c.FUNC+4+12*u(c.FUNC)
  return {b,u,c,code,pool,end,locals}
}
assert.equal(process.argv.length,7,'recipe.cjs clean-en built-en clean-zh built-zh output')
const [a,b,cn,zh]=process.argv.slice(2,6).map(parse)
const result=[]
const num=n=>{const buf=Buffer.alloc(4);buf.writeUInt32LE(n);result.push(buf)}
const bytes=buf=>{num(buf.length);result.push(buf)}
const begin=a.c.CODE-8, limit=a.c.STRG-4, newLimit=b.c.STRG-4
assert.equal(a.c.CODE,7583600)
assert.equal(a.pool,13426688)
assert.equal(a.end,16028093)
assert.equal(a.u(a.c.STRG),63977)
assert.equal(b.u(b.c.STRG),64291)
assert(a.b.subarray(begin,limit).equals(cn.b.subarray(begin,limit)))
assert(a.b.subarray(a.pool,a.end).equals(cn.b.subarray(cn.pool,cn.end)))
assert(b.b.subarray(b.pool,b.end).equals(zh.b.subarray(zh.pool,zh.end)))
assert(a.b.subarray(a.pool,a.end).equals(b.b.subarray(b.pool,b.pool+a.end-a.pool)))
// A fixed, audited set of insertion boundaries for the v0.2.0 GML and CLI 0.9.2.0.
// Fail if a different compiler, script or game layout changes the boundaries.
const spans=[
  [3179,40,148],[3179,1224,84],[3181,0,584],[5506,1664,2864],
  [5508,5600,7416],[5508,5620,76],[5516,156,8664],
  [5521,0,32],[5521,2140,764]
]
const inserts=spans.map(([index,off,n])=>[a.code[index].start+off,n])
for(const [i,m] of a.code.entries()){
  const added=spans.filter(r=>r[0]===i).reduce((s,r)=>s+r[2],0)
  assert.equal(m.length+added,b.code[i].length)
}
inserts.push([a.c.FUNC-8,2920],[a.locals,120])
let old=a.locals+4, fresh=b.locals+4
for(let i=0;i<a.code.length;i++){
  const extra=b.u(fresh)-a.u(old)
  assert(extra>=0)
  old+=8+8*a.u(old)
  fresh+=8+8*b.u(fresh)
  if(extra) inserts.push([old,extra*8])
}
assert.equal(old,a.c.STRG-8)
assert.equal(fresh,b.c.STRG-8)
num(3)
for (const n of [begin,limit,newLimit,a.pool,a.end,b.pool,b.end]) num(n)
for (const data of [a.b.subarray(begin,limit),b.b.subarray(begin,newLimit),
  zh.b.subarray(begin,newLimit),a.b.subarray(a.pool,a.end),b.b.subarray(b.pool,b.end)]) {
  result.push(digest(data))
}
// Relocate the player's existing string pointers, without copying the fields.
const pointers=[]
for(let p=8;p<begin;p+=4){
  if(a.u(p)===b.u(p)) continue
  assert.equal(b.u(p)-a.u(p),b.pool-a.pool)
  assert(a.u(p)>=a.pool+4&&a.u(p)<a.end)
  pointers.push(p)
}
assert.equal(pointers.length,12713)
num(pointers.length)
for(const p of pointers) num(p)
num(inserts.length)
let shift=0, cursor=begin
const corrections=[]
function walk(stop){
  assert(cursor<=stop)
  for(;cursor<stop;cursor+=4){
    const mask=(a.u(cursor)^b.u(cursor+shift))>>>0
    if(mask) corrections.push([cursor+shift,mask])
  }
}
for(const [at,size] of inserts){
  walk(at)
  num(at)
  bytes(b.b.subarray(at+shift,at+shift+size))
  shift+=size
}
walk(limit)
assert.equal(cursor+shift,newLimit)
num(corrections.length)
for(const [addr,mask] of corrections){num(addr);num(mask)}
const languages=[]
for(let i=begin;i<newLimit;i+=4){
  if(b.u(i)!==zh.u(i))languages.push([i,(b.u(i)^zh.u(i))>>>0])
}
assert.equal(languages.length,2)
for(const [addr,mask] of languages){num(addr);num(mask)}
const extra=b.b.subarray(b.pool+a.end-a.pool,b.end)
assert.equal(extra.length,4911)
assert(!extra.includes('jpTest')&&!extra.includes('jpTrace'))
// Only ship added names and text that can be traced to the public mod sources.
const path=require('node:path')
const read=n=>fs.readFileSync(path.join(__dirname,'..',n),'utf8')
const source=['tools/inject.cjs','src/control.gml','src/draw.gml','src/start.gml',
  'src/dialogue.gml','src/walk.gml','src/points.json'].map(read).join('\n')
let used=0
for(let i=0;i<314;i++){
  const length=extra.readUInt32LE(used)
  const value=extra.toString('utf8',used+4,used+4+length)
  assert(source.includes(value),'Unexpected string in generated data')
  used+=length+5
}
assert.equal(used,extra.length)
bytes(extra)
const recipe=Buffer.concat(result)
fs.writeFileSync(process.argv[6],gzip(recipe,{level:9}),{flag:'wx'})
console.log('Generated offline recipe for six events. Verify both outputs before packaging.')
