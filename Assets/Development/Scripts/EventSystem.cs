using System;

namespace Development.Scripts
{
    public static class EventSystem
    {
        public static event Action _magnet;
        public static event Action _stopMagnet;
        public static event Action _time;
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

      public  static void OnStopMagnet()
        {
            _stopMagnet?.Invoke();
        }

     public static void OnTime()
        {
            _time?.Invoke();
        }
    }
}