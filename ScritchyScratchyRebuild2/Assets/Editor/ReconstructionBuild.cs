using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Android;

public static class ReconstructionBuild {
    public static void Validate(){
        var state=new GameState();
        if(!state.Buy(0)||state.data.coins!=0||state.Buy(0))throw new Exception("Purchase or overdraft invariant failed");
        var ticket=state.data.tickets[0];if(state.CashOut(ticket.id))throw new Exception("Unfinished ticket paid out");
        ticket.completed=true;var restored=GameState.Restore(state.Serialize());
        if(restored.data.tickets.Count!=1||!restored.data.tickets[0].completed)throw new Exception("Pending ticket did not survive save");
        if(!restored.CashOut(ticket.id)||restored.CashOut(ticket.id)||restored.data.coins!=2||restored.data.completed!=1)throw new Exception("Reward or duplicate cashout invariant failed");
        if(restored.Upgrade(0))throw new Exception("Unaffordable upgrade purchased");
        var recovery=GameState.Restore("broken json");if(recovery.data.coins!=1)throw new Exception("Corrupt save recovery failed");
        ValidateRecoveredRules();
        ValidateDayJobCoating();
        Debug.Log("RECONSTRUCTION_VALIDATION_PASS: purchases, overdraft, pending saves, reward, duplicate cashout, upgrades, corrupt save");
    }
    static void ValidateDayJobCoating(){
        var source=new Color32[223*253];for(int i=0;i<source.Length;i++)source[i]=new Color32(180,120,100,255);
        var coating=new DayJobCoating(source,223,253,"","",false);
        float initial=coating.Progress;if(initial<=0||initial>=.5f)throw new Exception("Transparent mask support not pre-counted");
        coating.Wipe(new Vector2(.5f,.5f),.1f);
        if(coating.Progress!=initial)throw new Exception("Partial opacity incorrectly counted as cleared pixels");
        var faded=coating.Pixels();if(!Array.Exists(faded,p=>p.a>0&&p.a<255))throw new Exception("Coating does not fade locally");
        if(faded[0].a!=255)throw new Exception("Local brush faded untouched food");
        string partial=coating.Serialize();var restored=new DayJobCoating(source,223,253,partial,"",false);
        if(restored.Serialize()!=partial)throw new Exception("Fractional cleaning lost during save");
        for(int i=0;i<3;i++)restored.Wipe(new Vector2(.5f,.5f),.1f);
        if(restored.Progress<=initial)throw new Exception("Stationary repeated sponge did not cross alpha threshold");
        var migrated=new DayJobCoating(source,223,253,"",new string('1',64*48),false);
        if(migrated.Progress!=1)throw new Exception("Legacy bool mask lost cleaning");
        var malformed=new DayJobCoating(source,223,253,"r1:AAAA","",false);
        if(malformed.Progress!=initial)throw new Exception("Corrupt coating did not recover");
        restored.Clear();if(restored.Progress!=1||Array.Exists(restored.Pixels(),p=>p.a!=0))throw new Exception("Finished coating remains visible");
        var geometry=DayJobCoating.FoodRect(new Rect(0,0,266,266));
        Near(geometry.x,28.0267506,"Food trim offset");Near(geometry.y,0,"Food top alignment");Near(geometry.width,222.946503,"Food trim width");Near(geometry.height,252.973251,"Food trim height");
        var state=new GameState();state.Buy(0);state.data.tickets[0].dayJobCoating=partial;
        var reload=GameState.Restore(state.Serialize());if(reload.data.tickets[0].dayJobCoating!=partial)throw new Exception("Coating not serialized with pending ticket");
        state.data.experience[0]=0;for(int xp=0;xp<1000&&state.Level(0)<4;xp++)state.data.experience[0]++;
        if(GameState.RoundMoney(state.Reward(state.data.tickets[0]))!=10)throw new Exception("Recorded level four payout changed");
        Debug.Log("DAYJOB_COATING_VALIDATION_PASS: transparent support, threshold counts, local fade, stationary wiping, compressed persistence, legacy migration, corrupt recovery, trim placement, tutorial and level4 payouts");
    }
    static void ValidateRecoveredRules(){
        if(OriginalRules.Tickets.Length!=50||OriginalRules.Symbols.Length!=170||OriginalRules.Upgrades.Length!=43||OriginalRules.Goals.Length!=33)throw new Exception("Recovered catalog incomplete");
        if(GameState.Definitions.Length!=OriginalRules.Tickets.Length)throw new Exception("Playable ticket catalog is not complete");
        foreach(var rule in OriginalRules.Tickets)if(Array.Find(GameState.Definitions,d=>d.name==rule.id)==null)throw new Exception("Playable ticket missing: "+rule.id);
        var shop=GameState.ShopOrder();
        if(shop.Count<4||GameState.Definitions[shop[0]].name!="Day Job"||GameState.Definitions[shop[1]].name!="Two Win"||GameState.Definitions[shop[2]].name!="Mini Scratch"||GameState.Definitions[shop[3]].name!="Apple Tree")throw new Exception("Recovered catalogue opening order differs");
        int shopCursor=0;
        for(int catalogue=0;catalogue<=OriginalRules.Tickets.Length;catalogue++)foreach(var rule in OriginalRules.Tickets){
            if(rule.catalog!=catalogue||rule.price<=0)continue;
            if(shopCursor>=shop.Count||GameState.Definitions[shop[shopCursor++]].name!=rule.id)throw new Exception("Recovered catalogue order differs at "+rule.id);
        }
        if(shopCursor!=shop.Count)throw new Exception("Recovered catalogue contains unexpected entries");
        var s=new GameState();
        if(GameState.Definitions[4].price!=10||GameState.Definitions[2].price!=100||GameState.Definitions[1].price!=10000||OriginalRules.Ticket("Day Job").scratchRatio!=.98f)throw new Exception("Original price/scratch fixtures differ");
        if(GameState.DayJobSymbol(0,.99f)!="Clean"||GameState.DayJobSymbol(1,.899f)!="Clean"||GameState.DayJobSymbol(1,.90f)!="Broken"||GameState.DayJobSymbol(1,1)!="Broken"||GameState.DayJobSymbol(1,.95f,true)!="Gold Ring_DJ")throw new Exception("Tutorial, perk override or weighted outcome boundaries differ");
        s.data.experience[0]=5;
        if(s.Level(0)!=1||s.XPNeeded(0,1)!=7||s.XPProgress(0)!=0)throw new Exception("XP growth fixture differs");
        var broken=new PendingTicket{id=1,definition=0,symbol="Broken",originalDayJob=true,completed=true};
        s.data.tickets.Add(broken);s.data.coins=0;
        if(s.Reward(broken)!=-3||!s.CashOut(1)||s.data.coins!=-3||s.data.goalEarned!=0)throw new Exception("Negative Day Job settlement differs");
        s=new GameState();s.AddGoalEarnings(25);
        if(s.data.goal!=1||s.data.goalEarned!=0||s.Unlocked(4))throw new Exception("Goal surplus incorrectly carried forward");
        s.AddGoalEarnings(9);if(s.Unlocked(4))throw new Exception("Two Win unlocked early");
        s.AddGoalEarnings(1);if(!s.Unlocked(4))throw new Exception("Two Win goal failed");
        var legacy=GameState.Restore("{\"version\":1,\"coins\":42,\"tickets\":[{\"id\":7,\"definition\":0,\"reward\":2,\"completed\":true,\"scratched\":\"101\"}]}");
        if(legacy.data.version!=2||legacy.data.coins!=42||legacy.Reward(legacy.data.tickets[0])!=2||legacy.data.tickets[0].scratched!="101"||!legacy.CashOut(7)||legacy.data.coins!=44)throw new Exception("Legacy pending save changed");
        var rich=new GameState();rich.data.coins=2e14;rich.data.unlockedTickets.Add("Bank Break");
        if(!rich.Buy(8)||rich.data.coins!=0)throw new Exception("Original prices overflow wallet");
        if(s.UpgradeCost(0)!=25||s.UpgradeCost(3)!=200||s.UpgradeCost(2)!=1000)throw new Exception("Recovered upgrade prices differ");
        var two=new GameState();two.data.unlockedTickets.Add("Two Win");two.data.coins=10;if(!two.Buy(4))throw new Exception("Two Win purchase fixture failed");
        var twoTicket=two.data.tickets[0];if(twoTicket.symbols==null||twoTicket.symbols.Length!=3||two.CalculateTicketValue(twoTicket)!=twoTicket.reward)throw new Exception("Two Win symbol generation fixture differs");
        var mini=GameState.GenerateSymbols(2,12345,0);if(mini==null||mini.Length!=5)throw new Exception("Mini Scratch slot generation fixture differs");
        int slotIndex=Array.FindIndex(GameState.Definitions,d=>d.name=="Slot Machine");
        var multiplierTicket=new PendingTicket{definition=slotIndex,symbols=new[]{"Cherry_Slot","Cherry_Slot","Cherry_Slot","SlotX2","SlotX2","SlotX2","Cherry_Slot"},blocked=new bool[7]};
        double multiplierValue=new GameState().CalculateTicketValue(multiplierTicket);if(Math.Abs(multiplierValue-2e23)>1e10)throw new Exception("Type-4 multiplier payout differs");
        int twoWinIndex=Array.FindIndex(GameState.Definitions,d=>d.name=="Two Win");
        var jackpotTicket=new PendingTicket{definition=twoWinIndex,symbols=new[]{"Money Bag","Money Bag","Bill"},blocked=new bool[3]};
        if(!s.HasJackpot(jackpotTicket)||s.IsSuperJackpot(jackpotTicket)||Math.Abs(s.CalculateTicketValue(jackpotTicket)-50)>1e-6)throw new Exception("Type-2 jackpot branch differs");
        int finalWinIndex=Array.FindIndex(GameState.Definitions,d=>d.name=="Final Chance_Win");
        var finalWin=new PendingTicket{definition=finalWinIndex,symbols=new[]{"SuperJPCEverything"},blocked=new bool[1]};
        if(s.IsSuperJackpot(finalWin)||Math.Abs(s.CalculateTicketValue(finalWin)-1)>1e-6)throw new Exception("Final Chance win branch differs");
        int superTwoIndex=Array.FindIndex(GameState.Definitions,d=>d.name=="Super_Two Win");
        var superTwo=new PendingTicket{definition=superTwoIndex,symbols=new[]{"Money Bag_SJP","Money Bag_SJP","Money Bag_SJP"},blocked=new bool[3]};
        if(Math.Abs(s.CalculateTicketValue(superTwo)-5000)>1e-6)throw new Exception("Super ticket payout branch differs");
        ValidatePayoutModifiers();
        ValidateSlotLayouts();
        var blockedState=new GameState();blockedState.data.coins=1e30;blockedState.data.unlockedTickets.Add("Slot Machine");if(!blockedState.Buy(slotIndex))throw new Exception("Blocked-slot ticket purchase fixture failed");var blockedTicket=blockedState.data.tickets[0];var blockedRule=GameState.Definitions[slotIndex].Rule;int blockedCount=0;foreach(var b in blockedTicket.blocked)if(b)blockedCount++;if(blockedCount<blockedRule.blockedSlotsMin||blockedCount>blockedRule.blockedSlotsMax||blockedTicket.blocked.Length!=blockedTicket.symbols.Length)throw new Exception("Blocked-slot range differs");
        Debug.Log("RECOVERED_RULES_VALIDATION_PASS: table counts, original prices, scratch threshold, tutorial, weighted outcomes, XP growth, negative payouts, per-goal earnings, legacy saves, large currency");
    }
    static void Near(double actual,double expected,string label){if(Math.Abs(actual-expected)>Math.Max(1e-6,Math.Abs(expected)*2e-6))throw new Exception(label+" expected="+expected+" actual="+actual);}
    static void ValidateSlotLayouts(){
        if(OriginalRules.TicketLayouts.Length!=27)throw new Exception("Recovered layout table incomplete");
        string[] ids={"Challenge Complete","Apple Tree","Quick Cash","Final Chance","Sand Dollars","Scratch My Back","The Bomb","Bank Break","Xmas Countdown","Berry Picking","Trick or Treat","Slot Machine","Booster Pack","Final Chance_Win","Runestone","Hand of Death","Internal Documents"};
        int[] counts={3,5,7,3,9,7,8,1,24,10,3,9,6,3,1,3,1};
        for(int i=0;i<ids.Length;i++){
            int definition=Array.FindIndex(GameState.Definitions,d=>d.name==ids[i]);
            if(GameState.SlotCount(definition)!=counts[i])throw new Exception("Prefab count regression: "+ids[i]);
        }
        var panel=new Rect(0,0,220,220);int verified=0,runs=0;
        foreach(var layout in OriginalRules.TicketLayouts){
            int definition=Array.FindIndex(GameState.Definitions,d=>d.name==layout.id);if(definition<0)continue;verified++;
            var rects=TicketLayoutGeometry.Rects(layout.id,layout.slots.Length,panel);
            if(rects.Count!=layout.slots.Length)throw new Exception("Renderer/generator layout disagreement: "+layout.id);
            for(int i=0;i<rects.Count;i++){
                var rect=rects[i];if(rect.width<=0||rect.height<=0||rect.xMin<0||rect.yMin<0||rect.xMax>220||rect.yMax>220)throw new Exception("Slot extends outside scratch panel: "+layout.id);
                if(TicketLayoutGeometry.SlotAt(rects,rect.center,layout.isCircular)!=i)throw new Exception("Slot center overlaps or cannot be scratched: "+layout.id);
                int cells=0;for(int y=0;y<48;y++)for(int x=0;x<64;x++)if(TicketLayoutGeometry.SlotAt(rects,new Vector2((x+.5f)/64*220,(y+.5f)/48*220),layout.isCircular)==i)cells++;
                if(cells==0)throw new Exception("Slot has no scratch-mask coverage: "+layout.id);
            }
            foreach(int luck in new[]{-30,0,30})for(int seed=1;seed<=16;seed++){
                var symbols=GameState.GenerateSymbols(definition,seed,luck);runs++;
                if(symbols.Length!=layout.slots.Length)throw new Exception("Generated slot count differs: "+layout.id);
                var seen=new Dictionary<string,int>();
                for(int slot=0;slot<symbols.Length;slot++){
                    var symbol=Array.Find(OriginalRules.Symbols,s=>s.ticketID==layout.id&&s.id==symbols[slot]);
                    int slotType=layout.slots[slot].slotType;
                    if(symbol==null||(slotType==1&&symbol.type!=4)||(slotType==2&&symbol.type==4))throw new Exception("Invalid or empty generated slot: "+layout.id+"/"+slot);
                    seen[symbol.id]=seen.ContainsKey(symbol.id)?seen[symbol.id]+1:1;
                    if(symbol.maxCount>0&&seen[symbol.id]>symbol.maxCount)throw new Exception("Generation exceeded original symbol maxCount: "+layout.id);
                }
            }
        }
        if(verified!=25)throw new Exception("Recovered definition layout coverage differs");
        var berry=OriginalRules.Layout("Berry Picking");if(berry.slots[9].slotType!=1||berry.slots[0].slotType!=2)throw new Exception("Berry Picking slot order changed");
        var berrySymbols=new string[10];for(int i=0;i<9;i++)berrySymbols[i]="Gooseberry";berrySymbols[9]="x3";
        int berryIndex=Array.FindIndex(GameState.Definitions,d=>d.name=="Berry Picking");
        Near(new GameState().CalculateTicketValue(new PendingTicket{definition=berryIndex,symbols=berrySymbols}),1.35e19,"Berry Picking placement payout");
        var legacy=new PendingTicket{id=91,definition=3,symbols=new[]{"Green Apple","Green Apple","Green Apple","Green Apple","Green Apple","Green Apple","Green Apple"},blocked=new bool[7],completed=true,scratched="101"};
        var state=new GameState();state.data.tickets.Add(legacy);var restored=GameState.Restore(state.Serialize());
        if(restored.data.tickets[0].symbols.Length!=7||restored.data.tickets[0].scratched!="101"||TicketLayoutGeometry.Rects("Apple Tree",7,panel).Count!=7)throw new Exception("Legacy pending ticket changed or lost rendered symbols");
        Near(restored.CalculateTicketValue(restored.data.tickets[0]),7000,"Legacy payout preserved");
        var blocked=new PendingTicket{definition=2,symbols=new[]{"Pennies","Pennies","Pennies","Purse","Purse"},blocked=new[]{true,false,false,false,false}};
        Near(state.CalculateTicketValue(blocked),0,"Blocked matching symbol excluded");blocked.blocked[0]=false;Near(state.CalculateTicketValue(blocked),100,"Unblocked matching symbols pay");
        if(TicketLayoutGeometry.Contains(panel,new Vector2(1,1),true)||!TicketLayoutGeometry.Contains(panel,panel.center,true))throw new Exception("Circular coating footprint differs");
        Debug.Log("SLOT_LAYOUT_VALIDATION_PASS: fixed=17 layouts="+verified+" generatedRuns="+runs+"; type restrictions, maxCount, accessible mask cells, payouts, legacy saves");
    }
    static void ValidatePayoutModifiers(){
        if(OriginalRules.Perks.Length!=35||OriginalRules.Loans.Length!=5||OriginalRules.MachineTiers.Length!=26||OriginalRules.Challenges.Length!=9)throw new Exception("Recovered modifier tables incomplete");
        int two=Array.FindIndex(GameState.Definitions,d=>d.name=="Two Win"),superIndex=Array.FindIndex(GameState.Definitions,d=>d.name=="Super_Two Win"),slot=Array.FindIndex(GameState.Definitions,d=>d.name=="Slot Machine");
        var state=new GameState();var ticket=new PendingTicket{definition=two,symbols=new[]{"Money Bag","Money Bag","Bill"}};
        state.data.perks.Add(new OwnedPerk{type="BigWinner",count=2});
        state.data.perks.Add(new OwnedPerk{type="SelfMadeMillionaire",count=1});
        state.data.loans.Add(new ActiveLoan{id="Income reduction",severity=1});state.data.loans.Add(new ActiveLoan{id="Income reduction",severity=2});state.data.loans.Add(new ActiveLoan{id="Ticket price increase",severity=3});
        state.data.machineTier=2;state.data.activeChallenge="Print Error";
        Near(state.TicketMultiplier(ticket),4.32,"Additive perk/loan order with machine and challenge");Near(state.CalculateTicketValue(ticket),216,"Combined payout");
        ticket.autoScratched=true;Near(state.CalculateTicketValue(ticket),180,"Automatic scratch excludes manual bonus");
        state.data.perks.Add(new OwnedPerk{type="LoanShark",count=1});Near(state.CalculateTicketValue(ticket),540,"Loan Shark includes all loan types");
        Near(GameState.Restore(state.Serialize()).CalculateTicketValue(ticket),540,"Modifiers survive save/reload");
        state=new GameState();state.data.perks.Add(new OwnedPerk{type="LessIsMore",count=1});Near(state.CalculateTicketValue(ticket),50,"Jackpot excludes Less is More");
        ticket.symbols=new[]{"Bill","Bill","Lunch Money"};Near(state.CalculateTicketValue(ticket),32.5,"Non-jackpot Less is More");
        state.data.perks.Clear();state.data.perks.Add(new OwnedPerk{type="Completionist",count=1});ticket.allScratched=true;Near(state.CalculateTicketValue(ticket),30,"Completionist flag");
        state.data.perks.Clear();state.data.perks.Add(new OwnedPerk{type="IgnoranceIsBliss",count=1});ticket.slotScratch=new[]{0f,.019f,.02f};Near(state.CalculateTicketValue(ticket),30,"Untouched slot boundary");
        state.data.perks.Clear();state.data.perks.Add(new OwnedPerk{type="Collector",count=1});state.data.tickets.Add(ticket);state.data.tickets.Add(new PendingTicket{definition=two});state.data.tickets.Add(new PendingTicket{definition=0});Near(state.CalculateTicketValue(ticket),27.5,"Collector counts distinct types");
        state=new GameState();state.data.experience[two]=state.XPNeeded(two,0);
        var superTicket=new PendingTicket{definition=superIndex,symbols=new[]{"Money Bag_SJP","Money Bag_SJP","Money Bag_SJP"}};
        if(!state.IsSuperJackpot(superTicket)||state.HasJackpot(superTicket))throw new Exception("Super ticket identity conflated with type-2 jackpot");
        Near(state.CalculateTicketValue(superTicket),6500,"Super ticket inherits original ticket level");
        var repeated=new PendingTicket{definition=slot,symbols=new[]{"Cherry_Slot","Cherry_Slot","Cherry_Slot","SlotX3","SlotX3","SlotX3","SlotX3","SlotX3","SlotX3"}};
        Near(new GameState().CalculateTicketValue(repeated),6e23,"Repeated type-4 groups use multiplication rather than exponentiation");
        state=new GameState();state.data.activeChallenge="Scratcher IRL";var gold=Array.Find(OriginalRules.Symbols,symbol=>symbol.id=="Money Bag");Near(state.ChallengeSymbolValue(gold),50000,"Challenge jackpot multiplier");
        Near(state.ChallengeSymbolValue(Array.Find(OriginalRules.Symbols,symbol=>symbol.id=="Money Bag_SJP")),5e9,"Challenge super jackpot multiplier");
        state.data.activeChallenge="Gadget Only";Near(state.ChallengeSymbolValue(Array.Find(OriginalRules.Symbols,symbol=>symbol.id=="Worm_BP")),-2e18,"Challenge explicit value override");
        state=new GameState();state.data.loans.Add(new ActiveLoan{id="Income reduction",severity=3});state.data.loans.Add(new ActiveLoan{id="Income reduction",severity=3});state.data.loans.Add(new ActiveLoan{id="Income reduction",severity=3});state.data.loans.Add(new ActiveLoan{id="Income reduction",severity=3});Near(state.TicketMultiplier(ticket),-.2,"Native modifier permits negative income");
        state.data.machineTier=99;Near(state.MachineIncomeMultiplier(),3.6,"Machine tier clamps to last table entry");
        Debug.Log("PAYOUT_MODIFIERS_VALIDATION_PASS: modifier order, perks, loans, machine, challenge values, super progression, type4 repeats, persistence");
    }
    public static void Setup(){
        Validate();
        foreach(var guid in AssetDatabase.FindAssets("t:Texture2D",new[]{"Assets/Resources/GameArt"})){
            var importer=AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid)) as TextureImporter;
            if(importer==null)continue;
            if(AssetDatabase.GUIDToAssetPath(guid).EndsWith("/dayjob-food.png")&&(!importer.isReadable||importer.npotScale!=TextureImporterNPOTScale.None)){importer.isReadable=true;importer.npotScale=TextureImporterNPOTScale.None;importer.SaveAndReimport();}
            if(importer.filterMode!=FilterMode.Point||importer.mipmapEnabled||importer.textureCompression!=TextureImporterCompression.Uncompressed){importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.alphaIsTransparency=true;importer.SaveAndReimport();}
        }
        foreach(var guid in AssetDatabase.FindAssets("t:AudioClip",new[]{"Assets/Resources/GameAudio"})){
            string path=AssetDatabase.GUIDToAssetPath(guid);var importer=AssetImporter.GetAtPath(path) as AudioImporter;if(importer==null)continue;
            var settings=importer.defaultSampleSettings;bool track=path.Contains("dayjob-");
            var load=track?AudioClipLoadType.Streaming:AudioClipLoadType.DecompressOnLoad;
            var compression=track?AudioCompressionFormat.Vorbis:AudioCompressionFormat.PCM;
            if(settings.loadType!=load||settings.compressionFormat!=compression){settings.loadType=load;settings.compressionFormat=compression;settings.quality=.7f;importer.defaultSampleSettings=settings;importer.SaveAndReimport();}
        }
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var camera=new GameObject("Main Camera").AddComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.04f,.04f,.05f);camera.transform.position=new Vector3(0,0,-10);camera.gameObject.AddComponent<AudioListener>();
        new GameObject("Scratch Game").AddComponent<MainMenuBootstrap>();
        EditorSceneManager.SaveScene(scene,"Assets/MainMenu.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/MainMenu.unity",true)};
        PlayerSettings.companyName="Local Reconstruction";PlayerSettings.productName="Scratch Desk Demo";PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.runInBackground=true;
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"local.reconstruction.scratchdeskdemo");
        AssetDatabase.SaveAssets();Debug.Log("RECONSTRUCTION_SETUP_PASS");
    }
    static void Build(BuildTarget target,string path){
        Setup();Directory.CreateDirectory(Path.GetDirectoryName(path));
        if(target==BuildTarget.Android){
            string tools=Path.GetFullPath(Path.Combine(Application.dataPath,"../../rea-analysis/toolchain/android"));
            string[] java=Directory.Exists(tools)?Directory.GetFiles(Path.Combine(tools,"OpenJDK"),"java.exe",SearchOption.AllDirectories):new string[0];
            if(java.Length==0)throw new Exception("Portable JDK missing; run rea-analysis/bootstrap_android.py");
            AndroidExternalToolsSettings.jdkRootPath=Directory.GetParent(Path.GetDirectoryName(java[0])).FullName;
            AndroidExternalToolsSettings.sdkRootPath=Path.Combine(tools,"SDK");
            AndroidExternalToolsSettings.maxJvmHeapSize=1536;
            Debug.Log("ANDROID_TOOLCHAIN JDK="+AndroidExternalToolsSettings.jdkRootPath+" SDK="+AndroidExternalToolsSettings.sdkRootPath);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.Mono2x);
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARMv7;
            PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android,ManagedStrippingLevel.Disabled);
        }
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/MainMenu.unity"},locationPathName=path,target=target,options=BuildOptions.None});
        Debug.Log("RECONSTRUCTION_BUILD="+report.summary.result+" PATH="+path+" ERRORS="+report.summary.totalErrors);
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Build failed; inspect errors in log");
    }
    public static void Android(){Build(BuildTarget.Android,"Builds/ScratchDeskDemo.apk");}
    public static void Windows(){Build(BuildTarget.StandaloneWindows64,"Builds/Windows/ScritchyRecreation.exe");}
    public static void Web(){PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;Build(BuildTarget.WebGL,"../preview/unity");}
}
