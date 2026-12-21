const fs=require('fs'),assert=require('assert/strict')
const b=fs.readFileSync(process.argv[2]||'base.win'),u=x=>b.readUInt32LE(x),chunks={}
for(let p=8;p+8<=b.length;p+=8+u(p+4))chunks[b.toString('ascii',p,p+4)]=p+8
const f=chunks.FONT,s=chunks.STRG,d=chunks.TXTR,a=chunks.AUDO, put=(p,v)=>b.writeUInt32LE(v,p)
let p=f+4+4*u(f)
for(let i=0;i<u(f);i++){
 const count=u(p+40)
 assert(u(p+40+4*count)+16===p+44+20*count)
 put(f+4+4*i,p);p+=44+20*count
}
assert.equal(p+512,chunks.TMLN-8)
p=s+4+4*u(s)
let swaps=0
for(let i=0;i<u(s);i++){
 if(u(s+4+4*i)!==p)swaps++
 put(s+4+4*i,p);assert(b[p+4+u(p)]===0);p+=5+u(p)
}
const end=p,align=(n,k)=>Math.ceil(n/k)*k
console.log('Canonical string end',end,'external entries',swaps)
let at=align(end,128)
put(s-4,at-s)
const out=Buffer.alloc(b.length+1024*1024)
b.copy(out,0,0,end)
const w=(p,v)=>out.writeUInt32LE(v,p)
function table(kind,chunk,step,unit){
 out.write(kind,at,4,'ascii');const off=at+8,n=u(chunk)
 w(off,n);at=off+4+4*n+step*n
 for(let i=0;i<n;i++){
  const ix=chunk+4+i*4,t=u(ix),to=off+4+4*n+step*i
  at=align(at,unit)
  if(kind==='TXTR'){
   w(off+4+4*i,to); w(to,u(t)); w(to+4,at)
   const start=u(t+4)
   assert.equal(b.readUInt32BE(start),0x89504e47)
   let stop=start+8
   while(b.toString('ascii',stop+4,stop+8)!=='IEND')stop+=12+b.readUInt32BE(stop)
   stop+=12;b.copy(out,at,start,stop);at+=stop-start
  }else{
   w(off+4+4*i,at);b.copy(out,at,t,t+4+u(t));at+=4+u(t)
  }
 }
 if(kind==='TXTR')at=align(at,4);w(off-4,at-off)
}
table('TXTR',d,8,128);table('AUDO',a,0,4)
w(4,at-8)
fs.writeFileSync(process.argv[3]||'mirror.win',out.subarray(0,at))

