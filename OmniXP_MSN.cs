using UnityEngine; using System.Collections.Generic;

namespace Empress.XP
{
    public partial class EmpressXPPlugin
    {
        private enum MSNState
        {
            Login,
            ContactList,
            Chat
        }

        private MSNState _msnState = MSNState.Login;
        private string _msnEmail = "";
        private string _msnPassword = "";
        private string _msnTitle = "MSN Messenger";
        private Vector2 _msnScrollPos;

        private class MsnContact
        {
            public string Name;
            public string Status;
            public Color StatusColor;
            public string PersonalMessage;
            public List<ChatMessage> History = new List<ChatMessage>();
        }

        private List<MsnContact> _msnContacts = new List<MsnContact>();
        private MsnContact _currentChatContact;
        private string _msnChatInput = "";
        private ChatEngine _chatEngine;

        void InitMSN()
        {
            if (_chatEngine == null)
            {
                _chatEngine = new ChatEngine();
                _chatEngine.Init();
            }

            if (_msnContacts.Count == 0)
            {
                _msnContacts.Add(new MsnContact
                {
                    Name = "SmarterChild", Status = "Online", StatusColor = Color.green,
                    PersonalMessage = "Ask me anything!"
                });
                _msnContacts.Add(new MsnContact
                {
                    Name = "Bocon", Status = "Busy", StatusColor = Color.red,
                    PersonalMessage = "Playing Barbie DreamHouse"
                });
                _msnContacts.Add(new MsnContact
                {
                    Name = "RepackerX", Status = "Away", StatusColor = new Color(1f, 0.8f, 0f),
                    PersonalMessage = "Compressing..."
                });
                _msnContacts.Add(new MsnContact
                {
                    Name = "Skript", Status = "Online", StatusColor = Color.green, PersonalMessage = "In Argentina"
                });
                _msnContacts.Add(new MsnContact
                {
                    Name = "DarkSoul", Status = "Online", StatusColor = Color.black, PersonalMessage = "..."
                });
                _msnContacts.Add(new MsnContact
                {
                    Name = "GamerDude", Status = "Online", StatusColor = Color.green, PersonalMessage = "Gaming hard"
                });
                _msnContacts.Add(new MsnContact
                {
                    Name = "RetroFan", Status = "Online", StatusColor = Color.green, PersonalMessage = "X O X"
                });
                _msnContacts.Add(new MsnContact
                    { Name = "Bill Gates", Status = "Offline", StatusColor = Color.gray, PersonalMessage = "" });
            }

            _msnState = MSNState.Login;
            _msnTitle = "MSN Messenger";
        }

        public void TriggerMSNFileTransfer(string contactName, string fileName, string type)
        {
            var contact = _msnContacts.Find(c => c.Name == contactName);
            if (contact != null)
            {
                contact.History.Add(new ChatMessage
                {
                    Sender = contactName,
                    Content = "Sending file: " + fileName,
                    IsFileTransfer = true,
                    FileName = fileName,
                    FileAccepted = false,
                    OnAcceptFile = () =>
                    {
                        if (type == "virus") ActivateVirus();
                        if (type == "game1") ActivateGame1();
                        if (type == "game2") ActivateGame2();
                    }
                });
            }
        }

