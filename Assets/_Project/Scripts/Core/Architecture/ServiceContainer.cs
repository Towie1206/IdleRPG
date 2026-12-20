namespace IdleRPG.Core.Architecture
{
    // Contract: Lightweight centralized service registry for core Domain and Platform services (replaces scattered Static Singletons).
    // Capabilities: Register concrete or interface-mapped instances, resolve by type safely, and release/dispose all references cleanly on teardown.
    // Constraints: Fail fast on duplicate registration or missing dependency; zero scene-reload zombie references.
    public class ServiceContainer
    {
    }
}
