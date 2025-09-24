using DrawingLibrary.Graphics;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrawingLibrary.Graphics
{
    public class Screen : IScreen
    {
        private RenderTarget2D _renderTarget;
        private bool _isSet;
        public int Height => _renderTarget.Height;
        public int Width => _renderTarget.Width;

        public Screen(RenderTarget2D renderTarget)
        {
            _renderTarget = renderTarget;
        }

        public void Present(ISpritesRenderer spritesRenderer, bool textureFiltering = true)
        {
            if (spritesRenderer == null)
            {
                throw new ArgumentNullException(nameof(spritesRenderer));
            }

            var dest = CalculateDestinationRectangle();
            spritesRenderer.Begin(textureFiltering);
            spritesRenderer.Draw(_renderTarget, dest, Color.White);
            spritesRenderer.End();
        }

        public void Set()
        {
            if (_isSet)
            {
                throw new Exception("Screen is already set.");
            }
            _renderTarget.GraphicsDevice.SetRenderTarget(_renderTarget);
            _isSet = true;
        }

        public void UnSet()
        {
            if(!_isSet)
            {
                throw new Exception("Screen has not been set yet.");
            }
            _renderTarget.GraphicsDevice.SetRenderTarget(null);
            _isSet = false;
        }

        public Rectangle CalculateDestinationRectangle()
        {
            var viewport = _renderTarget.GraphicsDevice.Viewport;
            int windowH = viewport.Height;
            int windowW = viewport.Width;

            float screenAspect = (float)Width / Height;
            float windowAspect = (float)windowW / windowH;

            int drawH, drawW, x, y;

            if(windowAspect >= screenAspect)
            {
                drawH = windowH;
                drawW = (int)MathF.Round(drawH * screenAspect);
                x = (windowW - drawW) / 2;
                y = 0;
            }
            else
            {
                drawW = windowW;
                drawH = (int)MathF.Round(drawW / screenAspect);
                x = 0;
                y = (windowH - drawH) / 2;
            }

            return new Rectangle(x, y, drawW, drawH);
        }

        public void Dispose()
        {
            _renderTarget.Dispose();
        }
    }
}
