using Game.Content.Features.Signals;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Game.Content.Features.Signals.Conductor;
using Game.Content.Features.Signals.Connections;
using Game.Content.Features.Signals.Simulation;
using Game.Content.Features.Signals.Tick;
using Game.Core.Simulation;
using Core.Logging ;
using System.Linq;
using Game.Content.Features.Fluids;
using System.Diagnostics;

public class FluidAnalyzerSimulation(FluidAnalyzerSimulationState state) : Simulation<FluidAnalyzerSimulationState>(state), IFluidSimulation, ISignalSimulation,  ISimulation, IUpdatableSimulation {

    public readonly SignalConductorOutput OutputConductor = new ();
    public readonly ConsumingFluidContainer InputFluid = new (state.InputFluidState, new NoConsumeConfiguration());

    public int NumSignalProviders => 1;

    public int NumSignalReceivers => 0;

    public int NumFluidProviders => 0;

    public int NumFluidReceivers => 1;

    class NoConsumeConfiguration : IConsumingFluidContainerConfiguration
    {
        public FluidRate ConsumingRate => new(1);

        public FluidPriority ConsumingPriority => FluidPriority.Primary;

        public FluidUnit Capacity => new(1);
    }

    public ISignalProvider GetSignalProvider(int index)
    {
        return OutputConductor;
    }
    
    public IFluidReceiver GetFluidReceiver(int index)
    {
        return InputFluid;
    }

    public void Update(Ticks startTicks, Ticks deltaTicks)
    {
        int amountOfSignalsThisUpdate = SignalSimulation.GetAmountOfSignalsThisUpdate(startTicks, deltaTicks);
        SignalTicks signalTicks = SignalTicks.FromTicks(startTicks);
        for (int i = 0; i < amountOfSignalsThisUpdate; i++)
        {
            SignalTicks signalTick = new(signalTicks.NumOfTicks + i);
            ISignal value = (null == InputFluid.Fluid)?NullSignal.Instance:new FluidSignal(InputFluid.Fluid);
            OutputConductor.PushSignal(value, startTicks, signalTick);
        }
    }
    
}
