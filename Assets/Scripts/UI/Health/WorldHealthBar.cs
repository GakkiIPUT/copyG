using UnityEngine;
using UnityEngine.UI;

public class WorldHealthBar : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private Image fillImage;

    [Header("プロバイダ（参照/検索）")]
    [SerializeField] private Component healthProvider;   // 直接割り当て用
    [SerializeField] private GameObject providerObject;  // 任意の GameObject から検索
    [SerializeField] private string providerTag;         // Tag 検索
    [SerializeField] private string providerName;        // 名前検索
    [SerializeField] private string providerTypeName;    // 型名検索（例: "TestHealth"）

    // 共通ヘルスインターフェース
    public interface IHealth
    {
        int CurrentHP { get; }
        int MaxHP { get; }
        bool IsDead { get; }
        bool HasPercent { get; }
        float HPPercent { get; }
    }

    private IHealth cachedHealth;

    private void Awake()
    {
        BindHealthProvider();
        ValidateImage();
        if (fillImage != null && cachedHealth != null) UpdateFill();
    }

    private void OnEnable()
    {
        // 再有効化時に参照が失われていた場合の保険
        if (cachedHealth == null) BindHealthProvider();
        if (fillImage != null && cachedHealth != null) UpdateFill();
    }

    private void Update()
    {
        if (fillImage == null || cachedHealth == null) return;
        UpdateFill();
    }

    private void BindHealthProvider()
    {
        // 1) 直接割り当て優先
        if (healthProvider != null)
        {
            cachedHealth = WrapHealth(healthProvider);
            if (cachedHealth != null) return;
        }

        // 2) providerObject から推測
        if (providerObject != null)
        {
            var comp = PickHealthComponent(providerObject);
            if (comp != null)
            {
                healthProvider = comp;
                cachedHealth = WrapHealth(comp);
                if (cachedHealth != null) return;
            }
        }

        // 3) Tag 検索
        if (!string.IsNullOrEmpty(providerTag))
        {
            var go = GameObject.FindWithTag(providerTag);
            if (go != null)
            {
                providerObject = go;
                var comp = PickHealthComponent(go);
                if (comp != null)
                {
                    healthProvider = comp;
                    cachedHealth = WrapHealth(comp);
                    if (cachedHealth != null) return;
                }
            }
        }

        // 4) 名前検索
        if (!string.IsNullOrEmpty(providerName))
        {
            var go = GameObject.Find(providerName);
            if (go != null)
            {
                providerObject = go;
                var comp = PickHealthComponent(go);
                if (comp != null)
                {
                    healthProvider = comp;
                    cachedHealth = WrapHealth(comp);
                    if (cachedHealth != null) return;
                }
            }
        }

        // 5) 型名検索（例: "TestHealth"）
        if (!string.IsNullOrEmpty(providerTypeName))
        {
            var type = System.Type.GetType(providerTypeName);
            if (type == null)
            {
                foreach (var asm in System.AppDomain.CurrentDomain.GetAssemblies())
                {
                    type = asm.GetType(providerTypeName);
                    if (type != null) break;
                }
            }
            if (type != null)
            {
                var comp = Object.FindFirstObjectByType(type) as Component;
                if (comp != null)
                {
                    healthProvider = comp;
                    providerObject = comp.gameObject;
                    cachedHealth = WrapHealth(comp);
                    if (cachedHealth != null) return;
                }
            }
        }

        if (cachedHealth == null)
            Debug.LogWarning("[WorldHealthBar] Health プロバイダが見つかりません。healthProvider/provider* の設定を確認してください。");
    }

    private Component PickHealthComponent(GameObject go)
    {
        // 優先順でヘルスっぽいものを拾う
        var mh = go.GetComponent<MonsterHealth>();
        if (mh != null) return mh;
        var ah = go.GetComponent<AdventurerHealth>();
        if (ah != null) return ah;
        var th = go.GetComponent<TestHealth>();
        if (th != null) return th;
        // IDamageable 実装を最後に拾う
        var mb = go.GetComponent<MonoBehaviour>();
        if (mb is IDamageable) return mb;
        return null;
    }

    private void ValidateImage()
    {
        if (fillImage == null)
        {
            Debug.LogWarning("[WorldHealthBar] fillImage が未設定です。Image を割り当ててください。");
            return;
        }
        if (fillImage.type != Image.Type.Filled)
            fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;
        fillImage.fillOrigin = 0;
    }

    private void UpdateFill()
    {
        float ratio;
        if (cachedHealth.HasPercent)
        {
            ratio = Mathf.Clamp01(cachedHealth.HPPercent);
        }
        else
        {
            int max = Mathf.Max(1, cachedHealth.MaxHP);
            ratio = Mathf.Clamp01(cachedHealth.CurrentHP / (float)max);
        }
        fillImage.fillAmount = ratio;
        fillImage.enabled = !cachedHealth.IsDead;
    }

    private static IHealth WrapHealth(Component c)
    {
        if (c is MonsterHealth mh) return new MonsterHealthAdapter(mh);
        if (c is AdventurerHealth ah) return new AdventurerHealthAdapter(ah);
        if (c is TestHealth th) return new TestHealthAdapter(th);
        if (c is IDamageable dmg) return new DamageableAdapter(dmg);
        return null;
    }

    private class MonsterHealthAdapter : IHealth
    {
        private readonly MonsterHealth h;
        public MonsterHealthAdapter(MonsterHealth h) { this.h = h; }
        public int CurrentHP => h.CurrentHP;
        public int MaxHP => h.MaxHP;
        public bool IsDead => h.IsDead;
        public bool HasPercent => false;
        public float HPPercent => 0f;
    }

    private class AdventurerHealthAdapter : IHealth
    {
        private readonly AdventurerHealth h;
        public AdventurerHealthAdapter(AdventurerHealth h) { this.h = h; }
        public int CurrentHP => h.GetCurrentHP();
        public int MaxHP
        {
            get
            {
                float p = Mathf.Clamp01(h.GetHPPercent());
                int cur = Mathf.Max(0, h.GetCurrentHP());
                if (p <= 0.0001f) return cur;
                return Mathf.Max(cur, Mathf.RoundToInt(cur / p));
            }
        }
        public bool IsDead => h.IsDead;
        public bool HasPercent => true;
        public float HPPercent => Mathf.Clamp01(h.GetHPPercent());
    }

    private class TestHealthAdapter : IHealth
    {
        private readonly TestHealth t;
        public TestHealthAdapter(TestHealth t) { this.t = t; }
        public int CurrentHP => SafeGet(t.GetCurrentHealth);
        public int MaxHP => Mathf.Max(1, SafeGet(t.GetMaxHealth));
        public bool IsDead => CurrentHP <= 0;
        public bool HasPercent => false;
        public float HPPercent => 0f;

        private static int SafeGet(System.Func<int> func)
        {
            try { return func(); }
            catch { return 0; }
        }
    }

    private class DamageableAdapter : IHealth
    {
        private readonly IDamageable d;
        public DamageableAdapter(IDamageable d) { this.d = d; }
        public int CurrentHP => SafeGet(d.GetCurrentHealth);
        public int MaxHP => Mathf.Max(1, SafeGet(d.GetMaxHealth));
        public bool IsDead => CurrentHP <= 0;
        public bool HasPercent => false;
        public float HPPercent => 0f;

        private static int SafeGet(System.Func<int> func)
        {
            try { return func(); }
            catch { return 0; }
        }
    }

    // 公開API（ヘルス供給元の差し替え用）
    public void SetHealthProvider(Component provider)
    {
        healthProvider = provider;
        providerObject = provider != null ? provider.gameObject : null;
        cachedHealth = WrapHealth(provider);
        if (cachedHealth == null) Debug.LogWarning("[WorldHealthBar] 指定プロバイダがヘルス対応ではありません。");
        else if (fillImage != null) UpdateFill();
    }

    public void SetHealthProviderByObject(GameObject go)
    {
        providerObject = go;
        var comp = PickHealthComponent(go);
        healthProvider = comp;
        cachedHealth = comp != null ? WrapHealth(comp) : null;
        if (cachedHealth == null) Debug.LogWarning("[WorldHealthBar] 指定オブジェクトからヘルスを取得できません。");
        else if (fillImage != null) UpdateFill();
    }

    public void SetHealthProviderByTag(string tag)
    {
        providerTag = tag;
        var go = GameObject.FindWithTag(tag);
        if (go != null) SetHealthProviderByObject(go);
        else Debug.LogWarning($"[WorldHealthBar] Tag '{tag}' のオブジェクトが見つかりません。");
    }

    public void SetHealthProviderByName(string name)
    {
        providerName = name;
        var go = GameObject.Find(name);
        if (go != null) SetHealthProviderByObject(go);
        else Debug.LogWarning($"[WorldHealthBar] 名前 '{name}' のオブジェクトが見つかりません。");
    }

    public void SetHealthProviderByType(string typeName)
    {
        providerTypeName = typeName;
        var type = System.Type.GetType(typeName);
        if (type == null)
        {
            foreach (var asm in System.AppDomain.CurrentDomain.GetAssemblies())
            {
                type = asm.GetType(typeName);
                if (type != null) break;
            }
        }
        if (type != null)
        {
            var comp = Object.FindFirstObjectByType(type) as Component;
            if (comp != null) SetHealthProvider(comp);
            else Debug.LogWarning($"[WorldHealthBar] 型 '{typeName}' のコンポーネントが見つかりません。");
        }
        else
        {
            Debug.LogWarning($"[WorldHealthBar] 型 '{typeName}' を解決できません。");
        }
    }
}