
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using static CheckersNEA.Square;

namespace CheckersNEA
{
    /************************************************************
     * Class: InputHandler
     * 
     * This class is responsible for handling mouse events in the checkers game.
     * It processes mouse events and updates the game state accordingly.
     ***********************************************************/
    internal class InputHandler : IPieceMover
    {
       //enum to hold possible direction values. direction will be relative to the players view not relative to checkers piece.
        
        private Square SquareSelected = null;
        private bool PlayerOneTurn;    
        private Player[] Players = new Player[2]   ;
        public List<TakingSquareHolder> TotalTakingMovesList { get; private set; }
        private AIDecisionMaker aiDecisionMaker;
        public string Winner { get; private set; }
        private bool WasLastTurnAI = false;
        public enum UserEventAction
        {
            INVALID_SELECTION, SELECTED_PIECE, MOVED_PIECE,
            NOTHING_TO_DO, AI_MOVED_PIECE,
        }
        //private bool squareChanged;
        /************************************************************
         * Constructor: InputHandler
         * 
         * This constructor initializes the InputHandler class.
         * It sets up the necessary configurations for handling user input.
         ***********************************************************/
        public InputHandler()
        {
            // CheckersGame is initialized and ready to play. Player one starts the game. He will be the dark pieces.
            // Player two will be the light pieces.
            PlayerOneTurn = true;
            aiDecisionMaker = new AIDecisionMaker();
        }

            /************************************************************
             * Method: handleMouseEvent
             * 
             * This method processes mouse events. It calculates the coordinates of the square that was clicked
             * and carries out the necessary actions based on the state of the square and what 
             * mouse event occurred. 
             ***********************************************************/
        
        public UserEventAction HandleMouseEvent(MouseState mouse)
        {
            //doesnt allow for any moves after a winner has been declared. This is to prevent any further moves being made after the game has ended.
            if (Winner != null)
            {
                return UserEventAction.NOTHING_TO_DO;
            }
            // divide by scale factor of the square to get the cooresponding array position.
            int columnPosition = mouse.X / BoardContainer.SQUARE_SIZE;
            int rowPosition= mouse.Y / BoardContainer.SQUARE_SIZE;
            //Find position in the array of the square that was clicked on and store it in a variable.

            if (isAiTurn() && !WasLastTurnAI && mouse.LeftButton != ButtonState.Pressed)
            {
                Square Aitargetsquare = null;
                (SquareSelected, Aitargetsquare) = aiDecisionMaker.MakeDecision(PlayerOneTurn, this, null,null);
                
                bool additionalcaptures = PieceMove(Aitargetsquare, TotalTakingMovesList);
                if (additionalcaptures)
                {
                    return UserEventAction.MOVED_PIECE;
                }
                WasLastTurnAI = true;
                if (!additionalcaptures && TakingMovePossible())
                {
                    if (TotalTakingMovesList.Count > 0)
                    {

                        // If the piece can make a taking move, we need to highlight the possible squares that it can move to.
                        foreach (TakingSquareHolder holder in TotalTakingMovesList)
                        {
                            // use a lambda expression to set the colour of all the squares in the list to green
                            holder.getTakingSquares().ForEach(s => s.ColourOfSquare = SquareColour.Green);
                        }


                    }
                }
                return UserEventAction.AI_MOVED_PIECE;

            }
            Square currentSquare = BoardContainer.Board[rowPosition, columnPosition];
            //runs when the left mouse button is pressed and the square clicked on is not a red square.
            //Red squares are not playable squares and should be ignored.
            if (mouse.LeftButton == ButtonState.Pressed  && currentSquare.ColourOfSquare != Square.SquareColour.Red && !isAiTurn())
            {
                
                // if no piece is currently highlighted 
                if (SquareSelected == null )
                {

                    // We also ensure the current square has a piece in it and that the piece is
                    // the correct colour for the current player.
                    if (currentSquare.Man != null &&
                        ((currentSquare.Man.IsDarkPiece && PlayerOneTurn) ||
                        (!currentSquare.Man.IsDarkPiece && !PlayerOneTurn)))
                    {
                        // If there are taking moves available, we need to check if the selected square is one of the squares that can make a taking move.
                        bool isTakingMoveSquare = false;
                        if (TotalTakingMovesList != null && TotalTakingMovesList.Count > 0)
                        {
                            
                            foreach (TakingSquareHolder holder in TotalTakingMovesList)
                            {
                                if (holder.targetSquare == currentSquare)
                                {
                                    isTakingMoveSquare = true;
                                    break;
                                }
                            }
                            if (!isTakingMoveSquare)
                            {
                                // If the selected square is not one of the squares that can make a taking move, we need to ignore the selection and return.
                                return UserEventAction.INVALID_SELECTION;
                            }
                        }
                        SquareSelected = CheckAndSelectChosenSquare(currentSquare, isTakingMoveSquare);

                        return UserEventAction.SELECTED_PIECE;
                    }

                }
                //if a piece is already selected, we want to move it to the new square
                //TODO: we will need to add some logic here to check if the move is valid before moving the piece

                else if (CheckerLogicManager.Instance.CheckIfMoveValid(BoardContainer.Board, SquareSelected, currentSquare, TotalTakingMovesList) && !isAiTurn())
                {

                    bool additionalcaptures = PieceMove(currentSquare, TotalTakingMovesList);
                    
                    WasLastTurnAI = false;
                    if (isAiTurn())
                    {
                        return UserEventAction.MOVED_PIECE; 
                    }
                    if (!additionalcaptures && TakingMovePossible())
                    {
                        if (TotalTakingMovesList.Count > 0)
                        {
                            
                            // If the piece can make a taking move, we need to highlight the possible squares that it can move to.
                            foreach (TakingSquareHolder holder in TotalTakingMovesList)
                            {
                                // use a lambda expression to set the colour of all the squares in the list to green
                                holder.getTakingSquares().ForEach(s => s.ColourOfSquare = SquareColour.Green);
                            }


                        }
                    }
                    
                }
            }
            
            return UserEventAction.NOTHING_TO_DO;

        }

