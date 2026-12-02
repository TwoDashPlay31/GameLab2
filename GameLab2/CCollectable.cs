using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace GameLab2
{
    // Общий абстрактный родитель всех бонусных сфер (перенесён из GameLab3).
    // Хранит то, что есть у любой сферы: позицию, размер, время жизни и спрайт.
    // Что именно делает сфера при клике — решает наследник (abstract onClick).
    internal abstract class CCollectable
    {
        private Point position;
        protected Size size;
        private double lifetime;
        protected Ellipse sprite;

        public CCollectable(Point position, double size, double lifetime)
        {
            this.position = position;
            this.size = new Size(size, size);
            this.lifetime = lifetime;

            sprite = new Ellipse();
            sprite.Fill = Brushes.Gray;
            sprite.StrokeThickness = 2;
            sprite.Stroke = Brushes.Black;
            sprite.Width = this.size.Width;
            sprite.Height = this.size.Height;
            sprite.RenderTransform = new TranslateTransform(position.X, position.Y);
        }

        // Абстрактный метод: у сферы нет "общего" поведения при клике,
        // поэтому каждый наследник ОБЯЗАН его переопределить через override.
        // Возвращает true, если клик попал по сфере и эффект применён.
        public abstract bool onClick(Player player, Point mousePosition);

        // Название сферы для лога (тоже своё у каждого наследника)
        public abstract string Title { get; }

        public Ellipse getSprite() { return sprite; }

        // Уменьшаем время жизни, true — сфера "умерла" и её надо убрать
        public bool updateLifetime(double delta)
        {
            lifetime -= delta;
            return lifetime <= 0;
        }

        // Попадание считается от центра круга
        public bool isMouseOnObject(Point mousePosition)
        {
            double centerX = position.X + size.Width / 2;
            double centerY = position.Y + size.Height / 2;

            double distance = Math.Sqrt(Math.Pow(mousePosition.X - centerX, 2) +
                                        Math.Pow(mousePosition.Y - centerY, 2));
            return distance <= (size.Width / 2);
        }
    }
}
