using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable] public class TicketDefinition {
    public string name,art; public int mechanic;
    public TicketDefinition(string n,string a,int m){name=n;art=a;mechanic=m;}
    public OriginalTicketRule Rule {get{return OriginalRules.Ticket(name);}}
    public double price {get{return Rule.price;}}
    public double unlock {get{return OriginalRules.UnlockMoney(name);}}
}
[Serializable] public class PendingTicket {
    public int id,definition,seed; public double reward;
    public string scratched="",symbol="",dayJobCoating=""; public string[] symbols=new string[0];
    public bool[] blocked=new bool[0];
    public bool completed,originalDayJob,autoScratched,magicScratched,allScratched;
    public float[] slotScratch;
}
[Serializable] public class ScratchSave {
    public int version=2,completed,nextId=1,prestige,goal;
    public double coins=1,totalEarned,goalEarned;
    public int brush,capacity,bot,luck; public float music=.65f,sound=.8f;
    public int[] experience=new int[12]; public List<PendingTicket> tickets=new List<PendingTicket>();
    public List<string> unlockedTickets=new List<string>();
    public List<OwnedPerk> perks=new List<OwnedPerk>();
    public List<ActiveLoan> loans=new List<ActiveLoan>();
    public int machineTier,winningsUpgradeCount;
    public string activeChallenge="";
}
public partial class GameState {
    // Indices retained for v1 saves. Later card generators/gadget effects remain
    // provisional. Prices, XP and the baseline Day Job now use shipped evidence.
    // Keep the first twelve entries stable so v1/v2 saves continue to point at
    // the same cards. The remaining records are appended in the original APK's
    // serialized order. This exposes every recovered ticket without invalidating
    // existing pending tickets or XP arrays.
    public static readonly TicketDefinition[] Definitions=BuildDefinitions();
    static TicketDefinition[] BuildDefinitions(){
        var result=new List<TicketDefinition>{
            new TicketDefinition("Day Job","dayjob",0),
            new TicketDefinition("Quick Cash","quickcash",1),
            new TicketDefinition("Mini Scratch","mini",1),
            new TicketDefinition("Apple Tree","apple",2),
            new TicketDefinition("Two Win","twowin",3),
            new TicketDefinition("Snake Eyes","snake",4),
            new TicketDefinition("Lucky Cat","cat",1),
            new TicketDefinition("Trick or Treat","halloween",1),
            new TicketDefinition("Bank Break","bank",3),
            new TicketDefinition("Scratch My Back","turtle",2),
            new TicketDefinition("The Bomb","bomb",4),
            new TicketDefinition("Final Chance","final",1)
        };
        var known=new HashSet<string>();foreach(var d in result)known.Add(d.name);
        foreach(var rule in OriginalRules.Tickets){
            if(known.Contains(rule.id))continue;
            result.Add(new TicketDefinition(rule.id,ArtKey(rule.id),rule.catalog));known.Add(rule.id);
        }
        return result.ToArray();
    }
    static string ArtKey(string id){
        switch(id){
            case "Day Job":case "Super_Day Job":return "dayjob";
            case "Quick Cash":case "Super_Quick Cash":return "quickcash";
            case "Mini Scratch":case "Super_Mini Scratch":return "mini";
            case "Apple Tree":case "Super_Apple Tree":return "apple";
            case "Two Win":case "Super_Two Win":return "twowin";
            case "Snake Eyes":case "Super_Snake Eyes":return "snake";
            case "Lucky Cat":case "Super_Lucky Cat":return "cat";
            case "Trick or Treat":case "Super_Trick or Treat":return "halloween";
            case "Bank Break":case "Super_Bank Break":return "bank";
            case "Scratch My Back":case "Super_Scratch My Back":return "turtle";
            case "The Bomb":case "Super_The Bomb":return "bomb";
            case "Final Chance":case "Final Chance_2":case "Final Chance_3":case "Final Chance_4":case "Final Chance_Win":case "Super_Final Chance_Win":return "final";
            default:return "ticket";
        }
    }
    public static bool IsShopTicket(int i){
        if(i<0||i>=Definitions.Length)return false;
        var r=Definitions[i].Rule;return r!=null&&(i==0||(r.catalog>=0&&r.price>0));
    }
    // TicketData is serialized in the source catalogue order. Keep that order
    // within each catalogue rather than alphabetizing the reconstructed names.
    public static List<int> ShopOrder(){
        var result=new List<int>();
        int lastCatalog=0;
        foreach(var rule in OriginalRules.Tickets)lastCatalog=Math.Max(lastCatalog,rule.catalog);
        for(int catalog=0;catalog<=lastCatalog;catalog++)foreach(var rule in OriginalRules.Tickets){
            if(rule.catalog!=catalog)continue;
            int index=Array.FindIndex(Definitions,d=>d.name==rule.id);
            if(index>=0&&IsShopTicket(index))result.Add(index);
        }
        return result;
    }
    public ScratchSave data;
    public GameState(ScratchSave save=null){data=save??new ScratchSave();Normalize();}
    public int Capacity {get{return 3+data.capacity;}}
    public void Normalize(){
        if(data==null||data.version<1||data.version>2)data=new ScratchSave();
        data.version=2;
        if(double.IsNaN(data.coins)||double.IsInfinity(data.coins))data.coins=1;
        data.capacity=Math.Max(0,Math.Min(6,data.capacity));data.brush=Math.Max(0,Math.Min(5,data.brush));
        data.luck=Math.Max(0,Math.Min(60,data.luck));data.bot=Math.Max(0,Math.Min(3,data.bot));
        data.prestige=Math.Max(0,data.prestige);data.goal=Math.Max(0,Math.Min(OriginalRules.Goals.Length,data.goal));
        if(data.experience==null)data.experience=new int[Definitions.Length];
        if(data.experience.Length!=Definitions.Length)Array.Resize(ref data.experience,Definitions.Length);
        if(data.tickets==null)data.tickets=new List<PendingTicket>();
        if(data.unlockedTickets==null)data.unlockedTickets=new List<string>();
        if(data.perks==null)data.perks=new List<OwnedPerk>();
        if(data.loans==null)data.loans=new List<ActiveLoan>();
        if(data.activeChallenge==null)data.activeChallenge="";
        data.machineTier=Math.Max(0,data.machineTier);
        data.tickets.RemoveAll(t=>t==null||t.definition<0||t.definition>=Definitions.Length);
        foreach(var t in data.tickets){if(t.scratched==null)t.scratched="";if(t.symbol==null)t.symbol="";if(t.symbols==null)t.symbols=new string[0];if(t.blocked==null||t.blocked.Length!=t.symbols.Length)t.blocked=new bool[t.symbols.Length];data.nextId=Math.Max(data.nextId,t.id+1);}
    }
    public int XPNeeded(int i,int level){return Mathf.Max(1,Mathf.FloorToInt(Definitions[i].Rule.xpNeeded*Mathf.Pow(Definitions[i].Rule.xpIncreaseMult,level)));}
    public int Level(int i){int xp=Math.Max(0,data.experience[i]),level=0;while(level<10&&xp>=XPNeeded(i,level)){xp-=XPNeeded(i,level);level++;}return level;}
    public int XPRemaining(int i){int xp=Math.Max(0,data.experience[i]);for(int level=0;level<Level(i);level++)xp-=XPNeeded(i,level);return xp;}
    public float XPProgress(int i){return Level(i)>=10?1:Mathf.Clamp01((float)XPRemaining(i)/XPNeeded(i,Level(i)));}
    public bool Unlocked(int i){return i==0||data.unlockedTickets.Contains(Definitions[i].name);}
    public bool Buy(int i){
        if(i<0||i>=Definitions.Length||!IsShopTicket(i)||!Unlocked(i)||data.tickets.Count>=Capacity||data.coins<Definitions[i].price)return false;
        var seed=UnityEngine.Random.Range(1,int.MaxValue);
        var ticket=new PendingTicket{id=data.nextId++,definition=i,seed=seed};
        if(i==0){ticket.originalDayJob=true;ticket.symbol=DayJobSymbol(Level(0),UnityEngine.Random.value);ticket.symbols=new[]{ticket.symbol};}
        else {
            ticket.symbols=GenerateSymbols(i,seed,data.luck);
            ticket.blocked=GenerateBlocked(i,seed,ticket.symbols==null?0:ticket.symbols.Length);
            ticket.reward=CalculateTicketValue(ticket);
        }
        data.coins=RoundMoney(data.coins-Definitions[i].price);data.tickets.Add(ticket);return true;
    }
    static bool[] GenerateBlocked(int definition,int seed,int slots){
        var result=new bool[Math.Max(0,slots)];if(slots<1)return result;
        var rule=Definitions[definition].Rule;int min=Mathf.Clamp(rule.blockedSlotsMin,0,slots),max=Mathf.Clamp(rule.blockedSlotsMax,min,slots);
        if(max<=0)return result;var rng=new System.Random(seed^0x51f15e);int count=min+(max>min?rng.Next(max-min+1):0);
        for(int i=0;i<count;i++){int guard=0,at;do{at=rng.Next(slots);guard++;}while(result[at]&&guard<slots*4);result[at]=true;}
        return result;
    }
    public static int SlotCount(int definition){
        string id=Definitions[definition].name;
        var layout=OriginalRules.Layout(id);
        if(layout!=null)return layout.slots.Length;
        // A prefab is not recovered for every special variant yet. Keep that
        // fallback explicit rather than claiming catalog data defines geometry.
        var symbols=OriginalRules.TicketSymbols(id);
        return Math.Max(1,symbols==null?1:symbols.Length);
    }
    public static bool SymbolFitsSlot(OriginalSymbolRule symbol,OriginalSlotLayout slot){
        // Ticket::GenerateSymbols filters type 1 slots to type-4 multipliers,
        // type 2 slots to non-multipliers; type 0 accepts either.
        return slot==null||slot.slotType==0||(slot.slotType==1?symbol.type==4:slot.slotType==2&&symbol.type!=4);
    }
    static int MappedChanceIndex(OriginalTicketRule rule,int luck){
        var symbols=OriginalRules.TicketSymbols(rule.id);int count=0;
        foreach(var s in symbols)count=Math.Max(count,s.chances==null?0:s.chances.Length);
        if(count<1)count=7;int center=count/2;
        return Math.Max(0,Math.Min(count-1,Mathf.Clamp(luck-rule.baseLuck,-center,center)+center));
    }
    public static string[] GenerateSymbols(int definition,int seed,int luck){
        var rule=Definitions[definition].Rule;var source=OriginalRules.TicketSymbols(rule.id);
        if(source==null||source.Length==0)return new string[0];
        int slotCount=SlotCount(definition),index=MappedChanceIndex(rule,luck);var counts=new Dictionary<string,int>();var result=new string[slotCount];
        var layout=OriginalRules.Layout(rule.id);
        var rng=new System.Random(seed);
        for(int slot=0;slot<slotCount;slot++){
            var eligible=new List<OriginalSymbolRule>();double total=0;
            var slotLayout=layout==null?null:layout.slots[slot];
            foreach(var s in source){if(!SymbolFitsSlot(s,slotLayout))continue;int max=s.maxCount;if(max>0&&counts.ContainsKey(s.id)&&counts[s.id]>=max)continue;float[] chances=s.chances;double weight=chances!=null&&chances.Length>0?chances[Math.Min(index,chances.Length-1)]:0;if(weight>0){eligible.Add(s);total+=weight;}}
            // Native generation removes a symbol when its maxCount is reached.
            // Do not restore exhausted symbols or fill a slot with the wrong type.
            if(eligible.Count==0){result[slot]="";continue;}
            double target=rng.NextDouble()*total,cumulative=0;OriginalSymbolRule chosen=eligible[eligible.Count-1];
            foreach(var s in eligible){float[] chances=s.chances;double weight=chances!=null&&chances.Length>0?chances[Math.Min(index,chances.Length-1)]:0;cumulative+=weight;if(target<cumulative){chosen=s;break;}}
            result[slot]=chosen.id;counts[chosen.id]=counts.ContainsKey(chosen.id)?counts[chosen.id]+1:1;
        }
        return result;
    }
    public double CalculateTicketValue(PendingTicket t){
        if(t==null||t.definition<0||t.definition>=Definitions.Length)return 0;
        if(t.definition==0)return t.originalDayJob?Reward(t):t.reward;
        if(t.symbols==null||t.symbols.Length==0)return t.reward;
        var rule=Definitions[t.definition].Rule;var source=OriginalRules.TicketSymbols(rule.id);double value=0,mult=1;
        foreach(var s in source){int count=0;for(int i=0;i<t.symbols.Length;i++)if((t.blocked==null||i>=t.blocked.Length||!t.blocked[i])&&t.symbols[i]==s.id)count++;if(count<=0||s.countNeeded<=0)continue;double matches=Math.Floor((double)count/s.countNeeded);
            // Native Ticket::GetValue treats type 4 symbols as multiplier
            // symbols. Other types contribute their configured value,
            // including negative failure symbols.
            double symbolValue=ChallengeSymbolValue(s);
            // The native helper at 0x3a95be0 is max(double,double), not pow.
            if(s.type==4)mult*=Math.Max(1,symbolValue*matches);else value+=matches*symbolValue;
        }
        if(rule.id=="Loan")return value;
        return value*mult*TicketMultiplier(t);
    }
    // HasJackpot counts type-2 matches. IsSuperJackpot independently tests the
    // shipped Super_ prefix; these are different native branches.
    public bool HasJackpot(PendingTicket t){
        if(t==null||t.definition<0||t.definition>=Definitions.Length||t.symbols==null)return false;
        var source=OriginalRules.TicketSymbols(Definitions[t.definition].name);
        foreach(var s in source){
            if(s.type!=2||s.countNeeded<=0)continue;
            int count=0;for(int i=0;i<t.symbols.Length;i++)if((t.blocked==null||i>=t.blocked.Length||!t.blocked[i])&&t.symbols[i]==s.id)count++;
            if(count>=s.countNeeded)return true;
        }
        return false;
    }
    public bool IsSuperJackpot(PendingTicket t){
        return t!=null&&t.definition>=0&&t.definition<Definitions.Length&&Definitions[t.definition].name.StartsWith("Super_",StringComparison.Ordinal);
    }
    public double TicketMultiplier(PendingTicket t){
        if(t==null||t.definition<0||t.definition>=Definitions.Length)return 1;
        var rule=Definitions[t.definition].Rule;
        // Super tickets use the progression data of their original ticket when
        // the native IsSuperJackpot branch is active.
        string progressionId=IsSuperJackpot(t)?rule.id.Substring(6):rule.id;
        int index=Array.FindIndex(Definitions,d=>d.name==progressionId);
        var progressionRule=index>=0?Definitions[index].Rule:rule;
        float progression=Mathf.Pow(progressionRule.valueMultIncrease,Level(index>=0?index:t.definition));
        // Native Ticket::GetMult uses single precision and subtracts loan
        // reduction before multiplying the independent income modifiers.
        float result=progression*(PerkMultiplier(t)-LoanIncomeReduction());
        result*=MachineIncomeMultiplier()*ChallengeIncomeMultiplier()*LoanSharkMultiplier();
        return result;
    }
    // Native CheckGenerateCustomTicket forces Clean at Day Job level zero.
    // Without the ring perk, PerkManager transfers its weight to Clean.
    public static string DayJobSymbol(int level,float unitRoll,bool ringPerk=false){
        if(level==0)return "Clean";
        var symbols=OriginalRules.TicketSymbols("Day Job");float total=0;
        float ringWeight=0;foreach(var s in symbols){total+=s.chances[0];if(s.id=="Gold Ring_DJ")ringWeight=s.chances[0];}
        float target=Mathf.Clamp01(unitRoll)*total,cumulative=0;
        string last="Clean";
        foreach(var s in symbols){float weight=s.chances[0];if(!ringPerk){if(s.id=="Gold Ring_DJ")weight=0;else if(s.id=="Clean")weight+=ringWeight;}if(weight<=0)continue;last=s.id;cumulative+=weight;if(target<cumulative)return s.id;}
        return last;
    }
    public static double RoundMoney(double value){return Math.Round(value,0,MidpointRounding.AwayFromZero);}
    public double Reward(PendingTicket t){
        if(!t.originalDayJob)return CalculateTicketValue(t);
        var symbol=Array.Find(OriginalRules.Symbols,s=>s.ticketID=="Day Job"&&s.id==t.symbol);
        return symbol==null?0:ChallengeSymbolValue(symbol)*TicketMultiplier(t);
    }
    public bool CashOut(int id){
        var t=data.tickets.Find(v=>v.id==id);if(t==null||!t.completed)return false;
        double reward=Reward(t);data.coins=RoundMoney(data.coins+reward);
        if(reward>0){data.totalEarned+=reward;AddGoalEarnings(reward);}
        data.completed++;if(Level(t.definition)<10)data.experience[t.definition]++;
        data.tickets.Remove(t);return true;
    }
    public void AddGoalEarnings(double reward){
        if(reward<=0||data.goal>=OriginalRules.Goals.Length)return;
        var goal=OriginalRules.Goals[data.goal];data.goalEarned=RoundMoney(data.goalEarned+reward);
        if(data.goalEarned<goal.moneyNeeded)return;
        foreach(var item in goal.rewards)if(item.type=="Ticket"&&string.IsNullOrEmpty(item.condition)&&!data.unlockedTickets.Contains(item.id))data.unlockedTickets.Add(item.id);
        // Native path resets after one goal, discarding surplus; reward
        // presentation/claim interactions are still simplified in this demo.
        data.goalEarned=0;data.goal++;
    }
    public int UpgradeLevel(int i){return i==0?data.brush:i==1?data.capacity:i==2?data.bot:data.luck;}
    public OriginalUpgradeRule UpgradeRule(int i){return i==0?OriginalRules.Upgrade("Scratch Size_Base Coin"):i==2?OriginalRules.Upgrade("Scratch Bot"):i==3?OriginalRules.Upgrade("Scratch Luck"):null;}
    public int UpgradeLimit(int i){var rule=UpgradeRule(i);return rule==null?6:rule.upgradeCount;}
    public double UpgradeCost(int i){var rule=UpgradeRule(i);return rule==null?15*Math.Pow(2,UpgradeLevel(i)):rule.basePrice*Math.Pow(rule.priceIncrease,UpgradeLevel(i));}
    public bool Upgrade(int i){
        if(i<0||i>3||UpgradeLevel(i)>=UpgradeLimit(i)||data.coins<UpgradeCost(i))return false;
        data.coins=RoundMoney(data.coins-UpgradeCost(i));if(i==0)data.brush++;else if(i==1)data.capacity++;else if(i==2)data.bot++;else data.luck++;return true;
    }
    public bool Prestige(){if(data.totalEarned<10000||data.tickets.Count>0)return false;data=new ScratchSave{prestige=data.prestige+1,music=data.music,sound=data.sound};return true;}
    public string Serialize(){return JsonUtility.ToJson(data);}
    public static GameState Restore(string json){try{return new GameState(JsonUtility.FromJson<ScratchSave>(json));}catch{return new GameState();}}
}
