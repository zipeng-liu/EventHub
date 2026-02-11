namespace Event.Core.Entities
{
    public class EventTag
    {
        public int EventId { get; set; }
        public int TagId { get; set; }
        public virtual EventItem Event { get; set; } = null!;
        public virtual Tag Tag { get; set; } = null!;
    }
}