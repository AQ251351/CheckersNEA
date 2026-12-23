using CheckersNEA;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Threading.Tasks;

namespace CheckersNEA
{
    /**
     * PlayerSetupScreen class handles the UI for setting up players before the game starts.
     * It allows users to input player names and select whether each player is human or AI.
     */
    internal class PlayerSetupScreen
    {
        public Player Player1 = new("Player 1", false);
        public Player Player2 = new("Player 2", true);
        public bool IsSetupComplete { get; private set; } = false;

        private Texture2D _pixel;
        private SpriteFont _font;
        private int _activeTextBox = 0; // 0 = None, 1 = Player 1, 2 = Player 2
        private MouseState _prevMouseState;

        // UI Hitboxes Player 1
        private Rectangle _p1NameBox = new Rectangle(150, 100, 250, 40);
        private Rectangle _p1HumanRadio = new Rectangle(150, 160, 24, 24);
        private Rectangle _p1AIRadio = new Rectangle(280, 160, 24, 24);

        // UI Hitboxes Player 2
        private Rectangle _p2NameBox = new Rectangle(150, 260, 250, 40);
        private Rectangle _p2HumanRadio = new Rectangle(150, 320, 24, 24);
        private Rectangle _p2AIRadio = new Rectangle(280, 320, 24, 24);

        private Rectangle _startButton = new Rectangle(150, 400, 250, 50);

        /**********************************************
         * Constructor for PlayerSetupScreen.
         * @param window The GameWindow to subscribe to text input events.
         * @param pixelTexture A 1x1 pixel texture used for drawing UI elements.
         * @param font The SpriteFont used for rendering text.
         ********************************************/
        public PlayerSetupScreen(GameWindow window, Texture2D pixelTexture, SpriteFont font)
        {
            _pixel = pixelTexture;
            _font = font;

            // Subscribe to MonoGame's built-in text input event
            window.TextInput += OnTextInput;
        }

