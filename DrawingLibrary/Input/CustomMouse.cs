using DrawingLibrary.Graphics;
using DrawingLibrary.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace DrawingLibrary.Input
{
    public class CustomMouse : ICustomMouse
    {
        private MouseState _current;
        private MouseState _previous;
        private static CustomMouse _instance;
        public Point WindowPosition {
            get
            {
                return new Point(Mouse.GetState().X, Mouse.GetState().Y);
            }
        }

        private CustomMouse() 
        {
            _current = Mouse.GetState();
            _previous = Mouse.GetState();
        }

        public static CustomMouse Instance
        {
            get
            {
                if( _instance == null)
                {
                    _instance = new CustomMouse();
                }
                return _instance;
            }
        }

        public Vector2? GetScreenPosition(IScreen screen)
        { 
            Rectangle relativeScreen = screen.CalculateDestinationRectangle();
            int relativeX = WindowPosition.X - relativeScreen.X;
            int relativeY = WindowPosition.Y - relativeScreen.Y;

            int x = (int)MathF.Round((screen.Width * relativeX) / relativeScreen.Width);
            int y = (int)MathF.Round((screen.Height * relativeY) / relativeScreen.Height);
            if (x < 0 || x >= screen.Width || y < 0 || y >= screen.Height)
            {
                return null;
            }
            return new Vector2(x, y);
        }

        public bool IsLeftButtonClicked()
        {
            if (_current.LeftButton == ButtonState.Pressed && _previous.LeftButton == ButtonState.Released)
            {
                return true;
            }
            return false;
        }
        public bool IsLeftButtonDown()
        {
            if (_current.LeftButton == ButtonState.Pressed)
            {
                return true;
            }
            return false;
        }
      
        public bool IsLeftButtonUp()
        {
            if (_current.LeftButton == ButtonState.Released)
            {
                return true;
            }
            return false;
        }
        public bool IsMiddleButtonClicked()
        {
            if (_current.MiddleButton == ButtonState.Pressed && _previous.MiddleButton == ButtonState.Released)
            {
                return true;
            }
            return false;
        }
        public bool IsMiddleButtonDown()
        {
            if (_current.MiddleButton== ButtonState.Pressed)
            {
                return true;
            }
            return false;
        }
        public bool IsRightButtonClicked()
        {
            if (_current.RightButton == ButtonState.Pressed && _previous.RightButton == ButtonState.Released)
            {
                return true;
            }
            return false;
        }
        public bool IsRightButtonDown()
        {
            if (_current.RightButton == ButtonState.Pressed)
            {
                return true;
            }
            return false;
        }

        public void Update()
        {
            _previous = _current;
            _current = Mouse.GetState();
        }
    }
}