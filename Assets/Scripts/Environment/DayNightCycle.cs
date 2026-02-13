using UnityEngine;
using System.Collections;
using SurvivalGame.Core;

namespace SurvivalGame.Environment
{
    public class DayNightCycle : Singleton<DayNightCycle>
    {
        [SerializeField] private Light directionalLight;
        [SerializeField] private float dayDurationSeconds = 120f;

        [Header("Lighting")]
        [SerializeField] private Gradient lightColorGradient;
        [SerializeField] private AnimationCurve lightIntensityCurve = AnimationCurve.EaseInOut(0, 0.1f, 1, 1.2f);

        [Header("Fog")]
        [SerializeField] private Gradient fogColorGradient;
        [SerializeField] private AnimationCurve fogDensityCurve = AnimationCurve.Linear(0, 0.01f, 1, 0.005f);

        /// <summary>
        /// Normalized time of day: 0 = midnight, 0.25 = sunrise, 0.5 = noon, 0.75 = sunset
        /// </summary>
        public float TimeOfDay { get; private set; } = 0.25f;
        public bool IsDay => TimeOfDay > 0.2f && TimeOfDay < 0.8f;
        public int DayCount { get; private set; } = 1;

        private bool _isRunning;
        private bool _wasDay = true;

        private void OnEnable()
        {
            GameEvents.OnGameStart += OnGameStart;
            GameEvents.OnGameOver += OnGameOver;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStart -= OnGameStart;
            GameEvents.OnGameOver -= OnGameOver;
        }

        private void OnGameStart()
        {
            TimeOfDay = 0.25f;
            DayCount = 1;
            _wasDay = true;
            _isRunning = true;
            StartCoroutine(CycleRoutine());
        }

        private void OnGameOver(string reason)
        {
            _isRunning = false;
            StopAllCoroutines();
        }

        /// <summary>
        /// Coroutine-driven cycle. Updates lighting at fixed intervals instead of every frame.
        /// </summary>
        private IEnumerator CycleRoutine()
        {
            float tickInterval = 0.5f;

            while (_isRunning)
            {
                TimeOfDay += tickInterval / dayDurationSeconds;

                if (TimeOfDay >= 1f)
                {
                    TimeOfDay -= 1f;
                    DayCount++;
                }

                ApplyLighting();

                bool isDay = IsDay;
                if (isDay != _wasDay)
                {
                    _wasDay = isDay;
                    GameEvents.FireDayNightChanged(isDay);

                    if (!isDay)
                        GameEvents.FireNotification("Night is falling... enemies grow stronger.");
                    else
                        GameEvents.FireNotification("Day " + DayCount + " has begun.");
                }

                GameEvents.FireTimeOfDayChanged(TimeOfDay);

                yield return new WaitForSeconds(tickInterval);
            }
        }

        private void ApplyLighting()
        {
            if (directionalLight == null) return;

            float sunAngle = (TimeOfDay - 0.25f) * 360f;
            directionalLight.transform.rotation = Quaternion.Euler(sunAngle, 170f, 0f);

            if (lightColorGradient != null)
                directionalLight.color = lightColorGradient.Evaluate(TimeOfDay);

            directionalLight.intensity = lightIntensityCurve.Evaluate(TimeOfDay);

            if (fogColorGradient != null)
                RenderSettings.fogColor = fogColorGradient.Evaluate(TimeOfDay);

            RenderSettings.fogDensity = fogDensityCurve.Evaluate(TimeOfDay);
        }
    }
}
