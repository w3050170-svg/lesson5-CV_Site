

using Microsoft.Extensions.Caching.Memory;
using Octokit; // עבור RateLimitExceededException
using PortfolioApp.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PortfolioApp.Services
{
    public class CachedGitHubService : IGitHubService
    {
        private readonly IGitHubService _innerService;
        private readonly IMemoryCache _cache;

        private const string CacheKey = "PortfolioData";
        private const string LastUpdateKey = "PortfolioLastUpdateCheck";

        public CachedGitHubService(IGitHubService innerService, IMemoryCache cache)
        {
            _innerService = innerService;
            _cache = cache;
        }

        public async Task<List<PortfolioItem>> GetPortfolioAsync()
        {
            // ננסה לשלוף מהזיכרון את המידע הקיים (למקרה של שגיאה בהמשך)
            bool hasCachedData = _cache.TryGetValue(CacheKey, out List<PortfolioItem> cachedPortfolio);

            try
            {
                // 1. בדיקת עדכניות והחזרה מה-Cache אם אפשרי
                if (hasCachedData && _cache.TryGetValue(LastUpdateKey, out DateTimeOffset lastCheckTime))
                {
                    // ננסה לבדוק מול גיטהאב אם היה שינוי
                    // אם הקריאה הזו נכשלת, ה-Try-Catch יתפוס אותה ויחזיר את ה-Cache
                    bool hasNewActivity = await _innerService.HasNewActivitySince(lastCheckTime);

                    if (!hasNewActivity)
                    {
                        return cachedPortfolio; // אין פעילות חדשה, מחזירים מהזיכרון
                    }
                }

                // 2. שליפת מידע טרי (כי אין ב-Cache או שהיה עדכון)
                var freshPortfolio = await _innerService.GetPortfolioAsync();

                // 3. שמירה ב-Cache ושמירת זמן העדכון הנוכחי
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(10));

                _cache.Set(CacheKey, freshPortfolio, cacheOptions);
                _cache.Set(LastUpdateKey, DateTimeOffset.UtcNow, cacheOptions);

                return freshPortfolio;
            }
            catch (RateLimitExceededException) // טיפול ספציפי בחריגה ממכסה
            {
                // אם חרגנו מהמכסה ועדיין יש לנו מידע ב-Cache, נחזיר אותו
                if (hasCachedData)
                {
                    return cachedPortfolio;
                }
                throw; // אם אין כלום בזיכרון, אין ברירה
            }
            catch (Exception) // טיפול בשגיאות כלליות (רשת, שרת, וכו')
            {
                // אם הייתה שגיאה כללית ויש לנו מידע ב-Cache, נחזיר אותו
                if (hasCachedData)
                {
                    return cachedPortfolio;
                }
                throw; // אם אין כלום בזיכרון, אין ברירה
            }
        }

        // שאר הפונקציות עוברות לשירות הפנימי (innerService)
        public Task<List<Repository>> SearchRepositoriesAsync(string repoName, string language = null, string user = null)
        {
            return _innerService.SearchRepositoriesAsync(repoName, language, user);
        }

        public Task<bool> HasNewActivitySince(DateTimeOffset lastCheck)
        {
            // פונקציה זו משמשת את ה-Decorator עצמו וצריכה לעבור לשירות הפנימי בלבד
            return _innerService.HasNewActivitySince(lastCheck);
        }
    }
}