using System; using System.Collections.Generic; using UnityEngine;

namespace Empress.XP
{
    public class ChatMessage
    {
        public string Sender;
        public string Content;
        public bool IsFileTransfer;
        public string FileName;
        public Action OnAcceptFile;
        public bool FileAccepted;
    }

    public class ChatEngine
    {
        public class DialogNode
        {
            public string ID;
            public string BotText;

            public Dictionary<string, string> Responses =
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            public Action<EmpressXPPlugin> OnEnter;
            public string DefaultNextNode;
        }

        private Dictionary<string, Dictionary<string, DialogNode>> _conversations =
            new Dictionary<string, Dictionary<string, DialogNode>>();

        private Dictionary<string, string> _currentNodes = new Dictionary<string, string>();

        public void Init()
        {
            var sc = new Dictionary<string, DialogNode>();
            sc["start"] = new DialogNode
            {
                BotText = "Hello! I am SmarterChild. Ask me anything!",
                DefaultNextNode = "confused"
            };
            sc["start"].Responses["hello"] = "start";
            sc["start"].Responses["hi"] = "start";
            sc["start"].Responses["weather"] = "weather";

            sc["weather"] = new DialogNode
                { BotText = "It is currently 72 degrees and partly cloudy in Redmond, WA.", DefaultNextNode = "start" };
            sc["confused"] = new DialogNode { BotText = "I don't understand that.", DefaultNextNode = "start" };

            _conversations["SmarterChild"] = sc;
            _currentNodes["SmarterChild"] = "start";

            var bo = new Dictionary<string, DialogNode>();
            bo["start"] = new DialogNode
                { BotText = "I'm busy playing Barbie DreamHouse!", DefaultNextNode = "ignore" };
            bo["ignore"] = new DialogNode
                { BotText = "Seriously, leave me alone. Ken is about to arrive.", DefaultNextNode = "start" };
            _conversations["Bocon"] = bo;
            _currentNodes["Bocon"] = "start";

            var rx = new Dictionary<string, DialogNode>();
            rx["start"] = new DialogNode
                { BotText = "Compressing data... 98%... Do not disturb.", DefaultNextNode = "busy" };
            rx["busy"] = new DialogNode { BotText = "I said do not disturb.", DefaultNextNode = "start" };
            _conversations["RepackerX"] = rx;
            _currentNodes["RepackerX"] = "start";

            var sk = new Dictionary<string, DialogNode>();
            sk["start"] = new DialogNode
                { BotText = "Hola from Argentina! The internet is slow here.", DefaultNextNode = "lag" };
            sk["lag"] = new DialogNode { BotText = "Still buffering...", DefaultNextNode = "start" };
            _conversations["Skript"] = sk;
            _currentNodes["Skript"] = "start";

            var ds = new Dictionary<string, DialogNode>();
            ds["start"] = new DialogNode { BotText = "...", DefaultNextNode = "intro" };
            ds["intro"] = new DialogNode { BotText = "I see you looking at the screen.", DefaultNextNode = "offer" };
            ds["intro"].Responses["who are you"] = "mystery";

            ds["mystery"] = new DialogNode
                { BotText = "Someone who knows the truth about the lake.", DefaultNextNode = "offer" };

            ds["offer"] = new DialogNode
            {
                BotText = "I found a screensaver that reveals the real world. Want it?",
                DefaultNextNode = "wait"
            };
            ds["offer"].Responses["yes"] = "send_virus";
            ds["offer"].Responses["sure"] = "send_virus";
            ds["offer"].Responses["ok"] = "send_virus";
            ds["offer"].Responses["no"] = "bad_choice";

            ds["bad_choice"] = new DialogNode { BotText = "You will regret staying blind.", DefaultNextNode = "start" };

            ds["send_virus"] = new DialogNode
            {
                BotText = "Here. Open it.",
                OnEnter = (plugin) => plugin.TriggerMSNFileTransfer("DarkSoul", "LakeSaver.exe", "virus"),
                DefaultNextNode = "done"
            };
            ds["done"] = new DialogNode { BotText = "Enjoy the view.", DefaultNextNode = "done" };

            _conversations["DarkSoul"] = ds;
            _currentNodes["DarkSoul"] = "start";

            var gd = new Dictionary<string, DialogNode>();
            gd["start"] = new DialogNode { BotText = "Yo! Bored of Solitaire yet?", DefaultNextNode = "offer" };
            gd["offer"] = new DialogNode
                { BotText = "I coded a number guessing game. Want to try?", DefaultNextNode = "wait" };
            gd["offer"].Responses["yes"] = "send_game";
            gd["offer"].Responses["sure"] = "send_game";

            gd["send_game"] = new DialogNode
            {
                BotText = "Sending NumberGuess.exe...",
                OnEnter = (plugin) => plugin.TriggerMSNFileTransfer("GamerDude", "NumberGuess.exe", "game1"),
                DefaultNextNode = "post_send"
            };
            gd["post_send"] = new DialogNode { BotText = "Let me know if you beat it!", DefaultNextNode = "start" };

            _conversations["GamerDude"] = gd;
            _currentNodes["GamerDude"] = "start";

            var rf = new Dictionary<string, DialogNode>();
            rf["start"] = new DialogNode { BotText = "X or O? That is the question.", DefaultNextNode = "offer" };
            rf["offer"] = new DialogNode
                { BotText = "I have a TicTacToe build. You want in?", DefaultNextNode = "wait" };
            rf["offer"].Responses["yes"] = "send_game";

            rf["send_game"] = new DialogNode
            {
                BotText = "Sending TicTacToe.exe...",
                OnEnter = (plugin) => plugin.TriggerMSNFileTransfer("RetroFan", "TicTacToe.exe", "game2"),
                DefaultNextNode = "post_send"
            };
            rf["post_send"] = new DialogNode { BotText = "GG.", DefaultNextNode = "start" };

            _conversations["RetroFan"] = rf;
            _currentNodes["RetroFan"] = "start";
        }

        public string GetCurrentResponse(string contact, string input, EmpressXPPlugin plugin)
        {
            if (!_conversations.ContainsKey(contact)) return "...";

            var tree = _conversations[contact];
            string currentNodeID = _currentNodes[contact];

            if (!tree.ContainsKey(currentNodeID)) currentNodeID = "start";

            var node = tree[currentNodeID];
            string nextID = node.DefaultNextNode;

            if (!string.IsNullOrEmpty(input))
            {
                foreach (var kvp in node.Responses)
                {
                    if (input.IndexOf(kvp.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        nextID = kvp.Value;
                        break;
                    }
                }
            }

            if (string.IsNullOrEmpty(nextID) || !tree.ContainsKey(nextID)) nextID = "start";

            _currentNodes[contact] = nextID;
            var nextNode = tree[nextID];

            if (nextNode.OnEnter != null) nextNode.OnEnter.Invoke(plugin);

            return nextNode.BotText;
        }

        public string GetGreeting(string contact)
        {
            if (!_conversations.ContainsKey(contact)) return "";
            return _conversations[contact]["start"].BotText;
        }
    }
}