        /******************************************************
         * Method: TakingMovePossible
         * 
         * This method checks if a taking move is possible for the current player.
         * It iterates through the board and checks each piece to see if it can make a taking move.
         * If it can it adds the possible taking moves to a list.
         * It returns true if a taking move is possible, and false otherwise.
         ***********************************************************/

        public bool TakingMovePossible()
        {
            // start by clearing the board of any previous taking moves that were highlighted.
            foreach (Square s in BoardContainer.Board)
            {
                if (s.ColourOfSquare == SquareColour.Green)
                {
                    s.ColourOfSquare = SquareColour.Black;
                }
            }

            TotalTakingMovesList = new List<TakingSquareHolder>();
            foreach (Square s in BoardContainer.Board)
            {
                if (s.Man != null)
                {
                    // Player 1 is dark pieces and player 2 is light pieces.
                    // This checks that the piece being checked is the correct colour for the current player.
                    if ((PlayerOneTurn && s.Man.IsDarkPiece) ||
                        (!PlayerOneTurn && !s.Man.IsDarkPiece))
                    {
                        List<Square> TakingMoves = CheckerLogicManager.Instance.CheckSelectedPieceCanTakeAPiece(BoardContainer.Board, s);
                        if (TakingMoves.Count > 0)
                        {
                            TakingSquareHolder newHolder = new TakingSquareHolder(s);
                            newHolder.AddTakingSquares(TakingMoves);
                            TotalTakingMovesList.Add(newHolder);
                        }
                    }
                        
                }
             
            }
           
            return (TotalTakingMovesList.Count > 0 ? true : false);
        }
        
      

        
        /************************************************************
         * Method: CheckAndSelectChosenSquare
         * Checks the chosen square is valid and then selects it
         ***********************************************************/
        Square CheckAndSelectChosenSquare (Square currentSquare, bool isTakingMoveSquare)
        {
            
            //Checks that square chosen has a piece in it.
            if (currentSquare.Man != null)
            {
                //Checks that the piece chosen is the colour of the player whose turn it is. If it is, then the square is highlighted and the piece is selected.
                if ((PlayerOneTurn && currentSquare.Man.IsDarkPiece) || 
                    (!PlayerOneTurn && !currentSquare.Man.IsDarkPiece))
                {
                    if (! isTakingMoveSquare &&
                        CheckerLogicManager.Instance.CheckSelectedPieceCanMove(BoardContainer.Board, currentSquare) == false)
                    {
                        return null;
                    }                    


                    //highlights square
                    currentSquare.ColourOfSquare = SquareColour.Yellow;

                    // saves current square as to be used later when moving the piece. 
                    
                    SquareSelected = currentSquare;

                    return SquareSelected;
                }
            }
            return null;
        }
        /************************************************************
         * Method: PieceMove
         * 
         * This method is responsible for moving a selected piece to a new square.
         * 
         ***********************************************************/
        bool PieceMove( Square newSquare, List<TakingSquareHolder> totalTakingMovesList)
        {
            bool captures = false;
            if (newSquare.Man == null && newSquare.ColourOfSquare != SquareColour.Red)
            {
                //as soon as the button is pressed the piece should be moved from the old position to the new position
                
                BoardContainer.Board[newSquare.row, newSquare.column].Man =  SquareSelected.Man;

                if (CheckerLogicManager.Instance.CheckIfPieceShouldBeKinged(BoardContainer.Board, newSquare))
                {
                    BoardContainer.Board[newSquare.row, newSquare.column].Man.IsKing = true;
                   
                }
                //  We want to change the colour of the previous square back to black if it was yellow
                if (SquareSelected.ColourOfSquare == SquareColour.Yellow)
                {
                    SquareSelected.ColourOfSquare = SquareColour.Black;
                }
                // If the move was a taking move, we need to remove the taken piece from the board.
                if (totalTakingMovesList != null && totalTakingMovesList.Count > 0)
                {
                    removePiecesFromBoard(newSquare, totalTakingMovesList);
                    
                    List <Square> RepeatedTakingMoves = CheckerLogicManager.Instance.CheckSelectedPieceCanTakeAPiece(BoardContainer.Board, newSquare);
                    if ( RepeatedTakingMoves.Count > 0)
                    {
                        captures = true;
                        TakingSquareHolder newHolder = new TakingSquareHolder(newSquare);
                        newHolder.AddTakingSquares(RepeatedTakingMoves);
                        TotalTakingMovesList = new List<TakingSquareHolder>();
                        TotalTakingMovesList.Add(newHolder);
                        foreach (TakingSquareHolder holder in TotalTakingMovesList)
                        {
                            // use a lambda expression to set the colour of all the squares in the list to green
                            holder.getTakingSquares().ForEach(s => s.ColourOfSquare = SquareColour.Green);
                        }
                        
                    }
                    else
                    {
                        TotalTakingMovesList = null;
                    }
                }

                // Now remove piece from the old square
                SquareSelected.Man = null;


                if (TotalTakingMovesList == null || TotalTakingMovesList.Count == 0)
                {
                    CheckIfGameOver();
                    if (PlayerOneTurn)
                    {
                        
                        PlayerOneTurn = false;
                    }
                    else
                    {
                        PlayerOneTurn = true;
                    }
                }
                
                //allows a new square to be selected after the piece has been moved.
                SquareSelected = null;
               
            }
            return captures;
        }

