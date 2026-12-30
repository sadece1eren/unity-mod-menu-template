using UnityEngine;

namespace YourMenuName
{
    public class Mod : MonoBehaviour
    {
        // ---------- Settings ----------
        private const string Title = "YAPYAP Menu V 1.0";
        private const KeyCode ToggleKey = KeyCode.PageUp;
        private const KeyCode UnloadKey = KeyCode.End;
        private const int WindowId = 84213; // any number that no other window uses

        // To add a tab: add its name here, then add a case in DrawWindow()
        private static readonly string[] TabNames = { "Menu 1", "Menu 2" };

        // ---------- Your toggles ----------
        private bool loop1;
        private bool loop2;
        private bool loop3;

        // ---------- Menu state ----------
        private readonly MenuTheme theme = new MenuTheme();
        private Rect windowRect = new Rect(0f, 0f, 480f, 430f);
        private Vector2 scroll;
        private int selectedTab;
        private bool menuOpen;

        // The game's own cursor state, restored when the menu closes
        private CursorLockMode savedLockState;
        private bool savedCursorVisible;

        private void Start()
        {
            windowRect.center = new Vector2(Screen.width / 2f, Screen.height / 2f);
            SetMenuOpen(true);
        }

        private void Update()
        {
            if (Input.GetKeyDown(ToggleKey))
                SetMenuOpen(!menuOpen);

            if (Input.GetKeyDown(UnloadKey))
            {
                Loader.Unload();
                return;
            }

            RunLoops();
        }

        // ---------- Your code: runs every frame while a toggle is on ----------
        private void RunLoops()
        {
            if (loop1)
            {
                // loop 1 code
            }

            if (loop2)
            {
                // loop 2 code
            }

            if (loop3)
            {
                // loop 3 code
            }
        }

        // ---------- Your code: what each tab shows ----------
        private void DrawTab1()
        {
            GUILayout.Label("Actions", theme.Header);
            GUILayout.BeginHorizontal();
            if (Button("Button 1"))
            {
                // runs once per click
            }
            if (Button("Button 2"))
            {
                // runs once per click
            }
            if (Button("Button 3"))
            {
                // runs once per click
            }
            GUILayout.EndHorizontal();

            GUILayout.Label("Loops", theme.Header);
            loop1 = GUILayout.Toggle(loop1, " Loop 1");
            loop2 = GUILayout.Toggle(loop2, " Loop 2");
            loop3 = GUILayout.Toggle(loop3, " Loop 3");
        }

        private void DrawTab2()
        {
            GUILayout.Label("Menu 2", theme.Header);
            // add whatever you want here
        }

        // ---------- Menu internals: you rarely need to change these ----------
        private void OnGUI()
        {
            if (!menuOpen)
                return;

            theme.Build(); // only does work the first time
            windowRect = GUI.Window(WindowId, windowRect, DrawWindow, Title, theme.Window);

            // Keep the window on screen
            windowRect.x = Mathf.Clamp(windowRect.x, 0f, Mathf.Max(0f, Screen.width - windowRect.width));
            windowRect.y = Mathf.Clamp(windowRect.y, 0f, Mathf.Max(0f, Screen.height - windowRect.height));
        }

        private void DrawWindow(int id)
        {
            selectedTab = GUILayout.Toolbar(selectedTab, TabNames, theme.Button, GUILayout.Height(30f));

            scroll = GUILayout.BeginScrollView(scroll);
            switch (selectedTab)
            {
                case 0: DrawTab1(); break;
                case 1: DrawTab2(); break;
            }
            GUILayout.EndScrollView();

            GUILayout.Label(ToggleKey + ": show/hide     " + UnloadKey + ": unload");

            GUI.DragWindow(); // must stay last, or it blocks the buttons
        }

        private bool Button(string text)
        {
            return GUILayout.Button(text, theme.Button, GUILayout.Width(140f), GUILayout.Height(45f));
        }

        private void SetMenuOpen(bool open)
        {
            if (menuOpen == open)
                return;

            menuOpen = open;

            if (open)
            {
                SaveCursor();
            }
            else
            {
                Cursor.lockState = savedLockState;
                Cursor.visible = savedCursorVisible;
            }
        }

        // LateUpdate runs after the game's Update, so the cursor stays free
        // even if the game locks it again every frame
        private void LateUpdate()
        {
            if (!menuOpen || (Cursor.lockState == CursorLockMode.None && Cursor.visible))
                return;

            SaveCursor();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void SaveCursor()
        {
            savedLockState = Cursor.lockState;
            savedCursorVisible = Cursor.visible;
        }

        private void OnDestroy()
        {
            SetMenuOpen(false);
            theme.Dispose();
        }
    }
}
