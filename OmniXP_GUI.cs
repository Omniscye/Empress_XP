using UnityEngine; using System;

namespace Empress.XP
{
    public partial class EmpressXPPlugin
    {
        Rect DrawDraggableXPWindow(Rect rect, string title, string key, Action content, Action close)
        {
            Rect titleRect = new Rect(rect.x + 3, rect.y + 3, rect.width - 6, 25);

            if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
            {
                BringToFront(key);
            }

            if (Event.current.type == EventType.MouseDown && titleRect.Contains(Event.current.mousePosition))
            {
                _draggedWindowKey = key;
                _windowPosOffset = Event.current.mousePosition - rect.position;
            }
            
            if (_draggedWindowKey == key && Event.current.type == EventType.MouseDrag)
            {
                rect.position = Event.current.mousePosition - _windowPosOffset;
            }

            if (Event.current.type == EventType.MouseUp) _draggedWindowKey = null;

            GUI.color = new Color(0, 0, 0, 0.3f);
            GUI.DrawTexture(new Rect(rect.x + 4, rect.y + 4, rect.width, rect.height), _texWhite);
            GUI.color = Color.white;

            GUI.DrawTexture(rect, _texXPCream);

            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, 3), _texXPBlue);
            GUI.DrawTexture(new Rect(rect.x, rect.y + rect.height - 3, rect.width, 3), _texXPBlue);
            GUI.DrawTexture(new Rect(rect.x, rect.y, 3, rect.height), _texXPBlue);
            GUI.DrawTexture(new Rect(rect.x + rect.width - 3, rect.y, 3, rect.height), _texXPBlue);

            GUI.DrawTexture(titleRect, _texXPBlueGrad);
            GUI.Label(new Rect(rect.x + 10, rect.y + 4, rect.width, 25), title, _styleWindowHeader);

