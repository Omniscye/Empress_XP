using UnityEngine;
using System.Collections.Generic;

namespace Empress.XP
{
    public partial class EmpressXPPlugin
    {
        private int[,] _tGrid = new int[10, 20];
        private bool _tPlaying = false;
        private bool _tGameOver = false;
        private int _tScore = 0;
        private float _tTimer = 0f;
        private float _tStep = 0.5f;
        
        private int _tPX, _tPY, _tPT, _tPR;
        private Color[] _tColors = new Color[] { Color.clear, Color.cyan, Color.yellow, new Color(0.5f, 0, 0.5f), Color.green, Color.red, Color.blue, new Color(1f, 0.5f, 0f) };
        
        private readonly int[][][,] _tShapes = new int[][][,]
        {
            null,
            new int[][,] { new int[,] {{0,0,0,0}, {1,1,1,1}, {0,0,0,0}, {0,0,0,0}}, new int[,] {{0,0,1,0}, {0,0,1,0}, {0,0,1,0}, {0,0,1,0}} },
            new int[][,] { new int[,] {{1,1}, {1,1}} },
            new int[][,] { new int[,] {{0,1,0}, {1,1,1}, {0,0,0}}, new int[,] {{0,1,0}, {0,1,1}, {0,1,0}}, new int[,] {{0,0,0}, {1,1,1}, {0,1,0}}, new int[,] {{0,1,0}, {1,1,0}, {0,1,0}} },
            new int[][,] { new int[,] {{0,1,1}, {1,1,0}, {0,0,0}}, new int[,] {{0,1,0}, {0,1,1}, {0,0,1}} },
            new int[][,] { new int[,] {{1,1,0}, {0,1,1}, {0,0,0}}, new int[,] {{0,0,1}, {0,1,1}, {0,1,0}} },
            new int[][,] { new int[,] {{1,0,0}, {1,1,1}, {0,0,0}}, new int[,] {{0,1,1}, {0,1,0}, {0,1,0}}, new int[,] {{0,0,0}, {1,1,1}, {0,0,1}}, new int[,] {{0,1,0}, {0,1,0}, {1,1,0}} },
            new int[][,] { new int[,] {{0,0,1}, {1,1,1}, {0,0,0}}, new int[,] {{0,1,0}, {0,1,0}, {0,1,1}}, new int[,] {{0,0,0}, {1,1,1}, {1,0,0}}, new int[,] {{1,1,0}, {0,1,0}, {0,1,0}} }
        };

        void InitTetris()
        {
            _tGrid = new int[10, 20];
            _tScore = 0;
            _tGameOver = false;
            _tPlaying = true;
            _tStep = 0.5f;
            SpawnPiece();
        }

        void SpawnPiece()
        {
            _tPT = UnityEngine.Random.Range(1, 8);
            _tPR = 0;
            _tPX = 3;
            _tPY = 0;
            if (!IsValid(_tPX, _tPY, _tPR)) 
            { 
                _tGameOver = true; 
                _audioSource.PlayOneShot(_sfxTOver);
            }
        }

        void UpdateTetrisLogic()
        {
            _tTimer += Time.unscaledDeltaTime;
            if (_tTimer >= _tStep)
            {
                _tTimer = 0;
                if (IsValid(_tPX, _tPY + 1, _tPR)) { _tPY++; }
                else 
                { 
                    LockPiece(); 
                    _audioSource.PlayOneShot(_sfxTDrop);
                }
            }
        }

        void LockPiece()
        {
            int[,] s = _tShapes[_tPT][_tPR % _tShapes[_tPT].Length];
            int d = s.GetLength(0);
            for (int y = 0; y < d; y++)
            {
                for (int x = 0; x < d; x++)
                {
                    if (s[y, x] != 0) _tGrid[_tPX + x, _tPY + y] = _tPT;
                }
            }
            CheckLines();
            SpawnPiece();
        }

        void CheckLines()
        {
            bool lineCleared = false;
            for (int y = 19; y >= 0; y--)
            {
                bool full = true;
                for (int x = 0; x < 10; x++) if (_tGrid[x, y] == 0) full = false;
                if (full)
                {
                    for (int k = y; k > 0; k--)
                    {
                        for (int x = 0; x < 10; x++) _tGrid[x, k] = _tGrid[x, k - 1];
                    }
                    for (int x = 0; x < 10; x++) _tGrid[x, 0] = 0;
                    _tScore += 100;
                    _currentSouls += 10;
                    _tStep = Mathf.Max(0.1f, _tStep - 0.01f);
                    y++;
                    lineCleared = true;
                }
            }
            if (lineCleared) _audioSource.PlayOneShot(_sfxTLine);
        }

