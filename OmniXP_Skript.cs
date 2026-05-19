using UnityEngine; 
using System.Collections.Generic;

namespace Empress.XP
{
    public partial class EmpressXPPlugin
    {
        private RenderTexture _skriptRT;
        private GameObject _skriptRoot;
        private Camera _skriptCam;
        private List<GameObject> _skriptEnemies = new List<GameObject>();
        private float _skriptSpawnTimer = 0f;
        private int _skriptScore = 0;
        private bool _skriptInMenu = true;
        private bool _skriptGameOver = false;

        void InitSkript()
        {
            if (_skriptRT == null)
            {
                _skriptRT = new RenderTexture(800, 600, 16);
                _skriptRT.Create();
            }

            if (_skriptRoot == null)
            {
                _skriptRoot = new GameObject("SkriptRoot");
                _skriptRoot.transform.position = new Vector3(0, -5000, 0); 

                GameObject camObj = new GameObject("SkriptCam");
                camObj.transform.SetParent(_skriptRoot.transform);
                camObj.transform.localPosition = Vector3.zero;
                _skriptCam = camObj.AddComponent<Camera>();
                _skriptCam.targetTexture = _skriptRT;
                _skriptCam.backgroundColor = new Color(0.8f, 0.6f, 0.4f); 
                _skriptCam.clearFlags = CameraClearFlags.SolidColor;
                _skriptCam.cullingMask = -1; 
                
                GameObject lightObj = new GameObject("Light");
                lightObj.transform.SetParent(_skriptRoot.transform);
                Light l = lightObj.AddComponent<Light>();
                l.type = LightType.Directional;
                lightObj.transform.localRotation = Quaternion.Euler(50, -30, 0);
            }

            _skriptInMenu = true;
            _skriptGameOver = false;
            _skriptScore = 0;
            ClearEnemies();
        }

        void CloseSkript()
        {
            _showSkript = false;
            ClearEnemies();
            if (_skriptRoot != null) Destroy(_skriptRoot);
            _skriptRoot = null;
        }

        void ClearEnemies()
        {
            foreach (var e in _skriptEnemies)
                if (e)
                    Destroy(e);
            _skriptEnemies.Clear();
        }

        void UpdateSkript()
        {
            if (!_showSkript || _skriptInMenu || _skriptGameOver || _skriptRoot == null) return;
            
            _skriptSpawnTimer -= Time.unscaledDeltaTime;
            if (_skriptSpawnTimer <= 0)
            {
                _skriptSpawnTimer = 2.0f - Mathf.Min(1.5f, _skriptScore * 0.05f);
                SpawnEnemy();
            }
            
            for (int i = _skriptEnemies.Count - 1; i >= 0; i--)
            {
                if (_skriptEnemies[i] == null)
                {
                    _skriptEnemies.RemoveAt(i);
                    continue;
                }

                Transform t = _skriptEnemies[i].transform;
                t.LookAt(_skriptCam.transform);
                t.Translate(Vector3.forward * Time.unscaledDeltaTime * (5f + (_skriptScore * 0.2f)));

                if (Vector3.Distance(t.position, _skriptCam.transform.position) < 1.0f)
                {
                    _skriptGameOver = true;
                    _audioSource.PlayOneShot(_sfxTOver);
                }
            }
        }

        void SpawnEnemy()
        {
            GameObject e = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            
            e.transform.SetParent(_skriptRoot.transform);

            float angle = UnityEngine.Random.Range(0f, 360f);
            float dist = 20f;
            Vector3 pos = new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad) * dist, 0,
                Mathf.Cos(angle * Mathf.Deg2Rad) * dist);
            e.transform.localPosition = pos;
            
            var rend = e.GetComponent<Renderer>();
            if (rend) rend.material.color = Color.red;

            _skriptEnemies.Add(e);
        }

        void DrawSkriptContent()
        {
            Rect r = GUILayoutUtility.GetRect(780, 500);

            if (_skriptInMenu)
            {
                GUI.DrawTexture(r, _texBlack);
                DrawCenteredText(r.center.x, r.center.y - 50, "Skript: Adventures in Argentina", 24, Color.white, true);
                if (GUI.Button(new Rect(r.center.x - 60, r.center.y + 20, 120, 40), "START"))
                {
                    _skriptInMenu = false;
                    _skriptScore = 0;
                    _skriptGameOver = false;
                }

                return;
            }

            if (_skriptRT != null)
            {
                GUI.DrawTexture(r, _skriptRT);
            }
            
            GUI.Label(new Rect(r.center.x - 10, r.center.y - 10, 20, 20), "+",
                new GUIStyle(GUI.skin.label)
                    { fontSize = 20, normal = { textColor = Color.green }, alignment = TextAnchor.MiddleCenter });
            
            GUI.Label(new Rect(r.x + 10, r.y + 10, 200, 30), "Kills: " + _skriptScore,
                new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold });

            if (_skriptGameOver)
            {
                DrawCenteredText(r.center.x, r.center.y, "GAME OVER", 40, Color.red, true);
                if (GUI.Button(new Rect(r.center.x - 60, r.center.y + 50, 120, 40), "RETRY"))
                {
                    ClearEnemies();
                    _skriptGameOver = false;
                    _skriptScore = 0;
                }
            }
            else
            {
                if (Event.current.type == EventType.MouseDrag && r.Contains(Event.current.mousePosition))
                {
                    float rotX = Event.current.delta.x * 2.0f; 
                    if (_skriptCam != null)
                    {
                        _skriptCam.transform.Rotate(0, rotX, 0);
                    }
                }

                if (Event.current.type == EventType.MouseDown && r.Contains(Event.current.mousePosition))
                {
                    Shoot(Event.current.mousePosition, r);
                    _audioSource.PlayOneShot(_sfxTDrop); 
                }
            }
        }

        void Shoot(Vector2 mousePos, Rect screenRect)
        {
            
            Ray ray = new Ray(_skriptCam.transform.position, _skriptCam.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                GameObject hitObj = hit.collider.gameObject;
                if (_skriptEnemies.Contains(hitObj))
                {
                    _skriptEnemies.Remove(hitObj);
                    Destroy(hitObj);
                    _skriptScore++;
                    _currentSouls += 1;
                }
            }
        }
    }
}

