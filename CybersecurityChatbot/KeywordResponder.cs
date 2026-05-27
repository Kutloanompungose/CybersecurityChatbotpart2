using System;
using System.Collections.Generic;

namespace CybersecurityChatbot
{
    public class KeywordResponder
    {
        private Dictionary<string, List<string>> responses;
        private Random random;

        public KeywordResponder()
        {
            random = new Random();

            responses = new Dictionary<string, List<string>>();

            responses["password"] = new List<string>()
            {
                "Use strong passwords with numbers, symbols, and uppercase letters.",
                "Never use your birthday or name in a password.",
                "Use a different password for every account."
            };

            responses["phishing"] = new List<string>()
            {
                "Be careful of emails asking for personal information.",
                "Always verify website URLs before entering passwords.",
                "Do not click suspicious links from unknown senders."
            };

            responses["scam"] = new List<string>()
            {
                "Scammers often pretend to be trusted companies.",
                "Never send money to unknown online contacts.",
                "Watch out for deals that seem too good to be true."
            };

            responses["privacy"] = new List<string>()
            {
                "Review your social media privacy settings regularly.",
                "Avoid sharing sensitive personal information online.",
                "Use two-factor authentication to protect your accounts."
            };
        }

        public string GetResponse(string keyword)
        {
            if (responses.ContainsKey(keyword))
            {
                int index = random.Next(responses[keyword].Count);
                return responses[keyword][index];
            }

            return "No information available.";
        }
    }
}
