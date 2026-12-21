// Draw the application mark at each Windows icon size, with 4x supersampling.
const fs=require('node:fs')
const sizes=[16,24,32,48,64,128]
const head=Buffer.alloc(6+16*sizes.length)
head.writeUInt16LE(1,2);head.writeUInt16LE(sizes.length,4)
let next=head.length
const frames=sizes.map((s,i)=>{
  const at=6+i*16
  const pic=Buffer.alloc(40+s*s*4+s*Math.ceil(s/32)*4)
  head[at]=head[at+1]=s;head.writeUInt16LE(1,at+4);head.writeUInt16LE(32,at+6)
  head.writeUInt32LE(pic.length,at+8);head.writeUInt32LE(next,at+12);next+=pic.length
  pic.writeUInt32LE(40,0);pic.writeUInt32LE(s,4);pic.writeUInt32LE(2*s,8)
  pic.writeUInt16LE(1,12);pic.writeUInt16LE(32,14);pic.writeUInt32LE(4*s*s,20)
  for(let y=0;y<s;y++)for(let x=0;x<s;x++){
    const rgba=[0,0,0,0]
    for(let a=0;a<4;a++)for(let b=0;b<4;b++){
      const u=(x+(a+.5)/4)/s,v=(y+(b+.5)/4)/s
      if(Math.hypot(Math.max(0,Math.abs(u-.5)-.27),Math.max(0,Math.abs(v-.5)-.27))>.22)continue
      const plus=Math.abs(u-.47)<.092 && v>.18 && v<.84 ||
                 Math.abs(v-.53)<.092 && u>.15 && u<.8
      const dot=u>.645 && u<.825 && v>.15 && v<.33
      const color=dot?[255,214,112]:plus?[104,235,204]:[16,20,28]
      for(let c=0;c<3;c++)rgba[c]+=color[c]
      rgba[3]++
    }
    const p=40+4*((s-1-y)*s+x)
    for(let k=0;k<3;k++)pic[p+k]=Math.round(rgba[2-k]/(rgba[3]||1))
    pic[p+3]=Math.round(255*rgba[3]/16)
  }
  return pic
})
fs.writeFileSync(process.argv[2],Buffer.concat([head,...frames]),{flag:'wx'})
