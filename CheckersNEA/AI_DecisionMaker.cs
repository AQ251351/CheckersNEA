using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CheckersNEA
{
    
    internal class AIDecisionMaker
    {
        // Counts how many times the AI has been asked to choose a move.
        private int TurnCount { get; set; } = 0;
        private Square[,] BoardForMinimax { get; set; }
        public int Maxdepth { get; set; } = 3;
        public int currentdepth { get; set; } = 0;
        public (Square source, Square target) MakeDecision(bool PlayerOneTurn, IPieceMover ipieceMover, Square sourceSquare, Square targetSquare)
        {
            if (currentdepth == 0)
            {
                BoardForMinimax = BoardContainer.Board;
            }

            // If a taking move is possible, evaluate the taking moves and choose the best one.

            if (ipieceMover.TakingMovePossible())
            {
                var chosenTakingMove = TakingMoveEvaluator(ipieceMover.TotalTakingMovesList,PlayerOneTurn, ipieceMover);
                TurnCount++;
                return (chosenTakingMove.source, chosenTakingMove.target);
            }


            //If a takingmove is not possible , evaluate the standard moves and choose the best one.
            var chosenMove = StandardMoveEvaluation(PlayerOneTurn);
            // The way points will be awarded will change dynamically based on how far into the game it is.
            // This allows the Ai to play more principled defensive moves in the early game and more aggressive moves in the end game.
            TurnCount++;

            return (chosenMove.source, chosenMove.target);

        }
        private (Square source, Square target) TakingMoveEvaluator(List<TakingSquareHolder> takingMovesList, bool PlayerOneTurn, IPieceMover ipieceMover)
        {
            Square ChosenSource = null;
            Square Chosentarget = null; 
            int previousScore = -1000;

            //Evaluates every taking move.
            foreach (TakingSquareHolder takingMove in takingMovesList)
            {
                
                foreach (Square LandingSquare in takingMove.getTakingSquares())
                {
                    // Evaluate the taking move and assign a score to it.
                    int scoreofmove = 0;
                    scoreofmove += EvaluateCenteringOfMove(takingMove.targetSquare, LandingSquare, TurnCount);
                    scoreofmove += Advancementofmove(takingMove.targetSquare, LandingSquare, TurnCount);
                    currentdepth++;
                    if(PlayerOneTurn)
                    { 
                        PlayerOneTurn = false;
                    }
                    else
                    {
                        PlayerOneTurn = true;
                    }
                    MakeDecision(PlayerOneTurn, ipieceMover, takingMove.targetSquare, LandingSquare);
                    if (scoreofmove > previousScore)
                    {
                        // If the score of the cuurent taking move is higher than the previous best score it becomes the new best move.
                        previousScore = scoreofmove;
                        ChosenSource = takingMove.targetSquare;
                        Chosentarget = LandingSquare;
                        scoreofmove = 0;

                    }
                }
            }
            return (ChosenSource, Chosentarget);
        }
        private (Square source, Square target) StandardMoveEvaluation(bool PlayerOneTurn)
        {
      
            // Stores each candidate as its starting square and destination square.
            var possibleMoves = new List<(Square source, Square target)>();
            // Check each board square for a piece that can make a move.
            foreach (Square s in BoardContainer.Board)
            {
                int direction = PlayerOneTurn ? 1 : -1;
                if (IsPieceMoveable(s, PlayerOneTurn))
                {
                    if (s.Man.IsKing == false)
                    {
                        possibleMoves = ValidAiMoves(s, possibleMoves, direction);
                    }
                    else
                    {
                        possibleMoves = ValidAiMoves(s, possibleMoves, direction);
                        direction *= -1;
                        possibleMoves = ValidAiMoves(s, possibleMoves, direction);
                    }
                    
                }
            }
            // Add positional score contributions from each candidate move.
            int scoreofmove = 0;
            var chosenMove = (source: (Square)null, target: (Square)null);
            if (possibleMoves != null && possibleMoves.Count > 0)
            {
                chosenMove = possibleMoves[0];
            }

            int previousScore = -1000; 
            for (int i = 0; i < possibleMoves.Count; i++)
            {
                var move = possibleMoves[i];

                scoreofmove += EvaluateCenteringOfMove(move.source, move.target, TurnCount);
                scoreofmove += Advancementofmove(move.source, move.target, TurnCount);
                scoreofmove += DefensiveScoreOfMove(move.source, move.target);
                if (scoreofmove > previousScore)
                {
                    previousScore = scoreofmove;
                    chosenMove = possibleMoves[i];
                }
                previousScore = scoreofmove;
                scoreofmove = 0;
            }
            return chosenMove;
        }
        private int DefensiveScoreOfMove(Square source, Square target)
        {
            // Evaluates the defensive score of a move based on the source and target squares.
            // A move that results in the position being less defensibliy sound will have a low score.
            // A move that protects another piece will have a higher score.
            int scoreofmove = 0;
            scoreofmove += SourceSquareEvaluator(source);
            scoreofmove += TargetSquareEvaluator(target);
            return scoreofmove;
        }
        private int SourceSquareEvaluator(Square source)
        {
            int scoreofmove = 0;

            return 0;
        }
        private int TargetSquareEvaluator(Square target)
        {
            return 0;
        }
        private List<(Square source, Square target)> ValidAiMoves(Square s,List<(Square source, Square target)> possibleMoves, int direction)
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
            return possibleMoves;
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
