using System;
using System.Collections.Generic;
using System.Globalization;

[Serializable] public class OwnedPerk {
    public string type;
    public int count;
    public bool disabled;
}
[Serializable] public class ActiveLoan {
    public string id;
    public int severity;
}

public partial class GameState {
    // Static translations of shipped manager arithmetic. Acquisition, challenge
    // entry/exit and machine feeding are separate, still incomplete flows.
    public float PerkValue(string type){
        var rule=Array.Find(OriginalRules.Perks,p=>p.type==type);
        if(rule==null)return 0;
        var owned=data.perks.Find(p=>p!=null&&p.type==type&&!p.disabled&&p.count>0);
        if(owned==null)return 0;
        int count=Math.Min(owned.count,rule.count);
        return rule.value*count*(rule.description.Contains("%")?.01f:1f);
    }
    public bool HasPerk(string type){
        return data.perks.Exists(p=>p!=null&&p.type==type&&!p.disabled&&p.count>0)
            &&Array.Exists(OriginalRules.Perks,p=>p.type==type);
    }
    public float PerkMultiplier(PendingTicket ticket){
        float result=1;string id=Definitions[ticket.definition].name;
        int level=Level(ticket.definition);
        if(id=="Day Job")result+=PerkValue("CleanFreak")*level;
        if(ticket.allScratched)result+=PerkValue("Completionist");
        result+=PerkValue("SmartInvestment")*level;
        bool jackpot=HasJackpot(ticket);
        if(jackpot)result+=PerkValue("BigWinner");
        if(HasPerk("Collector")){
            var types=new HashSet<string>();
            foreach(var pending in data.tickets)types.Add(Definitions[pending.definition].name);
            result+=PerkValue("Collector")*types.Count;
        }
        if(!ticket.autoScratched)result+=PerkValue("SelfMadeMillionaire");
        if(!jackpot)result+=PerkValue("LessIsMore");
        if(ticket.slotScratch!=null){
            foreach(float amount in ticket.slotScratch)if(amount<.02f)result+=PerkValue("IgnoranceIsBliss");
        }
        result+=PerkValue("MuscleMemory");
        return Math.Max(1,result);
    }
    public float LoanIncomeReduction(){
        float result=0;
        var rule=Array.Find(OriginalRules.Loans,l=>l.id=="Income reduction");
        if(rule==null)return 0;
        foreach(var loan in data.loans){
            if(loan==null||loan.id!=rule.id)continue;
            float value=loan.severity==1?rule.lowValue:loan.severity==2?rule.mediumValue:loan.severity==3?rule.highValue:0;
            result+=value/100f;
        }
        return result;
    }
    public float LoanSharkMultiplier(){return HasPerk("LoanShark")?Math.Max(1,data.loans.Count):1;}
    public float MachineIncomeMultiplier(){
        if(data.machineTier<=0)return 1;
        int index=Math.Min(data.machineTier-1,OriginalRules.MachineTiers.Length-1);
        return OriginalRules.MachineTiers[index].bonusIncome;
    }
    OriginalChallengeRule CurrentChallenge(){return Array.Find(OriginalRules.Challenges,c=>c.id==data.activeChallenge);}
    string ChallengeRuleText(string name){
        var challenge=CurrentChallenge();if(challenge==null)return null;
        foreach(string text in challenge.rules.Split(',')){
            string rule=text.Trim();int separator=rule.IndexOf(':');
            if(separator>=0&&rule.Substring(0,separator).Trim()==name)return rule.Substring(separator+1).Trim();
            if(separator<0&&rule==name)return "1";
        }
        return null;
    }
    static double RuleNumber(string text,double fallback){
        if(string.IsNullOrEmpty(text))return fallback;
        double parsed;if(double.TryParse(text,NumberStyles.Float,CultureInfo.InvariantCulture,out parsed))return parsed;
        // Suffixes appearing in the recovered challenge payout declarations.
        string[] suffixes={"Qi","Sx","Oc","K","M"};double[] powers={1e18,1e21,1e27,1e3,1e6};
        for(int i=0;i<suffixes.Length;i++)if(text.EndsWith(suffixes[i],StringComparison.Ordinal)&&double.TryParse(text.Substring(0,text.Length-suffixes[i].Length),NumberStyles.Float,CultureInfo.InvariantCulture,out parsed))return parsed*powers[i];
        return fallback;
    }
    public float ChallengeIncomeMultiplier(){
        float result=(float)RuleNumber(ChallengeRuleText("IncomeBoost"),1);
        if(ChallengeRuleText("SpecialUpgrades")!=null){
            var upgrade=OriginalRules.Upgrade("Reset and Multiply");
            if(upgrade!=null){float count=Math.Max(0,data.winningsUpgradeCount);result*=upgrade.valueIncreaseOperator==1?(float)Math.Pow(upgrade.valueIncrease,count):1+upgrade.valueIncrease*count;}
        }
        return result;
    }
    public double ChallengeSymbolValue(OriginalSymbolRule symbol){
        string overrides=ChallengeRuleText("SymbolValue");
        if(overrides!=null)foreach(string item in overrides.Split('+')){
            int separator=item.IndexOf('=');
            if(separator>=0&&item.Substring(0,separator).Trim()==symbol.id)return RuleNumber(item.Substring(separator+1).Trim(),symbol.value);
        }
        string key=symbol.type==2?"JackpotMult":symbol.type==3?"SuperJackpotMult":null;
        return symbol.value*(key==null?1:RuleNumber(ChallengeRuleText(key),1));
    }
}
