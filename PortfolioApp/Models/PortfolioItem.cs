



using System;
using System.Collections.Generic;

namespace PortfolioApp.Models
{
    // המודל שמוחזר ללקוח (DTO)
    public class PortfolioItem
    {
        public string Name { get; set; }
        public string Language { get; set; } // שפת פיתוח מרכזית
        public DateTimeOffset LastCommit { get; set; }
        public int Stars { get; set; }
        public int PullRequestsCount { get; set; }
        public string Url { get; set; }
    }
}