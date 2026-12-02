using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace GameLab2
{
    // Контроллер бонусных сфер (адаптированный CController из GameLab3).
    // Вся логика появления / исчезновения / сбора сфер здесь, а не в окне.
    internal class CBonusController
    {
        // Все сферы хранятся в ОДНОМ списке через тип базового класса.
        // Благодаря полиморфизму контроллеру не важно, какая это сфера:
        // он просто вызывает onClick(), а нужный override выбирается сам.
        private List<CCollectable> objects;

        private Random rng;
        private Size sceneSize;
        private double time;            // сколько прошло с последнего появления
        private double nextSpawnTime;   // через сколько появится следующая сфера

        private double minSpawnTime = 2.0;
        private double maxSpawnTime = 5.0;
        private double minLifetime = 2.0;
        private double maxLifetime = 4.0;
        private double minSpriteSize = 28;
        private double maxSpriteSize = 40;

        public CBonusController(Size sceneSize)
        {
            rng = new Random();
            objects = new List<CCollectable>();
            this.sceneSize = sceneSize;
            time = 0;
            nextSpawnTime = RandomBetween(minSpawnTime, maxSpawnTime);
        }

        public List<CCollectable> Objects => objects;

        public void setSceneSize(Size size) { sceneSize = size; }

        private double RandomBetween(double min, double max)
        {
            return rng.NextDouble() * (max - min) + min;
        }

        // Создаёт сферу случайного типа в случайной точке зоны клика.
        // goldForSphere — сколько золота даст жёлтая сфера (зависит от текущего врага)
        public CCollectable spawnObject(BigNumber goldForSphere)
        {
            double size = RandomBetween(minSpriteSize, maxSpriteSize);
            double lifetime = RandomBetween(minLifetime, maxLifetime);
            Point position = new Point(
                rng.NextDouble() * Math.Max(0, sceneSize.Width - size),
                rng.NextDouble() * Math.Max(0, sceneSize.Height - size));

            CCollectable newObj;
            int roll = rng.Next(0, 100);
            if (roll < 40)
                newObj = new CGoldSphere(position, size, lifetime, goldForSphere);
            else if (roll < 70)
                newObj = new CDamageSphere(position, size, lifetime);
            else
                newObj = new CCooldownSphere(position, size, lifetime);

            objects.Add(newObj);
            return newObj;
        }

        // Тик: появление новых сфер и удаление тех, у кого кончилось время жизни
        public void update(double delta, Canvas canvas, BigNumber goldForSphere)
        {
            time += delta;
            if (time >= nextSpawnTime && sceneSize.Width > 0 && sceneSize.Height > 0)
            {
                time = 0;
                nextSpawnTime = RandomBetween(minSpawnTime, maxSpawnTime);
                CCollectable newObj = spawnObject(goldForSphere);
                canvas.Children.Add(newObj.getSprite());
            }

            for (int i = objects.Count - 1; i >= 0; i--)
            {
                if (objects[i].updateLifetime(delta))
                {
                    canvas.Children.Remove(objects[i].getSprite());
                    objects.RemoveAt(i);
                }
            }
        }

        // Клик по зоне: если попали по сфере — применяем её эффект и убираем её.
        // Возвращает собранную сферу или null, если клик был мимо сфер.
        public CCollectable? mouseClick(Point mousePosition, Canvas canvas, Player player)
        {
            for (int i = objects.Count - 1; i >= 0; i--)
            {
                CCollectable obj = objects[i];
                if (obj.onClick(player, mousePosition)) // полиморфный вызов
                {
                    canvas.Children.Remove(obj.getSprite());
                    objects.RemoveAt(i);
                    return obj;
                }
            }
            return null;
        }

        public void clear(Canvas canvas)
        {
            foreach (CCollectable obj in objects)
                canvas.Children.Remove(obj.getSprite());
            objects.Clear();
        }
    }
}
