using UnityEngine; using System.Collections.Generic; using System.Linq;

namespace Empress.XP
{
    public partial class EmpressXPPlugin
    {
        private bool _installerMusicStarted = false;

        void UpdateInstaller()
        {
            if (!_showInstaller) return;

            if (!_installerMusicStarted && _installerMusicEnabled && _installerSong != null)
            {
                _installerMusicStarted = true;
                if (_audioSource.isPlaying) _audioSource.Stop();
                _audioSource.clip = _installerSong;
                _audioSource.spatialBlend = 0f;
                _audioSource.volume = 1.0f;
                _audioSource.loop = true;
                _audioSource.Play();
                Debug.Log("Empress XP: Started installer music");
            }

            _installTimer += Time.unscaledDeltaTime;

            if (_installTimer >= 120f)
            {
                _installTimer = 120f;
                _showInstaller = false;
                _installerMusicStarted = false;
                _repoInstalledConfig.Value = true;
                Config.Save();

                if (_audioSource.clip == _installerSong) _audioSource.Stop();
            }
        }

        void DrawInstallerContent()
        {
            GUILayout.BeginHorizontal();

            GUILayout.BeginVertical(GUILayout.Width(180));
            Rect imageRect = GUILayoutUtility.GetRect(180, 300, GUILayout.ExpandHeight(true));

            if (_texFitGirlFace != null)
            {
                GUI.DrawTexture(imageRect, _texFitGirlFace, ScaleMode.ScaleAndCrop);
            }
            else
            {
                GUI.Box(imageRect, "MISSING\nIMAGE",
                    new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter });
            }

            GUILayout.EndVertical();

            GUILayout.Space(15);

            GUILayout.BeginVertical();
            GUILayout.Space(10);

            GUILayout.Label("R.E.P.O. Ultimate Installer",
                new GUIStyle(GUI.skin.label)
                    { fontSize = 22, fontStyle = FontStyle.Bold, normal = { textColor = Color.black } });
            
            GUILayout.Space(20);

            GUILayout.Label("Welcome to the R.E.P.O. Ultimate Installer",
                new GUIStyle(GUI.skin.label)
                    { fontSize = 16, fontStyle = FontStyle.Bold, normal = { textColor = Color.black } });
            GUILayout.Space(5);
            GUILayout.Label(
                "This wizard will install R.E.P.O. Ultimate Edition on your computer.\n\nIt is recommended that you close all other applications before continuing.",
                new GUIStyle(GUI.skin.label) { fontSize = 12, normal = { textColor = Color.black }, wordWrap = true });

            GUILayout.FlexibleSpace();

            float progress = _installTimer / 120f;
            string currentFile = "Unpacking: data_" + Mathf.FloorToInt(_installTimer * 5) + ".bin";
            if (progress >= 1.0f) currentFile = "Finalizing...";

            GUILayout.Label(currentFile,
                new GUIStyle(GUI.skin.label) { fontSize = 11, normal = { textColor = Color.black } });

            Rect r = GUILayoutUtility.GetRect(GUILayoutUtility.GetLastRect().width, 25);

            GUI.color = Color.gray;
            GUI.DrawTexture(r, _texWhite);
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(r.x + 1, r.y + 1, r.width - 2, r.height - 2), _texWhite);

            if (progress > 0)
            {
                GUI.color = new Color(0.2f, 0.8f, 0.2f);
                GUI.DrawTexture(new Rect(r.x + 2, r.y + 2, (r.width - 4) * progress, r.height - 4), _texWhite);
                GUI.color = Color.white;
            }

            float timeRem = 120f - _installTimer;
            if (timeRem < 0) timeRem = 0;
            GUILayout.Label($"Time remaining: {timeRem:F0} seconds",
                new GUIStyle(GUI.skin.label)
                    { fontSize = 11, normal = { textColor = Color.black }, alignment = TextAnchor.MiddleRight });

            GUILayout.Space(15);

            GUILayout.BeginHorizontal();

            bool newToggle = GUILayout.Toggle(_installerMusicEnabled, "");

            string musicLabel = " Installer Music";
            if (_installerSong == null) musicLabel += " (Loading...)";
            else if (_audioSource.isPlaying && _audioSource.clip == _installerSong) musicLabel += " (Playing)";

            GUILayout.Label(musicLabel,
                new GUIStyle(GUI.skin.label)
                {
                    fontSize = 12, fontStyle = FontStyle.Bold, normal = { textColor = Color.black },
                    alignment = TextAnchor.MiddleLeft
                });

