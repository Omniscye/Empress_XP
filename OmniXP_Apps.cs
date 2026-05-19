using UnityEngine; using System.Collections;

namespace Empress.XP
{
    public partial class EmpressXPPlugin
    {
        void DrawBrowserContent()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("Address:", GUILayout.Width(60));
            _browserInput = GUILayout.TextField(_browserUrl);
            if (GUILayout.Button("Go", GUILayout.Width(50)))
            {
                _browserUrl = _browserInput;
                StartCoroutine(LoadWebPage(_browserUrl));
            }

            GUILayout.EndHorizontal();

            if (_browserTex != null)
                GUI.DrawTexture(GUILayoutUtility.GetRect(780, 500), _browserTex, ScaleMode.ScaleToFit);
            else GUILayout.Label("Loading or unsupported (Unity WWW)...");
        }

        IEnumerator LoadWebPage(string url)
        {
            url = NormalizeBrowserUrl(url);
            WWW request;
            try
            {
                request = new WWW(url);
            }
            catch
            {
                yield break;
            }

            _browserWWW = request;
            yield return _browserWWW;
            if (_browserWWW.isDone && string.IsNullOrEmpty(_browserWWW.error) && _browserWWW.texture != null)
                _browserTex = _browserWWW.texture;
        }

        string NormalizeBrowserUrl(string url)
        {
            url = (url ?? "").Trim();
            int markdownStart = url.IndexOf("](", System.StringComparison.Ordinal);
            if (url.StartsWith("[", System.StringComparison.Ordinal) && markdownStart > 0 && url.EndsWith(")", System.StringComparison.Ordinal))
            {
                url = url.Substring(markdownStart + 2, url.Length - markdownStart - 3).Trim();
            }

            if (string.IsNullOrWhiteSpace(url))
            {
                return "https://www.google.com";
            }

            if (!url.StartsWith("http://", System.StringComparison.OrdinalIgnoreCase) && !url.StartsWith("https://", System.StringComparison.OrdinalIgnoreCase))
            {
                url = "https://" + url;
            }

            if (!System.Uri.TryCreate(url, System.UriKind.Absolute, out System.Uri uri))
            {
                return "https://www.google.com";
            }

            if (!string.Equals(uri.Scheme, System.Uri.UriSchemeHttp, System.StringComparison.OrdinalIgnoreCase) && !string.Equals(uri.Scheme, System.Uri.UriSchemeHttps, System.StringComparison.OrdinalIgnoreCase))
            {
                return "https://www.google.com";
            }

            return uri.AbsoluteUri;
        }

        void DrawPhotosContent()
        {
            if (_openedPhoto != null)
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Back to Folder", GUILayout.Width(100))) _openedPhoto = null;
                GUILayout.FlexibleSpace();
                GUILayout.Label(_openedPhoto.Name,
                    new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, normal = { textColor = Color.black } });
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();

