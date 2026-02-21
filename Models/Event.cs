using System.Text.Json.Serialization;

namespace EventManagement.Api.Models
{

    public class Event
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public string Location { get; set; } = string.Empty;
        public int Capacity { get; set; }
        
        [JsonIgnore]
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}