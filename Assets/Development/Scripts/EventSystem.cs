using System;

namespace Development.Scripts
{
    public static class EventSystem
    {
        public static event Action _magnet;

        public static void Magnet()
        {
            _magnet?.Invoke();
        }
    }
}