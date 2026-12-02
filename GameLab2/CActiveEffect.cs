using System;

namespace GameLab2
{
    // Временный эффект, который игрок получает от бонусной сферы.
    // Эффекты хранятся у игрока списком, поэтому несколько эффектов
    // могут действовать одновременно (их множители перемножаются).
    public class CActiveEffect
    {
        public string Name { get; private set; }
        public double DamageMultiplier { get; private set; }   // 2.0 = урон в 2 раза больше
        public double CooldownMultiplier { get; private set; } // 0.5 = перезарядка в 2 раза быстрее

        private CCountdownTimer timer;

        public CActiveEffect(string name, double damageMultiplier, double cooldownMultiplier, double duration)
        {
            Name = name;
            DamageMultiplier = damageMultiplier;
            CooldownMultiplier = cooldownMultiplier;

            timer = new CCountdownTimer(duration);
            timer.reset(); // начинаем отсчёт длительности эффекта с нуля
        }

        public void update(double delta) { timer.update(delta); }
        public bool isOver() { return timer.isReady(); }
        public double getTimeLeft() { return timer.getTimeLeft(); }
    }
}
