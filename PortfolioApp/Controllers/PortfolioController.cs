

using Microsoft.AspNetCore.Mvc;
using PortfolioApp.Services;
using System.Threading.Tasks;

namespace PortfolioApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public PortfolioController(IGitHubService gitHubService)
        {
            // מזרים לכאן את ה-CachedGitHubService (בזכות ההגדרות ב-Program.cs)
            _gitHubService = gitHubService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPortfolio()
        {
            var result = await _gitHubService.GetPortfolioAsync();
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string term, [FromQuery] string language, [FromQuery] string user)
        {
            var result = await _gitHubService.SearchRepositoriesAsync(term, language, user);
            return Ok(result);
        }
    }
}