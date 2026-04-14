using System;
using UnityEngine;
using VerbalFray.Data;

namespace VerbalFray.Core
{
    public class FighterController : MonoBehaviour
    {
        [Header("Stats")]
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private int currentHealth;

        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private Transform effectSpawnPoint;

        public int CurrentHealth => currentHealth;
        public int MaxHealth => maxHealth;

        // Events for UI and Sound hooks (Crucial for Multiplayer decoupling)
        public event Action<int, int> OnHealthChanged; // (current, max)
        public event Action OnDeath;
        public event Action<CombatMoveSO> OnMoveExecuted;

        private void Awake()
        {
            currentHealth = maxHealth;
        }

        private void Start()
        {
            // Initial UI sync
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        /// <summary>
        /// Logic to execute a validated combat move.
        /// </summary>
        public void ExecuteMove(CombatMoveSO move, FighterController target)
        {
            Debug.Log($"[Fighter] {gameObject.name} executing {move.word.ToUpper()}!");

            // 1. Play Local Animation
            if (animator != null && !string.IsNullOrEmpty(move.animationTrigger))
            {
                animator.SetTrigger(move.animationTrigger);
            }

            // 2. Spawn Effects
            if (move.impactEffectPrefab != null && effectSpawnPoint != null)
            {
                Instantiate(move.impactEffectPrefab, target.effectSpawnPoint.position, Quaternion.identity);
            }

            // 3. Trigger Move Event
            OnMoveExecuted?.Invoke(move);
        }

        public void TakeDamage(int amount)
        {
            if (amount <= 0) return;

            currentHealth -= amount;
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            if (animator != null) animator.SetTrigger("Hit");

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        public void Heal(int amount)
        {
            if (amount <= 0) return;

            currentHealth += amount;
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            
            // Play heal animation/FX here
        }

        private void Die()
        {
            if (animator != null) animator.SetTrigger("Die");
            OnDeath?.Invoke();
            Debug.Log($"[Fighter] {gameObject.name} has fallen.");
        }
    }
}
