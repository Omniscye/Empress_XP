using UnityEngine;

namespace Empress.XP
{
    public partial class EmpressXPPlugin
    {
        private bool _flappyGameActive = false;
        private bool _flappyWaitingForSpace = false;
        private float _flappyY = 300f;
        private float _flappyVel = 0f;
        private float _pipeX = Screen.width;
        private float _pipeGapY = 200f;
        private bool _flappyDead = false;

        void DrawFlappyContent()
        {
            if (!_flappyGameActive && !_flappyWaitingForSpace)
            {
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Start Game", GUILayout.Height(50)))
                {
                    _flappyWaitingForSpace = true;
                    _flappyY = 300;
                    _flappyVel = 0;
                    _pipeX = 400;
                    _flappyDead = false;
                }
                GUILayout.FlexibleSpace();
                return;
            }

            Rect area = GUILayoutUtility.GetRect(380, 550);
            GUI.BeginGroup(area);

            GUI.DrawTexture(new Rect(0, 0, 400, 600), _texXPBlue);

            GUI.DrawTexture(new Rect(80, _flappyY, 30, 30), _texIconFlappy);

            GUI.DrawTexture(new Rect(_pipeX, 0, 60, _pipeGapY - 80), _texXPGreen);
            GUI.DrawTexture(new Rect(_pipeX, _pipeGapY + 80, 60, 600 - _pipeGapY - 80), _texXPGreen);

            if (_flappyWaitingForSpace)
            {
                GUI.Label(new Rect(50, 200, 300, 50), "PRESS SPACE TO START", new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, normal = { textColor = Color.yellow }, alignment = TextAnchor.MiddleCenter });
            }

            if (_flappyDead)
            {
                GUI.Label(new Rect(100, 250, 200, 50), "Game Over", new GUIStyle(GUI.skin.label) { fontSize = 30, normal = { textColor = Color.red } });
                if (GUI.Button(new Rect(120, 300, 140, 40), "Retry"))
                {
                    _flappyGameActive = false;
                    _flappyWaitingForSpace = false;
                }
            }

            GUI.EndGroup();

            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Space)
            {
                if (_flappyWaitingForSpace)
                {
                    _flappyWaitingForSpace = false;
                    _flappyGameActive = true;
                    _flappyVel = -8f; 
                }
                else if (_flappyGameActive && !_flappyDead)
                {
                    _flappyVel = -8f;
                }
            }
        }
    }
}

