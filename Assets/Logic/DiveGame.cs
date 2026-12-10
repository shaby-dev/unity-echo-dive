using UnityEngine;

namespace EchoDive
{
    public sealed class DiveGame : MonoBehaviour
    {
        private static readonly Color Deep = new Color(.035f, .075f, .12f);
        private static readonly Color Cyan = new Color(.43f, .87f, .98f);
        private static readonly Color Coral = new Color(1f, .68f, .42f);
        private static readonly string[] Sites = { "Training Cavern", "Flooded Gallery", "Abyss Traverse" };
        private const string UnlockKey = "echo-dive.unlocked";
        private Dive dive;
        private bool isGuide, paused;
        private int unlocked;
        private GUIStyle heading, label, button;

        private void Awake()
        {
            useGUILayout = false;
            Application.targetFrameRate = 30;
            unlocked = Mathf.Clamp(PlayerPrefs.GetInt(UnlockKey), 0, Dive.LevelCount - 1);
            var camera = gameObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Deep;
        }

        private void Update()
        {
            if (dive == null || paused || dive.State != DiveState.Exploring) return;
            if (Input.GetKeyDown(KeyCode.UpArrow)) Swim(0, -1);
            else if (Input.GetKeyDown(KeyCode.DownArrow)) Swim(0, 1);
            else if (Input.GetKeyDown(KeyCode.LeftArrow)) Swim(-1, 0);
            else if (Input.GetKeyDown(KeyCode.RightArrow)) Swim(1, 0);
            else if (Input.GetKeyDown(KeyCode.Space)) dive.Ping();
            else if (Input.GetKeyDown(KeyCode.Escape)) paused = true;
        }

        private void OnApplicationPause(bool backgrounded)
        {
            if (backgrounded && dive?.State == DiveState.Exploring) paused = true;
        }

        private static string ScoreKey(int level) => "echo-dive.best." + level;

        private void Swim(int dx, int dy)
        {
            if (!dive.Swim(dx, dy) || dive.State != DiveState.Returned) return;
            unlocked = Mathf.Max(unlocked, Mathf.Min(Dive.LevelCount - 1, dive.Level + 1));
            PlayerPrefs.SetInt(UnlockKey, unlocked);
            PlayerPrefs.SetInt(ScoreKey(dive.Level), Mathf.Max(PlayerPrefs.GetInt(ScoreKey(dive.Level)), dive.Score));
            PlayerPrefs.Save();
        }

        private void OnGUI()
        {
            EnsureStyles();
            Rect safe = Screen.safeArea;
            float scale = Mathf.Min(safe.width / 1000, safe.height / 600);
            GUI.matrix = Matrix4x4.TRS(new Vector3(safe.center.x - 500 * scale, Screen.height - safe.center.y - 300 * scale, 0),
                Quaternion.identity, new Vector3(scale, scale, 1));
            Fill(new Rect(0, 0, 1000, 600), Deep);
            GUI.Label(new Rect(30, 18, 900, 53), "ECHO DIVE", heading);
            if (dive == null)
            {
                DrawHome();
                return;
            }
            GUI.Label(new Rect(31, 76, 940, 32),
                $"{Sites[dive.Level]}   /   OXYGEN {dive.Oxygen}   /   {(dive.HasSample ? "SAMPLE SECURED" : "FIND SAMPLE")}", label);
            DrawMap();
            if (paused || dive.State != DiveState.Exploring) DrawResult();
            else DrawControls();
        }

