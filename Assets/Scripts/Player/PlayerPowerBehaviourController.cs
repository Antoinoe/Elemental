using elemental;
using System;

namespace elemental.player
{
    public class PlayerPowerBehaviourController
    {
        public EPowerState? CurrentPowerState { get; private set; }
        public event Action<EPowerState> OnPowerStateChanges;

        public PlayerPowerBehaviourController()
        {
            Initialize();
        }
        public PlayerPowerBehaviourController(EPowerState state)
        {
            ChangeTo(state);
        }

        public void Initialize(EPowerState state = EPowerState.Default)
        {
            ChangeTo(state);
        }

        public void TriggerEvent()
        {
            OnPowerStateChanges?.Invoke(CurrentPowerState.Value);
        }

        public void NextState()
        {
            if (CurrentPowerState == null)
            {
                throw new InvalidOperationException("PowerStateController is not initialized. Call Initialize() before calling NextState().");
            }

            var nextState = (EPowerState)(((int)CurrentPowerState + 1) % Enum.GetValues(typeof(EPowerState)).Length);
            ChangeTo(nextState);
        }

        private void ChangeTo(EPowerState state)
        {
            CurrentPowerState = state;
            TriggerEvent();
        }
    }
}