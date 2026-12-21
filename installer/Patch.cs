// Copyright (c) 2026 Journey Plus Contributors. LicenseRef-MITNC-1.0
using System;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace JourneyPlus {
    // All game strings, fonts, graphics, audio and original code come from the local input.
    internal static class Patch {
        static int Get(byte[] data, int pos) { return BitConverter.ToInt32(data, pos); }
        static void Set(byte[] data, int pos, int n) {
            data[pos] = (byte)n;
            data[pos+1] = (byte)(n>>8);
            data[pos+2] = (byte)(n>>16);
            data[pos+3] = (byte)(n>>24);
        }
        static void Check(bool ok) {
            if (!ok) throw new InvalidDataException();
        }
        static int Chunk(byte[] data, string name) {
            for (int p=8; p<=data.Length-8;) {
                int len=Get(data,p+4);
                Check(len>=0 && len<=data.Length-p-8);
                if (Encoding.ASCII.GetString(data,p,4)==name) return p+8;
                p+=8+len;
            }
            throw new InvalidDataException();
        }
        public static byte[] Digest(byte[] data) { return Digest(data,0,data.Length); }
        static byte[] Digest(byte[] data, int start, int end) {
            using (var hash=SHA256.Create()) return hash.ComputeHash(data,start,end-start);
        }
        public static bool Same(byte[] a, byte[] b) {
            if (a.Length!=b.Length) return false;
            for (int i=0;i<a.Length;i++) if (a[i]!=b[i]) return false;
            return true;
        }
        static void Relocate(byte[] data,int at,int low,int high,int delta) {
            int value=Get(data,at);
            Check(value>=low && value<high);
            Set(data,at,value+delta);
        }
        static void Resources(byte[] src,byte[] dest,int at,int delta,bool textures) {
            int n=Get(src,at);
            Check(n>0 && n<10000);
            for(int i=0;i<n;i++) {
                int addr=at+4+4*i;
                Relocate(dest,addr+delta,at,src.Length,delta);
                if (textures) Relocate(dest,Get(src,addr)+4+delta,at,src.Length,delta);
            }
        }
        static void Fonts(byte[] src,byte[] dest,int low,int high,int delta) {
            int f=Chunk(src,"FONT"), count=0;
            Check(Get(src,f)==20);
            for(int i=0;i<Get(src,f);i++){
                int addr=f+4+i*4, font=Get(src,addr);
                if(font<low)continue;
                Relocate(dest,addr,low,high,delta);
                foreach(int off in new int[]{0,4,28})Relocate(dest,font+off+delta,low,high,delta);
                int glyphs=Get(src,font+40);
                Check(glyphs>0 && glyphs<65536 && font+44+4*glyphs<=high);
                for(int j=0;j<glyphs;j++)Relocate(dest,font+44+4*j+delta,low,high,delta);
                count++;
            }
            Check(count==6);
        }
        static void ApplyMask(BinaryReader reader,byte[] result,int low,int end,int count,bool apply) {
            Check(count>=0 && count<500000);
            for(int i=0;i<count;i++) {
                int p=reader.ReadInt32(), mask=reader.ReadInt32();
                Check(p>=low && p<=end-4);
                if(apply) Set(result,p,Get(result,p)^mask);
            }
        }
        public static byte[] Build(byte[] source,out bool localized) {
            using(var resource=Assembly.GetExecutingAssembly().GetManifestResourceStream("plan"))
            using(var zip=new GZipStream(resource,CompressionMode.Decompress))
            using(var r=new BinaryReader(zip)) {
                Check(r.ReadInt32()==3);
                int begin=r.ReadInt32(), limit=r.ReadInt32(), after=r.ReadInt32();
                int pool=r.ReadInt32(), end=r.ReadInt32(), newPool=r.ReadInt32(), newEnd=r.ReadInt32();
                byte[] beforeCode=r.ReadBytes(32), afterEN=r.ReadBytes(32), afterZH=r.ReadBytes(32);
                byte[] beforeText=r.ReadBytes(32), afterText=r.ReadBytes(32);
                Check(source.Length>end && Encoding.ASCII.GetString(source,0,4)=="FORM" && Get(source,4)==source.Length-8);
                Check(source[Chunk(source,"GEN8")+1]==16 && Chunk(source,"CODE")==begin+8);
                int table=Chunk(source,"STRG"), tx=Chunk(source,"TXTR"), audio=Chunk(source,"AUDO");
                Check(table==limit+4 && Get(source,table)==63977 && pool==table+4+4*63977);
                Check(tx>=end+8 && audio>tx && Chunk(source,"FONT")==2008368);
                Check(Same(Digest(source,begin,limit),beforeCode) && Same(Digest(source,pool,end),beforeText));
                int external=0, p=pool;
                for(int i=0;i<63977;i++) {
                    int actual=Get(source,table+4+4*i);
                    if(actual!=p) {
                        Check(actual>=audio && actual<=source.Length-5);
                        external++;
                    }
                    p+=5+Get(source,p);
                }
                Check(p==end && (external==0 || external==14002));
                localized=external>0;
                Check(localized ? tx-8-end==278466 : tx-8-end<128);
                int delta=localized ? ((newEnd-end+127)/128)*128 : ((newEnd+127)/128)*128-(tx-8);
                Check(delta>0 && delta%128==0);
                byte[] output=new byte[source.Length+delta];
                Buffer.BlockCopy(source,0,output,0,begin);
                Set(output,4,output.Length-8);
                int count=r.ReadInt32();
                Check(count==12713);
                for(int i=0;i<count;i++){
                    int at=r.ReadInt32();
                    Check(at>=8 && at<begin);
                    Relocate(output,at,pool+4,end,newPool-pool);
                }
                int inserted=r.ReadInt32(), pos=begin, offset=0;
                Check(inserted>0 && inserted<64);
                for(int i=0;i<inserted;i++){
                    int next=r.ReadInt32(), n=r.ReadInt32();
                    Check(next>=pos && next<=limit && n>0 && n<=after-next-offset);
                    Buffer.BlockCopy(source,pos,output,pos+offset,next-pos);
                    byte[] extra=r.ReadBytes(n);
                    Check(extra.Length==n);
                    Buffer.BlockCopy(extra,0,output,next+offset,n);
                    pos=next;
                    offset+=n;
                }
                Check(limit+offset==after);
                Buffer.BlockCopy(source,pos,output,pos+offset,limit-pos);
                ApplyMask(r,output,begin,after,r.ReadInt32(),true);
                ApplyMask(r,output,begin,after,2,localized);
                Check(Same(Digest(output,begin,after),localized?afterZH:afterEN));
                int newTable=after+4, nStrings=(newPool-newTable-4)/4;
                Set(output,after,tx+delta-8-newTable);
                Set(output,newTable,nStrings);
                Buffer.BlockCopy(source,pool,output,newPool,end-pool);
                int start=newPool+end-pool;
                Check(r.ReadInt32()==newEnd-start);
                byte[] additions=r.ReadBytes(newEnd-start);
                Check(additions.Length==newEnd-start && r.BaseStream.ReadByte()==-1);
                Buffer.BlockCopy(additions,0,output,start,additions.Length);
                Check(Same(Digest(output,newPool,newEnd),afterText));
                p=newPool;
                for(int i=0;i<nStrings;i++){
                    int old=i<63977?Get(source,table+4+4*i):0;
                    Set(output,newTable+4+4*i,old>=end?old+delta:p);
                    p+=5+Get(output,p);
                }
                Check(p==newEnd);
                int tail=localized?end:tx-8;
                Buffer.BlockCopy(source,tail,output,tail+delta,source.Length-tail);
                if(localized) Fonts(source,output,end,tx-8,delta);
                Resources(source,output,tx,delta,true);
                Resources(source,output,audio,delta,false);
                Check(Chunk(output,"TXTR")==tx+delta && Chunk(output,"AUDO")==audio+delta);
                return output;
            }
        }
    }
}
