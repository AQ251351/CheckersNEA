using CheckersNEA;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


    public class PlayerSetupScreen
    {
        public Player Player1 = new Player("Player 1", false);
        public Player Player2 = new Player("Player 2", true)    ;
        public bool IsSetupComplete { get; private set; } = false;

        private Texture2D _pixel;
        private SpriteFont _font;
        private int _activeTextBox = 0; // 0 = None, 1 = Player 1, 2 = Player 2
        private MouseState _prevMouseState;

        // UI Hitboxes
        private Rectangle _p1NameBox = new Rectangle(150, 100, 250, 40);
        private Rectangle _p1HumanRadio = new Rectangle(150, 160, 24, 24);
        private Rectangle _p1AIRadio = new Rectangle(280, 160, 24, 24);

        private Rectangle _p2NameBox = new Rectangle(150, 260, 250, 40);
        private Rectangle _p2HumanRadio = new Rectangle(150, 320, 24, 24);
        private Rectangle _p2AIRadio = new Rectangle(280, 320, 24, 24);

        private Rectangle _startButton = new Rectangle(150, 400, 250, 50);

        public PlayerSetupScreen(GameWindow window, Texture2D pixelTexture, SpriteFont font)
        {
            _pixel = pixelTexture;
            _font = font;

            // Subscribe to MonoGame's built-in text input event
            window.TextInput += OnTextInput;
        }

        private void OnTextInput(object sender, TextInputEventArgs e)
        {
            if (_activeTextBox == 0 || IsSetupComplete) return;

            Player target = _activeTextBox == 1 ? Player1 : Player2;

            if (e.Key == Keys.Back && target.getName().Length > 0)
            {
                target.setName(target.getName().Substring(0, target.getName().Length - 1));
            }
            else if (e.Key == Keys.Enter || e.Key == Keys.Tab)
            {
                _activeTextBox = 0; // Deselect box
            }
            else if (!char.IsControl(e.Character) && target.getName().Length < 15)
            {
                target.setName(target.getName() + e.Character);
            }
        }

        public void Update()
        {
            MouseState mouse = Mouse.GetState();
            bool clicked = mouse.LeftButton == ButtonState.Released && _prevMouseState.LeftButton == ButtonState.Pressed;

            if (clicked)
            {
                Point mousePos = mouse.Position;

                // Check Text Boxes
                if (_p1NameBox.Contains(mousePos)) _activeTextBox = 1;
                else if (_p2NameBox.Contains(mousePos)) _activeTextBox = 2;
                else _activeTextBox = 0;

                // Check Player 1 Radio Buttons
                if (_p1HumanRadio.Contains(mousePos)) Player1.setIsHuman(false);
                if (_p1AIRadio.Contains(mousePos)) Player1.setIsHuman(true);

                // Check Player 2 Radio Buttons
                if (_p2HumanRadio.Contains(mousePos)) Player2.setIsHuman(false);
                if (_p2AIRadio.Contains(mousePos)) Player2.setIsHuman(true);

                // Check Start Button
                if (_startButton.Contains(mousePos))
                {
                    // Fallback names if left blank
                    if (string.IsNullOrWhiteSpace(Player1.getName())) Player1.setName("Player 1");
                    if (string.IsNullOrWhiteSpace(Player2.getName())) Player2.setName("Player 2");

                    IsSetupComplete = true;
                }
            }

            _prevMouseState = mouse;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            // --- PLAYER 1 UI ---
            spriteBatch.DrawString(_font, "Player 1 Name:", new Vector2(150, 70), Color.White);
            DrawTextBox(spriteBatch, _p1NameBox, Player1.getName(), _activeTextBox == 1);
            DrawRadioButton(spriteBatch, _p1HumanRadio, "Human", !Player1.getIsHuman());
            DrawRadioButton(spriteBatch, _p1AIRadio, "AI", Player1.getIsHuman());

            // --- PLAYER 2 UI ---
            spriteBatch.DrawString(_font, "Player 2 Name:", new Vector2(150, 230), Color.White);
            DrawTextBox(spriteBatch, _p2NameBox, Player2.getName(), _activeTextBox == 2);
            DrawRadioButton(spriteBatch, _p2HumanRadio, "Human", !Player2.getIsHuman());
            DrawRadioButton(spriteBatch, _p2AIRadio, "AI", Player2.getIsHuman());

            // --- START BUTTON ---
            spriteBatch.Draw(_pixel, _startButton, Color.DarkGreen);
            spriteBatch.DrawString(_font, "START GAME", new Vector2(_startButton.X + 65, _startButton.Y + 12), Color.White);
        }

        private void DrawTextBox(SpriteBatch sb, Rectangle rect, string text, bool isSelected)
        {
            // Border highlight if selected
            Rectangle border = new Rectangle(rect.X - 2, rect.Y - 2, rect.Width + 4, rect.Height + 4);
            sb.Draw(_pixel, border, isSelected ? Color.Yellow : Color.Gray);
            sb.Draw(_pixel, rect, Color.Black);

            string displayText = isSelected ? text + "|" : text;
            sb.DrawString(_font, displayText, new Vector2(rect.X + 8, rect.Y + 8), Color.White);
        }

        private void DrawRadioButton(SpriteBatch sb, Rectangle rect, string label, bool isChecked)
        {
            // Outer box
            sb.Draw(_pixel, rect, Color.White);

            // Inner fill (simulates a radio button dot)
            Rectangle inner = new Rectangle(rect.X + 4, rect.Y + 4, rect.Width - 8, rect.Height - 8);
            sb.Draw(_pixel, inner, isChecked ? Color.LimeGreen : Color.Black);

            sb.DrawString(_font, label, new Vector2(rect.Right + 10, rect.Y), Color.White);
        }
    }

