namespace DotNetAI.API.Models
{
    public class PromptModels
    {
        public record CodeReviewRequest(string code, string language = "csharp");
        

        public record CodeReviewResponse(
            string Verdict, 
            string provider);

    }
}
