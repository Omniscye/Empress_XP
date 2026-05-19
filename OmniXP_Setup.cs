using UnityEngine;

namespace Empress.XP
{
    public partial class EmpressXPPlugin
    {
        void DrawBSOD()
        {
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), _texBSOD);
            string text = "A problem has been detected and Windows has been shut down to prevent damage\nto your computer.\n\nERROR_SOUL_CORRUPTION\n\nIf this is the first time you've seen this Stop error screen,\nrestart your computer (Press Alt+F4).\n\nTechnical Information:\n\n*** STOP: 0x00000666 (0xC0000005, 0xDEADBEEF, 0x00000000)\n\nbeginning dump of physical memory";
            GUI.Label(new Rect(60, 60, Screen.width - 120, Screen.height - 120), text, new GUIStyle(GUI.skin.label) { fontSize = 18, normal = { textColor = Color.white }, fontStyle = FontStyle.Bold });
        }

        void DrawRSOD()
        {
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), _texRSOD);
            string text = "A CRITICAL FAULT has been detected.\n\nERROR_RECYCLE_OVERFLOW\n\nDELETION IS PERMANENT.\n\nTechnical Information:\n\n*** STOP: 0x00000999 (0xBADDA7A, 0xDEADCODE, 0x00000000)\n\nSYSTEM HALTED";
            GUI.Label(new Rect(60, 60, Screen.width - 120, Screen.height - 120), text, new GUIStyle(GUI.skin.label) { fontSize = 18, normal = { textColor = Color.white }, fontStyle = FontStyle.Bold });
        }

        void DrawSetupContent()
        {
            if (_currentState == OSState.Setup_Welcome)
            {
                GUILayout.Label("Welcome to Microsoft Windows XP", new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold, normal = { textColor = Color.black } });
                GUILayout.Label("\nThis version of Windows is... different.\nBy continuing, you verify that you are not faint of heart.");
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Next >", GUILayout.Height(30))) _currentState = OSState.Setup_TOS;
            }
            else if (_currentState == OSState.Setup_TOS)
            {
                GUILayout.Label("End User License Agreement", new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, normal = { textColor = Color.black } });
                _scrollPos = GUILayout.BeginScrollView(_scrollPos, GUI.skin.box, GUILayout.Height(200));
                GUILayout.Label("1. YOUR SOUL IS CURRENCY.\n2. NO REFUNDS.\n3. EMPRESS IS WATCHING.\n4. R.E.P.O. IS MANDATORY.");
                GUILayout.EndScrollView();
                GUILayout.FlexibleSpace();
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("I Decline")) _currentState = OSState.BSOD;
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("I Accept")) _currentState = OSState.Setup_Login;
                GUILayout.EndHorizontal();
            }
            else if (_currentState == OSState.Setup_Login)
            {
                GUILayout.Label("User Identification", new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, normal = { textColor = Color.black } });
                GUILayout.Space(20);
                GUILayout.BeginHorizontal();
                GUILayout.Label("Username:", GUILayout.Width(80));
                _inputUsername = GUILayout.TextField(_inputUsername);
                GUILayout.EndHorizontal();
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Finish Setup", GUILayout.Height(30)))
                {
                    _usernameConfig.Value = _inputUsername;
                    _isSetupComplete.Value = true;
                    Config.Save();
                    _currentState = OSState.Desktop;
                }
            }
        }
    }
}

