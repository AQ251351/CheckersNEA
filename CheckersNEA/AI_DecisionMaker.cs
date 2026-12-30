using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CheckersNEA
{
    
    internal class AIDecisionMaker
    {
        // Counts how many times the AI has been asked to choose a move.
        private int TurnCount { get; set; } = 0;
        

        public (Square source, Square target) MakeDecision(bool PlayerOneTurn, IPieceMover ipieceMover)
        {
            
            if (ipieceMover.TakingMovePossible())
            {
                var chosenTakingMove = TakingMoveEvaluator(ipieceMover.TotalTakingMovesList);
                TurnCount++;
                return (chosenTakingMove.source, chosenTakingMove.target);
            }
            
                
            
            var chosenMove = StandardMoveEvaluation(PlayerOneTurn);
            TurnCount++;
            return (chosenMove.source, chosenMove.target);

        }
        private (Square source, Square target) TakingMoveEvaluator(List<TakingSquareHolder> takingMovesList)
        {
            Square ChosenSource = null;
            Square Chosentarget = null;
            int previousScore = -1000;
            foreach (TakingSquareHolder takingMove in takingMovesList)
            {
                foreach (Square LandingSquare in takingMove.getTakingSquares())
                {
                    // Evaluate the taking move and assign a score to it.
                    int scoreofmove = 0;
                    scoreofmove += EvaluateCenteringOfMove(takingMove.targetSquare, LandingSquare, TurnCount);
                    scoreofmove += Advancementofmove(takingMove.targetSquare, LandingSquare, TurnCount);
                    if (scoreofmove > previousScore)
                    {
                        ChosenSource = takingMove.targetSquare;
                        Chosentarget = LandingSquare;
                    }
                }
            }
            return (ChosenSource, Chosentarget);
        }
        private (Square source, Square target) StandardMoveEvaluation(bool PlayerOneTurn)
        {
            // Dark pieces move toward increasing row numbers; light pieces move the other way.
            int direction = PlayerOneTurn ? 1 : -1;

            // Stores each candidate as its starting square and destination square.
            var possibleMoves = new List<(Square source, Square target)>();
            // Check each board square for a piece that can make a move.
            foreach (Square s in BoardContainer.Board)
            {
                if (IsPieceMoveable(s, PlayerOneTurn))
                {

                    if (CheckerLogicManager.Instance.CheckDiagonalMoves(BoardContainer.Board, s, direction, 1))
                    {
                        Square possiblelandingsquare = BoardContainer.Board[s.row + direction, s.column + 1];
                        possibleMoves.Add((s, possiblelandingsquare));
                    }
                    if (CheckerLogicManager.Instance.CheckDiagonalMoves(BoardContainer.Board, s, direction, -1))
                    {
                        Square possiblelandingsquare = BoardContainer.Board[s.row + direction, s.column - 1];
                        possibleMoves.Add((s, possiblelandingsquare));
                    }
                }
            }
            // Add positional score contributions from each candidate move.
            int scoreofmove = 0;
            var chosenMove = possibleMoves[0];
            int previousScore = 0;
            for (int i = 0; i < possibleMoves.Count; i++)
            {
                var move = possibleMoves[i];

                scoreofmove += EvaluateCenteringOfMove(move.source, move.target, TurnCount);
                scoreofmove += Advancementofmove(move.source, move.target, TurnCount);
                if (scoreofmove > previousScore)
                {
                    chosenMove = possibleMoves[i];
                }
                previousScore = scoreofmove;
            }
            return chosenMove;
        }
        // Calculates a score adjustment based on how far into the game it is and the source row.
        private int Advancementofmove(Square source, Square target, int turnCount)
        {
            int advancementPoints = 0;

            if (turnCount < 15)
            {
                if ( source.row == 0 || source.row == 7)
                {
                    advancementPoints -= 20;        
                }
                else if (source.row == 1 || source.row == 6)
                {
                    advancementPoints -= 10;
                }
                else  
                {
                    advancementPoints += 10;
                }
                
            }
            return advancementPoints; 

        }
        // Rewards moves toward the center, with a multiplier that depends on the turn count.
        private int EvaluateCenteringOfMove(Square source, Square target, int turnCount)
        {
            int multiplier = 0;
            int CenteringPoints = 0;
            if (turnCount < 5)
            {
                 multiplier = 2;
            }
            if (source.column < 4 && target.column > source.column)
            {
                CenteringPoints += 20;
            }
            else if (source.column > 5 && target.column < source.column)
            {
                CenteringPoints += 20;
            }
            return CenteringPoints * multiplier;
        }

        // Checks whether the square contains a piece that the move rules allow to move.
        private bool IsPieceMoveable(Square s, bool PlayerOneTurn)
        {
            if (s.ColourOfSquare != Square.SquareColour.Red && s.Man != null)
            {
                if (PlayerOneTurn && s.Man.IsDarkPiece)
                {
                    if(CheckerLogicManager.Instance.CheckSelectedPieceCanMove(BoardContainer.Board, s))
                    {
                        return true;
                    }
                }
                if(!(PlayerOneTurn && !s.Man.IsDarkPiece))
                {
                    if (CheckerLogicManager.Instance.CheckSelectedPieceCanMove(BoardContainer.Board, s))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

    }
}
