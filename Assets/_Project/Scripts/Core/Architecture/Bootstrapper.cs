namespace IdleRPG.Core.Architecture
{
    // Contract: Single application entry point living in Bootstrap.unity responsible for runtime setup, core service registration, and transitioning into Gameplay.unity.
    // Mobile Setup: Explicitly lock mobile target frame rate (60 FPS) and manage clean lifecycle teardown without Static Singleton leaks across scene reloads.
    public class Bootstrapper
    {
    }
}
