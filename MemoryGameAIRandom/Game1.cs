using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System;
using System.Linq;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;


namespace MemoryGameAIRandom;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private SpriteFont _gameFont;

    //game textures
    private Texture2D _spaceBGSprite, _gameOverSprite;
    private List<Texture2D> _listOfCardSprites;

    //a list for our cards
    private List<Card> _listOfCards;

    //booleans
    private bool _gameOver;

    private int _numCardsFlipped, _decisionTimer, _numPairsFlipped;
    private Song _gameMusic;
    private SoundEffect _cardFlipSound, _matchMadeSound, _gameOverHappySound, _gameOverSadSound;
    
    //FOR AI - THESE ARE FOR THE RANDOM CARD SELECTION
    private int _firstCardIndex, _secondCardIndex;




    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        _graphics.PreferredBackBufferWidth = 1280;
        _graphics.PreferredBackBufferHeight = 768;

    }

    protected override void Initialize()
    {
        _listOfCards = new List<Card>();
        _listOfCardSprites = new List<Texture2D>();

        _numCardsFlipped = 0;
        _decisionTimer = 0;
        _gameOver = false;


        //FOR AI - INITIALIZE ALL OUR AI VARIABLES
        _firstCardIndex = 0;
        _secondCardIndex = 0;

        _numPairsFlipped = 0;

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _gameFont = Content.Load<SpriteFont>("Fonts/gameFont");

        _spaceBGSprite = Content.Load<Texture2D>("Sprites/starryBackground");
        _gameOverSprite = Content.Load<Texture2D>("Sprites/gameOver");

        _gameMusic = Content.Load<Song>("Sounds/slimeSong");
        _cardFlipSound = Content.Load<SoundEffect>("Sounds/cardFlipSound");
        _matchMadeSound = Content.Load<SoundEffect>("Sounds/cashRegisterSound");
        _gameOverHappySound = Content.Load<SoundEffect>("Sounds/gameBonusSound"); 
        _gameOverSadSound = Content.Load<SoundEffect>("Sounds/gameOverSound"); 

        if(MediaPlayer.State != MediaState.Stopped)
        {
            MediaPlayer.Stop();
        }

        MediaPlayer.Play(_gameMusic);

        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/asteroid"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/asteroid"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/coin"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/coin"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/console"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/console"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/crate"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/crate"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/gremlin"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/gremlin"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/healthVial"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/healthVial"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/hero"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/hero"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/star"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/star"));

        _listOfCardSprites = _listOfCardSprites.OrderBy(x => Random.Shared.Next()).ToList();

        float startX = 100;
        float startY = 125;
        float xSpace = 125;
        float ySpace = 175;

        for (int i = 0; i < _listOfCardSprites.Count; i++)
        {
            _listOfCards.Add(new Card(startX + (xSpace * (i % 4)), startY + (ySpace * (i / 4)), Content.Load<Texture2D>("Sprites/cardBack"), _listOfCardSprites[i], _cardFlipSound));
        }

        //FOR AI - SELECT OUR FIRST TWO RANDOM CARDS, MAKE SURE THEY AREN'T THE SAME CARD
        while (_secondCardIndex == _firstCardIndex)
        {
            _secondCardIndex = Random.Shared.Next(0, _listOfCards.Count);
            _firstCardIndex = Random.Shared.Next(0, _listOfCards.Count);
        }

    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        if (!_gameOver)
        {
            _numCardsFlipped = 0;

            //FOR AI - FLIP ONE CARD
            if (!_listOfCards[_firstCardIndex].IsFlipped())
            {
                //FOR AI - FLIP ONE CARD
                _listOfCards[_firstCardIndex].Flip();
            }
            

            //FOR AI - NO MEMORY, SO FLIP ANOTHER RANDOM CARD.
            if (!_listOfCards[_secondCardIndex].IsFlipped())
            {
                //FOR AI - FLIP SECOND CARD
                _listOfCards[_secondCardIndex].Flip();
            }


            //mostly just gameplay stuff

            for (int cardIndex = 0; cardIndex < _listOfCards.Count; cardIndex++)
            {
                if (_listOfCards[cardIndex].IsFlipped())
                    _numCardsFlipped++;

                if (_decisionTimer <= 0 && _numCardsFlipped >= 2)
                    _decisionTimer = 30;
            }

            if (_decisionTimer > 0)
            {
                _decisionTimer--;
                if (_decisionTimer == 0)
                {
                    _numPairsFlipped++;

                    //Step 1. Find the flipped cards
                    Card tempCard1 = null;
                    Card tempCard2 = null;
                    for (int cardIndex = 0; cardIndex < _listOfCards.Count; cardIndex++)
                    {
                        if (_listOfCards[cardIndex].IsFlipped() && tempCard1 == null)
                            tempCard1 = _listOfCards[cardIndex];
                        else if (_listOfCards[cardIndex].IsFlipped() && tempCard2 == null)
                            tempCard2 = _listOfCards[cardIndex];

                        
                    }
                    //Step 2. See if there is a match
                    if (tempCard1 != null && tempCard2 != null)
                    {
                        //Step 3. Remove matched card.
                        if (tempCard1.GetCardType() == tempCard2.GetCardType())
                        {
                            _matchMadeSound.Play();
                            for(int i = _listOfCards.Count - 1; i >= 0; i--)
                            {
                                if (_listOfCards[i].GetCardType() == tempCard1.GetCardType())
                                {
                                    _listOfCards.RemoveAt(i);
                                }
                            }
                            for (int i = _listOfCards.Count - 1; i >= 0; i--)
                            {
                                if (_listOfCards[i].GetCardType() == tempCard2.GetCardType())
                                {
                                    _listOfCards.RemoveAt(i);
                                }
                            }
                        }
                        //Step 4. Flip unmatched cards back over
                        else
                        {
                            tempCard1.Flip();
                            tempCard2.Flip();
                        }


                        //FOR AI - MATCH OR NO, WE NEED TO PICK NEW RANDOM CARDS TO FLIP OVER
                        if (_listOfCards.Count > 0)
                        {
                            _secondCardIndex = Random.Shared.Next(0, _listOfCards.Count);
                            _firstCardIndex = Random.Shared.Next(0, _listOfCards.Count);
                            while (_secondCardIndex == _firstCardIndex)
                            {
                                _secondCardIndex = Random.Shared.Next(0, _listOfCards.Count);
                                _firstCardIndex = Random.Shared.Next(0, _listOfCards.Count);
                            }
                        }
                    }
                }
            }


            //FOR AI - THERE IS NO AI CODE AFTER THIS EXCEPT SOME DRAW STATEMENTS

            if (_listOfCards.Count <= 0)
            {
                if (!_gameOver)
                    _gameOverHappySound.Play();
                
                _gameOver = true;
                
            }
        }


        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin();
        _spriteBatch.Draw(_spaceBGSprite, new Vector2(0, 0), Color.White);


        if (_gameOver)
        {
            _spriteBatch.Draw(_gameOverSprite, new Vector2(_graphics.PreferredBackBufferWidth / 2 -
                _gameOverSprite.Width / 2, _graphics.PreferredBackBufferHeight / 2 - _gameOverSprite.Height / 2), Color.White);
            //_spriteBatch.DrawString(_gameFont, "Press R to restart.", new Vector2(400 - _gameFont.MeasureString("Press R to restart.").X / 2, 350), Color.White);
        }

        //FOR AI - SOME AI-RELATED PRINTING
        _spriteBatch.DrawString(_gameFont, "Num Pairs Flipped: " + _numPairsFlipped, new Vector2(1000, 700), Color.White);


        _spriteBatch.End();

        if (!_gameOver)
        {
            for (int cardIndex = 0; cardIndex < _listOfCards.Count; cardIndex++)
            {
                _listOfCards[cardIndex].Draw(_spriteBatch);
            }
        }




        base.Draw(gameTime);
    }
}
