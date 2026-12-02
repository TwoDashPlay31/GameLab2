using System;
using System.Collections.Generic;
using System.Text;

namespace GameLab2
{
    internal class Player
    {
        private int lvl;
        private BigNumber gold;
        private BigNumber damage;
        private double damageModifier;
        private BigNumber upgradeCost;
        private double upgradeModifier;

        // Перезарядка между атаками. Время считает отдельный класс CCountdownTimer,
        // игрок только хранит ссылку на него и спрашивает "готов ли удар".
        private const double baseCooldown = 1.0; // секунды
        private CCountdownTimer cooldownTimer;

        public int Lvl { get => lvl; private set => lvl = value; }
        public BigNumber Gold { get => gold; private set => gold = value; }
        public BigNumber Damage { get => damage; private set => damage = value; }
        public double DamageModifier { get => damageModifier; private set => damageModifier = value; }
        public BigNumber UpgradeCost { get => upgradeCost; private set => upgradeCost = value; }
        public double UpgradeModifier { get => upgradeModifier; private set => upgradeModifier = value; }

        public double CooldownTimeLeft => cooldownTimer.getTimeLeft();
        public double CooldownProgress => cooldownTimer.getProgress();
        public bool CanAttack => cooldownTimer.isReady();

        public Player()
        {
            lvl = 1;
            gold = new BigNumber("0");
            damage = new BigNumber("5");
            upgradeCost = new BigNumber("10");
            damageModifier = 1.5;
            upgradeModifier = 1.2;

            cooldownTimer = new CCountdownTimer(baseCooldown);

            RecalculateStats();
        }

        // Вызывается каждый тик игрового таймера
        public void Update(double delta)
        {
            cooldownTimer.update(delta);
        }

        // Попытка ударить: если перезарядка не закончилась — удара нет
        public bool TryAttack()
        {
            if (!cooldownTimer.isReady()) return false;

            cooldownTimer.reset();
            return true;
        }

        public void AddGold(BigNumber amount)
        {
            if (amount != null)
            {
                gold = gold + amount;
            }
        }

        public bool TryUpgrade()
        {
            if (TrySpendGold(upgradeCost))
            {
                lvl++;
                RecalculateStats();
                return true;
            }
            return false;
        }

        public BigNumber DealDamage()
        {
            return CalculateTotalDamage();
        }

        private void RecalculateStats()
        {
            damage = CalculateTotalDamage();
            upgradeCost = CalculateNextUpgradeCost();
        }

        private BigNumber CalculateNextUpgradeCost()
        {

            BigNumber currentCost = new BigNumber("10");

            for (int i = 1; i < lvl; i++)
            {
                double currentMultiplier = upgradeModifier * i;
                currentCost = currentCost * currentMultiplier;
            }
            return currentCost;
        }

        private BigNumber CalculateTotalDamage()
        {
            BigNumber baseDamage = new BigNumber("5");

            for (int i = 1; i < lvl; i++)
            {
                baseDamage = baseDamage * damageModifier;
            }
            return baseDamage;
        }

        private bool TrySpendGold(BigNumber amount)
        {

            if (amount > gold)
            {
                return false;
            }

            gold = gold - amount;
            return true;
        }
    }
}
