namespace CheckersNEA
{
    /************************************************************
     * Class: Square
     * 
     * This class represents a square on the checkers board. 
     * 
     ***********************************************************/
    
    public class Square
    {
        public enum SquareColour
        { 
            Black, Yellow, Red, Green
        }
        public SquareColour ColourOfSquare { set; get; }
        // each square will hold its own x and y postiton within the array. Square position will never change in the board, so we can make these properties read-only.
        public int column { get; set; }
        public int row { get; set; }
        public Piece Man { get; set; }

        /************************************************************
         * Constructor: Square
         * 
         * This constructor initializes the square with its colour.
         * The Man piece is set to null, indicating that there is no piece on the square initially.
         * The colour is set where true indicates a dark square and false indicates a light square.
         ***********************************************************/
        public Square (SquareColour c, int x, int y)
        {
            ColourOfSquare = c;
            Man = null;
            column = x;
            row = y;
        }
        

    }
} 