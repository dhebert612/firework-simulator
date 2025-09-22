using DrawingLibrary.Input;
using Microsoft.Xna.Framework.Input;

namespace DrawingLibrary.Input
{
    public class CustomKeyboard : ICustomKeyboard
    {
        private KeyboardState _current;
        private KeyboardState _previous;
        private static CustomKeyboard _instance;
        private CustomKeyboard()
        {
            _current = Keyboard.GetState();
            _previous = Keyboard.GetState();
        }
        public static CustomKeyboard Instance 
        {
            get 
            {
                if( _instance == null)
                {
                    _instance = new CustomKeyboard();
                }
                return _instance;
            } 
        }

        public bool IsKeyClicked(Keys key)
        {
            if (_current.IsKeyDown(key) && _previous.IsKeyUp(key))
            {
                return true;
            }
            return false;
        }

        public bool IsKeyDown(Keys key)
        {
            if (_current.IsKeyDown(key))
            {
                return true;
            }
            return false;
        }

        public void Update()
        {
            _previous = _current;
            _current = Keyboard.GetState();
        }
    }
}