using System;
using System.Collections.Generic;
using System.Linq;

namespace ConnectFour
{
    public class GameState
    {
        public int[] TheBoard { get; private set; } = new int[42];
        public int PlayerTurn => TheBoard.Count(x => x != 0) % 2 + 1;
        public int CurrentTurn { get; private set; } = 1;

        // 5번 링크 Board.razor가 요구하는 승리 상태(WinState) 추가
        public enum WinState
        {
            No_Winner = 0,
            Player1_Wins = 1,
            Player2_Wins = 2,
            Tie = 3
        }

        public void ResetBoard()
        {
            Array.Clear(TheBoard, 0, TheBoard.Length);
            CurrentTurn = 1;
        }

        // 5번 링크 Board.razor가 요구하는 반환값(landingRow) 추가
        public int PlayPiece(int column)
        {
            if (CheckForWin() != WinState.No_Winner) throw new ArgumentException("Game is over");
            if (TheBoard[column] != 0) throw new ArgumentException("Column is full");

            int landingSpot = column;
            while (landingSpot < 42 - 7 && TheBoard[landingSpot + 7] == 0)
            {
                landingSpot += 7;
            }

            TheBoard[landingSpot] = PlayerTurn;
            CurrentTurn++;

            return (landingSpot / 7) + 1;
        }

        public WinState CheckForWin()
        {
            if (TheBoard.Count(x => x != 0) == 42) return WinState.Tie;

            for (int row = 0; row < 6; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    int index = row * 7 + col;
                    if (TheBoard[index] != 0 && TheBoard[index] == TheBoard[index + 1] && TheBoard[index] == TheBoard[index + 2] && TheBoard[index] == TheBoard[index + 3])
                        return (WinState)TheBoard[index];
                }
            }

            for (int col = 0; col < 7; col++)
            {
                for (int row = 0; row < 3; row++)
                {
                    int index = row * 7 + col;
                    if (TheBoard[index] != 0 && TheBoard[index] == TheBoard[index + 7] && TheBoard[index] == TheBoard[index + 14] && TheBoard[index] == TheBoard[index + 21])
                        return (WinState)TheBoard[index];
                }
            }

            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    int index = row * 7 + col;
                    if (TheBoard[index] != 0 && TheBoard[index] == TheBoard[index + 8] && TheBoard[index] == TheBoard[index + 16] && TheBoard[index] == TheBoard[index + 24])
                        return (WinState)TheBoard[index];
                }
            }

            for (int row = 0; row < 3; row++)
            {
                for (int col = 3; col < 7; col++)
                {
                    int index = row * 7 + col;
                    if (TheBoard[index] != 0 && TheBoard[index] == TheBoard[index + 6] && TheBoard[index] == TheBoard[index + 12] && TheBoard[index] == TheBoard[index + 18])
                        return (WinState)TheBoard[index];
                }
            }

            return WinState.No_Winner;
        }
    }
}