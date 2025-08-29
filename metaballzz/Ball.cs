using Raylib_CSharp.Colors;
using Raylib_CSharp.Interact;
using Raylib_CSharp.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace metaballzz
{
    public class Ball
    {
        public int radius;
        public Vector2 position;
        public Color color;

        public Vector2 lastMousePos;
        public Vector2 mousePos;

        public bool isDragging = false;

        public Ball(int radius, Vector2 position, Color color)
        {
            this.radius = radius;
            this.position = position;
            this.color = color;
        }

        public void Update()
        {
            if(Input.IsMouseButtonPressed(MouseButton.Left))
            {
                isDragging = true;
                lastMousePos = Input.GetMousePosition();
            }
            if (Input.IsMouseButtonDown(MouseButton.Left) && isDragging)
            {
                mousePos = Input.GetMousePosition();
                if(Vector2.Distance(mousePos, position) < radius)
                {
                    Vector2 delta = mousePos - lastMousePos;
                    position += delta;
                    lastMousePos = mousePos;   
                }
            }
            if (Input.IsMouseButtonReleased(MouseButton.Left))
            {
                isDragging = false;
            }
        }

        public float BallzInfluence(Vector2 point)
        {
            return radius / Vector2.Distance(point, position);
        }

        public bool IsPointInside(Vector2 point)
        {
            return Vector2.Distance(point, position) < radius;
        }

        public void Draw()
        {
            Graphics.DrawCircle((int)position.X, (int)position.Y, radius, color);
            
        }
    }
}
