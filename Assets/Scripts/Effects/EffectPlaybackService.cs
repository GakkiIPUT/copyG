using UnityEngine;

public struct AttackEffectContext
{
    public Transform attacker;   // 発生元
    public Transform target;     // 省略可（null 可）
    public AttackVisualKind kind;
    public Transform attackerMuzzle; // 発射点があれば
}

[AddComponentMenu("VFX/EffectPlaybackService")]
public class EffectPlaybackService : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource audioSourcePrefab; // 3D/2D どちらでも可

    // シーンに1つ置く（または GameLoopManager 等で生成）
    private static EffectPlaybackService s_instance;
    public static EffectPlaybackService Instance
    {
        get
        {
            if (s_instance == null)
            {
                s_instance = FindFirstObjectByType<EffectPlaybackService>();
                if (s_instance == null)
                {
                    var go = new GameObject("EffectPlaybackService");
                    s_instance = go.AddComponent<EffectPlaybackService>();
                }
            }
            return s_instance;
        }
    }

    public void PlayAttackEffect(AttackEffectDefinition def, AttackEffectContext ctx)
    {
        if (def == null) return;

        // Self 側
        if (def.selfEffectPrefab != null && ctx.attacker != null)
        {
            var posRot = ResolveAnchor(def.selfAnchor, ctx.attacker, ctx.attackerMuzzle, def.alignToForward);
            var go = Instantiate(def.selfEffectPrefab, posRot.position + def.selfOffset, posRot.rotation);
            Destroy(go, def.selfLifeTime);
        }
        if (def.selfSE != null && ctx.attacker != null)
        {
            PlayOneShotAt(ctx.attacker.position + def.selfOffset, def.selfSE, def.selfSEVolume);
        }

        // Target 側
        if (ctx.target != null)
        {
            if (def.targetEffectPrefab != null)
            {
                var posRot = ResolveAnchor(def.targetAnchor, ctx.target, null, def.alignToForward);
                var go = Instantiate(def.targetEffectPrefab, posRot.position + def.targetOffset, posRot.rotation);
                Destroy(go, def.targetLifeTime);
            }
            if (def.targetSE != null)
            {
                PlayOneShotAt(ctx.target.position + def.targetOffset, def.targetSE, def.targetSEVolume);
            }
        }
    }

    private (Vector3 position, Quaternion rotation) ResolveAnchor(EffectAnchor anchor, Transform root, Transform muzzle, bool alignForward)
    {
        Vector3 pos = root.position;
        switch (anchor)
        {
            case EffectAnchor.SelfCenter:
            case EffectAnchor.TargetCenter:
                pos = root.position + Vector3.up * 0.7f; // 適度に持ち上げる（必要なら調整）
                break;
            case EffectAnchor.TargetFeet:
                pos = root.position;
                break;
            case EffectAnchor.SelfMuzzle:
                if (muzzle != null) pos = muzzle.position;
                else pos = root.position + root.forward * 0.5f;
                break;
        }
        Quaternion rot = alignForward ? Quaternion.LookRotation(root.forward, Vector3.up) : Quaternion.identity;
        return (pos, rot);
    }

    private void PlayOneShotAt(Vector3 pos, AudioClip clip, float volume)
    {
        if (clip == null) return;
        AudioSource src;
        if (audioSourcePrefab != null)
        {
            src = Instantiate(audioSourcePrefab, pos, Quaternion.identity);
        }
        else
        {
            var go = new GameObject("TempAudio");
            go.transform.position = pos;
            src = go.AddComponent<AudioSource>();
            src.spatialBlend = 1f; // 3D
        }
        src.clip = clip;
        src.volume = volume;
        src.Play();
        Destroy(src.gameObject, clip.length + 0.1f);
    }
}