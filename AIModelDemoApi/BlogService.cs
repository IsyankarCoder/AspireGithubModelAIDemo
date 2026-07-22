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
            htmlDoc.LoadHtml(htmlContent);

            //Try to find the article tag
            var articleNode = htmlDoc.DocumentNode.SelectSingleNode("//article");

            //Remove sponsorship content div if it exists
            var sponsorshipDiv = articleNode.SelectSingleNode(".//div[contains(@class,'sponsorship-content')]");
            sponsorshipDiv.Remove();

            //Remove div containing "Sponsor" in class or text if it exists
            var sponsorDiv = articleNode.SelectSingleNode(".//div[contains(@class,'Sponsor') or contains(text(),'')]");
            sponsorDiv.Remove();

            // Return the inner text content of the article
            return articleNode.InnerText.Trim();
        }

    }
}
