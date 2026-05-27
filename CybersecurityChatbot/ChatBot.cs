using System;
using System.Collections.Generic;

namespace CyberSecurityBot
{
    public class ChatBot
    {
        private string userName = "there";

        private bool greeted = false;

        private string currentTopic = "";

        private Random random = new Random();

        private UserMemory memory = new UserMemory();

        // ================= RESPONSES =================

        Dictionary<string, List<string>> responses = new Dictionary<string, List<string>>()
        {
            {
                "password",
                new List<string>()
                {
                    "Use strong unique passwords for every account.",
                    "Avoid using personal details in passwords.",
                    "Enable two-factor authentication for extra security."
                }
            },

            {
                "phishing",
                new List<string>()
                {
                    "Do not click suspicious links in emails.",
                    "Always verify sender email addresses.",
                    "Scammers often impersonate trusted companies."
                }
            },

            {
                "privacy",
                new List<string>()
                {
                    "Review your privacy settings regularly.",
                    "Limit what you share online.",
                    "Use secure websites (HTTPS)."
                }
            },

            {
                "scam",
                new List<string>()
                {
                    "Never share banking details online.",
                    "Be careful of urgent money requests.",
                    "Always verify before trusting offers."
                }
            }
        };

        // ================= MAIN METHOD =================

        public string GetResponse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "Please type something.";

            string lower = input.ToLower();

            // ================= GREETING TRIGGER =================

            if (!greeted && lower.Contains("hello"))
            {
                greeted = true;

                return "Hello! Welcome to the Cybersecurity Awareness Bot.\n\n" +
                       "I can help you with:\n" +
                       "- Password Safety\n" +
                       "- Phishing Awareness\n" +
                       "- Scam Detection\n" +
                       "- Privacy Protection\n\n" +
                       "You can ask me anything!";
            }

            // ================= NAME MEMORY =================

            if (lower.Contains("my name is"))
            {
                userName = input.Replace("my name is", "").Trim();

                memory.Name = userName;

                return $"Nice to meet you, {userName}!";
            }

            // ================= SENTIMENT =================

            if (lower.Contains("worried") || lower.Contains("scared"))
            {
                currentTopic = "phishing";

                return $"It's okay to feel worried, {userName}.\n" +
                       "Let me help you stay safe.\n\n" +
                       GetRandom("phishing");
            }

            if (lower.Contains("frustrated"))
            {
                return $"I understand, {userName}. Cybersecurity can be confusing.";
            }

            if (lower.Contains("curious"))
            {
                return $"Great curiosity, {userName}! Let's learn more.";
            }

            // ================= MEMORY =================

            if (lower.Contains("i like") || lower.Contains("interested in"))
            {
                memory.FavouriteTopic = input;

                return "Got it! I'll remember your interest.";
            }

            // ================= FOLLOW UP =================

            if (lower.Contains("more") ||
                lower.Contains("another") ||
                lower.Contains("tell me more"))
            {
                if (!string.IsNullOrEmpty(currentTopic))
                    return GetRandom(currentTopic);

                return "Please tell me what topic you'd like more info on.";
            }

            // ================= KEYWORDS =================

            foreach (var item in responses)
            {
                if (lower.Contains(item.Key))
                {
                    currentTopic = item.Key;

                    return GetRandom(item.Key);
                }
            }

            // ================= MEMORY RECALL =================

            if (lower.Contains("remember"))
            {
                if (!string.IsNullOrEmpty(memory.FavouriteTopic))
                    return $"You said you're interested in {memory.FavouriteTopic}.";

                return "I don't remember anything yet.";
            }

            // ================= DEFAULT =================

            return "I'm not sure I understand. Can you rephrase?";
        }

        // ================= RANDOM RESPONSE =================

        private string GetRandom(string topic)
        {
            int index = random.Next(responses[topic].Count);
            return responses[topic][index];
        }
    }
}