        private bool CheckIfGameOver()
        {
            
            if (PlayerOneTurn)
            {
                foreach (Square s in BoardContainer.Board)
                {
                    if (s.Man == null || s.ColourOfSquare == SquareColour.Red || s.Man.IsDarkPiece)
                    {
                        continue;
                    }
                    else if (CheckerLogicManager.Instance.CheckSelectedPieceCanMove(BoardContainer.Board, s) ||
                        (CheckerLogicManager.Instance.CheckSelectedPieceCanTakeAPiece(BoardContainer.Board, s).Count > 0))
                    {
                        return false;
                    }
                }
                Winner = Players[0].getName();
            }
            if (!PlayerOneTurn)
            {
                foreach (Square s in BoardContainer.Board)
                {
                    if (s.Man == null || s.ColourOfSquare == SquareColour.Red || !s.Man.IsDarkPiece)
                    {
                        continue;
                    }
                    else if (CheckerLogicManager.Instance.CheckSelectedPieceCanMove(BoardContainer.Board, s)||
                        (CheckerLogicManager.Instance.CheckSelectedPieceCanTakeAPiece(BoardContainer.Board, s).Count > 0))
                    {
                        return false;
                    }
                }
               Winner = Players[1].getName();
            }
            return true;
        }
        /************************************************************
         * Method: removePiecesFromBoard
         * 
         * This method is responsible for removing pieces from the board that have been taken.
         * It checks if the move was a taking move and removes the taken piece from the board.
         ***********************************************************/
        private void removePiecesFromBoard(Square newSquare, List<TakingSquareHolder> totalTakingMovesList)
        {
            foreach (TakingSquareHolder holder in totalTakingMovesList)
            {
                if (holder.targetSquare == SquareSelected)
                {
                    foreach (Square takenSquare in holder.getTakingSquares())
                    {
                        if (takenSquare == newSquare)
                        {
                            // Remove the taken piece from the board.

                            
                            // Remove the piece between the two squares from the board.
                            RemovePiecesBetweenTheSquares(SquareSelected, newSquare);


                            break;
                        }
                    }
                }
            }
           
        }

        private void RemovePiecesBetweenTheSquares(Square originalSquare, Square newSquare)
        {
            // Calculate the row and column of the square that is between the original square and the new square.
            // Then remove the piece from that square.
            int rowBetween = (originalSquare.row + newSquare.row) / 2;
            int columnBetween = (originalSquare.column + newSquare.column) / 2;

            Square capturedSquare = BoardContainer.Board[rowBetween, columnBetween];
            if (capturedSquare.Man != null)
            {
                if (capturedSquare.Man.IsDarkPiece)
                {
                    BoardContainer.PlayerOnePieces--;
                }
                else
                {
                    BoardContainer.PlayerTwoPieces--;
                }

                capturedSquare.Man = null;
            }

        }

        public void StorePlayersDetails(Player player1, Player player2)
        {
            // Store the player details in the Players array for later use.
            Players[0] = player1;
            Players[1] = player2;
        }


        /************************************************************
         * Method: isAiTurn
         * 
         * This method checks if it is the AI's turn to play.
         * It checks the current player's turn and whether the player is human or AI.
         * Returns true if it is the AI's turn, false otherwise.
         ***********************************************************/
        private bool isAiTurn ()
        {
            if (PlayerOneTurn && Players[0].getIsHuman() == false)
            {
                return true;
            }
            else if (!PlayerOneTurn && Players[1].getIsHuman() == false)        
            {
                return true;
            }
            return false;
        }
    }
}
