namespace Event.Core.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public virtual ICollection<EventItem> Events { get; set; } = new List<EventItem>();
    }
}