using System.Windows;
using System.Windows.Media;

namespace GameLab2
{
    // Синяя сфера: на 5 секунд уменьшает перезарядку между атаками в 2 раза
    internal class CCooldownSphere : CCollectable
    {
        private const double multiplier = 0.5;
        private const double duration = 5.0;

        public CCooldownSphere(Point position, double size, double lifetime)
            : base(position, size, lifetime)
        {
            sprite.Fill = Brushes.SteelBlue;
        }

        public override string Title => $"Перезарядка x{multiplier} на {duration} с";

        public override bool onClick(Player player, Point mousePosition)
        {
            if (isMouseOnObject(mousePosition) == false)
                return false;

            player.AddEffect(new CActiveEffect(Title, 1.0, multiplier, duration));
            return true;
        }
    }
}
