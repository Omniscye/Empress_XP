using BepInEx; using BepInEx.Configuration; using UnityEngine; using UnityEngine.Networking; using UnityEngine.Video; using System; using System.Collections; using System.Collections.Generic; using System.IO; using System.Linq;

namespace Empress.XP
{
    [BepInPlugin("empress.repo.xp", "Empress XP", "5.8.0")]
    public partial class EmpressXPPlugin : BaseUnityPlugin
    {
        public class PhotoFile
        {
            public string Name;
            public Texture2D Texture;
        }

        private ConfigEntry<bool> _isSetupComplete;
        private ConfigEntry<string> _usernameConfig;
        private ConfigEntry<double> _soulCount;
        private ConfigEntry<string> _limewireDownloads;
        private ConfigEntry<bool> _repoInstalledConfig;

        private ConfigEntry<float> _boconHungerConfig;
        private ConfigEntry<float> _boconHappyConfig;
        private ConfigEntry<float> _boconEnergyConfig;

        private enum OSState
        {
            Boot_BIOS,
            Boot_Splash,
            Setup_Welcome,
            Setup_TOS,
            Setup_Login,
            Desktop,
            BSOD,
            RSOD,
            RunningGame
        }

        private OSState _currentState;

        private bool _showClicker = false;
        private bool _showTerminal = false;
        private bool _showSolitaire = false;
        private bool _showBrowser = false;
        private bool _showFlappy = false;
        private bool _showPhotos = false;
        private bool _showRepo = false;
        private bool _showTetris = false;
        private bool _showNorton = false;
        private bool _showLimewire = false;
        private bool _showMediaPlayer = false;
        private bool _showBocon = false;
        private bool _showSkript = false;
        private bool _showInstaller = false;
        private bool _showMinesweeper = false;
        private bool _showPaint = false;
        private bool _showMSN = false;
        private bool _showGame1 = false;
        private bool _showGame2 = false;

        private List<string> _windowZOrder = new List<string>();

        private bool _startMenuOpen = false;

        private bool _hasDownloadedLinkinPark = false;
        private bool _hasDownloadedBBD = false;
        private bool _hasDownloadedSkript = false;

        private bool _virusActive = false;
        private bool _hasGame1 = false;
        private bool _hasGame2 = false;

        private bool _videoIsReady = false;
        private string _videoError = "";

        private Texture2D _texBliss, _texLake;
        private Texture2D _texXPBlue;
        private Texture2D _texXPBlueGrad;
        private Texture2D _texXPGreen;
        private Texture2D _texXPCream;
        private Texture2D _texXPRed;
        private Texture2D _texWhite, _texBlack, _texBSOD, _texRSOD;

        private Texture2D _texIconGeneric,
            _texIconTrash,
            _texIconSolitaire,
            _texIconBrowser,
            _texIconFlappy,
            _texIconPhotos,
            _texIconRepo,
            _texIconTetris,
            _texIconFolder;

        private Texture2D _texIconNorton, _texIconLimewire, _texIconHDD;
        private Texture2D _texIconLinkinPark, _texIconSouls, _texIconCMD;
        private Texture2D _texIconBBD, _texIconSkript;
        private Texture2D _texIconFitGirl, _texFitGirlFace;
        private Texture2D _texIconMine, _texIconPaint;
        private Texture2D _texIconMSN;
        private Texture2D _texIconGame1, _texIconGame2;

        private AudioSource _audioSource;
        private AudioClip _startupClip;
        private AudioClip _sfxTMove, _sfxTRotate, _sfxTLine, _sfxTDrop, _sfxTOver;
        private AudioClip _installerSong;
        private bool _hasPlayedStartup = false;

        private VideoPlayer _videoPlayer;
        private RenderTexture _videoTexture;

        private float _bootTimer = 0f;
        private string _bootLog = "";
        private float _lastClickTime = 0f;
        private string _inputUsername = "Admin";
        private Vector2 _scrollPos;

        private double _currentSouls = 0;
        private double _clickPower = 1;