        void DrawMSNContent()
        {
            if (_msnState == MSNState.Login)
            {
                GUILayout.BeginVertical();
                GUILayout.FlexibleSpace();

                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                if (_texIconMSN != null)
                    GUILayout.Box(_texIconMSN, GUIStyle.none, GUILayout.Width(64), GUILayout.Height(64));
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();

                GUILayout.Space(20);

                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                GUILayout.BeginVertical(GUILayout.Width(200));

                GUILayout.Label("E-mail Address:");
                _msnEmail = GUILayout.TextField(_msnEmail);

                GUILayout.Space(5);

                GUILayout.Label("Password:");
                _msnPassword = GUILayout.PasswordField(_msnPassword, '*');

                GUILayout.Space(5);

                GUILayout.BeginHorizontal();
                bool remember = false;
                GUILayout.Toggle(remember, "Remember me");
                GUILayout.EndHorizontal();

                GUILayout.Space(15);

                if (GUILayout.Button("Sign In", GUILayout.Height(30)))
                {
                    _msnState = MSNState.ContactList;
                    _msnTitle = "MSN Messenger - Signed In";
                    _msnEmail = _usernameConfig.Value + "@hotmail.com";
                }

                GUILayout.EndVertical();
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();

                GUILayout.FlexibleSpace();
                GUILayout.Label("NET .NET Messenger Service",
                    new GUIStyle(GUI.skin.label)
                        { alignment = TextAnchor.MiddleCenter, fontSize = 10, normal = { textColor = Color.gray } });
                GUILayout.EndVertical();
            }
            else if (_msnState == MSNState.ContactList)
            {
                GUILayout.BeginHorizontal(GUILayout.Height(40));
                if (_texFitGirlFace != null)
                    GUILayout.Box(_texFitGirlFace, GUIStyle.none, GUILayout.Width(32), GUILayout.Height(32));
                else GUILayout.Box("", GUILayout.Width(32), GUILayout.Height(32));

                GUILayout.BeginVertical();
                GUILayout.Label(_usernameConfig.Value + " (Online)",
                    new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, normal = { textColor = Color.black } });
                GUILayout.Label("<Type a personal message>",
                    new GUIStyle(GUI.skin.label)
                        { fontSize = 10, fontStyle = FontStyle.Italic, normal = { textColor = Color.gray } });
                GUILayout.EndVertical();
                GUILayout.EndHorizontal();

                GUI.DrawTexture(GUILayoutUtility.GetRect(10, 1), _texBlack);

                _msnScrollPos = GUILayout.BeginScrollView(_msnScrollPos);

                GUILayout.Label("  Online (" + (_msnContacts.Count - 1) + ")",
                    new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, normal = { textColor = Color.black } });

                foreach (var c in _msnContacts)
                {
                    if (c.Status == "Offline") continue;

                    GUILayout.BeginHorizontal();
                    GUI.color = c.StatusColor;
                    GUILayout.Box("", GUILayout.Width(10), GUILayout.Height(10));
                    GUI.color = Color.white;

                    if (GUILayout.Button(c.Name + (c.PersonalMessage.Length > 0 ? " - " + c.PersonalMessage : ""),
                            new GUIStyle(GUI.skin.label) { normal = { textColor = Color.black } }))
                    {
                        if (Time.unscaledTime - _lastClickTime < 0.5f)
                        {
                            _currentChatContact = c;
                            _msnState = MSNState.Chat;
                            _msnTitle = c.Name + " - Conversation";

                            if (c.History.Count == 0)
                            {
                                string greeting = _chatEngine.GetGreeting(c.Name);
                                c.History.Add(new ChatMessage { Sender = c.Name, Content = greeting });
                            }
                        }

                        _lastClickTime = Time.unscaledTime;
                    }

                    GUILayout.EndHorizontal();
                }

                GUILayout.Space(10);
                GUILayout.Label("  Offline (1)",
                    new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, normal = { textColor = Color.black } });
                foreach (var c in _msnContacts)
                {
                    if (c.Status != "Offline") continue;
                    GUILayout.BeginHorizontal();
                    GUI.color = c.StatusColor;
                    GUILayout.Box("", GUILayout.Width(10), GUILayout.Height(10));
                    GUI.color = Color.white;
                    GUILayout.Label(c.Name, new GUIStyle(GUI.skin.label) { normal = { textColor = Color.gray } });
                    GUILayout.EndHorizontal();
                }

                GUILayout.EndScrollView();

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Add Contact"))
                {
                }

                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Sign Out"))
                {
                    _msnState = MSNState.Login;
                    _msnTitle = "MSN Messenger";
                }

