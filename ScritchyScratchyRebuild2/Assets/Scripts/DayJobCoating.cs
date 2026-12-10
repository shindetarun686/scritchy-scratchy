using System;
using System.Collections.Generic;
using UnityEngine;

// Recovered: 266px coating, transparent pixels pre-cleared, progress counts
// accumulated brush alpha > .5. The soft radial sponge is provisional until
// the native brush texture/shader have been recovered.
public sealed class DayJobCoating {
    public const int Size=266;
    public const float TrimX=28.0267506f,TrimY=13.0267506f,TrimWidth=222.946503f,TrimHeight=252.973251f;
    readonly byte[] erased=new byte[Size*Size];
    readonly Color32[] food;
    readonly int width,height;
    int cleared;
    public bool dirty=true;
    public float Progress {get{return (float)cleared/erased.Length;}}
    public DayJobCoating(Color32[] source,int width,int height,string saved,string legacy,bool complete){
        this.food=source;this.width=width;this.height=height;
        bool restored=Restore(saved);
        for(int y=0;y<Size;y++)for(int x=0;x<Size;x++){
            int i=y*Size+x;
            if(complete||SourceAlpha(x,y)==0)erased[i]=255;
            else if(!restored&&!String.IsNullOrEmpty(legacy)){
                int old=Math.Min(47,y*48/Size)*64+Math.Min(63,x*64/Size);
                if(old<legacy.Length&&legacy[old]=='1')erased[i]=255;
            }
            if(erased[i]>127)cleared++;
        }
    }
    byte SourceAlpha(int x,int y){
        int sx=Mathf.FloorToInt((x+.5f-TrimX)/TrimWidth*width);
        int sy=Mathf.FloorToInt((Size-y-.5f-TrimY)/TrimHeight*height);
        return sx<0||sy<0||sx>=width||sy>=height?(byte)0:food[sy*width+sx].a;
    }
    public void Wipe(Vector2 uv,float radius){
        float px=uv.x*Size,py=uv.y*Size,rad=Mathf.Max(1,radius*Size);
        for(int y=Math.Max(0,(int)(py-rad));y<Math.Min(Size,py+rad+1);y++)for(int x=Math.Max(0,(int)(px-rad));x<Math.Min(Size,px+rad+1);x++){
            float distance=Vector2.Distance(new Vector2(x+.5f,y+.5f),new Vector2(px,py))/rad;
            if(distance>=1)continue;
            int i=y*Size+x;byte before=erased[i];
            erased[i]=(byte)Math.Min(255,before+Mathf.CeilToInt(48*Mathf.Clamp01((1-distance)*3)));
            if(before<=127&&erased[i]>127)cleared++;
        }
        dirty=true;
    }
    public void Clear(){for(int i=0;i<erased.Length;i++)erased[i]=255;cleared=erased.Length;dirty=true;}
    public Color32[] Pixels(){
        var pixels=(Color32[])food.Clone();
        for(int y=0;y<height;y++)for(int x=0;x<width;x++){
            int mx=Mathf.Clamp(Mathf.FloorToInt(TrimX+(x+.5f)/width*TrimWidth),0,Size-1);
            int my=Mathf.Clamp(Mathf.FloorToInt(Size-TrimY-(y+.5f)/height*TrimHeight),0,Size-1);
            int i=y*width+x;pixels[i].a=(byte)(pixels[i].a*(255-erased[my*Size+mx])/255);
        }
        dirty=false;return pixels;
    }
    public static Rect FoodRect(Rect plate){return new Rect(plate.x+plate.width*TrimX/Size,plate.y+plate.height*Mathf.Max(0,Size-TrimY-TrimHeight)/Size,plate.width*TrimWidth/Size,plate.height*TrimHeight/Size);}
    public string Serialize(){
        var bytes=new List<byte>();
        for(int i=0;i<erased.Length;){byte value=erased[i];int count=1;while(i+count<erased.Length&&erased[i+count]==value&&count<65535)count++;bytes.Add((byte)(count&255));bytes.Add((byte)(count>>8));bytes.Add(value);i+=count;}
        return "r1:"+Convert.ToBase64String(bytes.ToArray());
    }
    bool Restore(string saved){
        if(String.IsNullOrEmpty(saved)||!saved.StartsWith("r1:")||saved.Length>Size*Size*4+3)return false;
        try{
            byte[] bytes=Convert.FromBase64String(saved.Substring(3));if(bytes.Length%3!=0)return false;
            int at=0;var decoded=new byte[erased.Length];
            for(int i=0;i<bytes.Length;i+=3){int count=bytes[i]+(bytes[i+1]<<8);if(count==0||at+count>decoded.Length)return false;for(int j=0;j<count;j++)decoded[at++]=bytes[i+2];}
            if(at!=decoded.Length)return false;Array.Copy(decoded,erased,at);return true;
        }catch(FormatException){return false;}
    }
}
