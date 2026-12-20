namespace IdleRPG.Core.Architecture
{
    // Contract: Decoupled publish/subscribe event bus for cross-layer notifications (Combat/Economy -> UI/Quests/Analytics).
    // Constraints: Prefer generic value-type event payloads to avoid Heap allocation per dispatch; require symmetric subscribe/unsubscribe.
    // Safety: Must handle subscribe/unsubscribe during active dispatch and nested re-entrant publishes without throwing CollectionModified exceptions.
    public class GameEventBus
    {
    }
}
