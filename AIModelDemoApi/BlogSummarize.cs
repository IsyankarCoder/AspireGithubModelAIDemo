using Microsoft.Extensions.AI;

namespace AIModelDemoApi
{
    public class BlogSummarize(IChatClient chatClient)
    {
        private static string category = "Technology, Business, Programming,Architecture, DevOps, Cloud,Security, General";
        public async Task<string> SummarizeBlogAsync(string blogContent)
        {
            var propmt = $"""
                You are a blog content assistant.Summarize the following blog post as one of the following
                categories : {category}.
                Only those eight values are allowed.Be as concise as possible.
                I want a 1-word response with one of these options :{category}

                The blog content is :{blogContent}
                """;

            var response = await chatClient.GetResponseAsync(propmt);
            if (!response.Messages.Any())
            {
                return "General";
            }

            var categ = response.Messages.First().Text switch
            {
                var s when s.Contains("Technology", StringComparison.OrdinalIgnoreCase) => "Technology",
                var s when s.Contains("Business", StringComparison.OrdinalIgnoreCase) => "Business",
                var s when s.Contains("Programming", StringComparison.OrdinalIgnoreCase) => "Programming",
                var s when s.Contains("Architecture", StringComparison.OrdinalIgnoreCase) => "Architecture",
                var s when s.Contains("DevOps", StringComparison.OrdinalIgnoreCase) => "DevOps",
                var s when s.Contains("Cloud", StringComparison.OrdinalIgnoreCase) => "Cloud",
                var s when s.Contains("Security", StringComparison.OrdinalIgnoreCase) => "Security",
                var s when s.Contains("General", StringComparison.OrdinalIgnoreCase) => "General",
                _ => "General"
            };
            return categ;
        }
    }
}
