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
[Serializable] public class OriginalPerkRule {
    public string id,type,description;
    public int price,count;
    public float priceIncrease,value;
}
[Serializable] public class OriginalLoanRule {
    public string id,description;
    public float lowValue,mediumValue,highValue;
}
[Serializable] public class OriginalMachineTier {
    public double price;
    public int paymentCount,souls;
    public float bonusIncome;
}
[Serializable] public class OriginalChallengeRule {
    public string id,description,rules,goal,reward,unlockConditions,music;
}
[Serializable] public class OriginalSlotLayout {
    public string name;
    public float x,y,customScratchRatio;
    public int slotType,sourcePathId;
}
[Serializable] public class OriginalTicketLayout {
    public string id,sourceFile,sourceSha256;
    public bool isCircular;
    public OriginalSlotLayout[] slots;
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
    public static readonly OriginalPerkRule[] Perks=Read<OriginalPerkRule>("PerkData");
    public static readonly OriginalLoanRule[] Loans=Read<OriginalLoanRule>("LoanData");
    public static readonly OriginalMachineTier[] MachineTiers=Read<OriginalMachineTier>("MachineTiersData");
    public static readonly OriginalChallengeRule[] Challenges=Read<OriginalChallengeRule>("ChallengeData");
    public static readonly OriginalTicketLayout[] TicketLayouts=Read<OriginalTicketLayout>("TicketLayouts");
    public static OriginalTicketLayout Layout(string id){return Array.Find(TicketLayouts,t=>t.id==id);}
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