            Rect closeRect = new Rect(rect.x + rect.width - 25, rect.y + 5, 20, 20);
            GUI.DrawTexture(closeRect, _texXPRed);
            GUI.Label(closeRect, "X",
                new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white },
                    fontStyle = FontStyle.Bold
                });
            if (GUI.Button(closeRect, "", GUIStyle.none)) close?.Invoke();

            GUILayout.BeginArea(new Rect(rect.x + 10, rect.y + 35, rect.width - 20, rect.height - 45));
            content();
            GUILayout.EndArea();

            return rect;
        }

        void DrawXPWindow(Rect rect, string title, Action content)
        {
            DrawDraggableXPWindow(rect, title, "", content, null);
        }

        void DrawDesktopIcons()
        {
            float x = 20;
            float y = 20;
            float gap = 90;
            int col = 0;
            float startY = 20;

            if (_repoInstalledConfig.Value)
            {
                DrawIcon(new Rect(x + (col * 80), y, 64, 80), "R.E.P.O.", _texIconRepo, () => LaunchGame());
            }
            else
            {
                DrawIcon(new Rect(x + (col * 80), y, 64, 80), "Setup.exe", _texIconFitGirl ?? _texIconGeneric,
                    () => OpenWindow("Installer"));
            }

            y += gap;
            DrawIcon(new Rect(x + (col * 80), y, 64, 80), "My Souls", _texIconSouls ?? _texIconGeneric,
                () => OpenWindow("SoulHarvester"));
            y += gap;
            DrawIcon(new Rect(x + (col * 80), y, 64, 80), "CMD", _texIconCMD ?? _texIconGeneric,
                () => OpenWindow("CMD"));
            y += gap;
            DrawIcon(new Rect(x + (col * 80), y, 64, 80), "Solitaire", _texIconSolitaire,
                () => OpenWindow("Solitaire"));
            y += gap;
            DrawIcon(new Rect(x + (col * 80), y, 64, 80), "Empress Explorer", _texIconBrowser, () => OpenWindow("Browser"));
            y += gap;
            DrawIcon(new Rect(x + (col * 80), y, 64, 80), "Flappy Bird", _texIconFlappy, () => OpenWindow("Flappy"));
            y += gap;
            DrawIcon(new Rect(x + (col * 80), y, 64, 80), "My Photos", _texIconFolder ?? _texIconPhotos,
                () => OpenWindow("Photos"));
            y += gap;

            y = startY;
            col++;
            DrawIcon(new Rect(x + (col * 80), y, 64, 80), "Oetris", _texIconTetris, () => OpenWindow("Tetris"));
            y += gap;
            DrawIcon(new Rect(x + (col * 80), y, 64, 80), "Norton AV", _texIconNorton ?? _texIconGeneric,
                () => OpenWindow("Norton"));
            y += gap;
            DrawIcon(new Rect(x + (col * 80), y, 64, 80), "Limewire", _texIconLimewire ?? _texIconGeneric,
                () => OpenWindow("Limewire"));
            y += gap;
            DrawIcon(new Rect(x + (col * 80), y, 64, 80), "Minesweeper", _texIconMine ?? _texIconGeneric,
                () => OpenWindow("Minesweeper"));
            y += gap;
            DrawIcon(new Rect(x + (col * 80), y, 64, 80), "Paint", _texIconPaint ?? _texIconGeneric,
                () => OpenWindow("Paint"));
            y += gap;
            DrawIcon(new Rect(x + (col * 80), y, 64, 80), "MSN", _texIconMSN ?? _texIconGeneric,
                () => OpenWindow("MSN"));
            y += gap;

            if (_hasDownloadedLinkinPark)
            {
                DrawIcon(new Rect(x + (col * 80), y, 64, 80), "LinkinPark.exe", _texIconLinkinPark ?? _texIconGeneric,
                    () =>
                    {
                        OpenWindow("Media");
                        if (!_videoPlayer.isPlaying) _videoPlayer.Play();
                    });
                y += gap;
            }

            if (_hasDownloadedBBD)
            {
                DrawIcon(new Rect(x + (col * 80), y, 64, 80), "BBD.exe", _texIconBBD ?? _texIconGeneric,
                    () => OpenWindow("Bocon"));
                y += gap;
            }

            if (_hasDownloadedSkript)
            {
                DrawIcon(new Rect(x + (col * 80), y, 64, 80), "SAIA.exe", _texIconSkript ?? _texIconGeneric, () =>
                {
                    OpenWindow("Skript");
                    InitSkript();
                });
                y += gap;
            }

            y = startY;
            col++;

            if (_hasGame1)
            {
                DrawIcon(new Rect(x + (col * 80), y, 64, 80), "NumberGuess", _texIconGame1 ?? _texIconGeneric,
                    () => OpenWindow("Game1"));
                y += gap;
            }

            if (_hasGame2)
            {
                DrawIcon(new Rect(x + (col * 80), y, 64, 80), "TicTacToe", _texIconGame2 ?? _texIconGeneric,
                    () => OpenWindow("Game2"));
                y += gap;
            }

            DrawIcon(new Rect(Screen.width - 80, Screen.height - 120, 64, 80), "Recycle Bin", _texIconTrash,
                () => _currentState = OSState.RSOD);
        }

        void DrawIcon(Rect r, string label, Texture2D icon, Action onDblClick)
        {
            if (GUI.Button(r, "", GUIStyle.none))
            {
                if (Time.unscaledTime - _lastClickTime < 0.5f) onDblClick();
                _lastClickTime = Time.unscaledTime;
            }

            if (icon != null) GUI.DrawTexture(new Rect(r.x + 8, r.y + 4, 48, 48), icon);
            GUI.Label(new Rect(r.x, r.y + 56, 64, 40), label, _styleDesktopIcon);
        }

        void DrawTaskBar()
        {
            GUI.DrawTexture(new Rect(0, Screen.height - 30, Screen.width, 30), _texXPBlue);

            Rect startRect = new Rect(0, Screen.height - 30, 100, 30);
            GUI.DrawTexture(startRect, _texXPGreen);
            GUI.Label(new Rect(10, Screen.height - 30, 100, 30), "Start",
                new GUIStyle(GUI.skin.label)
                {
                    fontStyle = FontStyle.BoldAndItalic, fontSize = 18, normal = { textColor = Color.white },
                    alignment = TextAnchor.MiddleCenter
                });

            if (GUI.Button(startRect, "", GUIStyle.none)) _startMenuOpen = !_startMenuOpen;

            Rect clockRect = new Rect(Screen.width - 80, Screen.height - 30, 80, 30);
            GUI.Label(clockRect, DateTime.Now.ToString("HH:mm"),
                new GUIStyle(GUI.skin.label)
                    { normal = { textColor = Color.white }, alignment = TextAnchor.MiddleCenter, fontSize = 14 });

            if (_startMenuOpen)
            {
                Rect menu = new Rect(0, Screen.height - 330, 200, 300);
                GUI.DrawTexture(menu, _texWhite);
                GUI.DrawTexture(new Rect(2, Screen.height - 328, 196, 40), _texXPBlue);
                GUI.Label(new Rect(10, Screen.height - 325, 180, 30), _usernameConfig.Value,
                    new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, normal = { textColor = Color.white } });

                if (GUI.Button(new Rect(10, Screen.height - 280, 180, 30), "Run Game")) LaunchGame();
                if (GUI.Button(new Rect(10, Screen.height - 240, 180, 30), "Solitaire")) OpenWindow("Solitaire");
                if (GUI.Button(new Rect(10, Screen.height - 200, 180, 30), "Log Off")) Application.Quit();
            }
        }

        void DrawCenteredText(float x, float y, string text, int size, Color col, bool bold)
        {
            GUIStyle s = new GUIStyle(GUI.skin.label)
                { fontSize = size, normal = { textColor = col }, fontStyle = bold ? FontStyle.Bold : FontStyle.Normal };
            Vector2 sz = s.CalcSize(new GUIContent(text));
            GUI.Label(new Rect(x - sz.x / 2, y - sz.y / 2, sz.x, sz.y), text, s);
        }

        void SetupStyles()
        {
            _styleDesktopIcon = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.UpperCenter, fontSize = 12, normal = { textColor = Color.white },
                fontStyle = FontStyle.Bold
            };
            _styleWindowHeader = new GUIStyle(GUI.skin.label)
                { fontStyle = FontStyle.Bold, normal = { textColor = Color.white }, fontSize = 14 };
            _styleCard = new GUIStyle(GUI.skin.box)
                { normal = { background = _texWhite }, border = new RectOffset(4, 4, 4, 4) };
            _styleTaskbarClock = new GUIStyle(GUI.skin.label)
                { normal = { textColor = Color.white }, fontSize = 14, alignment = TextAnchor.MiddleCenter };
            _styleFolderIcon = new GUIStyle(GUI.skin.label)
                { alignment = TextAnchor.UpperCenter, fontSize = 11, normal = { textColor = Color.black } };
        }
    }
}