        private void DrawHome()
        {
            if (isGuide)
            {
                GUI.Label(new Rect(31, 110, 930, 35), "Tap the direction buttons or use the arrow keys to swim.", label);
                GUI.Label(new Rect(31, 150, 930, 35), "Sonar reveals nearby tiles and costs two units of oxygen.", label);
                GUI.Label(new Rect(31, 190, 930, 35), "Collect the sample, then return to the entrance with air to spare.", label);
                if (GUI.Button(new Rect(31, 274, 280, 66), "Back", button)) isGuide = false;
                return;
            }
            for (int i = 0; i < Sites.Length; i++)
            {
                GUI.enabled = i <= unlocked;
                if (GUI.Button(new Rect(31, 120 + 91 * i, 595, 67), $"{Sites[i]}   /   Best {PlayerPrefs.GetInt(ScoreKey(i))}", button))
                    dive = new Dive(i);
                GUI.enabled = true;
            }
            if (GUI.Button(new Rect(692, 120, 273, 67), "How to dive", button)) isGuide = true;
        }

        private void DrawMap()
        {
            if (Event.current.type != EventType.Repaint) return;
            float tile = Mathf.Min(620f / dive.Width, 454f / dive.Height);
            for (int y = 0; y < dive.Height; y++)
            for (int x = 0; x < dive.Width; x++)
            {
                Rect rect = new Rect(30 + x * tile, 124 + y * tile, tile - 2, tile - 2);
                char? cell = dive.Tile(x, y);
                Color color = cell == null ? new Color(.062f, .11f, .16f) :
                    cell == '#' ? new Color(.23f, .29f, .37f) : new Color(.12f, .35f, .49f);
                if (cell == 'S') color = new Color(.22f, .62f, .53f);
                if (cell == 'R' && !dive.HasSample) color = Coral;
                Fill(rect, color);
                if (x == dive.X && y == dive.Y)
                    Fill(new Rect(rect.x + 10, rect.y + 10, tile - 22, tile - 22), Cyan);
            }
        }

        private void DrawControls()
        {
            if (GUI.Button(new Rect(817, 121, 147, 51), "Pause", button)) paused = true;
            if (GUI.Button(new Rect(782, 203, 90, 58), "Up", button)) Swim(0, -1);
            if (GUI.Button(new Rect(683, 274, 90, 58), "Left", button)) Swim(-1, 0);
            if (GUI.Button(new Rect(782, 274, 90, 58), "Down", button)) Swim(0, 1);
            if (GUI.Button(new Rect(881, 274, 90, 58), "Right", button)) Swim(1, 0);
            if (GUI.Button(new Rect(683, 383, 288, 62), "Sonar  /  2 oxygen", button)) dive.Ping();
        }

        private void DrawResult()
        {
            bool returned = dive.State == DiveState.Returned;
            string title = paused ? "PAUSED" : returned ? "SAMPLE RECOVERED" : "OUT OF OXYGEN";
            GUI.Label(new Rect(681, 128, 300, 54), title, heading);
            if (returned) GUI.Label(new Rect(682, 191, 280, 34), $"Score {dive.Score}", label);
            if (paused && GUI.Button(new Rect(682, 244, 290, 56), "Resume", button)) paused = false;
            if (returned && dive.Level + 1 < Dive.LevelCount &&
                GUI.Button(new Rect(682, 244, 290, 56), "Next dive", button)) dive = new Dive(dive.Level + 1);
            if (GUI.Button(new Rect(682, 313, 290, 56), "Restart dive", button))
            {
                dive = new Dive(dive.Level);
                paused = false;
            }
            if (GUI.Button(new Rect(682, 382, 290, 56), "Dive select", button))
            {
                dive = null;
                paused = false;
            }
        }

        private void EnsureStyles()
        {
            if (heading != null) return;
            heading = new GUIStyle(GUI.skin.label) { fontSize = 27, fontStyle = FontStyle.Bold };
            heading.normal.textColor = Cyan;
            label = new GUIStyle(GUI.skin.label) { fontSize = 18 };
            label.normal.textColor = Color.white;
            button = new GUIStyle(GUI.skin.button) { fontSize = 18, fontStyle = FontStyle.Bold };
        }

        private static void Fill(Rect rect, Color color)
        {
            if (Event.current.type != EventType.Repaint) return;
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = old;
        }
    }
}
