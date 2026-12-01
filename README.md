# Лабораторна робота №13. Патерн Strategy

**Мета:** змінювати поведінку об'єкта під час виконання через взаємозамінні стратегії.

Сцена: `Assets/Lab13_Strategy/Scenes/Lab13_Strategy.unity`. Клавіші `1–4` — вибір атаки, `Space` — атакувати.

## Що реалізовано
- `AttackStrategies.cs` — `IAttackStrategy`, `MeleeAttack`, `RangedAttack`, `MagicAttack` + `PoisonAttack`, доданий **без змін** у класі `Player` (Context).
- `PlayerController` — перемикання стратегії кнопками/клавішами, повідомлення про обрану атаку в Console.
- **Самостійна робота:** `EnemyMovement.cs` — стратегії пересування ворогів (`SlowMovement`, `FastMovement`, `DashMovement` — ривками); три вороги переслідують гравця, стратегію можна змінити кнопками під час гри.

## Порівняння зі звичайними умовами
Замість `if/else` за типом атаки/руху кожна поведінка — окремий клас. Нова поведінка не змінює Context.

## Як відкрити
Відкрити теку проєкту в Unity Hub (**Unity 6.3 LTS, 6000.3.29f1**), відкрити сцену з теки `Assets/Lab13_Strategy/Scenes` і натиснути **Play**.
