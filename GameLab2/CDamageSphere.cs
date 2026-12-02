using System.Windows;
using System.Windows.Media;

namespace GameLab2
{
    // Красная сфера: на 5 секунд увеличивает урон в 2 раза
    internal class CDamageSphere : CCollectable
    {
        private const double multiplier = 2.0;
        private const double duration = 5.0;

        public CDamageSphere(Point position, double size, double lifetime)
            : base(position, size, lifetime)
        {
            sprite.Fill = Brushes.IndianRed;
        }

        public override string Title => $"Урон x{multiplier} на {duration} с";

        public override bool onClick(Player player, Point mousePosition)
        {
            if (isMouseOnObject(mousePosition) == false)
                return false;

            player.AddEffect(new CActiveEffect(Title, multiplier, 1.0, duration));
            return true;
        }
    }
}