        bool IsValid(int px, int py, int pr)
        {
            int[,] s = _tShapes[_tPT][pr % _tShapes[_tPT].Length];
            int d = s.GetLength(0);
            for (int y = 0; y < d; y++)
            {
                for (int x = 0; x < d; x++)
                {
                    if (s[y, x] != 0)
                    {
                        if (px + x < 0 || px + x >= 10 || py + y >= 20 || (py + y >= 0 && _tGrid[px + x, py + y] != 0)) return false;
                    }
                }
            }
            return true;
        }

        void DrawTetrisContent()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("Score: " + _tScore, new GUIStyle(GUI.skin.label) { normal = { textColor = Color.black }, fontSize = 18, fontStyle = FontStyle.Bold });
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("New Game")) InitTetris();
            GUILayout.EndHorizontal();

            if (_tGameOver)
            {
                GUILayout.FlexibleSpace();
                GUILayout.Label("GAME OVER", new GUIStyle(GUI.skin.label) { normal = { textColor = Color.red }, fontSize = 30, alignment = TextAnchor.MiddleCenter });
                GUILayout.FlexibleSpace();
                return;
            }

            Event e = Event.current;
            if (e.type == EventType.KeyDown && _tPlaying)
            {
                if (e.keyCode == KeyCode.LeftArrow && IsValid(_tPX - 1, _tPY, _tPR)) 
                { 
                    _tPX--; 
                    _audioSource.PlayOneShot(_sfxTMove);
                }
                else if (e.keyCode == KeyCode.RightArrow && IsValid(_tPX + 1, _tPY, _tPR)) 
                { 
                    _tPX++; 
                    _audioSource.PlayOneShot(_sfxTMove);
                }
                else if (e.keyCode == KeyCode.DownArrow && IsValid(_tPX, _tPY + 1, _tPR)) 
                { 
                    _tPY++; 
                    _audioSource.PlayOneShot(_sfxTMove);
                }
                else if (e.keyCode == KeyCode.UpArrow && IsValid(_tPX, _tPY, _tPR + 1)) 
                { 
                    _tPR++; 
                    _audioSource.PlayOneShot(_sfxTRotate);
                }
            }

            Rect r = GUILayoutUtility.GetRect(300, 600);
            float cs = 25;
            float offX = (r.width - (10 * cs)) / 2;
            
            GUI.DrawTexture(new Rect(r.x + offX - 2, r.y - 2, 10 * cs + 4, 20 * cs + 4), _texBlack);
            GUI.DrawTexture(new Rect(r.x + offX, r.y, 10 * cs, 20 * cs), _texWhite);

            for (int y = 0; y < 20; y++)
            {
                for (int x = 0; x < 10; x++)
                {
                    if (_tGrid[x, y] != 0)
                    {
                        Color c = _tColors[_tGrid[x, y]];
                        GUI.DrawTexture(new Rect(r.x + offX + x * cs + 1, r.y + y * cs + 1, cs - 2, cs - 2), Texture2D.whiteTexture);
                        GUI.color = c;
                        GUI.DrawTexture(new Rect(r.x + offX + x * cs + 2, r.y + y * cs + 2, cs - 4, cs - 4), Texture2D.whiteTexture);
                        GUI.color = Color.white;
                    }
                }
            }

            if (!_tGameOver && _tPlaying)
            {
                int[,] s = _tShapes[_tPT][_tPR % _tShapes[_tPT].Length];
                int d = s.GetLength(0);
                for (int y = 0; y < d; y++)
                {
                    for (int x = 0; x < d; x++)
                    {
                        if (s[y, x] != 0 && _tPY + y >= 0)
                        {
                            GUI.DrawTexture(new Rect(r.x + offX + (_tPX + x) * cs + 1, r.y + (_tPY + y) * cs + 1, cs - 2, cs - 2), Texture2D.whiteTexture);
                            GUI.color = _tColors[_tPT];
                            GUI.DrawTexture(new Rect(r.x + offX + (_tPX + x) * cs + 2, r.y + (_tPY + y) * cs + 2, cs - 4, cs - 4), Texture2D.whiteTexture);
                            GUI.color = Color.white;
                        }
                    }
                }
            }
        }
    }
}

