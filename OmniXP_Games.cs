using UnityEngine; using System.Collections.Generic;

namespace Empress.XP
{
    public partial class EmpressXPPlugin
    {
        private int[,] _mineGrid;
        private bool[,] _mineRevealed;
        private bool[,] _mineFlagged;
        private bool _mineGameOver;
        private bool _mineWin;
        private int _mineRows = 9;
        private int _mineCols = 9;
        private int _totalMines = 10;
        private Texture2D _texMineFlag;
        private Texture2D _texMineBomb;

        void InitMinesweeper()
        {
            _mineGrid = new int[_mineRows, _mineCols];
            _mineRevealed = new bool[_mineRows, _mineCols];
            _mineFlagged = new bool[_mineRows, _mineCols];
            _mineGameOver = false;
            _mineWin = false;

            _texMineFlag = MakeIcon(Color.red);
            _texMineBomb = MakeIcon(Color.black);

            int placed = 0;
            while (placed < _totalMines)
            {
                int r = UnityEngine.Random.Range(0, _mineRows);
                int c = UnityEngine.Random.Range(0, _mineCols);
                if (_mineGrid[r, c] != 9)
                {
                    _mineGrid[r, c] = 9;
                    placed++;
                }
            }

            for (int r = 0; r < _mineRows; r++)
            {
                for (int c = 0; c < _mineCols; c++)
                {
                    if (_mineGrid[r, c] == 9) continue;
                    int count = 0;
                    for (int i = -1; i <= 1; i++)
                    for (int j = -1; j <= 1; j++)
                    {
                        if (r + i >= 0 && r + i < _mineRows && c + j >= 0 && c + j < _mineCols)
                        {
                            if (_mineGrid[r + i, c + j] == 9) count++;
                        }
                    }

                    _mineGrid[r, c] = count;
                }
            }
        }

        void RevealMine(int r, int c)
        {
            if (r < 0 || r >= _mineRows || c < 0 || c >= _mineCols || _mineRevealed[r, c] || _mineFlagged[r, c]) return;

            _mineRevealed[r, c] = true;

            if (_mineGrid[r, c] == 9)
            {
                _mineGameOver = true;
            }
            else if (_mineGrid[r, c] == 0)
            {
                for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                    RevealMine(r + i, c + j);
            }

            CheckMineWin();
        }

        void CheckMineWin()
        {
            if (_mineGameOver) return;
            int covered = 0;
            for (int r = 0; r < _mineRows; r++)
            for (int c = 0; c < _mineCols; c++)
                if (!_mineRevealed[r, c])
                    covered++;

            if (covered == _totalMines) _mineWin = true;
        }

        void DrawMinesweeperContent()
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("New Game")) InitMinesweeper();
            GUILayout.Label(_mineGameOver ? "GAME OVER" : (_mineWin ? "WINNER!" : "Playing..."),
                new GUIStyle(GUI.skin.label) { normal = { textColor = Color.black }, fontStyle = FontStyle.Bold });
            GUILayout.EndHorizontal();

            GUILayout.Space(5);

