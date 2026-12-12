using UnityEngine;
using UnityEngine.SceneManagement;

namespace OffsetLab.Tide
{
    public static class Route
    {
        public const string Folder = "Assets/OffsetLab/Course";
        public const string Bench = "Assets/OffsetLab/Generated/EquipmentBench.unity";
        public static readonly string[] Titles =
        {
            "Intake", "Breakwater", "Cargo bay", "Undertow", "Head pressure", "High tide",
            "Twin locks", "Rainfall", "Refraction", "Switchyard", "Updraft", "Daybreak"
        };

        public static string PathFor(int number) => number < 0 ? Bench :
            $"{Folder}/Scenes/{number:00}_{Titles[number].Replace(" ", "")}.unity";

        public static void Load(int number)
        {
            string path = PathFor(number);
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(path,
                new LoadSceneParameters(LoadSceneMode.Single));
#else
            SceneManager.LoadSceneAsync(path, LoadSceneMode.Single);
#endif
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            SceneManager.sceneLoaded -= ConnectBench;
            SceneManager.sceneLoaded += ConnectBench;
        }

        private static void ConnectBench(Scene scene, LoadSceneMode mode)
        {
            if (scene.path != Bench) return;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (!root.TryGetComponent(out ChamberManager manager)) continue;
                GameObject annex = Object.Instantiate(Resources.Load<GameObject>("TideAnnex"));
                SceneManager.MoveGameObjectToScene(annex, scene);
                annex.GetComponent<BenchLink>().manager = manager;
                ProjectorRig.Equip(manager.player);
                break;
            }
        }
    }
}
