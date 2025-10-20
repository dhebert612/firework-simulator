using DrawingLibrary.Graphics;
using DrawingLibrary.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ShapeLibrary;
using System.Collections.Generic;
using Fireworks;
using System;

namespace FireworksSimulator;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private ShapesRenderer _renderer;
    private CustomKeyboard _keyboard;
    private CustomMouse _mouse;
    private RenderTarget2D _renderTarget;
    private Screen _screen;
    private SpritesRenderer _spritesRenderer;
    private List<ICircle> _circles;
    private List<IRectangle> _rectangles;
    private List<IParticle> _particles;
    private FireworkEnvironment _fireworkEnvironment;
    private Texture2D _fadeTexture;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.AllowUserResizing = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        _circles = new List<ICircle>();
        _rectangles = new List<IRectangle>();
        _keyboard = CustomKeyboard.Instance;
        _mouse = CustomMouse.Instance;
        _particles = new List<IParticle>();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        const int VIRTUAL_W = 800;
        const int VIRTUAL_H = 600;

        _renderTarget = new RenderTarget2D(GraphicsDevice, VIRTUAL_W, VIRTUAL_H);
        _screen = new Screen(_renderTarget);
        _spritesRenderer = new SpritesRenderer(GraphicsDevice);
        _fireworkEnvironment = new FireworkEnvironment();
        _fadeTexture = new Texture2D(GraphicsDevice, 1, 1);
        _fadeTexture.SetData(new[] { Color.White });


        _renderer = new ShapesRenderer(GraphicsDevice);

        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
        
        int? x = null;
        int? y = null;
        Random random = new Random();
        if (_keyboard.IsKeyClicked(Keys.Space))
        {
            int r = random.Next(0, 256);
            int g = random.Next(0, 256);
            int b = random.Next(0, 256);
            Colour c = new Colour(r, g, b);
            float vx = (float)(random.NextDouble() * (-8 - -15.0)) + -15;
            float vy = (float)(random.NextDouble() * (-8 - -15.0)) + -15;
            IExplosionPattern pattern = new ExplosionPattern(new Vector(vx,vy));
            IFirework f = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, c, pattern);
            _fireworkEnvironment.AddFireWork(f);
        }
        if (_mouse.GetScreenPosition(_screen).HasValue)
        {
            x = (int)_mouse.GetScreenPosition(_screen).Value.X;
            y = (int)_mouse.GetScreenPosition(_screen).Value.Y;
        }

        if (_mouse.IsLeftButtonClicked())
        {
            var p = ParticleFactory.CreateNewParticle((float)x, (float)y, new Colour(255, 200, 50), 120);
            float vx = (float)(random.NextDouble() * (10 - -10.0)) + -10;
            float vy = (float)(random.NextDouble() * (10 - -10.0)) + -10;
            p.ApplyVelocity(new Vector(vx, vy));
            _particles.Add(p);
        }
        if (_mouse.IsRightButtonClicked())
        {
            if (x.HasValue && y.HasValue)
            {
                _rectangles.Add(ShapesFactory.CreateRectangle((float)x, (float)y, 20, 20, new Colour(255, 255, 0)));
            }
        }
        if (_mouse.IsMiddleButtonClicked())
        {
            _rectangles.Clear();
            _circles.Clear();
        }
        _keyboard.Update();
        _mouse.Update();
        for (int i = _particles.Count - 1; i >= 0; i--)
        {
            _particles[i].Update();
            if (_particles[i].Done)
                _particles.RemoveAt(i);
        }
        _fireworkEnvironment.Update();
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _screen.Set();
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _renderer.Begin();
        foreach (ICircle circle in _circles)
        {
            _renderer.DrawShape(circle, 2);
        }
        foreach(IRectangle rectangle in _rectangles)
        {
            _renderer.DrawShape(rectangle, 2);
        }
        foreach(IParticle p in _particles)
        {
            _renderer.DrawShape(p.Circle, 2);
        }
        foreach (var fw in _fireworkEnvironment.Fireworks)
        {
            if (!fw.Exploded)
                _renderer.DrawShape(fw.Launcher.Circle, 2);

            foreach (var p in fw.Particles)
                _renderer.DrawShape(p.Circle, 2);
        }
        _renderer.End();

        _screen.UnSet();
        _screen.Present(_spritesRenderer, textureFiltering: true);
        base.Draw(gameTime);
    }
}