        /***********************************************
         * Handles text input events for the player name text boxes.
         * @param sender The source of the event.
         * @param e The TextInputEventArgs containing information about the input.
         ***********************************************/
        private void OnTextInput(object sender, TextInputEventArgs e)
        {
            // If no text box is active or setup is complete, ignore input and return.
            if (_activeTextBox == 0 || IsSetupComplete)
            {
                return;
            }

            // determine which player is currently active based on the active text box
            Player target = _activeTextBox == 1 ? Player1 : Player2;

            // if the backspace key is pressed and the name is not empty, remove the last character
            if (e.Key == Keys.Back &&
                target.getName().Length > 0)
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

        /*************************************************
         * Updates the player setup screen, handling mouse clicks and interactions with UI elements.
         *************************************************/

        public void Update()
        {
            MouseState mouse = Mouse.GetState();

            // Detect a mouse click (left button released after being pressed)
            bool mouseClicked = (mouse.LeftButton == ButtonState.Released &&
                            _prevMouseState.LeftButton == ButtonState.Pressed);

            if (mouseClicked)
            {
                Point mousePos = mouse.Position;

                // Check Text Boxes against mouse position to determine which box is active
                if (_p1NameBox.Contains(mousePos))
                {
                    _activeTextBox = 1;
                }
                else if (_p2NameBox.Contains(mousePos))
                {
                    _activeTextBox = 2;
                }
                else
                {
                    _activeTextBox = 0;
                }

                // Check Player 1 Radio Buttons
                if (_p1HumanRadio.Contains(mousePos))
                {
                    Player1.setIsHuman(true);                    
                }

                if (_p1AIRadio.Contains(mousePos))
                {
                    Player1.setIsHuman(false);
                }

                // Check Player 2 Radio Buttons
                if (_p2HumanRadio.Contains(mousePos))
                {
                    Player2.setIsHuman(true);
                }

                if (_p2AIRadio.Contains(mousePos))
                {
                    Player2.setIsHuman(false);
                }

                // Check Start Button
                if (_startButton.Contains(mousePos))
                {
                    if (validateEntries())
                    {
                        // Mark setup as complete, allowing the game to proceed
                        IsSetupComplete = true;
                    }
                }
            }

            _prevMouseState = mouse;
        }

        /*************************************************
         * Validates the player entries to ensure they meet the required conditions.
         * @return True if the entries are valid; otherwise, false.
         *************************************************/
        private bool validateEntries()
        {
            if (Player1.getName() == Player2.getName())
            {
                // display a message or handle the case where both players have the same name
                // do not allow it.
                ShowInvalidInputPopup("Both players cannot have the same name. Please choose different names.");
                return false;

            }
            if (!Player1.getIsHuman() && !Player2.getIsHuman())
            {
                // display a message saying that both players cannot be AI and
                // do not allow it.
                ShowInvalidInputPopup("Both players cannot be AI. Please select at least one human player.");
                return false;
            }
            // Fallback names if left blank
            if (string.IsNullOrWhiteSpace(Player1.getName()))
            {
                Player1.setName("Player 1");
            }
            if (string.IsNullOrWhiteSpace(Player2.getName()))
            {
                Player2.setName("Player 2");
            }
            return true;

        }

        /*******************************************************************
         * Draws the player setup UI, including text boxes for names, radio buttons for player types, and the start button.
         * @param spriteBatch The SpriteBatch used for drawing.
         * 
         ******************************************************************/
        public void Draw(SpriteBatch spriteBatch)
        {
            // --- PLAYER 1 UI ---
            spriteBatch.DrawString(_font, "Player 1 Name:", new Vector2(150, 70), Color.White);
            DrawTextBox(spriteBatch, _p1NameBox, Player1.getName(), _activeTextBox == 1);
            DrawRadioButton(spriteBatch, _p1HumanRadio, "Human", Player1.getIsHuman());
            DrawRadioButton(spriteBatch, _p1AIRadio, "AI", !Player1.getIsHuman());

            // --- PLAYER 2 UI ---
            spriteBatch.DrawString(_font, "Player 2 Name:", new Vector2(150, 230), Color.White);
            DrawTextBox(spriteBatch, _p2NameBox, Player2.getName(), _activeTextBox == 2);
            DrawRadioButton(spriteBatch, _p2HumanRadio, "Human", Player2.getIsHuman());
            DrawRadioButton(spriteBatch, _p2AIRadio, "AI", !Player2.getIsHuman());

            // --- START BUTTON ---
            spriteBatch.Draw(_pixel, _startButton, Color.DarkGreen);
            spriteBatch.DrawString(_font, "START GAME", new Vector2(_startButton.X + 65, _startButton.Y + 12), Color.White);
        }

        /********************************************************
         * Draws a text box with the specified properties.
         * @param sb The SpriteBatch to draw with.
         * @param rect The rectangle representing the text box's bounds.
         * @param text The text to display inside the text box.
         * @param isSelected Whether the text box is currently selected (active).
         ********************************************************/
        private void DrawTextBox(SpriteBatch sb, Rectangle rect, string text, bool isSelected)
        {
            // Border highlight if selected
            Rectangle border = new Rectangle(rect.X - 2, rect.Y - 2, rect.Width + 4, rect.Height + 4);
            sb.Draw(_pixel, border, isSelected ? Color.Yellow : Color.Gray);
            sb.Draw(_pixel, rect, Color.Black);

            string displayText = isSelected ? text + "|" : text;
            sb.DrawString(_font, displayText, new Vector2(rect.X + 8, rect.Y + 8), Color.White);
        }

        /***********************************************************
         * Draws a radio button with the specified properties.
         * @param sb The SpriteBatch to draw with.
         * @param rect The rectangle representing the radio button's bounds.
         * @param label The label for the radio button.
         * @param isChecked Whether the radio button is checked.
         ***********************************************************************/
        private void DrawRadioButton(SpriteBatch sb, Rectangle rect, string label, bool isChecked)
        {
            // Outer box
            sb.Draw(_pixel, rect, Color.White);

            // Inner fill (simulates a radio button dot)
            Rectangle inner = new Rectangle(rect.X + 4, rect.Y + 4, rect.Width - 8, rect.Height - 8);
            sb.Draw(_pixel, inner, isChecked ? Color.LimeGreen : Color.Black);

            sb.DrawString(_font, label, new Vector2(rect.Right + 10, rect.Y), Color.White);
        }

        /***************************************************************
         * Displays a popup message indicating invalid input.
         * @param message The message to display in the popup.
         ***********************************************************************/
        private async Task ShowInvalidInputPopup(String message)
        {
            // MessageBox.Show is asynchronous and returns the index of the clicked button
            var buttons = new[] { "OK" };

            int? result = await MessageBox.Show(
                "Invalid Details",
                message,
                buttons
            );
        }
    }
}