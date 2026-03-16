using elemental;
using System;

public class PowerStateController
{
    public EPowerState? CurrentPowerState { get; private set; }
    public event Action<EPowerState> OnPowerStateChanges;

    public PowerStateController()
    {
        CurrentPowerState = null;
    }

    public PowerStateController(EPowerState state)
    {
        ChangeTo(state);
    }

    public void Initialize()
    {
        ChangeTo(EPowerState.Default);
    }

    public void NextState()
    {
        if(CurrentPowerState == null)
        {
            throw new InvalidOperationException("PowerStateController is not initialized. Call Initialize() before calling NextState().");
        }

        var nextState = (EPowerState)(((int)CurrentPowerState + 1) % Enum.GetValues(typeof(EPowerState)).Length);
        ChangeTo(nextState);
    }
    private void ChangeTo(EPowerState state)
    {
        CurrentPowerState = state;
        OnPowerStateChanges?.Invoke(state);
    }
}