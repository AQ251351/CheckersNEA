using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using static CheckersNEA.Square;
using static System.Net.Mime.MediaTypeNames;

namespace CheckersNEA
{
    /************************************************************
     * Class: CheckersGame
     * 
     * This class represents the game of checkers.
     * It is derived from the Game class provided by the MonoGame framework.
     ***********************************************************/
    public class CheckersGame : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private Texture2D _texture;
        private BoardContainer checkersGame;

        private InputHandler handleinput;
        private Texture2D _lightSquare;
        private Texture2D _darkSquare;
        private Texture2D _lightPiece;
        private Texture2D _darkPiece;
        private Texture2D _lightPieceKing;
        private Texture2D _darkPieceKing;

        private Texture2D _highlightSquare;

        // Variables for Player Setup Screen
        private Texture2D _pixel;
        private SpriteFont _font;
        private PlayerSetupScreen _setupScreen;

        private  float _timer = 0f;
        private  float _delayInSeconds = 0.5f; // Adjust this value for the desired delay
        private bool _isWaiting = false; // Flag to indicate if we are waiting


        /*****************************************************
         * Constructor: CheckersGame
         * 
         * Default constructor for the CheckersGame class. 
         * 
         ********************************************************/

        public CheckersGame()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        /*****************************************************
         * Method: Initialize
         * 
         * Monogame dedicated place for additional configuration and initializations.
         ********************************************************/
        protected override void Initialize()
        {
            _graphics.PreferredBackBufferHeight = 640;
            _graphics.PreferredBackBufferWidth = 1000;
            _graphics.ApplyChanges();
            checkersGame =  new BoardContainer();
            handleinput = new InputHandler();

            base.Initialize();
        }

        /*****************************************************
         * Method: LoadContent
         * 
         * The place for asset management. 
         * Here you can load textures, and other game assets
         ********************************************************/
        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // use this.Content to load your game content here
            _texture = new Texture2D(GraphicsDevice,1,1);
            _texture.SetData(new[] { Color.White });

