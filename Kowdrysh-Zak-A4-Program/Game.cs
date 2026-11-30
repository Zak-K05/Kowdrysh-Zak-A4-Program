// Include code libraries you need below (use the namespace).
using System;
using System.Numerics;
using System.Security.Cryptography;

// The namespace your code is in.
namespace Game10003
{
    
    public class Game
    {
        // Player
        Vector2 playerPosition = new Vector2(450, 400);
        Vector2 playerVelocity = new Vector2(0, 0);
        int playerSize = 20;
        float playerGravity = 0.1f;
        float playerSpeed = 2.5f;
        float playerJumpSpeed = 5f;

        // Platforms
        Vector2 platformSize = new Vector2(50, 10);
        Vector2[] platformPositions = { 
            new Vector2(275, 700),
            new Vector2(450, 200),
        };
        
        public void Setup()
        {
            Window.SetSize(600, 800);
            Window.TargetFPS = 60;

            
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(Color.OffWhite);

            DrawPlatforms();
            HandlePlayer();
        }

        void HandlePlayer()
        {
            // Apply gravity once per frame
            playerVelocity = new Vector2(playerVelocity.X, playerVelocity.Y + playerGravity);

            // Move player 
            HandleInput();
            playerPosition = playerPosition + playerVelocity;

            for (int i = 0; i < platformPositions.Length; i++)
            {
                // Landing on top of the platform while moving downward
                if (playerVelocity.Y >= 0 &&
                    playerPosition.X + playerSize >= platformPositions[i].X &&
                    playerPosition.X - playerSize <= platformPositions[i].X + platformSize.X &&
                    playerPosition.Y + playerSize >= platformPositions[i].Y &&
                    playerPosition.Y - playerVelocity.Y + playerSize <= platformPositions[i].Y)
                {
                    playerPosition = new Vector2(playerPosition.X, platformPositions[i].Y - playerSize);
                    playerVelocity = new Vector2(playerVelocity.X, 0);
                    HandleJump();
                    break;
                }
            }

            // Landing on ground
            if (playerPosition.Y + playerSize >= 800)
            {
                playerPosition = new Vector2(playerPosition.X, 800 - playerSize);
                playerVelocity = new Vector2(playerVelocity.X, 0);
                HandleJump();
            }

            // Draw player at position
            Draw.FillColor = Color.Blue;
            Draw.Rectangle(playerPosition, new Vector2(playerSize, playerSize));
        }


        void HandleInput()
        {
            if (Input.IsKeyboardKeyDown(KeyboardInput.A))
            {
                playerVelocity = new Vector2(-playerSpeed, playerVelocity.Y);
            }
            else if (Input.IsKeyboardKeyDown(KeyboardInput.D))
            {
                playerVelocity = new Vector2(playerSpeed, playerVelocity.Y);
            }
            else
            {
                playerVelocity = new Vector2(0, playerVelocity.Y);
            }
        }

        void HandleJump()
        {
            if (Input.IsKeyboardKeyPressed(KeyboardInput.W))
            {
                playerVelocity = new Vector2(playerVelocity.X, -playerJumpSpeed);
            }
        }


        void DrawPlatforms()
        {
            Draw.FillColor = Color.Red;
            
            for (int i = 0; i < platformPositions.Length; i++)
            {
                Draw.Rectangle(platformPositions[i], platformSize);
            }
        }
    }
}
