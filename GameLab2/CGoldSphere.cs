using System.Windows;
using System.Windows.Media;

namespace GameLab2
{
    // Жёлтая сфера: моментально добавляет золото
    internal class CGoldSphere : CCollectable
    {
        private BigNumber goldAmount;

        public CGoldSphere(Point position, double size, double lifetime, BigNumber goldAmount)
            : base(position, size, lifetime) // сначала отрабатывает конструктор CCollectable
        {
            this.goldAmount = goldAmount;
            sprite.Fill = Brushes.Gold;
        }

        public override string Title => $"Золото +{goldAmount}";

        public override bool onClick(Player player, Point mousePosition)
        {
            if (isMouseOnObject(mousePosition) == false)
                return false;

            player.AddGold(goldAmount);
            return true;
        }
    }
}
