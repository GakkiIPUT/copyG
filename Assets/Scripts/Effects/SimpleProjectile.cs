using UnityEngine;
using System;

namespace Effects
{
    /// <summary>
    /// 目標へ向けてスプライト（または任意Prefab）を一直線に移動させる簡易プロジェクタイル演出。
    /// ダメージ適用は行わず、見た目のみ。到達時に対象側エフェクト/SEを再生するためのコールバックを持つ。
    /// </summary>
    public class SimpleProjectile : MonoBehaviour
    {
        public static SimpleProjectile Spawn(
            GameObject prefab,
            Vector3 startPos,
            Transform target,
            float speed,
            float maxLifetime,
            float arcHeight,
            Action onArrived)
        {
            if (prefab == null)
            {
                Debug.LogWarning("[SimpleProjectile] prefab is null → skip spawn");
                return null;
            }

            // 生成
            var go = Instantiate(prefab, startPos, Quaternion.identity);
            var prj = go.GetComponent<SimpleProjectile>();
            if (prj == null) prj = go.AddComponent<SimpleProjectile>();

            prj._target = target;
            prj._speed = Mathf.Max(0.01f, speed);
            prj._maxLifetime = Mathf.Max(0f, maxLifetime);
            prj._arc = Mathf.Max(0f, arcHeight);
            prj._onArrived = onArrived;

            // 初期回転（進行方向 + X軸に90度）
            prj.ApplyInitialRotation();

            Debug.Log($"[WitchAttack] Projectile Spawn: start={startPos}, target={(target ? target.position : startPos)}, speed={speed:F2}, maxLife={maxLifetime:F2}, arc={arcHeight:F2}");
            return prj;
        }

        [SerializeField] private Transform _visualRoot; // 見た目用root（任意）
        private Transform _target;
        private float _speed;
        private float _maxLifetime;
        private float _arc;
        private float _age;
        private Action _onArrived;

        private void ApplyInitialRotation()
        {
            // ターゲット方向を基準に向きを決定
            Vector3 dir = Vector3.forward;
            if (_target != null)
            {
                dir = (_target.position - transform.position);
                dir.y = 0f;
                if (dir.sqrMagnitude < 1e-6f) dir = Vector3.forward;
            }
            dir = dir.normalized;

            // 進行方向に回す（Y軸）
            var face = Quaternion.LookRotation(dir, Vector3.up);

            // スプライトが上向きのためX+90度で正面を見せる
            var rotFix = Quaternion.Euler(90f, 0f, 0f);

            // 適用先（_visualRoot があればそこへ、無ければ自身）
            var t = _visualRoot != null ? _visualRoot : transform;
            t.rotation = face * rotFix;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            _age += dt;
            if (_maxLifetime > 0f && _age >= _maxLifetime)
            {
                Destroy(gameObject);
                return;
            }

            if (_target == null)
            {
                // ターゲット喪失 → 前方へ直進
                transform.position += transform.forward * (_speed * dt);
                return;
            }

            // ターゲットXZへホーミング直線（必要ならここで回転も追従）
            Vector3 pos = transform.position;
            Vector3 dest = new Vector3(_target.position.x, pos.y, _target.position.z);
            Vector3 dir = (dest - pos);
            float dist = dir.magnitude;
            if (dist <= _speed * dt)
            {
                transform.position = dest;
                try { _onArrived?.Invoke(); } finally { Destroy(gameObject); }
                return;
            }

            dir = dir.normalized;
            transform.position += dir * (_speed * dt);

            // 見た目の向きも更新（移動方向 + X90）
            var face = Quaternion.LookRotation(dir, Vector3.up);
            var rotFix = Quaternion.Euler(90f, -90f, 0f);
            var t = _visualRoot != null ? _visualRoot : transform;
            t.rotation = face * rotFix;
        }
    }
}