using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace SkibidiMetalWars;

public sealed class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;
    private Texture2D _pixel = null!;
    private SpriteFont _font = null!;

    private readonly string[] _factions =
    [
        "CAMERAMEN",
        "SPEAKERMEN",
        "TV MEN",
        "SKIBIDI TOILETS",
        "ASTRO TOILETS"
    ];

    private readonly Color[] _factionColors =
    [
        new Color(25, 105, 255),
        new Color(235, 45, 55),
        new Color(165, 55, 235),
        new Color(20, 190, 175),
        new Color(235, 170, 25)
    ];

    private int _selectedFaction;
    private int _metal = 1000;
    private int _damageLevel;
    private int _shopLevel;
    private KeyboardState _previousKeyboard;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.Title = "Skibidi Toilet: Metal Wars";
        _graphics.PreferredBackBufferWidth = 1280;
        _graphics.PreferredBackBufferHeight = 720;
        _graphics.ApplyChanges();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);
        _font = Content.Load<SpriteFont>("Fonts/Default");
    }

    protected override void Update(GameTime gameTime)
    {
        var keyboard = Keyboard.GetState();

        if (Pressed(keyboard, Keys.Escape))
            Exit();

        if (Pressed(keyboard, Keys.A) || Pressed(keyboard, Keys.Left))
            _selectedFaction = (_selectedFaction + _factions.Length - 1) % _factions.Length;

        if (Pressed(keyboard, Keys.D) || Pressed(keyboard, Keys.Right))
            _selectedFaction = (_selectedFaction + 1) % _factions.Length;

        if (Pressed(keyboard, Keys.U) && _metal >= 250)
        {
            _metal -= 250;
            _damageLevel++;
        }

        if (Pressed(keyboard, Keys.B) && _metal >= 500)
        {
            _metal -= 500;
            _shopLevel++;
        }

        _previousKeyboard = keyboard;
        base.Update(gameTime);
    }

    private bool Pressed(KeyboardState current, Keys key) =>
        current.IsKeyDown(key) && !_previousKeyboard.IsKeyDown(key);

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(new Color(9, 10, 22));
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        // Background panels
        Rect(0, 0, 1280, 720, new Color(13, 15, 31));
        Rect(0, 0, 1280, 8, new Color(115, 45, 210));
        Rect(34, 34, 590, 420, new Color(20, 22, 43));
        Rect(650, 34, 596, 420, new Color(20, 22, 43));

        Text("SKIBIDI", 58, 48, Color.White, 3f);
        Text("TOILET: METAL WARS", 60, 105, new Color(255, 55, 65), 1.5f);
        Text("2D FACTION PROTOTYPE", 62, 151, new Color(150, 155, 185), 0.8f);

        // Main menu
        Button("PLAY", 65, 225, 520, 62, new Color(180, 25, 40));
        Button("FACTION SELECT", 65, 300, 520, 54, new Color(42, 47, 75));
        Button("UPGRADES  [U]", 65, 366, 250, 54, new Color(42, 47, 75));
        Button("SHOP  [B]", 335, 366, 250, 54, new Color(42, 47, 75));

        // Currency
        Rect(920, 45, 290, 62, new Color(35, 37, 61));
        Text($"METAL: {_metal}", 950, 62, new Color(255, 220, 90), 1.1f);

        // Character selection
        Text("CHOOSE YOUR FACTION", 690, 140, Color.White, 1.15f);
        var accent = _factionColors[_selectedFaction];
        Rect(700, 195, 495, 185, new Color(27, 29, 52));
        Rect(700, 195, 495, 5, accent);
        Text(_factions[_selectedFaction], 735, 235, accent, 1.3f);
        Text("STARTER AGENT", 735, 285, Color.White, 0.9f);
        Text("A new fighter ready for battle.", 735, 320, new Color(165, 170, 195), 0.65f);

        // Faction cards
        Text("FACTIONS", 38, 490, Color.White, 1.0f);
        for (var i = 0; i < _factions.Length; i++)
        {
            var x = 35 + i * 247;
            var selected = i == _selectedFaction;
            var color = _factionColors[i];
            Rect(x, 535, 225, 125, new Color(24, 27, 48));
            Rect(x, 535, 225, 6, color);
            if (selected)
                Outline(x, 535, 225, 125, color, 3);
            Text(_factions[i], x + 12, 580, Color.White, 0.65f);
            Text(selected ? "SELECTED" : "PRESS A / D", x + 12, 615, color, 0.55f);
        }

        // Upgrade and shop info
        Text($"DAMAGE LEVEL: {_damageLevel}", 690, 395, new Color(255, 190, 75), 0.7f);
        Text($"SHOP ITEMS: {_shopLevel}", 965, 395, new Color(190, 120, 255), 0.7f);
        Text("A/D: FACTION   U: UPGRADE (250)   B: SHOP (500)   ESC: EXIT",
            38, 680, new Color(130, 135, 165), 0.52f);

        _spriteBatch.End();
        base.Draw(gameTime);
    }

    private void Button(string label, int x, int y, int width, int height, Color color)
    {
        Rect(x, y, width, height, color);
        Outline(x, y, width, height, new Color(105, 110, 145), 2);
        Text(label, x + 18, y + 17, Color.White, 0.85f);
    }

    private void Rect(int x, int y, int width, int height, Color color) =>
        _spriteBatch.Draw(_pixel, new Rectangle(x, y, width, height), color);

    private void Outline(int x, int y, int width, int height, Color color, int thickness)
    {
        Rect(x, y, width, thickness, color);
        Rect(x, y + height - thickness, width, thickness, color);
        Rect(x, y, thickness, height, color);
        Rect(x + width - thickness, y, thickness, height, color);
    }

    private void Text(string value, int x, int y, Color color, float scale) =>
        _spriteBatch.DrawString(_font, value, new Vector2(x, y), color, 0f,
            Vector2.Zero, scale, SpriteEffects.None, 0f);
}
