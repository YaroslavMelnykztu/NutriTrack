using NutriTrack.Models;
using NutriTrack.Services.Strategies;
using System;

namespace NutriTrack.Services
{
    public class CalorieCalculator
    {
        private ICalorieStrategy _strategy;

        // Конструктор за замовчуванням встановлює стратегію Mifflin-St Jeor
        public CalorieCalculator()
        {
            _strategy = new MifflinStJeorStrategy();
        }

        public void SetStrategy(ICalorieStrategy strategy)
        {
            _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }

        public double CalculateDailyGoal(User user)
        {
            if (_strategy == null)
                throw new InvalidOperationException("Strategy not set!");

            double bmr = _strategy.CalculateBMR(user);  // ← Правильна назва методу

            double multiplier = user.Activity switch
            {
                ActivityLevel.Sedentary => 1.2,
                ActivityLevel.Light => 1.375,
                ActivityLevel.Moderate => 1.55,
                ActivityLevel.Heavy => 1.725,
                ActivityLevel.Athlete => 1.5,
                _ => 1.2
            };

            return bmr * multiplier;
        }
    }
}
