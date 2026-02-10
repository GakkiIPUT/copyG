using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace Legacy
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Legacy/PoisonSwamp (Deprecated)")]
    public class PoisonSwamp : MonoBehaviour
    {
        public float lifeTime = 5f;
        public int damagePerTick = 1;
        public float tickInterval = 1f;
        public float radius = 2.5f; // ÉvÉåÉnÉuÇ…ê›íË (Collider è»ó™)
        public bool debugLog = false;

        private Dictionary<AdventurerHealth, float> _nextTickTime = new Dictionary<AdventurerHealth, float>();

        private void OnEnable()
        {
            if (tickInterval > 0f) StartCoroutine(TickLoop());
            if (lifeTime > 0f) Destroy(gameObject, lifeTime);
        }

        private IEnumerator TickLoop()
        {
            var wait = new WaitForSeconds(tickInterval);
            while (true)
            {
                ApplyTick();
                yield return wait;
            }
        }

        private void ApplyTick()
        {
            Vector2 center = new Vector2(transform.position.x, transform.position.z);
            float r2 = radius * radius;
            int applied = 0;
            var advs = AdventurerRegistry.All;

            for (int i = 0; i < advs.Count; i++)
            {
                var a = advs[i];
                if (a == null) continue;
                var hp = a.GetComponent<AdventurerHealth>();
                if (hp == null || hp.IsDead) continue;

                Vector2 pos = new Vector2(a.transform.position.x, a.transform.position.z);
                if ((pos - center).sqrMagnitude > r2) continue;

                float now = Time.time;
                if (!_nextTickTime.TryGetValue(hp, out float next) || now >= next)
                {
                    hp.TakeDamage(damagePerTick);
                    _nextTickTime[hp] = now + tickInterval;
                    applied++;
                }
            }

            if (debugLog)
                Debug.Log($"[PoisonSwamp-NoCollider] tick applied={applied}, dmg={damagePerTick}");
        }
    }
}