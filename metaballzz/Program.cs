using Raylib_CSharp.Colors;
using metaballzz;
using Raylib_CSharp.Windowing;
using System.Numerics;
using Raylib_CSharp.Rendering;

Window.Init(800, 600, "Metaballzz");

float threshold = 1.3f;

Ball ball1 = new Ball(100, new Vector2(200, 200), Color.Red);
Ball ball2 = new Ball(50, new Vector2(500, 200), Color.Green);
Ball ball3 = new Ball(30, new Vector2(200, 500), Color.Blue);

List<Ball> balls = new List<Ball>();
balls.Add(ball1);
balls.Add(ball2);
balls.Add(ball3);


while (!Window.ShouldClose())
{
    Graphics.BeginDrawing();
    Graphics.ClearBackground(Color.RayWhite);

    for (int x = 0; x < 800; x += 1)
    {
        for (int y = 0; y < 600; y += 1)
        {
            Vector2 point = new Vector2(x, y);
            float sum = 0;
            Color color = new Color(0, 0, 0, 255);
            foreach (var ball in balls)
            {
                float influence = ball.BallzInfluence(point);
                sum += influence;
                color.R += (byte)(ball.color.R * influence * 0.5f);
                color.G += (byte)(ball.color.G * influence * 0.5f);
                color.B += (byte)(ball.color.B * influence * 0.5f);
            }
            if (sum >= threshold && sum <= threshold+0.1f)
            {
                foreach (var ball in balls)
                {
                    if(ball.IsPointInside(point))
                    {
                        //color = ball.color;

                        //color.A = 0;
                        break;
                    }
                }

                Graphics.DrawPixel(x, y, color);
            }
        }
    }

    balls.ForEach(b => b.Update());

    Graphics.EndDrawing();
}

