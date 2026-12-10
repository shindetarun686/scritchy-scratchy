using System;
using System.Collections.Generic;
using UnityEngine;

public static class TicketLayoutGeometry {
    // Serialized positions and hierarchy order come from the APK. Fitting and
    // slot extents are presentation choices until coating meshes are recovered.
    public static List<Rect> Rects(string id,int symbolCount,Rect panel){
        var result=new List<Rect>();var layout=OriginalRules.Layout(id);
        int count=Math.Max(1,symbolCount);
        // Older saves can contain a previous generator's slot count. Display
        // every saved symbol instead of discarding or silently paying hidden ones.
        if(layout==null||layout.slots.Length!=count){
            int cols=Mathf.CeilToInt(Mathf.Sqrt(count)),rows=Mathf.CeilToInt((float)count/cols);
            float width=panel.width/cols,height=panel.height/rows;
            for(int i=0;i<count;i++)result.Add(new Rect(panel.x+i%cols*width+3,panel.y+i/cols*height+3,Math.Max(1,width-6),Math.Max(1,height-6)));
            return result;
        }
        if(count==1){
            if(id=="Day Job"){result.Add(panel);return result;}
            float size=Math.Min(panel.width,panel.height)*.72f;
            result.Add(new Rect(panel.center.x-size*.5f,panel.center.y-size*.5f,size,size));return result;
        }
        float minX=layout.slots[0].x,maxX=minX,minY=layout.slots[0].y,maxY=minY,nearest=float.MaxValue;
        for(int i=0;i<count;i++){
            var at=layout.slots[i];minX=Math.Min(minX,at.x);maxX=Math.Max(maxX,at.x);minY=Math.Min(minY,at.y);maxY=Math.Max(maxY,at.y);
            for(int k=0;k<i;k++){var other=layout.slots[k];float distance=Vector2.Distance(new Vector2(at.x,at.y),new Vector2(other.x,other.y));if(distance>.0001f)nearest=Math.Min(nearest,distance);}
        }
        if(nearest==float.MaxValue)nearest=1;
        float diameter=nearest*.78f,spanX=maxX-minX,spanY=maxY-minY;
        float scale=Math.Min(panel.width*.92f/(spanX+diameter),panel.height*.92f/(spanY+diameter));
        float sizePx=diameter*scale;
        foreach(var slot in layout.slots){
            float x=panel.center.x+(slot.x-(minX+maxX)*.5f)*scale;
            float y=panel.center.y-((slot.y-(minY+maxY)*.5f)*scale);
            result.Add(new Rect(x-sizePx*.5f,y-sizePx*.5f,sizePx,sizePx));
        }
        return result;
    }
    public static bool IsCircular(string id){var layout=OriginalRules.Layout(id);return layout!=null&&layout.isCircular;}
    public static bool Contains(Rect slot,Vector2 point,bool circular){
        if(!slot.Contains(point))return false;
        if(!circular)return true;
        float x=(point.x-slot.center.x)/(slot.width*.5f),y=(point.y-slot.center.y)/(slot.height*.5f);
        return x*x+y*y<=1;
    }
    public static int SlotAt(IList<Rect> slots,Vector2 point,bool circular){
        for(int i=0;i<slots.Count;i++)if(Contains(slots[i],point,circular))return i;
        return -1;
    }
}