                GUILayout.EndHorizontal();
            }
            else if (_msnState == MSNState.Chat)
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("< Back", GUILayout.Width(60)))
                {
                    _msnState = MSNState.ContactList;
                    _msnTitle = "MSN Messenger - Signed In";
                }

                GUILayout.Label("To: " + _currentChatContact.Name,
                    new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, normal = { textColor = Color.black } });
                GUILayout.EndHorizontal();

                GUI.DrawTexture(GUILayoutUtility.GetRect(10, 1), _texBlack);

                GUILayout.BeginVertical(GUI.skin.box);
                _msnScrollPos = GUILayout.BeginScrollView(_msnScrollPos);

                GUILayout.Label("Never give out your password or credit card number.",
                    new GUIStyle(GUI.skin.label) { normal = { textColor = Color.gray }, fontSize = 10 });
                GUILayout.Space(10);

                foreach (var msg in _currentChatContact.History)
                {
                    if (msg.IsFileTransfer)
                    {
                        GUILayout.BeginHorizontal("box");
                        GUILayout.BeginVertical();
                        GUILayout.Label(msg.Sender + " is sending: " + msg.FileName,
                            new GUIStyle(GUI.skin.label)
                                { fontStyle = FontStyle.Bold, normal = { textColor = Color.black } });
                        if (msg.FileAccepted)
                        {
                            GUILayout.Label("Transfer Complete.",
                                new GUIStyle(GUI.skin.label) { normal = { textColor = Color.green } });
                        }
                        else
                        {
                            if (GUILayout.Button("Accept Download"))
                            {
                                msg.FileAccepted = true;
                                msg.OnAcceptFile?.Invoke();
                            }
                        }

                        GUILayout.EndVertical();
                        GUILayout.EndHorizontal();
                    }
                    else
                    {
                        string prefix = msg.Sender == "You" ? "You say:" : msg.Sender + " says:";
                        Color c = msg.Sender == "You" ? Color.gray : Color.blue;
                        GUILayout.Label(prefix,
                            new GUIStyle(GUI.skin.label) { normal = { textColor = c }, fontSize = 10 });
                        GUILayout.Label(msg.Content,
                            new GUIStyle(GUI.skin.label) { normal = { textColor = Color.black }, wordWrap = true });
                        GUILayout.Space(5);
                    }
                }

                GUILayout.EndScrollView();
                GUILayout.EndVertical();

                GUILayout.FlexibleSpace();

                GUI.DrawTexture(GUILayoutUtility.GetRect(10, 1), _texBlack);

                GUILayout.BeginHorizontal(GUILayout.Height(50));
                _msnChatInput = GUILayout.TextArea(_msnChatInput, GUILayout.Height(50));
                GUILayout.BeginVertical(GUILayout.Width(60));
                if (GUILayout.Button("Send", GUILayout.Height(25)))
                {
                    if (!string.IsNullOrEmpty(_msnChatInput))
                    {
                        _currentChatContact.History.Add(new ChatMessage { Sender = "You", Content = _msnChatInput });

                        string reply = _chatEngine.GetCurrentResponse(_currentChatContact.Name, _msnChatInput, this);
                        if (!string.IsNullOrEmpty(reply))
                        {
                            _currentChatContact.History.Add(new ChatMessage
                                { Sender = _currentChatContact.Name, Content = reply });
                        }

                        _msnChatInput = "";
                        _msnScrollPos.y = 10000;
                    }
                }

                if (GUILayout.Button("Nudge", GUILayout.Height(20)))
                {
                    _currentChatContact.History.Add(new ChatMessage
                        { Sender = "System", Content = "You have just sent a Nudge!" });
                    _audioSource.PlayOneShot(_sfxTDrop);
                }

                GUILayout.EndVertical();
                GUILayout.EndHorizontal();
            }
        }
    }
}