        private string _termInput = "";
        private string _termLog = "Microsoft Windows XP [Version 5.1.2600]\n(C) Copyright 1985-2001 Microsoft Corp.\n";

        private List<PhotoFile> _photoFiles = new List<PhotoFile>();
        private PhotoFile _openedPhoto = null;
        private Vector2 _photoScroll = Vector2.zero;

        private string _browserUrl = "https://www.google.com";
        private string _browserInput = "";
        private WWW _browserWWW;
        private Texture2D _browserTex;

        private RenderTexture _repoTex;
        private Rect _repoRect = new Rect(100, 50, 660, 525);

        private GUIStyle _styleDesktopIcon;
        private GUIStyle _styleWindowHeader;
        private GUIStyle _styleStartBtn;
        private GUIStyle _styleCard;
        private GUIStyle _styleTaskbarClock;
        private GUIStyle _styleFolderIcon;

        private Vector2 _windowPosOffset;
        private string _draggedWindowKey = null;

        private Rect _clickerRect = new Rect(100, 50, 350, 400);
        private Rect _terminalRect = new Rect(400, 100, 500, 350);
        private Rect _solitaireRect = new Rect(150, 80, 700, 500);
        private Rect _browserRect = new Rect(200, 100, 800, 600);
        private Rect _flappyRect = new Rect(300, 150, 400, 600);
        private Rect _photosRect = new Rect(250, 100, 600, 500);
        private Rect _tetrisRect = new Rect(400, 100, 350, 600);
        private Rect _nortonRect = new Rect(200, 200, 500, 400);
        private Rect _limewireRect = new Rect(150, 100, 800, 550);
        private Rect _mediaPlayerRect = new Rect(150, 100, 640, 540);
        private Rect _boconRect = new Rect(250, 150, 300, 400);
        private Rect _skriptRect = new Rect(100, 50, 800, 600);
        private Rect _installerRect = new Rect(200, 150, 600, 400);
        private Rect _mineRect = new Rect(300, 200, 300, 400);
        private Rect _paintRect = new Rect(150, 100, 600, 500);
        private Rect _msnRect = new Rect(200, 100, 300, 500);
        private Rect _game1Rect = new Rect(300, 200, 300, 200);
        private Rect _game2Rect = new Rect(300, 200, 300, 300);

        private float _installTimer = 0f;
        private bool _installerMusicEnabled = true;

        void Awake()
        {
            gameObject.transform.parent = null;
            gameObject.hideFlags = HideFlags.HideAndDontSave;
            DontDestroyOnLoad(gameObject);

            Time.timeScale = 0f;

            _isSetupComplete = Config.Bind("General", "SetupComplete", false);
            _usernameConfig = Config.Bind("General", "Username", "Admin");
            _soulCount = Config.Bind("GameData", "SoulsHarvested", 0.0);
            _limewireDownloads = Config.Bind("GameData", "LimewireDownloads", "");
            _repoInstalledConfig = Config.Bind("GameData", "RepoInstalled", false);

            _boconHungerConfig = Config.Bind("Bocon", "Hunger", 100f);
            _boconHappyConfig = Config.Bind("Bocon", "Happy", 100f);
            _boconEnergyConfig = Config.Bind("Bocon", "Energy", 100f);

            _currentSouls = _soulCount.Value;

            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;

            _videoTexture = new RenderTexture(640, 480, 16, RenderTextureFormat.ARGB32);
            _videoTexture.Create();

            RenderTexture.active = _videoTexture;
            GL.Clear(true, true, Color.black);
            RenderTexture.active = null;

            SetupVideoPlayer();

            GenerateProceduralAssets();
            StartCoroutine(LoadExternalAssets());

            InitSolitaire();
            InitLimewire();
            LoadPhotos();
            InitBocon();
            InitMinesweeper();
            InitPaint();
            InitMSN();

            if (_isSetupComplete.Value)
            {
                _currentState = OSState.Boot_BIOS;
                _bootLog = "Memory Test: 640K OK\nPrimary Master: EMPRESS-HD 666GB\n";
            }
            else
            {
                _currentState = OSState.Boot_BIOS;
                _bootLog = "BIOS DATE 06/06/06 18:00:00 VER 1.0\n";
            }
        }

