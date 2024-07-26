using System;

namespace Development.Scripts
{
    public static class EventSystem
    {
        public static event Action _magnet;
        public static event Action _updateMoves;
        public static event Action<int> _upGradeMoves;

        public static void Magnet()
        {
            _magnet?.Invoke();
        }

       public static void UpdateMoves()
        {
            _updateMoves?.Invoke();
        }

        public static void UpGradeMoves(int number)
        {
            _upGradeMoves?.Invoke(number);
        }
    }
}