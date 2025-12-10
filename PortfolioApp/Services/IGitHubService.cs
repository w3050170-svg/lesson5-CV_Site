

using Octokit; // עבור Repository
using PortfolioApp.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PortfolioApp.Services
{
    public interface IGitHubService
    {
        Task<List<PortfolioItem>> GetPortfolioAsync();
        Task<List<Repository>> SearchRepositoriesAsync(string repoName, string language = null, string user = null);
        Task<bool> HasNewActivitySince(DateTimeOffset lastCheck); // פונקציית עזר ל-Caching
    }
}