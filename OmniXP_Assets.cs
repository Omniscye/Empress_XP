using UnityEngine; using UnityEngine.Networking; using UnityEngine.Video; using System.Collections; using System.Collections.Generic; using System.IO; using System.Linq; using System.Text;

namespace Empress.XP
{
    public partial class EmpressXPPlugin
    {
        private Dictionary<string, byte[]> _assetCache = new Dictionary<string, byte[]>();

        void LoadAssetsFromBin()
        {
            _assetCache.Clear();
            string folder = Path.GetDirectoryName(Info.Location);
            string path = Path.Combine(folder, "omnixp.bin");

            if (!File.Exists(path)) return;

            try
            {
                using (FileStream fs = File.OpenRead(path))
                using (BinaryReader br = new BinaryReader(fs))
                {
                    string magic = Encoding.ASCII.GetString(br.ReadBytes(4));
                    if (magic != "XORB") return;

                    br.ReadInt32();
                    string key = "e1911";
                    byte[] keyBytes = Encoding.UTF8.GetBytes(key);

                    while (fs.Position < fs.Length)
                    {
                        int pathLen = br.ReadInt32();
                        string relPath = Encoding.UTF8.GetString(br.ReadBytes(pathLen));

                        long dataLen = br.ReadInt64();
                        byte[] data = br.ReadBytes((int)dataLen);

                        for (int i = 0; i < data.Length; i++)
                        {
                            data[i] = (byte)(data[i] ^ keyBytes[i % keyBytes.Length]);
                        }

                        if (!_assetCache.ContainsKey(relPath))
                        {
                            _assetCache.Add(relPath, data);
                        }
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Empress XP: Bin Load Error: {e.Message}");
            }
        }

        byte[] GetBytesFromCache(string targetFilename)
        {
            if (_assetCache.ContainsKey(targetFilename)) return _assetCache[targetFilename];

            foreach (var kvp in _assetCache)
            {
                string keyFileName = Path.GetFileName(kvp.Key);
                if (string.Equals(keyFileName, targetFilename, System.StringComparison.OrdinalIgnoreCase))
                {
                    return kvp.Value;
                }
            }

            return null;
        }

        Texture2D LoadCustomImage(string filename)
        {
            byte[] data = GetBytesFromCache(filename);
            if (data != null)
            {
                Texture2D tex = new Texture2D(2, 2);
                if (tex.LoadImage(data)) return tex;
            }

            string folder = Path.GetDirectoryName(Info.Location);
            string localPath = Path.Combine(folder, filename);
            if (File.Exists(localPath))
            {
                byte[] localData = File.ReadAllBytes(localPath);
                Texture2D tex = new Texture2D(2, 2);
                if (tex.LoadImage(localData)) return tex;
            }

            return null;
        }

        string ExtractToTempFile(string filename)
        {
            byte[] data = GetBytesFromCache(filename);
            string foundName = filename;

            if (data == null)
            {
                string[] exts = { ".mp4", ".webm", ".ogg" };
                foreach (var ext in exts)
                {
                    data = GetBytesFromCache(filename + ext);
                    if (data != null)
                    {
                        foundName = filename + ext;
                        break;
                    }
                }
            }

            if (data != null)
            {
                string tempPath = Path.Combine(Application.temporaryCachePath, Path.GetFileName(foundName));
                File.WriteAllBytes(tempPath, data);
                return tempPath;
            }

            string folder = Path.GetDirectoryName(Info.Location);
            string localPath = Path.Combine(folder, filename);
            if (File.Exists(localPath)) return localPath;

            return null;
        }

        IEnumerator LoadExternalAssets()
        {
            LoadAssetsFromBin();

            _texBliss = LoadCustomImage("wallpaper.png");
            _texLake = LoadCustomImage("lake.png");
            _texIconFlappy = LoadCustomImage("flappy.png");
            _texIconTrash = LoadCustomImage("bin.png");
            _texIconSolitaire = LoadCustomImage("cards.png");
            _texIconBrowser = LoadCustomImage("internet.png");
            _texIconRepo = LoadCustomImage("Repo.png");
            _texIconTetris = LoadCustomImage("tetris.png");
            _texIconFolder = LoadCustomImage("folder.png");
            _texIconNorton = LoadCustomImage("NortonAV.png");
            _texIconLimewire = LoadCustomImage("Limewire.png");
            _texIconHDD = LoadCustomImage("hdd.png");
            _texIconLinkinPark = LoadCustomImage("LinkinPark.png");
            _texIconSouls = LoadCustomImage("Souls.png");
            _texIconCMD = LoadCustomImage("CMD.png");
            _texIconBBD = LoadCustomImage("BBD.png");
            _texIconSkript = LoadCustomImage("Skript.png");

            _texIconFitGirl = LoadCustomImage("fitgirl.png");
            _texFitGirlFace = LoadCustomImage("face.png");

            _texIconMine = LoadCustomImage("mine.png");
            _texIconPaint = LoadCustomImage("paint.png");
            _texIconMSN = LoadCustomImage("msn.png");

            _texIconGame1 = LoadCustomImage("game1.png");
            _texIconGame2 = LoadCustomImage("game2.png");

            string audioPath = ExtractToTempFile("startup.ogg");
            if (audioPath != null)
            {
                using (UnityWebRequest uwr =
                       UnityWebRequestMultimedia.GetAudioClip("file://" + audioPath, AudioType.OGGVORBIS))
                {
                    yield return uwr.SendWebRequest();
                    if (uwr.result == UnityWebRequest.Result.Success)
                        _startupClip = DownloadHandlerAudioClip.GetContent(uwr);
                }
            }

            string songPath = ExtractToTempFile("song.ogg");
            if (songPath != null)
            {
                using (UnityWebRequest uwr =
                       UnityWebRequestMultimedia.GetAudioClip("file://" + songPath, AudioType.OGGVORBIS))
                {
                    yield return uwr.SendWebRequest();
                    if (uwr.result == UnityWebRequest.Result.Success)
                    {
                        _installerSong = DownloadHandlerAudioClip.GetContent(uwr);
                    }
                    else
                    {
                        Debug.LogError("Empress XP: Failed to load song.ogg: " + uwr.error);
                    }
                }
            }

            string videoPath = ExtractToTempFile("LinkinPark");
            if (videoPath != null)
            {
                _videoPlayer.source = VideoSource.Url;
                _videoPlayer.url = "file://" + videoPath;
                _videoPlayer.Prepare();
            }
        }

        void LoadPhotos()
        {
            _photoFiles.Clear();

            var photoKeys = _assetCache.Keys
                .Where(k => k.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase))
                .Where(k => char.IsDigit(Path.GetFileName(k)[0]))
                .OrderBy(k => k)
                .ToList();

            foreach (string key in photoKeys)
            {
                byte[] data = _assetCache[key];
                Texture2D tex = new Texture2D(2, 2);
                if (tex.LoadImage(data))
                {
                    _photoFiles.Add(new PhotoFile
                    {
                        Name = Path.GetFileName(key),
                        Texture = tex
                    });
                }
            }
        }

        AudioClip MakeTone(string name, float freq, float dur, float vol = 0.5f)
        {
            int samples = (int)(44100 * dur);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++) data[i] = Mathf.Sin(2 * Mathf.PI * freq * i / 44100f) * vol;
            AudioClip c = AudioClip.Create(name, samples, 1, 44100, false);
            c.SetData(data, 0);
            return c;
        }

