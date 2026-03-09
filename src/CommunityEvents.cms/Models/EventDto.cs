using System;

namespace CommunityEvents.Cms.Models
{
    public class EventDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public DateTime? EventDate { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public string Url { get; set; } = string.Empty;
    }
}