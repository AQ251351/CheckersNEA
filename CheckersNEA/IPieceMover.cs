using System.Collections.Generic;

namespace CheckersNEA
{
    internal interface IPieceMover
    {
        bool TakingMovePossible();
        List<TakingSquareHolder> TotalTakingMovesList { get; }
    }
}