            if (newToggle != _installerMusicEnabled)
            {
                _installerMusicEnabled = newToggle;
                if (_installerMusicEnabled)
                {
                    if (_installerSong != null && !_audioSource.isPlaying)
                    {
                        _audioSource.clip = _installerSong;
                        _audioSource.loop = true;
                        _audioSource.volume = 1.0f;
                        _audioSource.spatialBlend = 0f;
                        _audioSource.Play();
                        Debug.Log("Empress XP: Toggled installer music ON");
                    }
                }
                else
                {
                    if (_audioSource.clip == _installerSong)
                    {
                        _audioSource.Stop();
                        Debug.Log("Empress XP: Toggled installer music OFF");
                    }
                }
            }

            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();

            GUILayout.Space(10);
            GUILayout.EndVertical();
            GUILayout.Space(10);
            GUILayout.EndHorizontal();
        }

        private bool _nortonScanning = false;
        private float _nortonProgress = 0f;
        private string _nortonCurrentFile = "";
        private float _nortonFileTimer = 0f;

        private string[] _nortonFakePaths = new string[]
        {
            "C:\\Windows\\System32\\drivers\\", "C:\\Program Files\\Empress\\",
            "C:\\Users\\Admin\\AppData\\Local\\", "HKLM\\SOFTWARE\\Microsoft\\",
            "C:\\Windows\\Fonts\\", "D:\\Backups\\Souls\\"
        };

        private string[] _nortonFakeFiles = new string[]
        {
            "kernel32.dll", "user32.dll", "soul_driver.sys", "doom_tracker.log",
            "winlogon.exe", "svchost.exe", "explorer.exe", "not_a_virus.vbs",
            "hal.dll", "ntoskrnl.exe", "registry_hive.dat", "memory_dump.bin"
        };

        private List<string> _nortonLog = new List<string>();
        private Vector2 _nortonScroll;

        private class WireFile
        {
            public string Name;
            public string Author;
            public float SizeMB;
            public float Progress;
            public float TotalTime;
            public float ElapsedTime;
            public bool IsComplete;
            public string Status;
            public int Quality;
        }

        private List<WireFile> _wireFiles = new List<WireFile>();
        private Vector2 _wireScroll;
        private bool _wireInitialized = false;

        void InitLimewire()
        {
            if (_wireInitialized) return;
            _wireFiles.Clear();
            AddWireFile("Bocon's Barbie DreamHouse", "Empress", 850, 250);
            AddWireFile("Skript's Adventures in Argentina", "Empress", 1200, 300);
            AddWireFile("Linkin_Park_Numb.exe", "TotallySafe", 3, 180);

            LoadLimewireDownloads();

            _wireInitialized = true;
        }

        void AddWireFile(string name, string auth, float size, float timeSec)
        {
            _wireFiles.Add(new WireFile
            {
                Name = name,
                Author = auth,
                SizeMB = size,
                TotalTime = timeSec + UnityEngine.Random.Range(-30f, 60f),
                Progress = 0f,
                ElapsedTime = 0f,
                Status = "Pending...",
                IsComplete = false,
                Quality = UnityEngine.Random.Range(2, 6)
            });
        }

        void LoadLimewireDownloads()
        {
            string saved = _limewireDownloads.Value;
            if (string.IsNullOrEmpty(saved)) return;

            string[] downloadedFiles = saved.Split(new char[] { '|' }, System.StringSplitOptions.RemoveEmptyEntries);

            foreach (string fileName in downloadedFiles)
            {
                var file = _wireFiles.FirstOrDefault(f => f.Name == fileName);
                if (file != null)
                {
                    file.Progress = 1.0f;
                    file.IsComplete = true;
                    file.Status = "Seeding";
                    file.ElapsedTime = file.TotalTime;

                    if (file.Name == "Linkin_Park_Numb.exe") _hasDownloadedLinkinPark = true;
                    if (file.Name == "Bocon's Barbie DreamHouse") _hasDownloadedBBD = true;
                    if (file.Name == "Skript's Adventures in Argentina") _hasDownloadedSkript = true;
                }
            }
        }

        void SaveLimewireDownloads()
        {
            var completedFiles = _wireFiles.Where(f => f.IsComplete).Select(f => f.Name);
            _limewireDownloads.Value = string.Join("|", completedFiles.ToArray());
            Config.Save();
        }

        void UpdateNorton()
        {
            if (!_showNorton) return;

            if (_nortonScanning && _nortonProgress < 1.0f)
            {
                float duration = 120f;
                _nortonProgress += Time.unscaledDeltaTime / duration;

                _nortonFileTimer += Time.unscaledDeltaTime;
                if (_nortonFileTimer > 0.08f)
                {
                    _nortonFileTimer = 0;
                    string path = _nortonFakePaths[UnityEngine.Random.Range(0, _nortonFakePaths.Length)];
                    string file = _nortonFakeFiles[UnityEngine.Random.Range(0, _nortonFakeFiles.Length)];
                    _nortonCurrentFile = path + file;
                    if (UnityEngine.Random.value > 0.95f)
                    {
                        _nortonLog.Add("Scanning: " + _nortonCurrentFile);
                        if (_nortonLog.Count > 15) _nortonLog.RemoveAt(0);
                    }
                }

                if (_nortonProgress >= 1.0f)
                {
                    _nortonProgress = 1.0f;
                    _nortonScanning = false;
                    _nortonCurrentFile = "Scan Complete. No threats found.";
                }
            }
        }

        void UpdateLimewire()
        {
            if (!_showLimewire) return;

            bool anyNewlyCompleted = false;

            foreach (var f in _wireFiles)
            {
                if (!f.IsComplete)
                {
                    if (f.Status == "Pending...") f.Status = "Downloading";

                    f.ElapsedTime += Time.unscaledDeltaTime;
                    f.Progress = f.ElapsedTime / f.TotalTime;

                    if (f.Progress >= 1.0f)
                    {
                        f.Progress = 1.0f;
                        f.IsComplete = true;
                        f.Status = "Seeding";
                        _currentSouls += 5;
                        anyNewlyCompleted = true;

                        if (f.Name == "Linkin_Park_Numb.exe") _hasDownloadedLinkinPark = true;
                        if (f.Name == "Bocon's Barbie DreamHouse") _hasDownloadedBBD = true;
                        if (f.Name == "Skript's Adventures in Argentina") _hasDownloadedSkript = true;
                    }
                }
            }

            if (anyNewlyCompleted)
            {
                SaveLimewireDownloads();
            }
        }

        void DrawNortonContent()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("Norton AntiVirus 2003 System Scan",
                new GUIStyle(GUI.skin.label)
                {
                    fontStyle = FontStyle.Bold, fontSize = 16, normal = { textColor = new Color(0.6f, 0.6f, 0) }
                });
            GUILayout.FlexibleSpace();
            if (_texIconNorton != null)
                GUI.DrawTexture(GUILayoutUtility.GetRect(40, 40), _texIconNorton, ScaleMode.ScaleToFit);
            GUILayout.EndHorizontal();

            GUILayout.Space(10);

            GUI.skin.box.normal.background = _texWhite;
            GUILayout.BeginVertical("box");
            GUILayout.Label(
                "Status: " + (_nortonScanning ? "Scanning..." : (_nortonProgress >= 1f ? "Secure" : "Ready")),
                new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, normal = { textColor = Color.black } });
            GUILayout.Label("Current Item: " + _nortonCurrentFile,
                new GUIStyle(GUI.skin.label) { fontSize = 11, normal = { textColor = Color.gray }, wordWrap = false });
            GUILayout.EndVertical();

            GUILayout.Space(10);

            Rect pRect = GUILayoutUtility.GetRect(400, 25);
            GUI.DrawTexture(pRect, _texBlack);
            GUI.DrawTexture(new Rect(pRect.x + 2, pRect.y + 2, pRect.width - 4, pRect.height - 4), _texWhite);
            if (_nortonProgress > 0)
            {
                GUI.color = new Color(1f, 0.8f, 0f);
                GUI.DrawTexture(
                    new Rect(pRect.x + 2, pRect.y + 2, (pRect.width - 4) * _nortonProgress, pRect.height - 4),
                    _texWhite);
                GUI.color = Color.white;
            }

            GUILayout.Space(20);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Scan Now", GUILayout.Height(30)))
            {
                _nortonScanning = true;
                _nortonProgress = 0f;
                _nortonLog.Clear();
            }

            if (GUILayout.Button("Stop", GUILayout.Height(30)))
            {
                _nortonScanning = false;
            }

            GUILayout.EndHorizontal();

            GUILayout.Space(10);
            GUILayout.Label("Detailed Report:", new GUIStyle(GUI.skin.label) { normal = { textColor = Color.black } });

            _nortonScroll = GUILayout.BeginScrollView(_nortonScroll, GUI.skin.box);
            foreach (var l in _nortonLog)
            {
                GUILayout.Label(l,
                    new GUIStyle(GUI.skin.label) { fontSize = 10, normal = { textColor = Color.black } });
            }

            GUILayout.EndScrollView();
        }

        void DrawLimewireContent()
        {
            GUILayout.BeginHorizontal(GUILayout.Height(25));
            GUILayout.Button("Search", GUILayout.Width(80));
            GUILayout.Button("Monitor", GUILayout.Width(80));
            GUILayout.Button("Library", GUILayout.Width(80));
            GUILayout.FlexibleSpace();
            GUILayout.Label("Connected (Gnutella)",
                new GUIStyle(GUI.skin.label)
                    { alignment = TextAnchor.MiddleRight, fontSize = 10, normal = { textColor = Color.gray } });
            GUILayout.EndHorizontal();

            GUILayout.Box("", GUILayout.Height(2), GUILayout.ExpandWidth(true));

            GUILayout.BeginHorizontal();
            GUILayout.Label("Search P2P:", GUILayout.Width(80));
            GUILayout.TextField("");
            GUILayout.Button("Go", GUILayout.Width(40));
            GUILayout.EndHorizontal();

            GUILayout.Space(5);

            GUILayout.BeginHorizontal("box");
            GUILayout.Label("Name", GUILayout.Width(250));
            GUILayout.Label("Size", GUILayout.Width(60));
            GUILayout.Label("Status", GUILayout.Width(100));
            GUILayout.Label("Progress", GUILayout.Width(150));
            GUILayout.Label("Speed", GUILayout.Width(60));
            GUILayout.EndHorizontal();

            _wireScroll = GUILayout.BeginScrollView(_wireScroll);

            foreach (var f in _wireFiles)
            {
                GUILayout.BeginHorizontal();

                GUILayout.BeginVertical(GUILayout.Width(250));
                GUILayout.Label(f.Name, new GUIStyle(GUI.skin.label) { normal = { textColor = Color.blue } });
                GUILayout.Label("User: " + f.Author,
                    new GUIStyle(GUI.skin.label) { fontSize = 10, normal = { textColor = Color.gray } });
                GUILayout.EndVertical();

                GUILayout.Label(f.SizeMB + " MB", GUILayout.Width(60));

                Color statusColor = f.IsComplete ? new Color(0, 0.5f, 0) : Color.black;
                GUILayout.Label(f.Status, new GUIStyle(GUI.skin.label) { normal = { textColor = statusColor } },
                    GUILayout.Width(100));

                Rect r = GUILayoutUtility.GetRect(150, 20);
                GUI.DrawTexture(r, _texBlack);
                GUI.DrawTexture(new Rect(r.x + 1, r.y + 1, r.width - 2, r.height - 2), _texWhite);
                GUI.color = f.IsComplete ? new Color(0, 0.8f, 0) : new Color(0.2f, 0.6f, 1f);
                GUI.DrawTexture(new Rect(r.x + 1, r.y + 1, (r.width - 2) * f.Progress, r.height - 2), _texWhite);
                GUI.color = Color.white;

                string speed = f.IsComplete ? "-" : (UnityEngine.Random.Range(15, 450) + " KB/s");
                GUILayout.Label(speed, GUILayout.Width(60));

                GUILayout.EndHorizontal();
                GUILayout.Space(5);
            }

            GUILayout.EndScrollView();

            GUILayout.Space(10);
            GUILayout.Box("", GUILayout.Height(1), GUILayout.ExpandWidth(true));
            GUILayout.Label("Transfer Details",
                new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, normal = { textColor = Color.black } });

            Rect animArea = GUILayoutUtility.GetRect(400, 80);
            if (_texIconFolder != null && _texIconHDD != null)
            {
                float midY = animArea.y + 10;

                GUI.DrawTexture(new Rect(animArea.x + 20, midY, 48, 48), _texIconFolder);
                GUI.Label(new Rect(animArea.x + 20, midY + 50, 50, 20), "P2P Net",
                    new GUIStyle(GUI.skin.label) { fontSize = 10 });

                GUI.DrawTexture(new Rect(animArea.x + 300, midY, 48, 48), _texIconHDD);
                GUI.Label(new Rect(animArea.x + 300, midY + 50, 50, 20), "Local Disk",
                    new GUIStyle(GUI.skin.label) { fontSize = 10 });

                bool anyDownloading = false;
                foreach (var f in _wireFiles)
                    if (!f.IsComplete)
                        anyDownloading = true;

                if (anyDownloading)
                {
                    float t = Mathf.Repeat(Time.unscaledTime * 0.5f, 1f);
                    float xPos = Mathf.Lerp(animArea.x + 70, animArea.x + 290, t);

                    GUI.color = new Color(0.9f, 0.9f, 0.9f);
                    GUI.DrawTexture(new Rect(xPos, midY + 10, 24, 30), _texWhite);
                    GUI.color = Color.black;
                    GUI.DrawTexture(new Rect(xPos + 4, midY + 15, 16, 2), _texWhite);
                    GUI.DrawTexture(new Rect(xPos + 4, midY + 20, 16, 2), _texWhite);
                    GUI.DrawTexture(new Rect(xPos + 4, midY + 25, 10, 2), _texWhite);
                    GUI.color = Color.white;
                }
            }
        }
    }
}

