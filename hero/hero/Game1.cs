using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using library.Graphics;
namespace hero;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    
    private SpriteBatch _spriteBatch;
    private Vector2 _posicion = new Vector2 (100,150);
    private SpriteEffects _direccion;
    private AnimatedSprite actual;
    private AnimatedSprite _walk;
    private AnimatedSprite _Run;
    private Texture2D _suelo;    
    private Rectangle _hit;
    private Rectangle _hitHero;

    private int _tiempo = 0;
    private bool _estaEnElsuelo = false;
    private bool _habilidatado = false;
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferHeight = 600;
        _graphics.PreferredBackBufferWidth = 800;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _suelo = Content.Load<Texture2D>("objetos/piso");
        // TODO: use this.Content to load your game content here
        int altoSuelo  = 80;
        int anchoPantalla = GraphicsDevice.Viewport.Width;
        int altoPantalla = GraphicsDevice.Viewport.Height;

        _hit = new Rectangle (0, altoPantalla - altoSuelo, anchoPantalla, altoSuelo);
        //suelo

        var atlas = TextureAtlas.FromFile(Content, "atlas-definition.xml");
        _walk = atlas.CreateAnimatedSprite("hero_walk");
        
        var atlas_Run = TextureAtlas.FromFile(Content, "atlas-correr.xml");
        _Run = atlas_Run.CreateAnimatedSprite("hero_Run");
        actual = _walk;
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        float velocidad = 4F;
        actual = _walk;
        
        if (Keyboard.GetState().IsKeyDown(Keys.LeftShift))
        {
            velocidad += 2f;
            actual = _Run;
        }

        if (Keyboard.GetState().IsKeyDown(Keys.W))
        {
            _posicion.Y -= velocidad;
        }
        if (Keyboard.GetState().IsKeyDown(Keys.Space) && _estaEnElsuelo && !_habilidatado)
        {
            _tiempo = 20;
            _estaEnElsuelo = false;
        }
        _habilidatado = Keyboard.GetState().IsKeyDown(Keys.Space);
        if (_tiempo > 0)
        {
            _posicion.Y -= 6f;
            _tiempo--;
        }
        else
        {
            _posicion.Y +=3f;
        }

        
        if (Keyboard.GetState().IsKeyDown(Keys.S))
        {
            _posicion.Y += velocidad;
        }
        var teclado = Keyboard.GetState();
        if (teclado.IsKeyDown(Keys.A) && teclado.IsKeyUp(Keys.D))
        {
            _posicion.X -= velocidad;
            _direccion = SpriteEffects.FlipHorizontally;
            actual.Update(gameTime);
        }
        if (teclado.IsKeyDown(Keys.D) && teclado.IsKeyUp(Keys.A))
        {
            _posicion.X += velocidad;
            _direccion = SpriteEffects.None;
            actual.Update(gameTime);
        }

        _hitHero = new Rectangle((int)_posicion.X + 37, (int)_posicion.Y + 48, 38, 36);
        _estaEnElsuelo = false;
        if (_hitHero.Intersects(_hit))
        {
            _posicion.Y = _hit.Top - 84;
            _estaEnElsuelo = true;
        }
        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin ();
        _spriteBatch.Draw(_suelo, _hit, Color.White);
        actual.Draw(_spriteBatch, _posicion, effects: _direccion);
        _spriteBatch.End();
        // TODO: Add your drawing code here

        base.Draw(gameTime);
    }
}
