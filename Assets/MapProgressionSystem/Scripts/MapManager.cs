using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Map
{
    public class MapManager : MonoBehaviour
    {
        [Tooltip("Act 1, Act 2, ... in order. If empty, 'config' is used.")]
        public List<MapConfig> acts;

        public MapConfig config;
        public MapView view;

        public Map CurrentMap { get; private set; }

        private void Start()
        {
            if (PlayerPrefs.HasKey("Map"))
            {
                Map map = JsonConvert.DeserializeObject<Map>(PlayerPrefs.GetString("Map"));

                if (!view.allMapConfigs.Any(c => c != null && c.name == map.configName))
                {
                    Debug.LogWarning($"Saved map uses config '{map.configName}', which is not in MapView's All Map Configs. Generating a new map.");
                    GenerateNewMap();
                }
                else if (map.path.Any(p => p.Equals(map.GetBossNode().point)))
                {
                    GenerateNewMap(NextActConfig(map.configName));    // the boss was reached: start the next act
                }
                else
                {
                    CurrentMap = map;
                    view.ShowMap(map);
                }
            }
            else
            {
                GenerateNewMap();
            }
        }

        public void GenerateNewMap()
        {
            GenerateNewMap(acts != null && acts.Count > 0 ? acts[0] : config);
        }

        public void GenerateNewMap(MapConfig actConfig)
        {
            Map map = MapGenerator.GetMap(actConfig);
            CurrentMap = map;
            Debug.Log(map.ToJson());
            view.ShowMap(map);
        }

        MapConfig NextActConfig(string finishedConfigName)
        {
            if (acts == null || acts.Count == 0) return config;

            int index = acts.FindIndex(c => c != null && c.name == finishedConfigName);
            return acts[(index + 1) % acts.Count];
        }

        public void SaveMap()
        {
            if (CurrentMap == null) return;

            string json = JsonConvert.SerializeObject(CurrentMap, Formatting.Indented,
                new JsonSerializerSettings {ReferenceLoopHandling = ReferenceLoopHandling.Ignore});
            PlayerPrefs.SetString("Map", json);
            PlayerPrefs.Save();
        }

        public static void ClearSavedMap()
        {
            PlayerPrefs.DeleteKey("Map");
            PlayerPrefs.Save();
        }

        private void OnApplicationQuit()
        {
            SaveMap();
        }
    }
}
