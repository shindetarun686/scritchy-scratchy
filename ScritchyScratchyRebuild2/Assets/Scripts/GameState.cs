using System;
using System.Collections.Generic;
using UnityEngine;

// Names/art are from the shipped APK. Balance values are provisional until
// TicketData/native payout functions are recovered; see RECONSTRUCTION_STATUS.md.
[Serializable] public class TicketDefinition {
    public string name, art; public int price, unlock, mechanic;
    public TicketDefinition(string n,string a,int p,int u,int m){name=n;art=a;price=p;unlock=u;mechanic=m;}
}
[Serializable] public class PendingTicket {
    public int id, definition, seed, reward; public string scratched=""; public bool completed;
}
[Serializable] public class ScratchSave {
    public int version=1,coins=1,totalEarned,completed,nextId=1,prestige;
    public int brush,capacity,bot,luck; public float music=.65f,sound=.8f;
    public int[] experience=new int[12]; public List<PendingTicket> tickets=new List<PendingTicket>();
}
public class GameState {
    public static readonly TicketDefinition[] Definitions={
        new TicketDefinition("Day Job","dayjob",1,0,0),
        new TicketDefinition("Quick Cash","quickcash",5,3,1),
        new TicketDefinition("Mini Scratch","mini",10,8,1),
        new TicketDefinition("Apple Tree","apple",20,15,2),
        new TicketDefinition("Two $ Win","twowin",35,25,3),
        new TicketDefinition("Snake Eyes","snake",60,40,4),
        new TicketDefinition("Scratchy Scratchy","ticket",100,60,1),
        new TicketDefinition("Trick or Treat","halloween",175,85,1),
        new TicketDefinition("Bank Break","bank",300,115,3),
        new TicketDefinition("Scratch n Catch","turtle",500,150,2),
        new TicketDefinition("Mine Bomb","bomb",850,190,4),
        new TicketDefinition("Final Chance","final",1500,240,1)
    };
    public ScratchSave data;
    public GameState(ScratchSave save=null){data=save??new ScratchSave();Normalize();}
    public int Capacity {get{return 3+data.capacity;}}
    public void Normalize(){
        if(data==null || data.version!=1)data=new ScratchSave();
        data.coins=Math.Max(0,data.coins);data.capacity=Math.Max(0,Math.Min(6,data.capacity));
        data.brush=Math.Max(0,Math.Min(5,data.brush));data.luck=Math.Max(0,Math.Min(5,data.luck));
        data.bot=Math.Max(0,Math.Min(3,data.bot));data.prestige=Math.Max(0,data.prestige);
        if(data.experience==null||data.experience.Length!=12)data.experience=new int[12];
        if(data.tickets==null)data.tickets=new List<PendingTicket>();
        data.tickets.RemoveAll(t=>t==null||t.definition<0||t.definition>=Definitions.Length);
        foreach(var t in data.tickets)if(t.scratched==null)t.scratched="";
    }
    public int Level(int i){return data.experience[i]/5;}
    public bool Unlocked(int i){return data.completed>=Definitions[i].unlock;}
    public bool Buy(int i){
        if(i<0||i>=Definitions.Length||!Unlocked(i)||data.tickets.Count>=Capacity||data.coins<Definitions[i].price)return false;
        var seed=UnityEngine.Random.Range(1,int.MaxValue);var rng=new System.Random(seed);
        var multiplier=Definitions[i].mechanic==0?2:new[]{0,1,1,2,2,3,5,10}[rng.Next(8)];
        if(data.luck>0&&rng.Next(100)<data.luck*4)multiplier=Math.Max(2,multiplier);
        int reward=(int)Math.Min(100000000L,(long)Definitions[i].price*multiplier+Level(i));
        reward=(int)Math.Min(100000000L,(long)reward*(100+data.prestige*10)/100);
        data.coins-=Definitions[i].price;
        data.tickets.Add(new PendingTicket{id=data.nextId++,definition=i,seed=seed,reward=reward});return true;
    }
    public bool CashOut(int id){
        var t=data.tickets.Find(v=>v.id==id);if(t==null||!t.completed)return false;
        data.coins=(int)Math.Min(1000000000L,(long)data.coins+t.reward);
        data.totalEarned=(int)Math.Min(1000000000L,(long)data.totalEarned+t.reward);
        data.completed++;data.experience[t.definition]++;data.tickets.Remove(t);return true;
    }
    public int UpgradeCost(int i){int level=i==0?data.brush:i==1?data.capacity:i==2?data.bot:data.luck;return (int)((i==2?75:15)*Math.Pow(2,level));}
    public bool Upgrade(int i){
        int level=i==0?data.brush:i==1?data.capacity:i==2?data.bot:data.luck,limit=i==1?6:i==2?3:5;
        if(i<0||i>3||level>=limit||data.coins<UpgradeCost(i))return false;
        data.coins-=UpgradeCost(i);if(i==0)data.brush++;else if(i==1)data.capacity++;else if(i==2)data.bot++;else data.luck++;return true;
    }
    public bool Prestige(){if(data.totalEarned<10000||data.tickets.Count>0)return false;data=new ScratchSave{prestige=data.prestige+1,music=data.music,sound=data.sound};return true;}
    public string Serialize(){return JsonUtility.ToJson(data);}
    public static GameState Restore(string json){try{return new GameState(JsonUtility.FromJson<ScratchSave>(json));}catch{return new GameState();}}
}
