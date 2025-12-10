using Octokit;
using PortfolioApp.Models;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PortfolioApp.Services
{
    // שימי לב: מחלקה זו מממשת את הממשק, אך ב-Program.cs נזריק את ה-CachedGitHubService
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly GitHubSettings _settings;

        public GitHubService(IOptions<GitHubSettings> options)
        {
            _settings = options.Value;

            // יצירת הקליינט והזרקת הטוקן
            _client = new GitHubClient(new ProductHeaderValue("MyPortfolioApp"));

            if (!string.IsNullOrEmpty(_settings.Token))
            {
                _client.Credentials = new Credentials(_settings.Token);
            }
        }

        public async Task<List<PortfolioItem>> GetPortfolioAsync()
        {
            // שליפת כל ה-Repositories של המשתמש
            var repos = await _client.Repository.GetAllForUser(_settings.UserName);
            var portfolio = new List<PortfolioItem>();

            foreach (var repo in repos)
            {
                // שליפת Pull Requests עבור כל ריפו
                var pulls = await _client.PullRequest.GetAllForRepository(repo.Owner.Login, repo.Name);

                portfolio.Add(new PortfolioItem
                {
                    Name = repo.Name,
                    Language = repo.Language,
                    Stars = repo.StargazersCount,
                    Url = repo.HtmlUrl,
                    LastCommit = repo.UpdatedAt, // UpdatedAt משמש כאינדיקטור לפעילות האחרונה
                    PullRequestsCount = pulls.Count
                });
            }

            return portfolio;
        }

        public async Task<List<Repository>> SearchRepositoriesAsync(string repoName, string language = null, string user = null)
        {
            // חיפוש ציבורי לפי קריטריונים
            var request = new SearchRepositoriesRequest(repoName);

            if (!string.IsNullOrEmpty(language))
            {
                // ניסיון להמיר את המחרוזת ל-Enum של שפה עבור Octokit
                if (Enum.TryParse(language, true, out Language langEnum))
                {
                    request.Language = langEnum;
                }
            }

            if (!string.IsNullOrEmpty(user))
            {
                request.User = user;
            }

            var result = await _client.Search.SearchRepo(request);
            return result.Items.ToList();
        }

        // מימוש עזר לאתגר: בדיקה אם הייתה פעילות מאז זמן מסוים
        public async Task<bool> HasNewActivitySince(DateTimeOffset lastCheck)
        {
            // שליפת אירועי פעילות אחרונים של המשתמש
            var activities = await _client.Activity.Events.GetAllUserPerformed(_settings.UserName);
            var latestActivity = activities.FirstOrDefault();

            if (latestActivity != null && latestActivity.CreatedAt > lastCheck)
            {
                return true;
            }
            return false;
        }
    }
}