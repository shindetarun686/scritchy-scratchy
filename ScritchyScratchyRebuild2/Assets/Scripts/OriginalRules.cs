using System;
using System.Collections.Generic;
using UnityEngine;

// Raw values are imported from the supplied APK. Native formula parity is tracked
// separately in rea-analysis/rules-recovery; data recovery alone does not prove it.
[Serializable] public class OriginalTicketRule {
    public string id,description;
    public double price;
    public int hardness,baseLuck,xpNeeded,catalog,blockedSlotsMin,blockedSlotsMax;
    public float scratchRatio,xpIncreaseMult,valueMultIncrease;
}
[Serializable] public class OriginalSymbolRule {
    public string ticketID,id;
    public double value;
    public int countNeeded,maxCount,type;
    public float[] chances;
}
[Serializable] public class OriginalUpgradeRule {
    public string id,icon,IconID;
    public int upgradeCount,valueIncreaseOperator,panelIndex;
    public double basePrice;
    public float priceIncrease,valueIncrease;
}
[Serializable] public class OriginalProgressionReward {
    public string type,id,dialogue,condition,instantClaim;
}
[Serializable] public class OriginalProgressionGoal {
    public double moneyNeeded;
    public OriginalProgressionReward[] rewards;
}
public static class OriginalRules {
    [Serializable] class Rows<T> { public T[] items; }
    static T[] Read<T>(string name) {
        var text=Resources.Load<TextAsset>("OriginalRules/"+name);
        if(!text)throw new InvalidOperationException("Recovered rule table missing: "+name);
        return JsonUtility.FromJson<Rows<T>>(text.text).items;
    }
    public static readonly OriginalTicketRule[] Tickets=Read<OriginalTicketRule>("TicketData");
    public static readonly OriginalSymbolRule[] Symbols=Read<OriginalSymbolRule>("SymbolData");
    public static readonly OriginalUpgradeRule[] Upgrades=Read<OriginalUpgradeRule>("UpgradeData");
    public static readonly OriginalProgressionGoal[] Goals=Read<OriginalProgressionGoal>("ProgressionGoalData");
    public static OriginalTicketRule Ticket(string id){return Array.Find(Tickets,t=>t.id==id);}
    public static OriginalUpgradeRule Upgrade(string id){return Array.Find(Upgrades,t=>t.id==id);}
    public static OriginalSymbolRule[] TicketSymbols(string id){return Array.FindAll(Symbols,s=>s.ticketID==id);}
    public static double UnlockMoney(string id){
        if(id=="Day Job")return 0;
        foreach(var goal in Goals)foreach(var reward in goal.rewards)
            if(reward.type=="Ticket"&&reward.id==id)return goal.moneyNeeded;
        return double.PositiveInfinity;
    }
}
