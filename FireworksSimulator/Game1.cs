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
    private ICannon _cannon;
    private bool _cannonMode = false;
    private Vector _aimDirection = new Vector(0f, -1f);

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
        _cannon = ShapesFactory.CreateCannon((VIRTUAL_W - 30) / 2f, VIRTUAL_H-15, 30, 15, RandomColour());
    }

    /*
     *Update game logic
     *On space press create firework
     *Update mouse, keyboard, fireworkEnv, and game time
     */
    protected override void Update(GameTime gameTime)
    {
        _keyboard.Update();
        _mouse.Update();

        bool shiftDown = _keyboard.IsKeyDown(Keys.LeftShift) || _keyboard.IsKeyDown(Keys.RightShift);
        if (shiftDown && _keyboard.IsKeyClicked(Keys.C))
        {
            _cannonMode = !_cannonMode;
        }

        if (_cannonMode)
        {
            Vector2? mousePos = _mouse.GetScreenPosition(_screen);

            if (mousePos.HasValue)
            {
                var (cx, cy) = GetCannonLaunchPosition();
                float mx = mousePos.Value.X;
                float my = mousePos.Value.Y;

                float dx = mx - cx;
                float dy = my - cy;

                //Only update amgle if the mouse isn't directly above cannon
                if (Math.Abs(dx) > 0.001f || Math.Abs(dy) > 0.001f)
                {
                    //Returns the angle of a vector in radians
                    float angleToMouse = (float)Math.Atan2(dy, dx);

                    //Rotate angle 90 to match my barrel direction
                    _cannon.Angle = angleToMouse + MathF.PI / 2f;
                }
            }
        }

        if (_keyboard.IsKeyClicked(Keys.L))
            SpawnBigShowPattern();

        if (_keyboard.IsKeyClicked(Keys.H))
            SpawnParallelogramFirework();

        if (_keyboard.IsKeyClicked(Keys.R))
            SpawnRectangleFirework();

        if (_keyboard.IsKeyClicked(Keys.C) && !shiftDown)
            SpawnCircleFirework();

        if (_keyboard.IsKeyClicked(Keys.Space))
            SpawnDefaultFirework();

        _fireworkEnvironment.Update();
        base.Update(gameTime);
    }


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
        if (_cannonMode)
            _renderer.DrawShape(_cannon, 2);
        _renderer.End();
        _screen.UnSet();
        _screen.Present(_spritesRenderer, textureFiltering: true);
        base.Draw(gameTime);
    }

    private Colour RandomColour()
    {
        int r = _random.Next(0, 256);
        int g = _random.Next(0, 256);
        int b = _random.Next(0, 256);
        return new Colour(r, g, b);
    }
    private (int x, int y) GetCannonLaunchPosition()
    {
        int x = (int)(_cannon.X + _cannon.Width / 2f);
        int y = (int)_cannon.Y;
        return (x, y);
    }

    private Vector GetCannonVelocity(float minSpeed, float maxSpeed)
    {
        float dirAngle = _cannon.Angle - MathF.PI / 2f;

        float speed = RandRange(minSpeed, maxSpeed);

        float vx = (float)Math.Cos(dirAngle) * speed;
        float vy = (float)Math.Sin(dirAngle) * speed;

        return new Vector(vx, vy);
    }

    private void SpawnBigShowPattern()
    {
        var fireworks = new List<IFirework>();

        //Determine which side to launch from
        int leftX = _screen.Width / 6;
        int centerX = _screen.Width / 2;
        int rightX = _screen.Width * 5 / 6;

        //Determine height
        float vyLow = RandRange(-10f, -8f);
        float vyHigh = RandRange(-15f, -13f);

        Colour c1 = RandomColour();
        IShape circle1 = ShapesFactory.CreateCircle(0f, 0f, 6f, c1);
        IExplosionPattern p1 = new ShapesExplosion(circle1, new Vector(0f, vyLow));
        IFirework f1 = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, leftX, _screen.Height, c1, 30, p1);
        fireworks.Add(f1);

        Colour c2 = RandomColour();
        IShape circle2 = ShapesFactory.CreateCircle(0f, 0f, 6f, c2);
        IExplosionPattern p2 = new ShapesExplosion(circle2, new Vector(0f, vyLow));
        IFirework f2 = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, centerX, _screen.Height, c2, 32, p2);
        fireworks.Add(f2);

        Colour c3 = RandomColour();
        IShape circle3 = ShapesFactory.CreateCircle(0f, 0f, 6f, c3);
        IExplosionPattern p3 = new ShapesExplosion(circle3, new Vector(0f, vyLow));
        IFirework f3 = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, rightX, _screen.Height, c3, 30, p3);
        fireworks.Add(f3);

        Colour c4 = RandomColour();
        IShape para1 = ShapesFactory.CreateParallelogram(0f, 0f, 60f, 12f, 10f, c4);
        IExplosionPattern p4 = new ShapesExplosion(para1, new Vector(0f, vyHigh));
        IFirework f4 = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, leftX, _screen.Height, c4, 45, p4);
        fireworks.Add(f4);

        Colour c5 = RandomColour();
        IShape rect = ShapesFactory.CreateRectangle(0f, 0f, 8f, 4f, c5);
        IExplosionPattern p5 = new ShapesExplosion(rect, new Vector(0f, vyHigh));
        IFirework f5 = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, centerX, _screen.Height, c5, 50, p5);
        fireworks.Add(f5);

        Colour c6 = RandomColour();
        IShape para2 = ShapesFactory.CreateParallelogram(0f, 0f, 60f, 12f, 10f, c6);
        IExplosionPattern p6 = new ShapesExplosion(para2, new Vector(0f, vyHigh));
        IFirework f6 = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, rightX, _screen.Height, c6, 45, p6);
        fireworks.Add(f6);

        foreach (var f in fireworks)
        {
            _fireworkEnvironment.AddFireWork(f);

        }
    }


    private void SpawnParallelogramFirework()
    {
        Colour c = RandomColour();

        float vx, vy;

        if (_cannonMode)
        {
            Vector velocity = GetCannonVelocity(8f, 15f);
            vx = velocity.X;
            vy = velocity.Y;
        }
        else
        {
            vx = RandRange(0, 0);
            vy = RandRange(-15f, -8f);
        }

        IShape parallelogram = ShapesFactory.CreateParallelogram(0f, 0f, 40f, 12f, 8f, c);
        IExplosionPattern pattern = new ShapesExplosion(parallelogram, new Vector(vx, vy));
        IFirework f;
        if (_cannonMode)
        {
            int lifespan = _random.Next(30, 60);
            var (lx, ly) = GetCannonLaunchPosition();
            f = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, lx, ly, c, lifespan, pattern);

        }
        else
        {
            f = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, c, pattern);
        }

        _fireworkEnvironment.AddFireWork(f);
    }

    private void SpawnRectangleFirework()
    {
        Colour c = RandomColour();

        float vx, vy;

        if (_cannonMode)
        {
            Vector velocity = GetCannonVelocity(8f, 15f);
            vx = velocity.X;
            vy = velocity.Y;
        }
        else
        {
            vx = RandRange(0, 0);
            vy = RandRange(-15f, -8f);
        }

        IShape rect = ShapesFactory.CreateRectangle(0f, 0f, 8f, 4f, c);
        IExplosionPattern pattern = new ShapesExplosion(rect, new Vector(vx, vy));
        IFirework f;
        if (_cannonMode)
        {
            int lifespan = _random.Next(30, 60);
            var (lx, ly) = GetCannonLaunchPosition();
            f = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, lx, ly, c, lifespan, pattern);

        }
        else
        {
            f = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, c, pattern);
        }

        _fireworkEnvironment.AddFireWork(f);
    }

    private void SpawnCircleFirework()
    {
        Colour c = RandomColour();

        float vx, vy;

        if (_cannonMode)
        {
            Vector velocity = GetCannonVelocity(8f, 15f);
            vx = velocity.X;
            vy = velocity.Y;
        }
        else
        {
            vx = RandRange(0,0);
            vy = RandRange(-15f, -8f);
        }

        IShape circle = ShapesFactory.CreateCircle(0f, 0f, 6f, c);
        IExplosionPattern pattern = new ShapesExplosion(circle, new Vector(vx, vy));

        IFirework f;
        if (_cannonMode)
        {
            int lifespan = _random.Next(30, 60);
            var (lx, ly) = GetCannonLaunchPosition();
            f = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, lx, ly, c, lifespan, pattern);

        }
        else
        {
            f = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, c, pattern);
        }

        _fireworkEnvironment.AddFireWork(f);
    }

    private void SpawnDefaultFirework()
    {
        Colour c = RandomColour();

        float vx, vy;

        if (_cannonMode)
        {
            Vector velocity = GetCannonVelocity(8f, 15f);
            vx = velocity.X;
            vy = velocity.Y;
        }
        else
        {
            vx = RandRange(0, 0);
            vy = RandRange(-15f, -8f);
        }

        IExplosionPattern pattern = new ExplosionPattern(new Vector(vx, vy));
        IFirework f;
         if (_cannonMode)
        {
            int lifespan = _random.Next(30, 60);
            var (lx, ly) = GetCannonLaunchPosition();
            f = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, lx, ly, c, lifespan, pattern);

        }
        else
        {
            f = FireworkFactory.CreateNewFirework(_screen.Width, _screen.Height, c, pattern);
        }

        _fireworkEnvironment.AddFireWork(f);
    }


}
