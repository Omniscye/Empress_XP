using UnityEngine;

namespace Empress.XP
{
    public partial class EmpressXPPlugin
    {
        private float _boconHunger;
        private float _boconHappy;
        private float _boconEnergy;
        private float _boconSaveTimer = 0f;

        void InitBocon()
        {
            _boconHunger = _boconHungerConfig.Value;
            _boconHappy = _boconHappyConfig.Value;
            _boconEnergy = _boconEnergyConfig.Value;
        }

        void UpdateBocon()
        {
            if (!_hasDownloadedBBD) return;

            float decay = Time.unscaledDeltaTime * 0.5f;
            _boconHunger = Mathf.Max(0, _boconHunger - decay);
            _boconHappy = Mathf.Max(0, _boconHappy - (decay * 0.8f));
            
            _boconEnergy = Mathf.Max(0, _boconEnergy - (decay * 0.3f));

            _boconSaveTimer += Time.unscaledDeltaTime;
            if (_boconSaveTimer > 10f)
            {
                _boconSaveTimer = 0;
                SaveBocon();
            }
        }

        void SaveBocon()
        {
            _boconHungerConfig.Value = _boconHunger;
            _boconHappyConfig.Value = _boconHappy;
            _boconEnergyConfig.Value = _boconEnergy;
            Config.Save();
        }

        void DrawBoconContent()
        {
            GUILayout.BeginVertical();
            
            Rect visRect = GUILayoutUtility.GetRect(200, 200);
            GUI.DrawTexture(visRect, _texWhite); 
            
            Color faceColor = (_boconHunger < 30 || _boconHappy < 30) ? Color.gray : new Color(1f, 0.6f, 0.8f);
            GUI.color = faceColor;
            GUI.DrawTexture(new Rect(visRect.x + 50, visRect.y + 50, 180, 150), _texIconBBD ?? _texIconGeneric, ScaleMode.ScaleToFit);
            GUI.color = Color.white;

            GUILayout.Space(10);
            DrawStatBar("Hunger", _boconHunger, Color.red);
            DrawStatBar("Happiness", _boconHappy, Color.green);
            DrawStatBar("Energy", _boconEnergy, Color.yellow);

            GUILayout.Space(10);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Feed")) { _boconHunger = Mathf.Min(100, _boconHunger + 15); _boconEnergy -= 2; }
            if (GUILayout.Button("Play")) { _boconHappy = Mathf.Min(100, _boconHappy + 15); _boconEnergy -= 5; _boconHunger -= 5; }
            if (GUILayout.Button("Sleep")) { _boconEnergy = Mathf.Min(100, _boconEnergy + 20); _boconHunger -= 2; }
            GUILayout.EndHorizontal();

            GUILayout.EndVertical();
        }

        void DrawStatBar(string label, float value, Color c)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, GUILayout.Width(70));
            Rect r = GUILayoutUtility.GetRect(150, 20);
            GUI.DrawTexture(r, _texBlack);
            GUI.DrawTexture(new Rect(r.x+1, r.y+1, r.width-2, r.height-2), _texWhite);
            GUI.color = c;
            GUI.DrawTexture(new Rect(r.x+1, r.y+1, (r.width-2) * (value/100f), r.height-2), _texWhite);
            GUI.color = Color.white;
            GUILayout.EndHorizontal();
        }
    }
}

