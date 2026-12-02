using System;

namespace GameLab2
{
    // Отсчёт времени (перезарядка атаки, длительность эффекта сферы).
    // Вынесен в отдельный класс, чтобы Player не считал время сам —
    // один и тот же таймер используется и для перезарядки, и для эффектов.
    public class CCountdownTimer
    {
        private double targetTime;   // сколько секунд нужно отсчитать
        private double currentTime;  // сколько секунд уже прошло

        public CCountdownTimer(double targetTime)
        {
            this.targetTime = targetTime;
            this.currentTime = targetTime; // при создании таймер уже "готов"
        }

        public void setTargetTime(double time) { targetTime = time; }
        public double getTargetTime() { return targetTime; }

        // Сколько секунд осталось до готовности
        public double getTimeLeft() { return Math.Max(0, targetTime - currentTime); }

        // Доля прошедшего времени от 0 до 1 (для полоски перезарядки)
        public double getProgress()
        {
            if (targetTime <= 0) return 1;
            return Math.Min(1, currentTime / targetTime);
        }

        public void update(double delta)
        {
            if (currentTime < targetTime)
                currentTime += delta;
        }

        public void reset() { currentTime = 0; }
        public bool isReady() { return currentTime >= targetTime; }
    }
}
