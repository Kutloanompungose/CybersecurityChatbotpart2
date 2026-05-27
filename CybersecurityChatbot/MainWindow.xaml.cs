using System.Windows;
using System.Windows.Input;
using System.Media;

namespace CyberSecurityBot
{
    public partial class MainWindow : Window
    {
        ChatBot bot = new ChatBot();

        public MainWindow()
        {
            InitializeComponent();

            PlayVoice();

            ChatDisplay.Text += "BOT: Say 'hello' to start the conversation.\n\n";
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            Send();
        }

        private void UserInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                Send();
        }

        private void Send()
        {
            string input = UserInput.Text;

            if (string.IsNullOrWhiteSpace(input))
                return;

            ChatDisplay.Text += $"YOU: {input}\n";

            string response = bot.GetResponse(input);

            ChatDisplay.Text += $"BOT: {response}\n\n";

            UserInput.Clear();
        }

        private void PlayVoice()
        {
            try
            {
                SoundPlayer player = new SoundPlayer("Audio/greeting.wav");
                player.Play();
            }
            catch
            {
                ChatDisplay.Text += "BOT: (Voice file missing)\n";
            }
        }
    }
}