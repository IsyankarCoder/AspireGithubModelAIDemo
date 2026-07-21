using HtmlAgilityPack;

namespace AIModelDemoApi
{
    public class BlogService
    {
        private readonly HttpClient _httpClient;
        public BlogService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GetBlogContentAsync(string slug)
        {
            var response = await _httpClient.GetAsync(slug);
            response.EnsureSuccessStatusCode();
            var htmlContent = await response.Content.ReadAsStringAsync();

            return ExtractArticleContent(htmlContent);
        }

        private static string ExtractArticleContent(string htmlContent)
        {
            var htmlDoc = new HtmlDocument();
            return "";
        }

    }
}
