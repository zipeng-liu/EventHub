namespace Event.Core.Entities
{
    public class Tag
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public virtual ICollection<EventTag> EventTags { get; set; } = new List<EventTag>();
    }
}