using System;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuBootstrap : MonoBehaviour {
    const int GW=64,GH=48;
    GameState game; string screen="menu",tab="Tickets",modal="",notice=""; float noticeUntil,botClock;
    int page; bool dragging,confirmReset; Vector2 lastScratch,scroll; Matrix4x4 layout;
    Dictionary<string,Texture2D> art=new Dictionary<string,Texture2D>();
    Dictionary<int,Texture2D> masks=new Dictionary<int,Texture2D>();
    Dictionary<int,bool[]> grids=new Dictionary<int,bool[]>();
    Dictionary<int,DayJobCoating> coatings=new Dictionary<int,DayJobCoating>();
    Dictionary<int,Texture2D> foodTextures=new Dictionary<int,Texture2D>();
    PendingTicket focusedTicket; bool focusWanted; float focusBlend,spongeAngle;
    Vector2 toolPointer;
    Texture2D backdrop;GUIStyle text,heading,small;Font font; AudioSource music,sfx,scratchAudio; AudioClip click,win;
    string SaveKey="scritchy.recreation.save.v1";

    void Awake(){
        game=GameState.Restore(PlayerPrefs.GetString(SaveKey,""));
        font=Resources.Load<Font>("GameArt/pixel-font");
        music=gameObject.AddComponent<AudioSource>();music.loop=true;music.volume=game.data.music;
        sfx=gameObject.AddComponent<AudioSource>();sfx.volume=game.data.sound;
        click=Resources.Load<AudioClip>("GameAudio/button-click")??Tone(330,.035f);win=Resources.Load<AudioClip>("GameAudio/cashout")??Tone(660,.17f);
        scratchAudio=gameObject.AddComponent<AudioSource>();scratchAudio.loop=true;scratchAudio.clip=Resources.Load<AudioClip>("GameAudio/scratch-loop");scratchAudio.volume=game.data.sound*.14f;
        StartCoroutine(MusicSequence());
        BuildBackground();
        Debug.Log("RECREATION_READY coins="+game.data.coins+" pending="+game.data.tickets.Count+" completed="+game.data.completed);
    }
    System.Collections.IEnumerator MusicSequence(){
        var intro=Resources.Load<AudioClip>("GameAudio/dayjob-intro");var loop=Resources.Load<AudioClip>("GameAudio/dayjob-loop");
        if(intro){music.loop=false;music.clip=intro;music.Play();yield return new WaitForSeconds(intro.length);}
        if(loop){music.loop=true;music.clip=loop;music.Play();}
    }
    AudioClip Tone(float hz,float seconds){int n=(int)(22050*seconds);var samples=new float[n];for(int i=0;i<n;i++)samples[i]=(float)Math.Sin(i*hz*2*Math.PI/22050)*.10f*(1-(float)i/n);var clip=AudioClip.Create("UI tone",n,1,22050,false);clip.SetData(samples,0);return clip;}
    void BuildBackground(){
        backdrop=new Texture2D(400,225,TextureFormat.RGBA32,false);backdrop.filterMode=FilterMode.Point;
        var pixels=new Color32[400*225];var rand=new System.Random(128);
        for(int y=0;y<225;y++)for(int x=0;x<400;x++){float distance=Vector2.Distance(new Vector2(x,y),new Vector2(200,115))/260f;int c=(int)(47-distance*13)+rand.Next(-5,6);pixels[y*400+x]=new Color32((byte)c,(byte)c,(byte)(c+10),255);}
        backdrop.SetPixels32(pixels);backdrop.Apply();
    }
    void Save(){
        foreach(var t in game.data.tickets){DayJobCoating coating;if(coatings.TryGetValue(t.id,out coating))t.dayJobCoating=coating.Serialize();}
        foreach(var t in game.data.tickets){bool[] grid;if(grids.TryGetValue(t.id,out grid)){var chars=new char[grid.Length];for(int i=0;i<chars.Length;i++)chars[i]=grid[i]?'1':'0';t.scratched=new string(chars);}}
        PlayerPrefs.SetString(SaveKey,game.Serialize());PlayerPrefs.Save();
        Debug.Log("RECREATION_SAVED coins="+game.data.coins+" pending="+game.data.tickets.Count+" completed="+game.data.completed);
    }
    void OnApplicationPause(bool paused){if(paused)Save();}
    void OnApplicationQuit(){Save();}
    void Update(){
        focusBlend=Mathf.MoveTowards(focusBlend,focusWanted?1:0,Time.unscaledDeltaTime/0.35f);
        if(!focusWanted&&focusBlend<=0){if(focusedTicket!=null&&!game.data.tickets.Contains(focusedTicket))ForgetDayJob(focusedTicket);focusedTicket=null;}
        Cursor.visible=true;
        if(Input.GetKeyDown(KeyCode.Escape)){if(modal!="")modal="";else if(focusWanted){focusWanted=false;Save();}else if(screen=="game")GoMenu();}
        if(screen!="game"||modal!=""){dragging=false;if(scratchAudio.isPlaying)scratchAudio.Stop();return;}
        float scale=Mathf.Min(Screen.width/1600f,Screen.height/900f);Vector2 offset=new Vector2((Screen.width-1600*scale)/2,(Screen.height-900*scale)/2);
        Vector2 pointer=((Vector2)new Vector2(Input.mousePosition.x,Screen.height-Input.mousePosition.y)-offset)/scale;
        bool pressed=Input.GetMouseButton(0),released=Input.GetMouseButtonUp(0);
        if(Input.touchCount>0){var touch=Input.GetTouch(0);pointer=(new Vector2(touch.position.x,Screen.height-touch.position.y)-offset)/scale;pressed=touch.phase!=TouchPhase.Ended&&touch.phase!=TouchPhase.Canceled;released=!pressed;}
        Vector2 direction=pointer-toolPointer;if(direction.sqrMagnitude>1)spongeAngle=Mathf.LerpAngle(spongeAngle,Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg+45,.2f);
        toolPointer=pointer;
        if(focusedTicket!=null&&focusWanted&&focusBlend>=1){
            Rect plate=DayJobRect(focusedTicket,Mathf.Max(0,VisibleTickets().IndexOf(focusedTicket)));
            Cursor.visible=!plate.Contains(pointer);
        }
        bool touchedSurface=false;
        if(pressed){
            var visible=VisibleTickets();foreach(var t in visible){if(t.completed)continue;if(t.definition==0&&(focusedTicket!=t||!focusWanted||focusBlend<1))continue;if(focusedTicket!=null&&t!=focusedTicket)continue;int slot=visible.IndexOf(t);Rect r=ScratchRect(t,slot);if(!r.Contains(pointer))continue;
                if(!dragging)lastScratch=pointer;int steps=Mathf.Max(1,Mathf.CeilToInt(Vector2.Distance(lastScratch,pointer)/5));
                for(int i=1;i<=steps;i++)Scratch(t,r,Vector2.Lerp(lastScratch,pointer,(float)i/steps),.055f+game.data.brush*.018f,slot);
                lastScratch=pointer;dragging=true;touchedSurface=true;
            }
        }else dragging=false;
        if(!touchedSurface)dragging=false;
        scratchAudio.volume=game.data.sound*.14f;
        if(dragging&&scratchAudio.clip&&!scratchAudio.isPlaying)scratchAudio.Play();else if(!dragging&&scratchAudio.isPlaying)scratchAudio.Stop();
        if(released)Save();
        botClock+=Time.deltaTime;
        if(game.data.bot>0&&botClock>.12f){botClock=0;var pending=game.data.tickets.Find(t=>!t.completed&&t.definition!=0);if(pending!=null){int slot=VisibleTickets().IndexOf(pending);Rect r=ScratchRect(pending,Mathf.Max(0,slot));pending.autoScratched=true;Scratch(pending,r,new Vector2(r.x+UnityEngine.Random.value*r.width,r.y+UnityEngine.Random.value*r.height),.035f*game.data.bot,Mathf.Max(0,slot));}}
    }
    List<PendingTicket> VisibleTickets(){int start=Math.Min(page*3,Math.Max(0,game.data.tickets.Count-1)/3*3);return game.data.tickets.GetRange(start,Math.Min(3,game.data.tickets.Count-start));}
    Rect TicketRect(int slot){return new Rect(385+slot*282,300,260,365);}
    Rect DayJobRect(PendingTicket t,int slot){Rect desk=new Rect(650+slot*140,365,100,100);return t==focusedTicket?LerpRect(desk,new Rect(177,80,733,733),Mathf.SmoothStep(0,1,focusBlend)):desk;}
    static Rect LerpRect(Rect a,Rect b,float t){return new Rect(Mathf.Lerp(a.x,b.x,t),Mathf.Lerp(a.y,b.y,t),Mathf.Lerp(a.width,b.width,t),Mathf.Lerp(a.height,b.height,t));}
    Rect ScratchRect(PendingTicket t,int slot){if(t.definition==0)return DayJobRect(t,slot);Rect c=TicketRect(slot);return new Rect(c.x+20,c.y+90,220,220);}
    List<Rect> SlotRects(PendingTicket t,int ticketSlot){
        int count=t.symbols==null||t.symbols.Length==0?GameState.SlotCount(t.definition):t.symbols.Length;
        return TicketLayoutGeometry.Rects(GameState.Definitions[t.definition].name,count,ScratchRect(t,ticketSlot));
    }
    bool IsCircularTicket(PendingTicket t){return TicketLayoutGeometry.IsCircular(GameState.Definitions[t.definition].name);}
    bool IsBlocked(PendingTicket t,int index){return t.blocked!=null&&index>=0&&index<t.blocked.Length&&t.blocked[index];}
    bool[] Grid(PendingTicket t){bool[] grid;if(!grids.TryGetValue(t.id,out grid)){grid=new bool[GW*GH];for(int i=0;i<Math.Min(grid.Length,t.scratched.Length);i++)grid[i]=t.scratched[i]=='1';grids[t.id]=grid;}return grid;}
    Texture2D Mask(PendingTicket t,int ticketSlot){Texture2D tex;if(!masks.TryGetValue(t.id,out tex)){tex=new Texture2D(GW,GH,TextureFormat.RGBA32,false);tex.filterMode=FilterMode.Point;masks[t.id]=tex;}UpdateMask(t,ticketSlot);return tex;}
    void UpdateMask(PendingTicket t,int ticketSlot){
        Texture2D tex;if(!masks.TryGetValue(t.id,out tex))return;
        var grid=Grid(t);var pixels=new Color32[grid.Length];Rect panel=ScratchRect(t,ticketSlot);var slots=SlotRects(t,ticketSlot);bool circular=IsCircularTicket(t);
        for(int y=0;y<GH;y++)for(int x=0;x<GW;x++){
            int i=y*GW+x;Vector2 point=new Vector2(panel.x+(x+.5f)/GW*panel.width,panel.y+(y+.5f)/GH*panel.height);
            int slotIndex=TicketLayoutGeometry.SlotAt(slots,point,circular);bool blocked=slotIndex>=0&&IsBlocked(t,slotIndex);
            byte shade=(byte)(t.definition==0?90+(x*17+y*7)%25:155+(x*7+y*11)%24);
            pixels[(GH-1-y)*GW+x]=slotIndex<0?new Color32(0,0,0,0):blocked?new Color32(65,70,78,255):grid[i]?new Color32(0,0,0,0):new Color32(shade,(byte)(t.definition==0?shade-30:shade),(byte)(t.definition==0?shade-50:shade+5),255);
        }
        tex.SetPixels32(pixels);tex.Apply();
    }
    void Scratch(PendingTicket t,Rect rect,Vector2 pointer,float radius,int ticketSlot){
        if(t.completed)return;
        if(t.definition==0){
            var coating=Coating(t);coating.Wipe(new Vector2((pointer.x-rect.x)/rect.width,(pointer.y-rect.y)/rect.height),radius);
            t.slotScratch=new[]{coating.Progress};
            if(coating.Progress>=GameState.Definitions[0].Rule.scratchRatio){t.completed=true;t.allScratched=true;coating.Clear();Save();Debug.Log("DAYJOB_CLEANED id="+t.id);}
            return;
        }
        Mask(t,ticketSlot);var grid=Grid(t);var slots=SlotRects(t,ticketSlot);bool circular=IsCircularTicket(t);
        int touchedSlot=TicketLayoutGeometry.SlotAt(slots,pointer,circular);if(touchedSlot<0||IsBlocked(t,touchedSlot))return;
        float px=(pointer.x-rect.x)/rect.width*GW,py=(pointer.y-rect.y)/rect.height*GH,rad=radius*GW;
        for(int y=Math.Max(0,(int)(py-rad));y<Math.Min(GH,py+rad);y++)for(int x=Math.Max(0,(int)(px-rad));x<Math.Min(GW,px+rad);x++){
            if((x-px)*(x-px)+(y-py)*(y-py)>=rad*rad)continue;
            var point=new Vector2(rect.x+(x+.5f)/GW*rect.width,rect.y+(y+.5f)/GH*rect.height);
            int at=TicketLayoutGeometry.SlotAt(slots,point,circular);if(at>=0&&!IsBlocked(t,at))grid[y*GW+x]=true;
        }
        Rect panel=ScratchRect(t,ticketSlot);int revealed=0,total=0;var slotTotal=new int[slots.Count];var slotRevealed=new int[slots.Count];
        for(int y=0;y<GH;y++)for(int x=0;x<GW;x++){
            var point=new Vector2(panel.x+(x+.5f)/GW*panel.width,panel.y+(y+.5f)/GH*panel.height);
            int at=TicketLayoutGeometry.SlotAt(slots,point,circular);if(at<0||IsBlocked(t,at))continue;
            total++;slotTotal[at]++;if(grid[y*GW+x]){revealed++;slotRevealed[at]++;}
        }
        t.slotScratch=new float[slots.Count];t.allScratched=total>0;
        float threshold=GameState.Definitions[t.definition].Rule.scratchRatio;
        for(int k=0;k<slots.Count;k++){t.slotScratch[k]=slotTotal[k]>0?(float)slotRevealed[k]/slotTotal[k]:0;if(!IsBlocked(t,k)&&t.slotScratch[k]<threshold)t.allScratched=false;}
        if(total>0&&(float)revealed/total>=threshold){t.completed=true;for(int i=0;i<grid.Length;i++)grid[i]=true;sfx.PlayOneShot(win);Toast("Ready to settle $"+Money(game.Reward(t)));Save();}
        UpdateMask(t,ticketSlot);
    }
    void Toast(string s){notice=s;noticeUntil=Time.unscaledTime+3;}
    string Money(double value){return Math.Abs(value)<1000000?value.ToString("N0"):value.ToString("G3");}
    Texture2D Art(string key){Texture2D tex;if(!art.TryGetValue(key,out tex)){tex=Resources.Load<Texture2D>("GameArt/"+key);if(tex)tex.filterMode=FilterMode.Point;art[key]=tex;}return tex;}
    void Pic(string key,Rect r){var tex=Art(key);if(tex)GUI.DrawTexture(r,tex,ScaleMode.StretchToFill,true);}
    void Box(Rect r,Color color){var old=GUI.color;GUI.color=old*color;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
    void Label(Rect r,string s,int size=25,Color? color=null,TextAnchor align=TextAnchor.MiddleCenter){text.fontSize=size;text.normal.textColor=color??Color.white;text.alignment=align;GUI.Label(r,s,text);}
    void PixelBox(Rect r,Color color,float cut=6){Box(new Rect(r.x+cut,r.y,r.width-cut*2,r.height),color);Box(new Rect(r.x,r.y+cut,r.width,r.height-cut*2),color);}
    bool Button(Rect r,string s,Color? color=null,bool enabled=true,int fontSize=28){
        Color tint=enabled?(color??new Color(.26f,.51f,.60f)):new Color(.25f,.27f,.29f);
        PixelBox(new Rect(r.x+5,r.y+7,r.width,r.height),new Color(0,0,0,.22f));PixelBox(r,tint*.78f);PixelBox(new Rect(r.x+5,r.y+5,r.width-10,r.height-10),tint);Box(new Rect(r.x+6,r.y+r.height*.52f,r.width-12,r.height*.48f-6),new Color(0,0,0,.08f));
        bool hit=GUI.Button(r,GUIContent.none,GUIStyle.none)&&enabled;Label(new Rect(r.x+2,r.y+3,r.width,r.height),s,fontSize,Color.black);Label(r,s,fontSize,enabled?Color.white:new Color(.6f,.6f,.6f));if(hit)sfx.PlayOneShot(click);return hit;
    }
    void OnGUI(){
        if(game==null)return;if(text==null){text=new GUIStyle(GUI.skin.label);if(font)text.font=font;text.wordWrap=true;heading=new GUIStyle(text);small=new GUIStyle(text);}
        float scale=Mathf.Min(Screen.width/1600f,Screen.height/900f);layout=Matrix4x4.TRS(new Vector3((Screen.width-1600*scale)/2,(Screen.height-900*scale)/2,0),Quaternion.identity,new Vector3(scale,scale,1));GUI.matrix=layout;
        GUI.DrawTexture(new Rect(0,0,1600,900),backdrop);
        GUI.enabled=modal=="";
        if(screen=="menu")Menu();else Playfield();
        GUI.enabled=true;
        if(modal!="")Modal();
        if(Time.unscaledTime<noticeUntil){Box(new Rect(465,810,800,60),new Color(.06f,.07f,.1f,.94f));Label(new Rect(470,815,790,50),notice,22);}
        Label(new Rect(1310,872,280,22),"Recreation • development build",13,new Color(.55f,.55f,.6f));
    }
    void Menu(){
        var old=GUI.color;GUI.color=new Color(1,.8f,.3f,.4f);Pic("glow",new Rect(485,20,640,320));GUI.color=old;
        Pic("logo",new Rect(525,50,624,258));Pic("desk",new Rect(276,365,1047,799));
        if(Button(new Rect(680,450,240,86),"Play",null,true,38)){screen="game";page=0;}
        if(Button(new Rect(680,554,240,86),"Settings",null,true,38))modal="settings";
        if(Button(new Rect(680,658,240,86),"Quit Game",null,true,38))modal="quit";
        if(Button(new Rect(567,795,225,76),"",new Color(.24f,.31f,.65f)))Application.OpenURL("https://discord.com/invite/sr6BvqUkCF");
        Pic("discord",new Rect(595,817,38,31));Label(new Rect(640,795,145,76),"Discord",30);
        if(Button(new Rect(825,795,210,76),"Credits",new Color(.61f,.39f,.14f)))modal="credits";
    }
    void GoMenu(){Save();screen="menu";modal="";focusWanted=false;focusBlend=0;focusedTicket=null;Cursor.visible=true;}
    void Playfield(){
        Pic("desk",LerpRect(new Rect(340,170,910,730),new Rect(-260,-230,2100,1700),Mathf.SmoothStep(0,1,focusBlend)));
        var originalColor=GUI.color;GUI.color=new Color(1,1,1,1-focusBlend);GUI.enabled=GUI.enabled&&focusBlend==0;
        Pic("phone-base",new Rect(1070,166,129,109));Pic("phone-top",new Rect(1034,145,195,73));Pic("phone-dial",new Rect(1098,194,66,66));
        if(GUI.Button(new Rect(1034,145,195,170),GUIContent.none,GUIStyle.none))modal="phone";
        Box(new Rect(25,0,291,104),new Color(.38f,.27f,.16f));Box(new Rect(28,0,285,62),new Color(.51f,.36f,.24f));Pic("coin",new Rect(135,12,42,42));Label(new Rect(182,0,130,64),game.data.coins.ToString("N0"),32,new Color(1,.8f,.15f),TextAnchor.MiddleLeft);
        if(game.data.goal<OriginalRules.Goals.Length){
            double needed=OriginalRules.Goals[game.data.goal].moneyNeeded;
            Box(new Rect(28,66,285,35),new Color(.51f,.32f,.13f));
            Box(new Rect(29,67,Mathf.Clamp01((float)(game.data.goalEarned/needed))*283,32),new Color(.94f,.57f,.16f));
            Label(new Rect(28,64,285,38),Money(game.data.goalEarned)+" / "+Money(needed),25);
        }
        if(Button(new Rect(1518,0,70,65),"")){modal="settings";}Pic("gear",new Rect(1525,6,55,55));
        if(Button(new Rect(420,0,75,65),"="))modal="progress";
        if(Button(new Rect(26,118,142,52),"Tickets",tab=="Tickets"?new Color(.24f,.47f,.55f):new Color(.3f,.32f,.33f)))tab="Tickets";
        if(Button(new Rect(175,118,141,52),"Gadgets",tab=="Gadgets"?new Color(.24f,.47f,.55f):new Color(.3f,.32f,.33f)))tab="Gadgets";
        Box(new Rect(25,182,291,706),new Color(.025f,.028f,.05f,.7f));
        if(tab=="Tickets")TicketShop();else GadgetShop();
        var visible=VisibleTickets();
        for(int slot=0;slot<visible.Count;slot++)DrawTicket(visible[slot],slot);
        if(game.data.tickets.Count==0){Label(new Rect(420,370,760,70),"Choose a ticket to start scratching",27,new Color(.23f,.15f,.09f));Label(new Rect(480,435,640,100),"Hold and drag to scratch.\nCollect your reward when the surface is clear.",21,new Color(.30f,.20f,.12f));}
        if(game.data.tickets.Count>3){if(Button(new Rect(410,730,180,50),"Previous"))page=Math.Max(0,page-1);if(Button(new Rect(980,730,180,50),"Next"))page=Math.Min((game.data.tickets.Count-1)/3,page+1);}
        if(Button(new Rect(1300,740,240,60),"Save & Menu"))GoMenu();
        if(game.data.coins<1&&game.data.tickets.Count==0){if(Button(new Rect(1300,650,240,60),"Day Job advance")){game.data.coins=1;Save();Toast("$1 advance — buy a Day Job");}}
        GUI.color=originalColor;GUI.enabled=modal=="";
        if(focusedTicket!=null){DrawDayJob(focusedTicket,Mathf.Max(0,visible.IndexOf(focusedTicket)));}
    }
    void TicketShop(){
        var order=GameState.ShopOrder();int headers=0,lastCatalog=0;
        foreach(int i in order){int catalog=GameState.Definitions[i].Rule.catalog;if(catalog!=lastCatalog){headers++;lastCatalog=catalog;}}
        scroll=GUI.BeginScrollView(new Rect(27,184,287,700),scroll,new Rect(0,0,260,order.Count*102+headers*92));
        int y=0;lastCatalog=0;
        foreach(int i in order){
            var d=GameState.Definitions[i];int catalog=d.Rule.catalog;
            if(catalog!=lastCatalog){
                Box(new Rect(2,y+2,258,84),new Color(.20f,.32f,.57f));
                Label(new Rect(8,y+3,246,37),"Scritchy Scratchy",24,new Color(1,.88f,.3f));
                Label(new Rect(8,y+39,246,36),"Catalogue #"+catalog,23,new Color(1,.88f,.3f));
                y+=92;lastCatalog=catalog;
            }
            bool unlocked=game.Unlocked(i);
            Box(new Rect(2,y+2,258,94),unlocked?new Color(.025f,.025f,.04f,.9f):new Color(.12f,.20f,.39f,.96f));
            if(unlocked){
                Pic(d.art,new Rect(10,y+17,48,60));Label(new Rect(68,y+3,185,37),d.name,20,Color.white,TextAnchor.MiddleLeft);
                Label(new Rect(68,y+36,185,26),"$ "+Money(d.price),16,game.data.coins>=d.price?Color.white:new Color(1,.28f,.28f),TextAnchor.MiddleLeft);
                Label(new Rect(68,y+62,180,25),"Lvl "+game.Level(i),15,new Color(.6f,.65f,.6f),TextAnchor.MiddleLeft);
                Box(new Rect(120,y+76,125,5),new Color(.12f,.23f,.12f));Box(new Rect(120,y+76,125*game.XPProgress(i),5),new Color(.3f,.7f,.2f));
            }else{
                Box(new Rect(20,y+38,30,33),new Color(.48f,.50f,.55f));
                Box(new Rect(26,y+28,18,22),new Color(.48f,.50f,.55f));
                Box(new Rect(30,y+32,10,13),new Color(.12f,.20f,.39f));
                Label(new Rect(66,y+17,180,62),"Locked",25,new Color(.7f,.73f,.78f),TextAnchor.MiddleLeft);
            }
            if(GUI.Button(new Rect(2,y+2,258,94),GUIContent.none,GUIStyle.none)){
                if(game.Buy(i)){sfx.PlayOneShot(click);page=(game.data.tickets.Count-1)/3;Save();}
                else Toast(!unlocked?"Complete the earnings goals to unlock this":game.data.tickets.Count>=game.Capacity?"Your desk is full":"Not enough coins");
            }
            y+=102;
        }GUI.EndScrollView();
    }
    void GadgetShop(){string[] names={"Scratching tool","Larger desk","Scratch Bot","Lucky Charm"};string[] icons={"sponge","desk","bot","clover"};string[] descriptions={"Wider scratch area","One more ticket slot","Scratches automatically","Improves winning chances"};
        for(int i=0;i<4;i++){int y=196+i*158;Pic(icons[i],new Rect(38,y+12,54,54));Label(new Rect(95,y,210,50),names[i],20);Label(new Rect(38,y+60,264,35),descriptions[i],17);int level=game.UpgradeLevel(i),max=game.UpgradeLimit(i);
            if(Button(new Rect(45,y+104,250,40),level>=max?"Max level":"Lv "+level+"  •  $"+Money(game.UpgradeCost(i)),null,level<max)){if(game.Upgrade(i)){Save();Toast("Upgrade purchased");}else Toast("Not enough coins");}}
    }
    void DrawTicket(PendingTicket t,int slot){Rect r=TicketRect(slot);var d=GameState.Definitions[t.definition];
        if(t.definition==0){if(t!=focusedTicket)DrawDayJob(t,slot);return;}
        if(t.definition==0){Label(new Rect(r.x,r.y-40,r.width,40),"Day Job",25,new Color(.23f,.15f,.08f));Pic(t.symbol=="Broken"?"dayjob-broken":"plate",ScratchRect(t,slot));if(t.symbol=="Gold Ring_DJ")Pic("dayjob-ring",new Rect(r.x+95,r.y+155,70,70));}
        else{Box(new Rect(r.x+6,r.y+6,r.width,r.height),new Color(0,0,0,.2f));Box(r,new Color(.94f,.83f,.53f));Pic(d.art,r);Box(ScratchRect(t,slot),new Color(.95f,.91f,.75f));Label(new Rect(r.x,r.y+9,r.width,65),d.name,23,new Color(.22f,.13f,.06f));}
        Rect scratch=ScratchRect(t,slot);
        if(t.definition!=0){
            string[] symbols=t.symbols;
            if(symbols==null||symbols.Length==0){symbols=new[]{"*","7","$"};}
            var slots=SlotRects(t,slot);for(int i=0;i<symbols.Length&&i<slots.Count;i++)Label(slots[i],SymbolGlyph(symbols[i]),t.definition==4?24:30,new Color(.23f,.25f,.35f));
        }
        GUI.DrawTexture(scratch,Mask(t,slot));
        if(!t.completed){Label(new Rect(r.x,r.y+320,r.width,40),t.definition==0?"Clean the plate":"Scratch to reveal",20,new Color(.24f,.15f,.08f));}
        else if(Button(new Rect(r.x,r.y+330,r.width,55),game.Reward(t)>0?"Collect $"+Money(game.Reward(t)):game.Reward(t)<0?"Settle -$"+Money(-game.Reward(t)):"Finish",new Color(.22f,.49f,.29f))){game.CashOut(t.id);Destroy(masks[t.id]);masks.Remove(t.id);grids.Remove(t.id);Save();sfx.PlayOneShot(win);Toast("Reward saved • "+game.data.completed+" tickets completed");}
    }
    DayJobCoating Coating(PendingTicket t){
        DayJobCoating result;if(!coatings.TryGetValue(t.id,out result)){
            var food=Art("dayjob-food");result=new DayJobCoating(food.GetPixels32(),food.width,food.height,t.dayJobCoating,t.scratched,t.completed);coatings[t.id]=result;
        }return result;
    }
    Texture2D Food(PendingTicket t){
        var coating=Coating(t);Texture2D texture;
        if(!foodTextures.TryGetValue(t.id,out texture)){var source=Art("dayjob-food");texture=new Texture2D(source.width,source.height,TextureFormat.RGBA32,false);texture.filterMode=FilterMode.Point;foodTextures[t.id]=texture;coating.dirty=true;}
        if(coating.dirty){texture.SetPixels32(coating.Pixels());texture.Apply();}return texture;
    }
    void ForgetDayJob(PendingTicket t){Texture2D texture;if(foodTextures.TryGetValue(t.id,out texture))Destroy(texture);foodTextures.Remove(t.id);coatings.Remove(t.id);grids.Remove(t.id);}
    void DrawDayJob(PendingTicket t,int slot){
        Rect plate=DayJobRect(t,slot);
        Pic(t.symbol=="Broken"?"dayjob-broken":"plate",plate);
        if(t.symbol=="Gold Ring_DJ")Pic("dayjob-ring",new Rect(plate.x+plate.width*.36f,plate.y+plate.height*.38f,plate.width*.28f,plate.height*.28f));
        if(!t.completed)GUI.DrawTexture(DayJobCoating.FoodRect(plate),Food(t));
        if(t!=focusedTicket){
            if(GUI.Button(plate,GUIContent.none,GUIStyle.none)){focusedTicket=t;focusWanted=true;dragging=false;Debug.Log("DAYJOB_FOCUSED id="+t.id);}
            return;
        }
        var previous=GUI.color;GUI.color=new Color(1,1,1,focusBlend);
        var panel=new Rect(980,247,450,412);PixelBox(panel,new Color(.12f,.09f,.07f,.82f),12);
        Label(new Rect(1000,257,405,54),"Day Job",38);
        Label(new Rect(1008,324,389,70),GameState.Definitions[0].Rule.description,25,new Color(.9f,.9f,.9f),TextAnchor.MiddleLeft);
        Label(new Rect(1008,428,389,48),"Symbol chance",29,Color.white,TextAnchor.MiddleLeft);
        var symbols=OriginalRules.TicketSymbols("Day Job");
        float total=0,cleanWeight=0;foreach(var s in symbols){float weight=s.chances[0];total+=weight;if(s.id=="Clean"||s.id=="Gold Ring_DJ")cleanWeight+=weight;}
        for(int i=0;i<2;i++){
            string id=i==0?"Clean":"Broken";var symbol=Array.Find(symbols,s=>s.id==id);
            Pic(i==0?"plate":"dayjob-broken",new Rect(1014,495+i*79,60,60));
            float chance=total>0?(i==0?cleanWeight:symbol.chances[0])/total*100:0;
            Label(new Rect(1087,490+i*79,110,64),chance.ToString("N0")+"%",29,Color.white,TextAnchor.MiddleLeft);
            double value=symbol==null?0:game.ChallengeSymbolValue(symbol)*game.TicketMultiplier(t);
            Label(new Rect(1215,490+i*79,180,64),"$ "+(value<0?"-":"")+Money(Math.Abs(value)),30,Color.white,TextAnchor.MiddleRight);
        }
        if(t.completed&&focusWanted&&focusBlend>=1){
            double reward=game.Reward(t);
            if(Button(new Rect(410,810,260,66),(reward<0?"-$":"$")+Money(Math.Abs(reward)),new Color(1,.77f,.08f),true,37)){
                if(game.CashOut(t.id)){focusWanted=false;Save();sfx.PlayOneShot(win);Debug.Log("DAYJOB_COLLECTED id="+t.id+" reward="+reward);}
            }
        }
        GUI.color=previous;
        if(focusWanted&&focusBlend>=1&&plate.Contains(toolPointer)&&modal==""){
            var matrix=GUI.matrix;GUIUtility.RotateAroundPivot(spongeAngle,toolPointer);Pic("sponge",new Rect(toolPointer.x-32,toolPointer.y-35,64,70));GUI.matrix=matrix;
        }
    }
    void OnDisable(){Cursor.visible=true;}
    void OnApplicationFocus(bool hasFocus){if(!hasFocus){Cursor.visible=true;dragging=false;}}
    string SymbolGlyph(string id){
        if(String.IsNullOrEmpty(id))return "?";
        if(id.IndexOf("Money",StringComparison.OrdinalIgnoreCase)>=0)return "$";
        if(id.IndexOf("Bill",StringComparison.OrdinalIgnoreCase)>=0)return "B";
        if(id.IndexOf("Bag",StringComparison.OrdinalIgnoreCase)>=0)return "◆";
        if(id.IndexOf("Coin",StringComparison.OrdinalIgnoreCase)>=0||id.IndexOf("Penn",StringComparison.OrdinalIgnoreCase)>=0)return "¢";
        if(id.IndexOf("Apple",StringComparison.OrdinalIgnoreCase)>=0)return "A";
        if(id.IndexOf("Ring",StringComparison.OrdinalIgnoreCase)>=0)return "○";
        return id.Length>2?id.Substring(0,2):id;
    }
    void Modal(){
        Box(new Rect(0,0,1600,900),new Color(0,0,0,.72f));Box(new Rect(410,145,780,600),new Color(.12f,.15f,.19f));Box(new Rect(420,155,760,580),new Color(.18f,.22f,.27f));
        Label(new Rect(460,175,680,65),modal.ToUpperInvariant(),34);
        if(modal=="settings"){
            Label(new Rect(470,275,220,60),"Music",25);game.data.music=GUI.HorizontalSlider(new Rect(720,300,350,25),game.data.music,0,1);
            Label(new Rect(470,365,220,60),"Sound effects",25);game.data.sound=GUI.HorizontalSlider(new Rect(720,390,350,25),game.data.sound,0,1);music.volume=game.data.music;sfx.volume=game.data.sound;
            if(Button(new Rect(520,485,560,55),confirmReset?"Confirm: erase local progress":"Reset local progress",new Color(.55f,.22f,.19f))){if(confirmReset){foreach(var mask in masks.Values)Destroy(mask);masks.Clear();grids.Clear();foreach(var food in foodTextures.Values)Destroy(food);foodTextures.Clear();coatings.Clear();focusedTicket=null;focusWanted=false;focusBlend=0;game=new GameState();Save();confirmReset=false;Toast("Progress reset");}else confirmReset=true;}
            Label(new Rect(490,550,620,70),"Volume changes apply immediately and are saved.",18,new Color(.7f,.75f,.8f));
        }else if(modal=="progress"){
            Label(new Rect(490,260,620,120),"Tickets completed: "+game.data.completed+"\nTotal earned: $"+Money(game.data.totalEarned)+"\n"+(game.data.goal<OriginalRules.Goals.Length?"Current goal: $"+Money(game.data.goalEarned)+" / $"+Money(OriginalRules.Goals[game.data.goal].moneyNeeded):"All earnings goals completed"),23);
            Label(new Rect(490,375,620,80),"Prestige "+game.data.prestige+"  •  +"+(game.data.prestige*10)+"% rewards\nPrestige requires $10,000 earned and an empty desk.",23);
            if(Button(new Rect(565,500,470,65),"Prestige & start again",null,game.data.totalEarned>=10000&&game.data.tickets.Count==0)){game.Prestige();Save();Toast("New run started");modal="";}
        }else if(modal=="phone"){
            Pic("phone-base",new Rect(690,265,220,180));Label(new Rect(490,455,620,90),"Keep scratching! Complete tickets to unlock the next scratch cards.",26);
        }else if(modal=="credits"){
            Label(new Rect(495,260,610,260),"Scritchy Scratchy\nOriginal game: Funday Games\n\nLocal reconstruction in development\nArtwork recovered from the supplied APK\nGame rules still being compared with the reference",24);
        }else if(modal=="quit"){
            Label(new Rect(495,290,610,120),"Save your progress and exit?",28);if(Button(new Rect(565,470,470,65),"Save & Quit")){Save();Application.Quit();GoMenu();}
        }
        if(Button(new Rect(660,650,280,60),"Back")){modal="";confirmReset=false;Save();}
    }
}
