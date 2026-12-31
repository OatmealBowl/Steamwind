// Optional machinery adapter example. MIT. References Steamwind only.
using Kettle;
using Steamwind;

namespace SampleVessel {
public sealed class EngineeringWatch {
    public readonly MachineryNetwork Plant;
    public readonly NetworkWatch Station;

    // A named order is a preset. Existing checks, confirmations and machinery
    // calls still apply. No reference to a particular controller is required.
    sealed class TwinWatch : NetworkWatch {
        readonly OrderRecipe[] recipes={
            new OrderRecipe{Key="port-ready",Label="Prepare port boiler",Order=Job.Prepare,
                            Boiler=0,Requires=Equipment.Condenser|Equipment.Mechanical}
        };
        bool held;
        public TwinWatch(string key,MachineryNetwork plant,bool restored)
            :base(key,"Twin boilers",plant){held=restored;}
        public override OrderRecipe[] Recipes=>recipes;
        public override bool HeldByOperator=>held;
        public override bool Acknowledge(){
            if(!held||!Aboard||Suspended||Sleeping)return false;
            for(int i=0;i<Count;i++)if(Read(i).State.Trip)return false;
            held=false;
            return true;
        }
    }

    public EngineeringWatch(string vesselKey,Spec spec,string saved=null){
        var boilers=new[]{
            new BoilerNode{Id="port",Header="main",Spec=spec,Coal=spec.Bunker,Feed=spec.FeedTank,
                           MaxFlow=.21,FeedDrive=true,Condenser=true},
            new BoilerNode{Id="starboard",Header="main",Spec=spec,Coal=spec.Bunker,Feed=spec.FeedTank,MaxFlow=.21}
        };
        var engines=new[]{new EngineNode{Id="screw",Header="main",Spec=spec}};
        Plant=saved==null?new MachineryNetwork(boilers,engines):MachineryNetwork.Restore(boilers,engines,saved);
        Plant.Drive(0,ActionKey.Cut);
        Station=new TwinWatch(vesselKey,Plant,saved!=null);
    }

    // Call once per actual fixed slice. The host latches emergencies until manual
    // recovery, verifies the crew and supplies the shaft's water boundary.
    public void Step(bool aboard,bool safetyHold,bool sleeping,double seconds,double speed,double wet){
        if(!aboard||safetyHold||sleeping)Plant.Drive(0,ActionKey.Cut);
        Plant.Boundary(0,speed,wet);
        Station.Tick(aboard,safetyHold,sleeping);
        Plant.Advance(seconds);
    }
    public void HandLeverHeld(int i)=>Station.Manual(i,Duties.Feed);
}
}
