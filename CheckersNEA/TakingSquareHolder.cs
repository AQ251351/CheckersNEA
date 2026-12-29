using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CheckersNEA
{
    /************************************************************
     * Class: TakingSquareHolder
     * 
     * This class is used to hold a target square and a list of squares that can be taken.
     * It is used in the game logic to determine valid moves and captures.
     ***********************************************************/
    internal class TakingSquareHolder
    {

      
        // property to hold the original square to be moved.
        public Square targetSquare {get; set; }

        //List of squares that can be moved to in order to take a piece.
        private List<Square> takingSquares = new List<Square>();

        public TakingSquareHolder(Square NewTargetSquare)
        {
            this.targetSquare = NewTargetSquare;
        }
        
       

        public List<Square> getTakingSquares()
        {
            return takingSquares;
        }       
        public void AddTakingSquares(List<Square> squares)
        {
            takingSquares.AddRange(squares);
        }

    }
}