            // First we capture players info. 
            // Create a 1x1 white texture for drawing rectangles
            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });

            // DefontFont is in the Content.mgcb
            _font = Content.Load<SpriteFont>("DefaultFont");

            _setupScreen = new PlayerSetupScreen(Window, _pixel, _font);

            _lightPiece = Content.Load<Texture2D>("LightPiece");
            _darkPiece = Content.Load<Texture2D>("DarkPiece");
            _lightPieceKing = Content.Load<Texture2D>("LightPieceKing");
            _darkPieceKing = Content.Load<Texture2D>("DarkPieceKing");

        }

        /*****************************************************
         * Method: Update
         * 
         * This method is called every frame and is used to update the game state.
         * It handles input and game logic within monogame's game loop
         ********************************************************/
        protected override void Update(GameTime gameTime)
        {
            if (_isWaiting)
            {
                _timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

                if (_timer >= _delayInSeconds)
                {
                    _timer = 0f;
                    _isWaiting = false; // Timer is done!
                }

                // Exit Update early so nothing below this runs while waiting
                return;

            }
            bool playerDetailsComplete = _setupScreen.IsSetupComplete;

            // If the setup screen is not complete, update it. Otherwise, handle game input which is the main game logic.
            if (! playerDetailsComplete)
            {
                _setupScreen.Update();
                playerDetailsComplete = _setupScreen.IsSetupComplete;

                if (playerDetailsComplete)
                {
                    // Setup is complete, initialize the game board with player details
                    checkersGame.InitializeBoard(_setupScreen.Player1, _setupScreen.Player2);
                    handleinput.StorePlayersDetails(_setupScreen.Player1, _setupScreen.Player2);
                }
            }
            else
            {
                if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
                    Keyboard.GetState().IsKeyDown(Keys.Escape))
                {
                   Exit();
                }
                // Main game logic goes here. Handle input and update the game state.                
                MouseState mouse = Mouse.GetState();

                Rectangle windowBounds = new Rectangle(0, 0, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);
                if (windowBounds.Contains(mouse.X, mouse.Y))
                {
                    if ( mouse.X < 640)
                    {

                        InputHandler.UserEventAction action = handleinput.HandleMouseEvent(mouse);

                        if (action == InputHandler.UserEventAction.INVALID_SELECTION)
                        {
                            // Fire and forget, or await if inside an async method
                            Task.Run(() => ShowInvalidInputPopup("You must select a piece that can take an opponent's piece."));
                        }
                        
                        else if (action == InputHandler.UserEventAction.MOVED_PIECE )
                        {

                            _isWaiting = true;
                            
                        }
                        

                    }
                }
            }
            


            base.Update(gameTime);

        }

        private async Task ShowInvalidInputPopup(String message)
        {
            // MessageBox.Show is asynchronous and returns the index of the clicked button
            var buttons = new[] { "OK" };

            int? result = await MessageBox.Show(
                "Invalid Input",
                message,
                buttons
            );
        }

       


        /*****************************************************
         * Method: Draw
         * 
         * This method is called every frame and is used to draw the game state.
         * It handles rendering within monogame's game loop
         ********************************************************/
        protected override void Draw(GameTime gameTime)
        {
            
            GraphicsDevice.Clear(Color.CornflowerBlue);

                        
            _spriteBatch.Begin();

            if (!_setupScreen.IsSetupComplete)
            {
                _setupScreen.Draw(_spriteBatch);
            }
            else
            {
                // Main game drawing method. Draw the board and pieces here.
                MainBoardDrawing();

                _spriteBatch.DrawString(
                    _font,
                    $"{_setupScreen.Player1.getName()}: {BoardContainer.PlayerOnePieces} pieces",
                    new Vector2(680, 100),
                    Color.White);
                _spriteBatch.DrawString(
                    _font,
                    $"{_setupScreen.Player2.getName()}: {BoardContainer.PlayerTwoPieces} pieces",
                    new Vector2(680, 150),
                    Color.White);

                if (handleinput.Winner != null)
                {
                    Rectangle box = new Rectangle(150, 330, 500, 130);
                    _spriteBatch.Draw(_pixel, box, Color.DarkSlateGray);

                    string message = handleinput.Winner + " wins!";
                    Vector2 textSize = _font.MeasureString(message);
                    Vector2 textPosition = new Vector2(
                        box.Center.X - textSize.X / 2,
                        box.Center.Y - textSize.Y / 2);

                    _spriteBatch.DrawString(_font, message, textPosition, Color.White);
                }
            }                      
                
            _spriteBatch.End();

            base.Draw(gameTime);
        }

        /*******************************************************
         * Method: MainBoardDrawing
         * 
         * This method is responsible for drawing the main game board and pieces.
         * It iterates through the board squares and draws them along with any pieces present.
         ********************************************************/
        private void MainBoardDrawing()
        {
            for (int row = 0; row < BoardContainer.BOARD_DIMENSION; row++)
            {
                for (int column = 0; column < BoardContainer.BOARD_DIMENSION; column++)
                {

                    int y = (row * BoardContainer.SQUARE_SIZE);
                    int x = (column * BoardContainer.SQUARE_SIZE);

                    Square square = BoardContainer.Board[row, column];

                    if (square.ColourOfSquare == SquareColour.Black)
                    {
                        _spriteBatch.Draw(_texture, new Rectangle(x, y, BoardContainer.SQUARE_SIZE, BoardContainer.SQUARE_SIZE), Color.Black);
                    }
                    else if (square.ColourOfSquare == SquareColour.Red)
                    {
                        _spriteBatch.Draw(_texture, new Rectangle(x, y, BoardContainer.SQUARE_SIZE, BoardContainer.SQUARE_SIZE), Color.Red);

                    }
                    else if (square.ColourOfSquare == SquareColour.Yellow)
                    {
                        _spriteBatch.Draw(_texture, new Rectangle(x, y, BoardContainer.SQUARE_SIZE, BoardContainer.SQUARE_SIZE), Color.Yellow);
                    }
                    else if (square.ColourOfSquare == SquareColour.Green)
                    {
                        _spriteBatch.Draw(_texture, new Rectangle(x, y, BoardContainer.SQUARE_SIZE, BoardContainer.SQUARE_SIZE), Color.Green);
                    }
                    // if there is a piece in the square 
                    if (square.Man != null)
                    {
                        // not dark piece means its white
                        if (!square.Man.IsDarkPiece)
                        {
                            
                            Rectangle destination = new Rectangle(x, y, BoardContainer.SQUARE_SIZE, BoardContainer.SQUARE_SIZE);
                            if (square.Man.IsKing)
                            {
                                _spriteBatch.Draw(_lightPieceKing, destination, Color.White);
                            }
                            else
                            {
                                _spriteBatch.Draw(_lightPiece, destination, Color.White);
                            }
                        }
                        else
                        {
                            Rectangle destination = new Rectangle(x, y, BoardContainer.SQUARE_SIZE, BoardContainer.SQUARE_SIZE);

                           
                            if (square.Man.IsKing)
                            {
                                _spriteBatch.Draw(_darkPieceKing, destination, Color.White);
                            }
                            else
                            {
                                _spriteBatch.Draw(_darkPiece, destination, Color.White);
                            }
                        }
                    }

                }
            }
        }
    }
}
