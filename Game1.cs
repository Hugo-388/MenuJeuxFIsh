using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Menu;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _background;
    private Texture2D _btnJouer;
    private Texture2D _btnQuitter;

    private Rectangle _btnJouerRect;
    private Rectangle _btnQuitterRect;
    private MouseState _previousMouseState;

    private Color _jouerColor = Color.White;
    private Color _quitterColor = Color.White;
    
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _graphics.PreferredBackBufferWidth = 1280;
        _graphics.PreferredBackBufferHeight = 720;
        //Permet de redimensionner l'écran
        Window.AllowUserResizing = true; 
        _graphics.ApplyChanges();
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _background = Content.Load<Texture2D>("wood");
        _btnJouer = Content.Load<Texture2D>("Jouer");
        _btnQuitter = Content.Load<Texture2D>("Quitter");
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        //Mets la fenetre en grand écran en appuyant sur f11
        if (Keyboard.GetState().IsKeyDown(Keys.F11))
        {
            _graphics.ToggleFullScreen();
        }

        MouseState currentMouseState = Mouse.GetState();

        // --- Calcule des positions et tailles ---
        int screenWidth = GraphicsDevice.Viewport.Width;
        int screenHeight = GraphicsDevice.Viewport.Height;
        
        //Dimmension de chaque bouton
        int jouerWidth = _btnJouer.Width;
        int jouerHeight = _btnJouer.Height;
        int quitterWidth = _btnQuitter.Width;
        int quitterHeight = _btnQuitter.Height;
        
        //Calcule de la position X
        int posJouerX = (screenWidth / 2) - (jouerWidth / 2);
        int posQuitterX = (screenWidth / 2) - (quitterWidth / 2);
        
        //Calcule de la position Y 
        int posYJouer = (screenHeight / 5) - (jouerHeight / 5);
        int posYQuitter = (screenHeight) - (quitterHeight) - 20; 

        // 2. Stocke les rectangles
        _btnJouerRect = new Rectangle(posJouerX, posYJouer, jouerWidth, jouerHeight);
        _btnQuitterRect = new Rectangle(posQuitterX, posYQuitter, quitterWidth, quitterHeight);
        
        // 3. Couleur des bouton
        _jouerColor = Color.White;
        _quitterColor = Color.White;

        // --- Logique Bouton Jouer ---
        //Condidition si on survol le bouton
        if (_btnJouerRect.Contains(currentMouseState.Position))
        {
            //Changement de couleur du bouton
            _jouerColor = Color.LightGray;
            
            //Condition si on clique sur le bouton
            if (currentMouseState.LeftButton == ButtonState.Pressed &&
                _previousMouseState.LeftButton == ButtonState.Released)
            { 
                //TODO Lancer le jeux
            }
        }
        
        // --- Logique Bouton Quitter ---
        //Condidition si on survol le bouton
        if (_btnQuitterRect.Contains(currentMouseState.Position))
        {
            //Changement de couleur du bouton
            _quitterColor = Color.LightGray; 

            //Condition si on clique sur le bouton
            if (currentMouseState.LeftButton == ButtonState.Pressed &&
                _previousMouseState.LeftButton == ButtonState.Released)
            {
                Exit();
            }
        }
            
        // 4. Mémorise l'état
        _previousMouseState = currentMouseState;

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _spriteBatch.Begin();
    
        _spriteBatch.Draw(_background, GraphicsDevice.Viewport.Bounds, Color.White);        
    
        _spriteBatch.Draw(_btnJouer, _btnJouerRect, _jouerColor);
        _spriteBatch.Draw(_btnQuitter, _btnQuitterRect, _quitterColor);
    
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}