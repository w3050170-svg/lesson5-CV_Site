
using System;

namespace PortfolioApp.Models
{
    // מחלקה למיפוי ההגדרות מ-appsettings.json או secrets.json
    public class GitHubSettings
    {
        public string UserName { get; set; }
        public string Token { get; set; }
    }
}