                Rect r = GUILayoutUtility.GetRect(500, 400);
                if (_openedPhoto.Texture != null)
                {
                    float aspect = (float)_openedPhoto.Texture.width / _openedPhoto.Texture.height;
                    float h = r.width / aspect;
                    if (h > r.height) h = r.height;
                    float w = h * aspect;
                    GUI.DrawTexture(new Rect(r.x + (r.width - w) / 2, r.y + (r.height - h) / 2, w, h),
                        _openedPhoto.Texture);
                }
            }
            else
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label("File Edit View Favorites Tools Help",
                    new GUIStyle(GUI.skin.label) { normal = { textColor = Color.black } });
                GUILayout.EndHorizontal();
                GUILayout.Box("", GUILayout.Height(2), GUILayout.ExpandWidth(true));

                _photoScroll = GUILayout.BeginScrollView(_photoScroll);
                int cols = 4;
                int rows = Mathf.CeilToInt((float)_photoFiles.Count / cols);

                for (int r = 0; r < rows; r++)
                {
                    GUILayout.BeginHorizontal();
                    for (int c = 0; c < cols; c++)
                    {
                        int i = r * cols + c;
                        if (i < _photoFiles.Count)
                        {
                            PhotoFile p = _photoFiles[i];
                            GUILayout.BeginVertical(GUILayout.Width(100), GUILayout.Height(100));
                            if (GUILayout.Button("", GUIStyle.none, GUILayout.Width(80), GUILayout.Height(70)))
                            {
                                if (Time.unscaledTime - _lastClickTime < 0.5f) _openedPhoto = p;
                                _lastClickTime = Time.unscaledTime;
                            }

                            Rect rect = GUILayoutUtility.GetLastRect();

                            if (p.Texture != null)
                                GUI.DrawTexture(rect, p.Texture, ScaleMode.ScaleToFit);

                            GUILayout.Label(p.Name, _styleFolderIcon ?? GUI.skin.label);
                            GUILayout.EndVertical();
                        }
                    }

                    GUILayout.EndHorizontal();
                }

                GUILayout.EndScrollView();
            }
        }

        void DrawRepoContent()
        {
        }

        void CloseRepo()
        {
        }

        void DrawClickerContent()
        {
            GUILayout.Label($"Souls: {_currentSouls:F0}",
                new GUIStyle(GUI.skin.label) { fontSize = 18, normal = { textColor = Color.black } });
            GUILayout.Space(10);
            if (GUILayout.Button("Harvest Soul", GUILayout.Height(50)))
            {
                _currentSouls += _clickPower;
                _soulCount.Value = _currentSouls;
            }

            GUILayout.Space(10);
            if (GUILayout.Button($"Install Adware (Upgrade) Cost: {10 * _clickPower:F0}"))
            {
                if (_currentSouls >= 10 * _clickPower)
                {
                    _currentSouls -= 10 * _clickPower;
                    _clickPower *= 2;
                }
            }
        }

        void DrawTerminalContent()
        {
            GUI.backgroundColor = Color.black;
            GUILayout.TextArea(_termLog, new GUIStyle(GUI.skin.textArea) { normal = { textColor = Color.white } },
                GUILayout.ExpandHeight(true));
            GUI.backgroundColor = Color.white;
            GUILayout.BeginHorizontal();
            GUILayout.Label("C:\\Users\\" + _usernameConfig.Value + ">", GUILayout.Width(120));
            _termInput = GUILayout.TextField(_termInput);
            if (Event.current.isKey && Event.current.keyCode == KeyCode.Return && _termInput.Length > 0)
            {
                string cmd = _termInput.ToUpper().Trim();
                _termLog += "\nC:\\Users\\" + _usernameConfig.Value + "> " + _termInput;
                if (cmd == "HELP") _termLog += "\nCOMMANDS: HELP, CLS, SOULS, EXIT, REPO";
                else if (cmd == "CLS") _termLog = "";
                else if (cmd == "SOULS") _termLog += $"\nTotal Souls: {_currentSouls}";
                else if (cmd == "EXIT") _showTerminal = false;
                else if (cmd == "REPO") LaunchGame();
                else _termLog += $"\n'{cmd}' is not recognized.";
                _termInput = "";
                Event.current.Use();
            }

            GUILayout.EndHorizontal();
        }

        void DrawMediaPlayerContent()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("File View Play Tools Help",
                new GUIStyle(GUI.skin.label) { normal = { textColor = Color.black } });
            GUILayout.EndHorizontal();
            GUILayout.Box("", GUILayout.Height(2), GUILayout.ExpandWidth(true));

            Rect videoRect = GUILayoutUtility.GetRect(640, 400);
            GUI.DrawTexture(videoRect, _texBlack);

            if (_videoTexture != null)
            {
                GUI.DrawTexture(videoRect, _videoTexture, ScaleMode.ScaleToFit);

                if (!string.IsNullOrEmpty(_videoError))
                {
                    GUI.Label(new Rect(videoRect.x + 20, videoRect.y + 100, 600, 100), $"MEDIA ERROR:\n{_videoError}",
                        new GUIStyle(GUI.skin.label)
                            { alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.red }, fontSize = 16 });
                }
                else if (!_videoIsReady)
                {
                    GUI.Label(new Rect(videoRect.center.x - 50, videoRect.center.y - 10, 100, 20), "Buffering...",
                        new GUIStyle(GUI.skin.label)
                            { alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } });
                }
            }

            GUILayout.Space(5);
            GUILayout.Box("", GUILayout.Height(2), GUILayout.ExpandWidth(true));
            GUILayout.Space(5);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("||", GUILayout.Width(40))) _videoPlayer.Pause();
            if (GUILayout.Button(">", GUILayout.Width(40)))
            {
                if (_videoIsReady) _videoPlayer.Play();
            }

            if (GUILayout.Button("[]", GUILayout.Width(40))) _videoPlayer.Stop();

            GUILayout.FlexibleSpace();
            GUILayout.Label("Now Playing: LinkinPark",
                new GUIStyle(GUI.skin.label) { normal = { textColor = Color.black } });
            GUILayout.EndHorizontal();
        }

        void LaunchGame()
        {
            Config.Save();
            _currentState = OSState.RunningGame;
            Time.timeScale = 1f;
        }
    }
}

