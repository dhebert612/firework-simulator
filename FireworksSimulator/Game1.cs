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
    private FireworkEnvironment _fireworkEnvironment;
    private Texture2D _fadeTexture;
    private Random _random = new Random();

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.AllowUserResizing = true;
    }

    //Instantiate non UI variables
    protected override void Initialize()
    {
        _keyboard = CustomKeyboard.Instance;
        _mouse = CustomMouse.Instance;
        base.Initialize();
    }

    //Instantiate UI variables that can be resourceful
    protected override void LoadContent()
    {
        const int VIRTUAL_W = 800;
        const int VIRTUAL_H = 600;
        _renderTarget = new RenderTarget2D(
            GraphicsDevice,
            VIRTUAL_W, VIRTUAL_H,
            false,
            SurfaceFormat.Color,
            DepthFormat.None,
            0,
            RenderTargetUsage.PreserveContents
        );
        _screen = new Screen(_renderTarget);
        _spritesRenderer = new SpritesRenderer(GraphicsDevice);
        _fireworkEnvironment = new FireworkEnvironment();
        _fadeTexture = new Texture2D(GraphicsDevice, 1, 1);
        _fadeTexture.SetData(new[] { Color.White });
        _renderer = new ShapesRenderer(GraphicsDevice);
        GraphicsDevice.Clear(Color.Navy);
    }

    /*
     *Update game logic
     *On space press create firework
     *Update mouse, keyboard, fireworkEnv, and game time
     */
    protected override void Update(GameTime gameTime)
    {
        if (_keyboard.IsKeyClicked(Keys.R))
        {
            int r = _random.Next(0, 256);
            int g = _random.Next(0, 256);
            int b = _random.Next(0, 256);
            Colour c = new Colour(r, g, b);
            float vx = (float)(_random.NextDouble() * (-8 - -15.0)) + -15;
            float vy = (float)(_random.NextDouble() * (-8 - -15.0)) + -15;
            IShape circle = ShapesFactory.CreateRectangle(0, 0, 8, 4, c);
            IExplosionPattern pattern = new ShapesExplosion(circle, new Vector(vx, vy));
            IFirework f = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, c, pattern);
            _fireworkEnvironment.AddFireWork(f);
        }

        if (_keyboard.IsKeyClicked(Keys.C))
        {
            int r = _random.Next(0, 256);
            int g = _random.Next(0, 256);
            int b = _random.Next(0, 256);
            Colour c = new Colour(r, g, b);
            float vx = (float)(_random.NextDouble() * (-8 - -15.0)) + -15;
            float vy = (float)(_random.NextDouble() * (-8 - -15.0)) + -15;
            IShape circle = ShapesFactory.CreateCircle(vx, vy, 6, c);
            IExplosionPattern pattern = new ShapesExplosion(circle, new Vector(vx, vy));
            IFirework f = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, c, pattern);
            _fireworkEnvironment.AddFireWork(f);
        }

        if (_keyboard.IsKeyClicked(Keys.Space))
        {
            int r = _random.Next(0, 256);
            int g = _random.Next(0, 256);
            int b = _random.Next(0, 256);
            Colour c = new Colour(r, g, b);
            float vx = (float)(_random.NextDouble() * (-8 - -15.0)) + -15;
            float vy = (float)(_random.NextDouble() * (-8 - -15.0)) + -15;
            IExplosionPattern pattern = new ExplosionPattern(new Vector(vx, vy));
            IFirework f = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, c, pattern);
            _fireworkEnvironment.AddFireWork(f);
        }

        _keyboard.Update();
        _mouse.Update();
        _fireworkEnvironment.Update();
        base.Update(gameTime);
    }

    //Draws fireworks on screen
    protected override void Draw(GameTime gameTime)
    {
        _screen.Set();
        _spritesRenderer.Begin(false);
        _spritesRenderer.Draw(_fadeTexture,
            new Microsoft.Xna.Framework.Rectangle(0, 0, _screen.Width, _screen.Height),
            Color.Black * 0.10f);
        _spritesRenderer.End();
        _renderer.Begin();
        foreach (var firework in _fireworkEnvironment.Fireworks)
        {
            if (!firework.Exploded)
                _renderer.DrawShape(firework.Launcher.Circle, 2);

            foreach (var p in firework.Particles)
                _renderer.DrawShape(p.Circle, 2);
        }
        _renderer.End();
        _screen.UnSet();
        _screen.Present(_spritesRenderer, textureFiltering: true);
        base.Draw(gameTime);
    }
}