        public void ActivateVirus()
        {
            _virusActive = true;
        }

        public void ActivateGame1()
        {
            _hasGame1 = true;
        }

        public void ActivateGame2()
        {
            _hasGame2 = true;
        }

        void SetupVideoPlayer()
        {
            _videoPlayer = gameObject.AddComponent<VideoPlayer>();
            _videoPlayer.playOnAwake = false;
            _videoPlayer.isLooping = true;
            _videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            _videoPlayer.targetTexture = _videoTexture;

            _videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
            _videoPlayer.SetTargetAudioSource(0, _audioSource);

            _videoPlayer.skipOnDrop = true;
            _videoPlayer.waitForFirstFrame = true;

            _videoPlayer.errorReceived += (vp, msg) =>
            {
                _videoError = msg;
                Debug.LogError($"Empress XP Video Error: {msg}");
            };

            _videoPlayer.prepareCompleted += (vp) => { _videoIsReady = true; };
        }

        void OpenWindow(string key)
        {
            if (!_windowZOrder.Contains(key))
            {
                _windowZOrder.Add(key);
            }
            else
            {
                _windowZOrder.Remove(key);
                _windowZOrder.Add(key);
            }

            switch (key)
            {
                case "SoulHarvester": _showClicker = true; break;
                case "CMD": _showTerminal = true; break;
                case "Solitaire": _showSolitaire = true; break;
                case "Browser": _showBrowser = true; break;
                case "Flappy": _showFlappy = true; break;
                case "Photos": _showPhotos = true; break;
                case "Tetris": _showTetris = true; break;
                case "Norton": _showNorton = true; break;
                case "Limewire": _showLimewire = true; break;
                case "Media": _showMediaPlayer = true; break;
                case "Bocon": _showBocon = true; break;
                case "Skript": _showSkript = true; break;
                case "Installer": _showInstaller = true; break;
                case "Minesweeper": _showMinesweeper = true; break;
                case "Paint": _showPaint = true; break;
                case "MSN": _showMSN = true; break;
                case "Game1":
                    _showGame1 = true;
                    InitGame1();
                    break;
                case "Game2":
                    _showGame2 = true;
                    InitGame2();
                    break;
            }
        }

        void BringToFront(string key)
        {
            if (_windowZOrder.Contains(key))
            {
                _windowZOrder.Remove(key);
                _windowZOrder.Add(key);
            }
        }

        void Update()
        {
            if (_currentState == OSState.RunningGame)
            {
                if (Time.timeScale == 0f) Time.timeScale = 1f;
                return;
            }

            Time.timeScale = 0f;

            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            if (_currentState == OSState.BSOD || _currentState == OSState.RSOD) return;

            if (_showInstaller) UpdateInstaller();

            if (_currentState == OSState.Boot_BIOS)
            {
                _bootTimer += Time.unscaledDeltaTime;
                if (UnityEngine.Random.value > 0.92f)
                    _bootLog += $"\nLoading Driver: {Guid.NewGuid().ToString().Substring(0, 8)}.sys ... OK";
                if (_bootTimer > 3.0f)
                {
                    _bootTimer = 0;
                    _currentState = OSState.Boot_Splash;
                }
            }
            else if (_currentState == OSState.Boot_Splash)
            {
                _bootTimer += Time.unscaledDeltaTime;
                if (_bootTimer > 3.0f) _currentState = _isSetupComplete.Value ? OSState.Desktop : OSState.Setup_Welcome;
            }

            if (_currentState == OSState.Desktop && !_hasPlayedStartup)
            {
                _hasPlayedStartup = true;
                if (_startupClip != null) _audioSource.PlayOneShot(_startupClip);
            }

            if (_flappyGameActive && !_flappyDead)
            {
                _flappyVel += 0.25f;
                _flappyY += _flappyVel;
                _pipeX -= 2f;
                if (_pipeX < -100)
                {
                    _pipeX = 400;
                    _pipeGapY = UnityEngine.Random.Range(100, 400);
                }

                bool hitPipe = (_pipeX < 100 && _pipeX > 20 &&
                                (_flappyY < _pipeGapY - 80 || _flappyY > _pipeGapY + 80));
                if (hitPipe || _flappyY > 520 || _flappyY < 0) _flappyDead = true;
            }

            if (_tPlaying && !_tGameOver) UpdateTetrisLogic();

            UpdateNorton();
            UpdateLimewire();
            UpdateBocon();
            UpdateSkript();
        }

