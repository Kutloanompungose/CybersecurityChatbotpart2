namespace CybersecurityChatbot
{
    public class SentimentDetector
    {
        public string DetectSentiment(string input)
        {
            input = input.ToLower();

            if (input.Contains("worried") ||
                input.Contains("scared") ||
                input.Contains("nervous"))
            {
                return "worried";
            }

            if (input.Contains("frustrated") ||
                input.Contains("angry") ||
                input.Contains("confused"))
            {
                return "frustrated";
            }

            return "neutral";
        }
    }
}