            for (int r = 0; r < _mineRows; r++)
            {
                GUILayout.BeginHorizontal();
                for (int c = 0; c < _mineCols; c++)
                {
                    string txt = "";
                    if (_mineRevealed[r, c])
                    {
                        if (_mineGrid[r, c] == 9) txt = "X";
                        else if (_mineGrid[r, c] > 0) txt = _mineGrid[r, c].ToString();
                    }
                    else if (_mineFlagged[r, c])
                    {
                        txt = "F";
                    }

                    GUIStyle btnStyle = new GUIStyle(GUI.skin.button);
                    if (_mineRevealed[r, c])
                    {
                        btnStyle.normal.background = _texWhite;
                        if (_mineGrid[r, c] == 9) btnStyle.normal.textColor = Color.red;
                        else if (_mineGrid[r, c] == 1) btnStyle.normal.textColor = Color.blue;
                        else if (_mineGrid[r, c] == 2) btnStyle.normal.textColor = new Color(0, 0.5f, 0);
                        else btnStyle.normal.textColor = Color.black;
                    }
                    else
                    {
                        btnStyle.normal.textColor = Color.red;
                    }

                    if (GUILayout.Button(txt, btnStyle, GUILayout.Width(25), GUILayout.Height(25)))
                    {
                        if (!_mineGameOver && !_mineWin)
                        {
                            if (Event.current.button == 0) RevealMine(r, c);
                            else if (Event.current.button == 1) _mineFlagged[r, c] = !_mineFlagged[r, c];
                        }
                    }
                }

                GUILayout.EndHorizontal();
            }
        }

        private Texture2D _paintTexture;
        private Color _paintColor = Color.black;
        private float _paintBrushSize = 1f;
        private Vector2 _lastPaintPos;
        private bool _isPainting = false;

        void InitPaint()
        {
            if (_paintTexture == null)
            {
                _paintTexture = new Texture2D(400, 300);
                Color[] cols = new Color[400 * 300];
                for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
                _paintTexture.SetPixels(cols);
                _paintTexture.Apply();
            }
        }

        void DrawPaintContent()
        {
            GUILayout.BeginHorizontal();

            GUILayout.BeginVertical(GUILayout.Width(50));
            if (GUILayout.Button("Clr"))
            {
                Color[] cols = new Color[400 * 300];
                for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
                _paintTexture.SetPixels(cols);
                _paintTexture.Apply();
            }

            GUILayout.Space(5);

            GUI.backgroundColor = _paintColor == Color.black ? Color.gray : Color.white;
            if (GUILayout.Button("Blk")) _paintColor = Color.black;
            GUI.backgroundColor = _paintColor == Color.red ? Color.gray : Color.white;
            if (GUILayout.Button("Red")) _paintColor = Color.red;
            GUI.backgroundColor = _paintColor == Color.blue ? Color.gray : Color.white;
            if (GUILayout.Button("Blu")) _paintColor = Color.blue;
            GUI.backgroundColor = _paintColor == Color.green ? Color.gray : Color.white;
            if (GUILayout.Button("Grn")) _paintColor = Color.green;
            GUI.backgroundColor = _paintColor == Color.white ? Color.gray : Color.white;
            if (GUILayout.Button("Ers")) _paintColor = Color.white;
            GUI.backgroundColor = Color.white;

            GUILayout.Space(5);
            GUILayout.Label("Size");
            _paintBrushSize = GUILayout.HorizontalSlider(_paintBrushSize, 1f, 10f);

            GUILayout.EndVertical();

            Rect canvasRect = GUILayoutUtility.GetRect(400, 300);
            GUI.DrawTexture(canvasRect, _paintTexture);

            float scaleX = _paintTexture.width / canvasRect.width;
            float scaleY = _paintTexture.height / canvasRect.height;

            if (Event.current.type == EventType.MouseDown && canvasRect.Contains(Event.current.mousePosition))
            {
                _isPainting = true;
                Vector2 mouseRel = Event.current.mousePosition - canvasRect.position;
                _lastPaintPos = new Vector2(mouseRel.x * scaleX, mouseRel.y * scaleY);
                PaintAt(_lastPaintPos);
            }
            else if (Event.current.type == EventType.MouseDrag && _isPainting)
            {
                Vector2 mouseRel = Event.current.mousePosition - canvasRect.position;
                Vector2 currentPos = new Vector2(mouseRel.x * scaleX, mouseRel.y * scaleY);

                if (canvasRect.Contains(Event.current.mousePosition))
                {
                    PaintLine(_lastPaintPos, currentPos);
                    _lastPaintPos = currentPos;
                }
            }
            else if (Event.current.type == EventType.MouseUp)
            {
                _isPainting = false;
            }

            GUILayout.EndHorizontal();
        }

        void PaintAt(Vector2 pos)
        {
            int x = (int)pos.x;
            int y = _paintTexture.height - (int)pos.y;

            int r = (int)_paintBrushSize;
            for (int i = -r; i <= r; i++)
            {
                for (int j = -r; j <= r; j++)
                {
                    if (x + i >= 0 && x + i < _paintTexture.width && y + j >= 0 && y + j < _paintTexture.height)
                    {
                        _paintTexture.SetPixel(x + i, y + j, _paintColor);
                    }
                }
            }

            _paintTexture.Apply();
        }

        void PaintLine(Vector2 from, Vector2 to)
        {
            float dist = Vector2.Distance(from, to);
            for (float t = 0; t <= 1; t += 1f / dist)
            {
                PaintAt(Vector2.Lerp(from, to, t));
            }
        }

        private int _g1Target = 0;
        private string _g1Input = "";
        private string _g1Msg = "I'm thinking of a number 1-100.";

        void InitGame1()
        {
            _g1Target = UnityEngine.Random.Range(1, 101);
            _g1Msg = "I'm thinking of a number 1-100.";
            _g1Input = "";
        }

        void DrawGame1Content()
        {
            GUILayout.Label(_g1Msg,
                new GUIStyle(GUI.skin.label)
                    { fontSize = 14, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.black } });
            GUILayout.Space(20);

            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            _g1Input = GUILayout.TextField(_g1Input, 3, GUILayout.Width(50));
            if (GUILayout.Button("Guess", GUILayout.Width(60)))
            {
                int g;
                if (int.TryParse(_g1Input, out g))
                {
                    if (g < _g1Target) _g1Msg = "Higher!";
                    else if (g > _g1Target) _g1Msg = "Lower!";
                    else _g1Msg = "Correct! You win!";
                }

                _g1Input = "";
            }

            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();

            GUILayout.Space(20);
            if (GUILayout.Button("Reset")) InitGame1();
        }

        private string[] _g2Board = new string[9];
        private bool _g2XTurn = true;
        private string _g2Winner = "";

        void InitGame2()
        {
            for (int i = 0; i < 9; i++) _g2Board[i] = "";
            _g2XTurn = true;
            _g2Winner = "";
        }

        void DrawGame2Content()
        {
            if (!string.IsNullOrEmpty(_g2Winner))
            {
                GUILayout.Label("Winner: " + _g2Winner,
                    new GUIStyle(GUI.skin.label)
                        { fontSize = 20, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.red } });
                if (GUILayout.Button("Play Again")) InitGame2();
                return;
            }

            GUILayout.Label("Turn: " + (_g2XTurn ? "X" : "O"),
                new GUIStyle(GUI.skin.label)
                    { alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.black } });

            for (int r = 0; r < 3; r++)
            {
                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                for (int c = 0; c < 3; c++)
                {
                    int idx = r * 3 + c;
                    if (GUILayout.Button(_g2Board[idx], GUILayout.Width(50), GUILayout.Height(50)))
                    {
                        if (string.IsNullOrEmpty(_g2Board[idx]))
                        {
                            _g2Board[idx] = _g2XTurn ? "X" : "O";
                            CheckG2Win();
                            _g2XTurn = !_g2XTurn;
                        }
                    }
                }

                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();
            }
        }

        void CheckG2Win()
        {
            int[][] wins = new int[][]
            {
                new int[] { 0, 1, 2 }, new int[] { 3, 4, 5 }, new int[] { 6, 7, 8 },
                new int[] { 0, 3, 6 }, new int[] { 1, 4, 7 }, new int[] { 2, 5, 8 },
                new int[] { 0, 4, 8 }, new int[] { 2, 4, 6 }
            };

            foreach (var w in wins)
            {
                if (!string.IsNullOrEmpty(_g2Board[w[0]]) &&
                    _g2Board[w[0]] == _g2Board[w[1]] &&
                    _g2Board[w[1]] == _g2Board[w[2]])
                {
                    _g2Winner = _g2Board[w[0]];
                    return;
                }
            }

            bool full = true;
            foreach (string s in _g2Board)
                if (string.IsNullOrEmpty(s))
                    full = false;
            if (full && string.IsNullOrEmpty(_g2Winner)) _g2Winner = "Draw";
        }
    }
}

