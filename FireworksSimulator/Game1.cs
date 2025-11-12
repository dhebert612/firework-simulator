using DrawingLibrary.Graphics;
using DrawingLibrary.Input;
using Fireworks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ShapeLibrary;
using System;
using System.Collections.Generic;
using System.Threading;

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

    private float RandRange(float min, float max)
    {
        return (float)(_random.NextDouble() * (max - min) + min);
    }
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
        if (_keyboard.IsKeyClicked(Keys.L))
        {
            List<IFirework> fireworks = new List<IFirework>();
            // random colour
            int r = _random.Next(0, 256);
            int g = _random.Next(0, 256);
            int b = _random.Next(0, 256);
            Colour c = new Colour(r, g, b);

            // launch velocity
            float vx = RandRange(-15f, -8f);
            float vy = RandRange(-15f, -8f);

            IShape parallelogram = ShapesFactory.CreateParallelogram(0f, 0f, 10f, 10f, 4f, c);
            IExplosionPattern Ppattern = new ShapesExplosion(parallelogram, new Vector(vx, vy));

            IShape rect = ShapesFactory.CreateRectangle(0f, 0f, 8f, 4f, c);
            IExplosionPattern Rpattern = new ShapesExplosion(rect, new Vector(vx, vy));

            IShape circle = ShapesFactory.CreateCircle(0f, 0f, 6f, c);
            IExplosionPattern Cpattern = new ShapesExplosion(circle, new Vector(vx, vy));

            IFirework fp = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, c, Ppattern);
            IFirework fr = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, c, Rpattern);
            IFirework fc = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, c, Cpattern);
            fireworks.Add(fp);
            fireworks.Add(fr);
            fireworks.Add(fc);
            foreach (IFirework f in fireworks)
            {
                _fireworkEnvironment.AddFireWork(f);
            }
        }
        if (_keyboard.IsKeyClicked(Keys.H))
        {
            // random colour
            int r = _random.Next(0, 256);
            int g = _random.Next(0, 256);
            int b = _random.Next(0, 256);
            Colour c = new Colour(r, g, b);

            // launch velocity
            float vx = RandRange(-15f, -8f);
            float vy = RandRange(-15f, -8f);

            IShape parallelogram = ShapesFactory.CreateParallelogram(0f, 0f, 10f, 10f, 4f, c);
            IExplosionPattern pattern = new ShapesExplosion(parallelogram, new Vector(vx, vy));
            
            IFirework f = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, c, pattern);

            _fireworkEnvironment.AddFireWork(f);
        }
        if (_keyboard.IsKeyClicked(Keys.R))
        {
            // random colour
            int r = _random.Next(0, 256);
            int g = _random.Next(0, 256);
            int b = _random.Next(0, 256);
            Colour c = new Colour(r, g, b);

            // launch velocity
            float vx = RandRange(-15f, -8f);
            float vy = RandRange(-15f, -8f);

            // RECTANGLE centered at (0,0) — width=8, height=4
            IShape rect = ShapesFactory.CreateRectangle(0f, 0f, 8f, 4f, c);

            IExplosionPattern pattern = new ShapesExplosion(rect, new Vector(vx, vy));
            IFirework f = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, c, pattern);
            _fireworkEnvironment.AddFireWork(f);
        }

        if (_keyboard.IsKeyClicked(Keys.C))
        {
            // random colour
            int r = _random.Next(0, 256);
            int g = _random.Next(0, 256);
            int b = _random.Next(0, 256);
            Colour c = new Colour(r, g, b);

            // launch velocity
            float vx = RandRange(-15f, -8f);
            float vy = RandRange(-15f, -8f);

            // CIRCLE centered at (0,0) — radius=6
            IShape circle = ShapesFactory.CreateCircle(0f, 0f, 6f, c);

            IExplosionPattern pattern = new ShapesExplosion(circle, new Vector(vx, vy));
            IFirework f = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, c, pattern);
            _fireworkEnvironment.AddFireWork(f);
        }

        if (_keyboard.IsKeyClicked(Keys.Space))
        {
            // random colour
            int r = _random.Next(0, 256);
            int g = _random.Next(0, 256);
            int b = _random.Next(0, 256);
            Colour c = new Colour(r, g, b);

            // launch velocity
            float vx = RandRange(-15f, -8f);
            float vy = RandRange(-15f, -8f);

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
