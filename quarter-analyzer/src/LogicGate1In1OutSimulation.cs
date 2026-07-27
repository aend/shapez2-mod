
using Game.Content.Features.Signals;
using Game.Content.Features.Signals.Conductor;
using Game.Content.Features.Signals.Connections;
using Game.Content.Features.Signals.Simulation;
using Game.Content.Features.Signals.Tick;
using Game.Core.Simulation;

public abstract class LogicGate1In1OutSimulation : Simulation<LogicGate1In1OutSimulationState>, ISignalSimulation, ISimulation, IUpdatableSimulation
{
    public readonly SignalConductorInput InputConductor;

    public readonly SignalConductorOutput OutputConductor;

    public int NumSignalProviders => 1;

    public int NumSignalReceivers => 1;

    public LogicGate1In1OutSimulation(LogicGate1In1OutSimulationState state)
        : base(state)
    {
        InputConductor = new SignalConductorInput(state.InputConductorState);
        OutputConductor = new SignalConductorOutput();
    }

    public ISignalProvider GetSignalProvider(int index)
    {
        return OutputConductor;
    }

    public ISignalReceiver GetSignalReceiver(int index)
    {
        return InputConductor;
    }

    public void Update(Ticks startTicks, Ticks deltaTicks)
    {
        int amountOfSignalsThisUpdate = SignalSimulation.GetAmountOfSignalsThisUpdate(startTicks, deltaTicks);
        SignalTicks signalTicks = SignalTicks.FromTicks(startTicks);
        for (int i = 0; i < amountOfSignalsThisUpdate; i++)
        {
            SignalTicks signalTick = new(signalTicks.NumOfTicks + i);
            InputConductor.TryPopSignal(startTicks, signalTick, out var value);
            ISignal value3 = ComputeOutputSignal(value);
            OutputConductor.PushSignal(value3, startTicks, signalTick);
        }
    }

    public abstract ISignal ComputeOutputSignal(ISignal a);
}