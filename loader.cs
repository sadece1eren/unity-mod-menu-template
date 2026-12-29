using UnityEngine;

namespace YourMenuName // use the same namespace in every file
{
    // Your injector calls YourMenuName.Loader.Init
    public static class Loader
    {
        private static GameObject root;

        public static void Init()
        {
            if (root != null)
                return; // already loaded, don't create a second menu

            root = new GameObject("YourMenuName");
            Object.DontDestroyOnLoad(root);
            root.AddComponent<Mod>();
        }

        public static void Unload()
        {
            if (root == null)
                return;

            Object.Destroy(root); // Mod.OnDestroy does the cleanup
            root = null;
        }
    }
}