        void GenerateProceduralAssets()
        {
            _texWhite = new Texture2D(1, 1).WithColor(Color.white);
            _texBlack = new Texture2D(1, 1).WithColor(Color.black);
            _texBSOD = new Texture2D(1, 1).WithColor(new Color(0, 0, 0.5f));
            _texRSOD = new Texture2D(1, 1).WithColor(new Color(0.6f, 0, 0));
            _texXPBlue = new Texture2D(1, 1).WithColor(new Color(0.14f, 0.35f, 0.86f));
            _texXPGreen = new Texture2D(1, 1).WithColor(new Color(0.23f, 0.72f, 0.28f));
            _texXPCream = new Texture2D(1, 1).WithColor(new Color(0.92f, 0.91f, 0.84f));
            _texXPRed = new Texture2D(1, 1).WithColor(new Color(0.9f, 0.2f, 0.2f));

            _texXPBlueGrad = new Texture2D(1, 32);
            for (int y = 0; y < 32; y++)
            {
                float t = y / 31f;
                _texXPBlueGrad.SetPixel(0, y, Color.Lerp(new Color(0.0f, 0.2f, 0.8f), new Color(0.3f, 0.6f, 1.0f), t));
            }

            _texXPBlueGrad.Apply();

            _texBliss = new Texture2D(256, 256);
            for (int y = 0; y < 256; y++)
            {
                for (int x = 0; x < 256; x++)
                {
                    float sky = y / 256f;
                    Color c = Color.Lerp(new Color(0.4f, 0.7f, 1f), new Color(0, 0.3f, 0.8f), sky);
                    if (y > 150) c = new Color(0.1f, 0.6f, 0.1f);
                    _texBliss.SetPixel(x, y, c);
                }
            }

            _texBliss.Apply();

            _texLake = new Texture2D(256, 256);
            for (int y = 0; y < 256; y++)
            {
                for (int x = 0; x < 256; x++)
                {
                    float sky = y / 256f;
                    Color c = Color.Lerp(new Color(0.2f, 0, 0), new Color(0.5f, 0, 0), sky);
                    if (y > 160) c = Color.Lerp(new Color(0.6f, 0, 0), new Color(0.1f, 0, 0), (y - 160) / 96f);
                    _texLake.SetPixel(x, y, c);
                }
            }

            _texLake.Apply();

            _texIconGeneric = MakeIcon(new Color(1f, 0.8f, 0));
            _texIconTrash = MakeIcon(new Color(0.7f, 0.7f, 0.7f));
            _texIconSolitaire = MakeIcon(new Color(0, 0.6f, 0));
            _texIconBrowser = MakeIcon(new Color(0, 0.6f, 1f));
            _texIconFlappy = MakeIcon(new Color(1f, 0.8f, 0));
            _texIconPhotos = MakeIcon(new Color(1f, 0.4f, 0.8f));
            _texIconRepo = MakeIcon(Color.red);
            _texIconTetris = MakeIcon(Color.cyan);
            _texIconFolder = MakeIcon(new Color(0.95f, 0.85f, 0.3f));
            _texIconGame1 = MakeIcon(new Color(0.5f, 0.0f, 0.5f));
            _texIconGame2 = MakeIcon(new Color(0.0f, 0.5f, 0.5f));

            _sfxTMove = MakeTone("t_move", 400, 0.05f);
            _sfxTRotate = MakeTone("t_rot", 600, 0.05f);
            _sfxTDrop = MakeTone("t_drop", 150, 0.1f);
            _sfxTLine = MakeTone("t_line", 900, 0.2f);
            _sfxTOver = MakeTone("t_over", 100, 0.5f);
        }

        Texture2D MakeIcon(Color c)
        {
            Texture2D t = new Texture2D(48, 48);
            for (int i = 0; i < 48 * 48; i++) t.SetPixel(i % 48, i / 48, Color.clear);
            for (int y = 6; y < 42; y++)
            for (int x = 6; x < 42; x++)
                t.SetPixel(x, y, c);
            t.Apply();
            return t;
        }
    }
}

