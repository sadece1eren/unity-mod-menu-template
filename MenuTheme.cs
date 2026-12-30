using System.Collections.Generic;
using UnityEngine;

namespace YourMenuName
{
    // Colors and styles. Everything is created once and never touches the game's own GUI skin.
    public class MenuTheme
    {
        // ---------- Colors ----------
        private static readonly Color WindowColor = new Color32(0, 51, 102, 245);
        private static readonly Color ButtonColor = new Color32(0, 76, 143, 255);
        private static readonly Color HoverColor = new Color32(0, 102, 184, 255);
        private static readonly Color ActiveColor = new Color32(0, 133, 235, 255); // pressed button, selected tab

        public GUIStyle Window { get; private set; }
        public GUIStyle Button { get; private set; }
        public GUIStyle Header { get; private set; }

        private readonly List<Texture2D> textures = new List<Texture2D>();
        private bool built;

        // Call from OnGUI, because GUI.skin only works there
        public void Build()
        {
            if (built)
                return;
            built = true;

            Texture2D window = MakeTexture(WindowColor);
            Texture2D normal = MakeTexture(ButtonColor);
            Texture2D hover = MakeTexture(HoverColor);
            Texture2D active = MakeTexture(ActiveColor);

            Window = new GUIStyle(GUI.skin.window);
            Window.border = new RectOffset(0, 0, 0, 0);
            Window.padding = new RectOffset(12, 12, 30, 8);
            Window.contentOffset = new Vector2(0f, -22f); // title position
            Window.fontStyle = FontStyle.Bold;
            SetState(Window.normal, window);
            SetState(Window.onNormal, window); // "on" = window has focus

            Button = new GUIStyle(GUI.skin.button);
            Button.border = new RectOffset(0, 0, 0, 0);
            SetState(Button.normal, normal);
            SetState(Button.hover, hover);
            SetState(Button.active, active);
            SetState(Button.onNormal, active); // "on" = selected tab
            SetState(Button.onHover, active);
            SetState(Button.onActive, active);

            Header = new GUIStyle(GUI.skin.label);
            Header.fontStyle = FontStyle.Bold;
            Header.margin.top = 10;
        }

        public void Dispose()
        {
            foreach (Texture2D texture in textures)
                Object.Destroy(texture);

            textures.Clear();
            built = false;
        }

        private static void SetState(GUIStyleState state, Texture2D background)
        {
            state.background = background;
            state.textColor = Color.white;
        }

        private Texture2D MakeTexture(Color color)
        {
            Texture2D texture = new Texture2D(1, 1);
            texture.hideFlags = HideFlags.HideAndDontSave; // survives scene changes
            texture.SetPixel(0, 0, color);
            texture.Apply();
            textures.Add(texture);
            return texture;
        }
    }
}
