using UnityEngine;

namespace Lab13
{
    /// <summary>Самостійна робота: стратегії пересування ворогів.</summary>
    public interface IMovementStrategy
    {
        string Name { get; }
        void Move(Transform self, Transform target, float deltaTime);
    }

    public class SlowMovement : IMovementStrategy
    {
        public string Name => "Повільна";
        public void Move(Transform self, Transform target, float dt)
        {
            self.position = Vector3.MoveTowards(self.position, target.position, 0.8f * dt);
        }
    }

    public class FastMovement : IMovementStrategy
    {
        public string Name => "Швидка";
        public void Move(Transform self, Transform target, float dt)
        {
            self.position = Vector3.MoveTowards(self.position, target.position, 3f * dt);
        }
    }

    /// <summary>Ривками: 0.3 с рух швидко, 0.7 с стоїть.</summary>
    public class DashMovement : IMovementStrategy
    {
        private float timer;
        public string Name => "Ривками";
        public void Move(Transform self, Transform target, float dt)
        {
            timer += dt;
            if (timer % 1f < 0.3f)
                self.position = Vector3.MoveTowards(self.position, target.position, 6f * dt);
        }
    }

    /// <summary>Context для ворога: стратегію можна змінити в будь-який момент.</summary>
    public class EnemyMover : MonoBehaviour
    {
        public Transform target;
        private IMovementStrategy strategy = new SlowMovement();

        public string StrategyName => strategy.Name;

        public void SetStrategy(IMovementStrategy newStrategy)
        {
            strategy = newStrategy;
            Debug.Log($"{name}: стратегія руху — {strategy.Name}");
        }

        void Update()
        {
            if (target != null) strategy.Move(transform, target, Time.deltaTime);
        }
    }

    /// <summary>Керування: перемикає стратегію всіх ворогів кнопками.</summary>
    public class EnemyMovementDemo : MonoBehaviour
    {
        public EnemyMover[] enemies;

        void OnGUI()
        {
            GUI.Label(new Rect(Screen.width - 260, 10, 250, 25), "Стратегія руху ворогів:");
            if (GUI.Button(new Rect(Screen.width - 260, 40, 250, 28), "Повільна")) SetAll(new SlowMovement());
            if (GUI.Button(new Rect(Screen.width - 260, 72, 250, 28), "Швидка")) SetAll(new FastMovement());
            if (GUI.Button(new Rect(Screen.width - 260, 104, 250, 28), "Ривками")) SetAll(new DashMovement());
        }

        void SetAll(IMovementStrategy s)
        {
            foreach (var e in enemies) if (e != null) e.SetStrategy(s is DashMovement ? new DashMovement() : s);
        }
    }
}
