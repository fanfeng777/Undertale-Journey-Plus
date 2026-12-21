const fs=require('fs'), assert=require('assert/strict')
function read(path) {
 const b=fs.readFileSync(path), u=x=>b.readUInt32LE(x), c={}
 assert.equal(u(4),b.length-8)
 for(let p=8;p+8<=b.length;p+=8+u(p+4)) c[b.toString('ascii',p,p+4)]=p+8
 const s=c.STRG,n=u(s),f=c.FONT
 const end=u(s+n*4)+5+u(u(s+n*4))
 return {b,u,c,s,n,f,end}
}
const o=read('base.win'),q=read(process.argv[2]||'compiled.win')
const delta=Math.ceil((q.end-o.end)/128)*128
assert(delta>=0 && o.n<=q.n)
const out=Buffer.concat([q.b.subarray(0,q.end),Buffer.alloc(o.end+delta-q.end),o.b.subarray(o.end)])
const w=(at,v)=>out.writeUInt32LE(v,at)
w(4,out.length-8)
w(q.s-4,o.c.TXTR-8+delta-q.s)
let p=o.s+4+o.n*4,ext=0,fc=0
for(let i=0;i<o.n;i++){
 const at=q.s+4+4*i,t=q.u(at),raw=o.u(o.s+4+4*i)
 assert(o.b.subarray(p,p+5+o.u(p)).equals(q.b.subarray(t,t+5+q.u(t))),'string '+i)
 if(raw!==p) {
  assert(raw>=o.end)
  w(at,raw+delta);ext++
 }
 p+=5+o.u(p)
}
assert.equal(p,o.end)
assert.equal(ext,14002)
function movePtr(a){
 const v=o.u(a)
 assert(v>=o.end && v<o.b.length)
 w(a+delta,v+delta)
}
for(let i=0;i<o.u(o.f);i++){
 const t=o.u(o.f+4+4*i)
 if(t<o.end) continue
 fc++
 w(q.f+4+4*i,t+delta)
 for(const k of [0,4,28])movePtr(t+k)
 for(let j=0;j<o.u(t+40);j++)movePtr(t+44+4*j)
}
assert.equal(fc,6)
for(const k of ['TXTR','AUDO']){
 const c=o.c[k]
 for(let i=0;i<o.u(c);i++){
  const at=c+4+4*i
  movePtr(at)
  if(k==='TXTR')movePtr(o.u(at)+4)
 }
}
for(let i=0;i<o.n;i++){
 const a=o.u(o.s+4+4*i),b=out.readUInt32LE(q.s+4+4*i),len=5+o.u(a)
 assert(o.b.subarray(a,a+len).equals(out.subarray(b,b+len)),'changed string '+i)
}
if(delta===0)assert(out.equals(o.b))
fs.writeFileSync(process.argv[3]||'final.win',out)
console.log('Verified',o.n,'original strings including',ext,'localized entries and',fc,'fonts; delta',delta,'bytes.')
