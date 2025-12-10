using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace AwsomeGame;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private int posX;
    
    List<Sprite> sprites;



    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        string path = @"C:\fileTest";
        Directory.CreateDirectory(path);

        string fileName = "sonicXPos.txt";

        string filePath = Path.Combine(path, fileName);


        if (File.Exists(filePath))
        {
            string fileData = File.ReadAllText(filePath);
            posX = Convert.ToInt32(fileData);
        }
        else
        {
            posX = 100;
        }
        
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here

        Texture2D texture = Content.Load<Texture2D>("sonic");

        sprites = new List<Sprite>();

        sprites.Add(new PlayerSprite(texture, new Vector2(posX,100), Color.White, 4));

        

    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
        {
            string path = @"C:\fileTest";
            Directory.CreateDirectory(path);

            string fileName = "sonicXPos.txt";

            string filePath = Path.Combine(path, fileName);

            float savePosX = sprites[0].position.X;

            File.WriteAllText(filePath, savePosX.ToString());

            Exit();
        }
            

        // TODO: Add your update logic here

        foreach (Sprite sprite in sprites)
        {
            sprite.Update();
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // TODO: Add your drawing code here

        _spriteBatch.Begin();

        foreach (Sprite sprite in sprites)
        {
            sprite.Draw(_spriteBatch);
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