        void OnGUI()
        {
            if (_currentState == OSState.RunningGame) return;
            if (_styleDesktopIcon == null || _styleFolderIcon == null) SetupStyles();

            if (_currentState == OSState.BSOD)
            {
                DrawBSOD();
                return;
            }

            if (_currentState == OSState.RSOD)
            {
                DrawRSOD();
                return;
            }

            if (_currentState == OSState.Boot_BIOS)
            {
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), _texBlack);
                GUI.Label(new Rect(20, 20, Screen.width, Screen.height), _bootLog,
                    new GUIStyle(GUI.skin.label) { normal = { textColor = Color.white } });
                return;
            }

            if (_currentState == OSState.Boot_Splash)
            {
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), _texBlack);
                DrawCenteredText(Screen.width / 2, Screen.height / 2 - 20, "Windows", 40, Color.white, true);
                DrawCenteredText(Screen.width / 2 + 70, Screen.height / 2 - 35, "XP", 20, new Color(1f, 0.5f, 0f),
                    true);
                float progress = (_bootTimer / 3.0f) * 200;
                GUI.DrawTexture(new Rect(Screen.width / 2 - 100, Screen.height / 2 + 50, 200, 15), _texWhite);
                GUI.DrawTexture(new Rect(Screen.width / 2 - 98, Screen.height / 2 + 52, 196, 11), _texBlack);
                GUI.DrawTexture(new Rect(Screen.width / 2 - 98, Screen.height / 2 + 52, progress, 11), _texXPBlue);
                return;
            }

            Texture2D wallpaper = _virusActive ? _texLake : _texBliss;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), wallpaper, ScaleMode.ScaleAndCrop);

            if (_currentState == OSState.Setup_Welcome || _currentState == OSState.Setup_TOS ||
                _currentState == OSState.Setup_Login)
            {
                DrawXPWindow(new Rect(Screen.width / 2 - 250, Screen.height / 2 - 200, 500, 400), "Windows Setup",
                    DrawSetupContent);
            }
            else if (_currentState == OSState.Desktop)
            {
                DrawDesktopIcons();

                List<string> drawOrder = new List<string>(_windowZOrder);
                foreach (string key in drawOrder)
                {
                    switch (key)
                    {
                        case "SoulHarvester":
                            if (_showClicker)
                                _clickerRect = DrawDraggableXPWindow(_clickerRect, "SoulHarvester.exe", key,
                                    DrawClickerContent, () => _showClicker = false);
                            break;
                        case "CMD":
                            if (_showTerminal)
                                _terminalRect = DrawDraggableXPWindow(_terminalRect, "Command Prompt", key,
                                    DrawTerminalContent, () => _showTerminal = false);
                            break;
                        case "Solitaire":
                            if (_showSolitaire)
                                _solitaireRect = DrawDraggableXPWindow(_solitaireRect, "Solitaire", key,
                                    DrawSolitaireContent, () => _showSolitaire = false);
                            break;
                        case "Browser":
                            if (_showBrowser)
                                _browserRect = DrawDraggableXPWindow(_browserRect, "Empress Explorer", key,
                                    DrawBrowserContent, () => _showBrowser = false);
                            break;
                        case "Flappy":
                            if (_showFlappy)
                                _flappyRect = DrawDraggableXPWindow(_flappyRect, "Flappy Bird", key, DrawFlappyContent,
                                    () =>
                                    {
                                        _showFlappy = false;
                                        _flappyGameActive = false;
                                        _flappyWaitingForSpace = false;
                                    });
                            break;
                        case "Photos":
                            if (_showPhotos)
                                _photosRect = DrawDraggableXPWindow(_photosRect,
                                    "C:\\Users\\" + _usernameConfig.Value + "\\My Photos", key, DrawPhotosContent, () =>
                                    {
                                        _showPhotos = false;
                                        _openedPhoto = null;
                                    });
                            break;
                        case "Tetris":
                            if (_showTetris)
                                _tetrisRect = DrawDraggableXPWindow(_tetrisRect, "Oetris", key, DrawTetrisContent, () =>
                                {
                                    _showTetris = false;
                                    _tPlaying = false;
                                });
                            break;
                        case "Norton":
                            if (_showNorton)
                                _nortonRect = DrawDraggableXPWindow(_nortonRect, "Norton Antivirus 2003", key,
                                    DrawNortonContent, () => _showNorton = false);
                            break;
                        case "Limewire":
                            if (_showLimewire)
                                _limewireRect = DrawDraggableXPWindow(_limewireRect, "Limewire PRO", key,
                                    DrawLimewireContent, () => _showLimewire = false);
                            break;
                        case "Media":
                            if (_showMediaPlayer)
                                _mediaPlayerRect = DrawDraggableXPWindow(_mediaPlayerRect, "Windows Media Player", key,
                                    DrawMediaPlayerContent, () =>
                                    {
                                        _showMediaPlayer = false;
                                        _videoPlayer.Stop();
                                    });
                            break;
                        case "Bocon":
                            if (_showBocon)
                                _boconRect = DrawDraggableXPWindow(_boconRect, "Bocon's Barbie DreamHouse", key,
                                    DrawBoconContent, () => _showBocon = false);
                            break;
                        case "Skript":
                            if (_showSkript)
                                _skriptRect = DrawDraggableXPWindow(_skriptRect, "Skript: AiA", key, DrawSkriptContent,
                                    () => CloseSkript());
                            break;
                        case "Installer":
                            if (_showInstaller)
                                _installerRect = DrawDraggableXPWindow(_installerRect, "R.E.P.O. Installer", key,
                                    DrawInstallerContent, () =>
                                    {
                                        _showInstaller = false;
                                        if (_audioSource.clip == _installerSong) _audioSource.Stop();
                                    });
                            break;
                        case "Minesweeper":
                            if (_showMinesweeper)
                                _mineRect = DrawDraggableXPWindow(_mineRect, "Minesweeper", key, DrawMinesweeperContent,
                                    () => _showMinesweeper = false);
                            break;
                        case "Paint":
                            if (_showPaint)
                                _paintRect = DrawDraggableXPWindow(_paintRect, "MS Paint", key, DrawPaintContent,
                                    () => _showPaint = false);
                            break;
                        case "MSN":
                            if (_showMSN)
                                _msnRect = DrawDraggableXPWindow(_msnRect, _msnTitle, key, DrawMSNContent,
                                    () => _showMSN = false);
                            break;
                        case "Game1":
                            if (_showGame1)
                                _game1Rect = DrawDraggableXPWindow(_game1Rect, "Number Guess", key, DrawGame1Content,
                                    () => _showGame1 = false);
                            break;
                        case "Game2":
                            if (_showGame2)
                                _game2Rect = DrawDraggableXPWindow(_game2Rect, "TicTacToe", key, DrawGame2Content,
                                    () => _showGame2 = false);
                            break;
                    }
                }

                DrawTaskBar();
            }
        }

        void OnDestroy()
        {
            Time.timeScale = 1f;
            if (_skriptRoot != null) Destroy(_skriptRoot);
            if (_paintTexture != null) Destroy(_paintTexture);
        }
    }
}

