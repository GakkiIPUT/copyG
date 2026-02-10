using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(AdventurerData))]
public class AdventurerDataDrawer : PropertyDrawer
{
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float lh = EditorGUIUtility.singleLineHeight;
        float sp = 4f;
        float height = 0f;

        float H(string prop)
        {
            var p = property.FindPropertyRelative(prop);
            return EditorGUI.GetPropertyHeight(p, true) + sp;
        }

        // 基本
        height += lh + sp;
        height += H("adventurerName");
        height += H("maxHP");
        height += H("moveSpeed");
        height += H("attackPower");
        height += H("attackRange");
        height += H("attackType"); // ← これが不足していた

        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
        if (attackType != AttackType.Multi)
        {
            height += H("attackCount");
            height += H("attackCooldown");
        }

        // 行動/スポーン
        height += lh + sp;
        height += H("patrolActionRange");
        height += H("patrolRange");
        height += H("spawnTime");
        height += H("adventurerPrefab");

        // ターゲット選択
        height += lh + sp;
        height += H("targetTags");
        height += H("targetMode");

        // 攻撃設定
        height += lh + sp;
        height += H("attackAngle");

        // マルチアタック
        if (attackType == AttackType.Multi)
        {
            height += lh + sp;
            height += H("multiAttackMode");
            height += H("multiAttackCount");
            height += H("multiAttackDuration");
            height += H("multiAttackCooldown");
        }

        // フラグ
        height += lh + sp;
        height += H("canMoveWhileAttacking");

        // DP
        height += lh + sp;
        height += H("rewardDP");

        // 死亡時効果
        height += lh + sp;
        height += H("deathEffectType");
        var deathType = (AdventurerDeathEffectType)property.FindPropertyRelative("deathEffectType").enumValueIndex;
        if (deathType == AdventurerDeathEffectType.Explosion)
        {
            height += H("explosionRadius");
            height += H("explosionDamage");
        }

        // Targeting Override
        height += lh + sp;
        height += H("targetMonsterOverrideRadius");
        height += H("targetMonsterHardEngageRadius");
        height += H("targetMonsterLayer");
        height += H("targetRetargetInterval");
        height += H("targetDisengagePadding");

        // Gizmo
        height += lh + sp;
        height += H("gizmoShowAttackRange");
        height += H("gizmoAttackRangeFill");
        height += H("gizmoAttackRangeOutline");
        height += H("gizmoAttackArcSegments");

        return height + 20f;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        float y = position.y + 2;
        float lh = EditorGUIUtility.singleLineHeight;
        float sp = 4f;
        float fullWidth = position.width;

        float boxHeight = GetPropertyHeight(property, label) - 4f;
        GUI.Box(new Rect(position.x, position.y + 2, position.width, boxHeight), GUIContent.none);

        void Draw(string prop, string text)
        {
            var p = property.FindPropertyRelative(prop);
            float ph = EditorGUI.GetPropertyHeight(p, true);
            EditorGUI.PropertyField(new Rect(position.x + 5, y, fullWidth - 10, ph), p, new GUIContent(text), true);
            y += ph + sp;
        }

        // 基本
        EditorGUI.LabelField(new Rect(position.x + 5, y, fullWidth, lh), "基本", EditorStyles.boldLabel);
        y += lh + sp;
        Draw("adventurerName", "Adventurer Name");
        Draw("maxHP", "Max HP");
        Draw("moveSpeed", "Move Speed");
        Draw("attackPower", "Attack Power");
        Draw("attackRange", "Attack Range");

        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
        Draw("attackType", "Attack Type");
        if (attackType != AttackType.Multi)
        {
            Draw("attackCount", "Attack Count");
            Draw("attackCooldown", "Attack Cooldown");
        }

        // 行動/スポーン
        EditorGUI.LabelField(new Rect(position.x + 5, y, fullWidth, lh), "行動/スポーン", EditorStyles.boldLabel);
        y += lh + sp;
        Draw("patrolActionRange", "Patrol Action Range");
        Draw("patrolRange", "Patrol Range");
        Draw("spawnTime", "Spawn Time");
        Draw("adventurerPrefab", "Adventurer Prefab");

        // ターゲット選択
        EditorGUI.LabelField(new Rect(position.x + 5, y, fullWidth, lh), "ターゲット選択", EditorStyles.boldLabel);
        y += lh + sp;
        Draw("targetTags", "Target Tags");
        Draw("targetMode", "Target Select Mode");

        // 攻撃設定
        EditorGUI.LabelField(new Rect(position.x + 5, y, fullWidth, lh), "攻撃設定", EditorStyles.boldLabel);
        y += lh + sp;
        Draw("attackAngle", "Attack Angle");

        // マルチアタック
        if (attackType == AttackType.Multi)
        {
            EditorGUI.LabelField(new Rect(position.x + 5, y, fullWidth, lh), "マルチアタック", EditorStyles.boldLabel);
            y += lh + sp;
            Draw("multiAttackMode", "Multi Attack Mode");
            Draw("multiAttackCount", "Multi Attack Count");
            Draw("multiAttackDuration", "Multi Attack Duration");
            Draw("multiAttackCooldown", "Multi Attack Cooldown");
        }

        // フラグ
        EditorGUI.LabelField(new Rect(position.x + 5, y, fullWidth, lh), "フラグ", EditorStyles.boldLabel);
        y += lh + sp;
        Draw("canMoveWhileAttacking", "Can Move While Attacking");

        // DP
        EditorGUI.LabelField(new Rect(position.x + 5, y, fullWidth, lh), "DP", EditorStyles.boldLabel);
        y += lh + sp;
        Draw("rewardDP", "Reward DP");

        // 死亡時効果
        EditorGUI.LabelField(new Rect(position.x + 5, y, fullWidth, lh), "死亡時効果", EditorStyles.boldLabel);
        y += lh + sp;
        Draw("deathEffectType", "Death Effect");
        var deathType = (AdventurerDeathEffectType)property.FindPropertyRelative("deathEffectType").enumValueIndex;
        if (deathType == AdventurerDeathEffectType.Explosion)
        {
            Draw("explosionRadius", "Explosion Radius");
            Draw("explosionDamage", "Explosion Damage");
        }

        // Targeting Override
        EditorGUI.LabelField(new Rect(position.x + 5, y, fullWidth, lh), "Targeting Override", EditorStyles.boldLabel);
        y += lh + sp;
        Draw("targetMonsterOverrideRadius", "Monster Override Radius");
        Draw("targetMonsterHardEngageRadius", "Monster Hard Engage Radius");
        Draw("targetMonsterLayer", "Monster Layer Mask");
        Draw("targetRetargetInterval", "Retarget Interval");
        Draw("targetDisengagePadding", "Disengage Padding");

        // Gizmo
        EditorGUI.LabelField(new Rect(position.x + 5, y, fullWidth, lh), "Gizmo (SceneView)", EditorStyles.boldLabel);
        y += lh + sp;
        Draw("gizmoShowAttackRange", "Show Attack Range");
        Draw("gizmoAttackRangeFill", "Attack Range Fill");
        Draw("gizmoAttackRangeOutline", "Attack Range Outline");
        Draw("gizmoAttackArcSegments", "Attack Arc Segments");

        EditorGUI.EndProperty();
    }
}



//死亡時効果表示されない-----------------------------
//using UnityEngine;
//using UnityEditor;
//using static UnityEditor.PlayerSettings;

//[CustomPropertyDrawer(typeof(AdventurerData))]
//public class AdventurerDataDrawer : PropertyDrawer
//{
//    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
//    {
//        float height = 0f;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;

//        // 基本設定
//        height += (1 + 10) * (lh + sp);

//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType != AttackType.Multi)
//        {
//            height += 2 * (lh + sp);
//        }

//        // 行動設定
//        height += (1 + 4) * (lh + sp);

//        // ターゲット設定
//        SerializedProperty targetTagsProp = property.FindPropertyRelative("targetTags");
//        height += lh + sp;
//        height += EditorGUI.GetPropertyHeight(targetTagsProp, true) + sp;
//        height += lh + sp;

//        // 攻撃設定
//        height += (1 + 2) * (lh + sp);

//        // マルチ攻撃
//        if (attackType == AttackType.Multi)
//        {
//            height += (1 + 4) * (lh + sp);
//        }

//        // 挙動
//        height += (1 + 1) * (lh + sp);

//        // DP
//        height += (1 + 1) * (lh + sp);

//        // 死亡時効果
//        height += (1 + 1) * (lh + sp);

//        var deathType = (AdventurerDeathEffectType)property.FindPropertyRelative("deathEffectType").enumValueIndex;
//        if (deathType == AdventurerDeathEffectType.Explosion)
//            height += 2 * (lh + sp);

//        return height + 20f;
//    }

//    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//    {
//        EditorGUI.BeginProperty(position, label, property);

//        float y = position.y;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;
//        float fullWidth = position.width;

//        void Draw(string prop, string text)
//        {
//            var p = property.FindPropertyRelative(prop);
//            float ph = EditorGUI.GetPropertyHeight(p, true);
//            EditorGUI.PropertyField(new Rect(position.x, y, fullWidth, ph), p, new GUIContent(text), true);
//            y += ph + sp;
//        }

//        GUI.Box(position, GUIContent.none);

//        // --- 基本設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "基本設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("adventurerName", "Adventurer Name");
//        Draw("maxHP", "Max HP");
//        Draw("moveSpeed", "Move Speed");
//        Draw("attackPower", "Attack Power");
//        Draw("attackRange", "Attack Range");

//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        Draw("attackType", "Attack Type");
//        if (attackType != AttackType.Multi)
//        {
//            Draw("attackCount", "Attack Count");
//            Draw("attackCooldown", "Attack Cooldown");
//        }

//        // --- 行動設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "行動設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("patrolActionRange", "Patrol Action Range");
//        Draw("patrolRange", "Patrol Range");
//        Draw("spawnTime", "Spawn Time");
//        Draw("adventurerPrefab", "Adventurer Prefab");

//        // --- ターゲット設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "ターゲット設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("targetTags", "Target Tags");
//        Draw("targetMode", "Target Select Mode");

//        // --- 攻撃設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "攻撃設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("attackAngle", "Attack Angle");

//        // --- マルチ攻撃 ---
//        if (attackType == AttackType.Multi)
//        {
//            EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "マルチ攻撃設定", EditorStyles.boldLabel);
//            y += lh + sp;
//            Draw("multiAttackMode", "Multi Attack Mode");
//            Draw("multiAttackCount", "Multi Attack Count");
//            Draw("multiAttackDuration", "Multi Attack Duration");
//            Draw("multiAttackCooldown", "Multi Attack Cooldown");
//        }

//        // --- 挙動フラグ ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "挙動フラグ", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("canMoveWhileAttacking", "Can Move While Attacking");

//        // --- DP ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "死亡時加算DP", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("rewardDP", "Reward DP");

//        // --- 死亡時効果 ---
//        EditorGUI.LabelField(new Rect(position.x + 5, y, position.width, lh), "死亡時効果", EditorStyles.boldLabel);
//        y += lh + sp;

//        Draw("deathEffectType", "Death Effect");

//        var deathType = (AdventurerDeathEffectType)property.FindPropertyRelative("deathEffectType").enumValueIndex;

//        if (deathType == AdventurerDeathEffectType.Explosion)
//        {
//            Draw("explosionRadius", "Explosion Radius");
//            Draw("explosionDamage", "Explosion Damage");
//        }

//        EditorGUI.EndProperty();
//    }
//}


//死亡時効果なし-----------------------------
//using UnityEngine;
//using UnityEditor;

//[CustomPropertyDrawer(typeof(AdventurerData))]
//public class AdventurerDataDrawer : PropertyDrawer
//{
//    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
//    {
//        float height = 0f;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;

//        // --- 基本設定 ---
//        height += (1 + 5) * (lh + sp); // Name, MaxHP, MoveSpeed, AttackPower, AttackRange
//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType != AttackType.Multi)
//        {
//            // 通常攻撃のみ AttackCount, AttackCooldown を追加
//            height += 2 * (lh + sp);
//        }

//        // --- 行動設定 ---
//        height += (1 + 4) * (lh + sp);

//        // --- ターゲット設定 ---
//        height += (1) * (lh + sp);
//        SerializedProperty targetTagsProp = property.FindPropertyRelative("targetTags");
//        height += EditorGUI.GetPropertyHeight(targetTagsProp, true) + sp;
//        height += (1) * (lh + sp); // targetMode

//        // --- 攻撃設定 ---
//        height += (1 + 2) * (lh + sp);

//        // --- マルチ攻撃設定 ---
//        if (attackType == AttackType.Multi)
//        {
//            height += (1 + 4) * (lh + sp);
//        }

//        // --- 挙動フラグ ---
//        height += (1 + 1) * (lh + sp);

//        // --- rewardDP ---
//        height += (1 + 1) * (lh + sp);

//        return height + 15f;
//    }

//    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//    {
//        EditorGUI.BeginProperty(position, label, property);

//        float y = position.y;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;
//        float fullWidth = position.width;

//        void Draw(string prop, string text)
//        {
//            var p = property.FindPropertyRelative(prop);
//            float ph = EditorGUI.GetPropertyHeight(p, true);
//            EditorGUI.PropertyField(new Rect(position.x, y, fullWidth, ph), p, new GUIContent(text), true);
//            y += ph + sp;
//        }

//        GUI.Box(position, GUIContent.none);

//        // --- 基本設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "基本設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("adventurerName", "Adventurer Name");
//        Draw("maxHP", "Max HP");
//        Draw("moveSpeed", "Move Speed");
//        Draw("attackPower", "Attack Power");
//        Draw("attackRange", "Attack Range");

//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType != AttackType.Multi)
//        {
//            Draw("attackCount", "Attack Count");
//            Draw("attackCooldown", "Attack Cooldown");
//        }

//        // --- 行動設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "行動設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("patrolActionRange", "Patrol Action Range");
//        Draw("patrolRange", "Patrol Range");
//        Draw("spawnTime", "Spawn Time");
//        Draw("adventurerPrefab", "Adventurer Prefab");

//        // --- ターゲット設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "ターゲット設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("targetTags", "Target Tags");
//        Draw("targetMode", "Target Select Mode");

//        // --- 攻撃設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "攻撃設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("attackType", "Attack Type");
//        Draw("attackAngle", "Attack Angle");

//        // --- マルチ攻撃設定 ---
//        if (attackType == AttackType.Multi)
//        {
//            EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "マルチ攻撃設定", EditorStyles.boldLabel);
//            y += lh + sp;
//            Draw("multiAttackMode", "Multi Attack Mode");
//            Draw("multiAttackCount", "Multi Attack Count");
//            Draw("multiAttackDuration", "Multi Attack Duration");
//            Draw("multiAttackCooldown", "Multi Attack Cooldown");
//        }

//        // --- 挙動フラグ ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "挙動フラグ", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("canMoveWhileAttacking", "Can Move While Attacking");

//        // --- 死亡時 DP 加算 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "死亡時加算DP", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("rewardDP", "Reward DP");

//        EditorGUI.EndProperty();
//    }
//}


//--------------------------連打あり
//using UnityEngine;
//using UnityEditor;

//[CustomPropertyDrawer(typeof(AdventurerData))]
//public class AdventurerDataDrawer : PropertyDrawer
//{
//    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
//    {
//        float height = 0f;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;

//        // --- 基本設定 ---
//        height += (1 + 5) * (lh + sp); // Name, MaxHP, MoveSpeed, AttackPower, AttackRange
//        // AttackType をチェック
//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType != AttackType.Multi)
//        {
//            // 通常攻撃のみ AttackCount, AttackCooldown を追加
//            height += 2 * (lh + sp);
//        }

//        // --- 行動設定 ---
//        height += (1 + 4) * (lh + sp);

//        // --- ターゲット設定 ---
//        height += (1) * (lh + sp); // label "ターゲット設定"
//        SerializedProperty targetTagsProp = property.FindPropertyRelative("targetTags");
//        height += EditorGUI.GetPropertyHeight(targetTagsProp, true) + sp;
//        height += (1) * (lh + sp); // targetMode

//        // --- 攻撃設定 ---
//        height += (1 + 2) * (lh + sp); // AttackType, AttackAngle

//        // --- マルチ攻撃設定 ---
//        if (attackType == AttackType.Multi)
//        {
//            height += (1 + 4) * (lh + sp);
//        }

//        // --- 挙動フラグ ---
//        height += (1 + 1) * (lh + sp);

//        return height + 10f;
//    }

//    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//    {
//        EditorGUI.BeginProperty(position, label, property);

//        float y = position.y;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;
//        float fullWidth = position.width;

//        void Draw(string prop, string text)
//        {
//            var p = property.FindPropertyRelative(prop);
//            float ph = EditorGUI.GetPropertyHeight(p, true);
//            EditorGUI.PropertyField(new Rect(position.x, y, fullWidth, ph), p, new GUIContent(text), true);
//            y += ph + sp;
//        }

//        GUI.Box(position, GUIContent.none);

//        // --- 基本設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "基本設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("adventurerName", "Adventurer Name");
//        Draw("maxHP", "Max HP");
//        Draw("moveSpeed", "Move Speed");
//        Draw("attackPower", "Attack Power");
//        Draw("attackRange", "Attack Range");

//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType != AttackType.Multi)
//        {
//            Draw("attackCount", "Attack Count");
//            Draw("attackCooldown", "Attack Cooldown");
//        }

//        // --- 行動設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "行動設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("patrolActionRange", "Patrol Action Range");
//        Draw("patrolRange", "Patrol Range");
//        Draw("spawnTime", "Spawn Time");
//        Draw("adventurerPrefab", "Adventurer Prefab");

//        // --- ターゲット設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "ターゲット設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("targetTags", "Target Tags");
//        Draw("targetMode", "Target Select Mode");

//        // --- 攻撃設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "攻撃設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("attackType", "Attack Type");
//        Draw("attackAngle", "Attack Angle");

//        // --- マルチ攻撃設定（AttackType == Multi の場合のみ） ---
//        if (attackType == AttackType.Multi)
//        {
//            EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "マルチ攻撃設定", EditorStyles.boldLabel);
//            y += lh + sp;
//            Draw("multiAttackMode", "Multi Attack Mode");
//            Draw("multiAttackCount", "Multi Attack Count");
//            Draw("multiAttackDuration", "Multi Attack Duration");
//            Draw("multiAttackCooldown", "Multi Attack Cooldown");
//        }

//        // --- 挙動フラグ ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "挙動フラグ", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("canMoveWhileAttacking", "Can Move While Attacking");

//        EditorGUI.EndProperty();
//    }
//}


//------------------------------mlti設定ない
//using UnityEngine;
//using UnityEditor;

//[CustomPropertyDrawer(typeof(AdventurerData))]
//public class AdventurerDataDrawer : PropertyDrawer
//{
//    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
//    {
//        float height = 0f;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;

//        // 基本設定
//        height += (1 + 7) * (lh + sp);

//        // 行動設定
//        height += (1 + 4) * (lh + sp);

//        // ターゲット設定
//        height += (1) * (lh + sp); // label "ターゲット設定"

//        // targetTags（リスト分の高さを動的に計算）
//        SerializedProperty targetTagsProp = property.FindPropertyRelative("targetTags");
//        height += EditorGUI.GetPropertyHeight(targetTagsProp, true) + sp;

//        // targetMode
//        height += (1) * (lh + sp);

//        // 攻撃設定
//        height += (1 + 2) * (lh + sp);

//        // マルチ攻撃設定
//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType == AttackType.Multi)
//        {
//            height += (1 + 4) * (lh + sp);
//        }

//        // 挙動フラグ
//        height += (1 + 1) * (lh + sp);

//        return height + 10f;
//    }

//    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//    {
//        EditorGUI.BeginProperty(position, label, property);

//        float y = position.y;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;
//        float fullWidth = position.width;

//        void Draw(string prop, string text)
//        {
//            var p = property.FindPropertyRelative(prop);
//            float ph = EditorGUI.GetPropertyHeight(p, true);
//            EditorGUI.PropertyField(new Rect(position.x, y, fullWidth, ph), p, new GUIContent(text), true);
//            y += ph + sp;
//        }

//        GUI.Box(position, GUIContent.none);

//        // --- 基本設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "基本設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("adventurerName", "Adventurer Name");
//        Draw("maxHP", "Max HP");
//        Draw("moveSpeed", "Move Speed");
//        Draw("attackPower", "Attack Power");
//        Draw("attackRange", "Attack Range");
//        Draw("attackCount", "Attack Count");
//        Draw("attackCooldown", "Attack Cooldown");

//        // --- 行動設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "行動設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("patrolActionRange", "Patrol Action Range");
//        Draw("patrolRange", "Patrol Range");
//        Draw("spawnTime", "Spawn Time");
//        Draw("adventurerPrefab", "Adventurer Prefab");

//        // --- ターゲット設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "ターゲット設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("targetTags", "Target Tags");
//        Draw("targetMode", "Target Select Mode");

//        // --- 攻撃設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "攻撃設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("attackType", "Attack Type");
//        Draw("attackAngle", "Attack Angle");

//        // --- マルチ攻撃設定（AttackType == Multi の場合のみ） ---
//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType == AttackType.Multi)
//        {
//            EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "マルチ攻撃設定", EditorStyles.boldLabel);
//            y += lh + sp;
//            Draw("multiAttackMode", "Multi Attack Mode");
//            Draw("multiAttackCount", "Multi Attack Count");
//            Draw("multiAttackDuration", "Multi Attack Duration");
//            Draw("multiAttackCooldown", "Multi Attack Cooldown");
//        }

//        // --- 挙動フラグ ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "挙動フラグ", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("canMoveWhileAttacking", "Can Move While Attacking");

//        EditorGUI.EndProperty();
//    }
//}


//------------------------------連打あり
//using UnityEngine;
//using UnityEditor;

//[CustomPropertyDrawer(typeof(AdventurerData))]
//public class AdventurerDataDrawer : PropertyDrawer
//{
//    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
//    {
//        float height = 0f;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;

//        // --- 基本設定 ---
//        height += (1 + 5) * (lh + sp); // Name, MaxHP, MoveSpeed, AttackPower, AttackRange
//        // AttackType をチェック
//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType != AttackType.Multi)
//        {
//            // 通常攻撃のみ AttackCount, AttackCooldown を追加
//            height += 2 * (lh + sp);
//        }

//        // --- 行動設定 ---
//        height += (1 + 4) * (lh + sp);

//        // --- ターゲット設定 ---
//        height += (1) * (lh + sp); // label "ターゲット設定"
//        SerializedProperty targetTagsProp = property.FindPropertyRelative("targetTags");
//        height += EditorGUI.GetPropertyHeight(targetTagsProp, true) + sp;
//        height += (1) * (lh + sp); // targetMode

//        // --- 攻撃設定 ---
//        height += (1 + 2) * (lh + sp); // AttackType, AttackAngle

//        // --- マルチ攻撃設定 ---
//        if (attackType == AttackType.Multi)
//        {
//            height += (1 + 4) * (lh + sp);
//        }

//        // --- 挙動フラグ ---
//        height += (1 + 1) * (lh + sp);

//        return height + 10f;
//    }

//    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//    {
//        EditorGUI.BeginProperty(position, label, property);

//        float y = position.y;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;
//        float fullWidth = position.width;

//        void Draw(string prop, string text)
//        {
//            var p = property.FindPropertyRelative(prop);
//            float ph = EditorGUI.GetPropertyHeight(p, true);
//            EditorGUI.PropertyField(new Rect(position.x, y, fullWidth, ph), p, new GUIContent(text), true);
//            y += ph + sp;
//        }

//        GUI.Box(position, GUIContent.none);

//        // --- 基本設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "基本設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("adventurerName", "Adventurer Name");
//        Draw("maxHP", "Max HP");
//        Draw("moveSpeed", "Move Speed");
//        Draw("attackPower", "Attack Power");
//        Draw("attackRange", "Attack Range");

//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType != AttackType.Multi)
//        {
//            Draw("attackCount", "Attack Count");
//            Draw("attackCooldown", "Attack Cooldown");
//        }

//        // --- 行動設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "行動設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("patrolActionRange", "Patrol Action Range");
//        Draw("patrolRange", "Patrol Range");
//        Draw("spawnTime", "Spawn Time");
//        Draw("adventurerPrefab", "Adventurer Prefab");

//        // --- ターゲット設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "ターゲット設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("targetTags", "Target Tags");
//        Draw("targetMode", "Target Select Mode");

//        // --- 攻撃設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "攻撃設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("attackType", "Attack Type");
//        Draw("attackAngle", "Attack Angle");

//        // --- マルチ攻撃設定（AttackType == Multi の場合のみ） ---
//        if (attackType == AttackType.Multi)
//        {
//            EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "マルチ攻撃設定", EditorStyles.boldLabel);
//            y += lh + sp;
//            Draw("multiAttackMode", "Multi Attack Mode");
//            Draw("multiAttackCount", "Multi Attack Count");
//            Draw("multiAttackDuration", "Multi Attack Duration");
//            Draw("multiAttackCooldown", "Multi Attack Cooldown");
//        }

//        // --- 挙動フラグ ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "挙動フラグ", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("canMoveWhileAttacking", "Can Move While Attacking");

//        EditorGUI.EndProperty();
//    }
//}


//------------------------------連打あり
//using UnityEngine;
//using UnityEditor;

//[CustomPropertyDrawer(typeof(AdventurerData))]
//public class AdventurerDataDrawer : PropertyDrawer
//{
//    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
//    {
//        float height = 0f;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;

//        // --- 基本設定 ---
//        height += (1 + 5) * (lh + sp); // Name, MaxHP, MoveSpeed, AttackPower, AttackRange
//        // AttackType をチェック
//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType != AttackType.Multi)
//        {
//            // 通常攻撃のみ AttackCount, AttackCooldown を追加
//            height += 2 * (lh + sp);
//        }

//        // --- 行動設定 ---
//        height += (1 + 4) * (lh + sp);

//        // --- ターゲット設定 ---
//        height += (1) * (lh + sp); // label "ターゲット設定"
//        SerializedProperty targetTagsProp = property.FindPropertyRelative("targetTags");
//        height += EditorGUI.GetPropertyHeight(targetTagsProp, true) + sp;
//        height += (1) * (lh + sp); // targetMode

//        // --- 攻撃設定 ---
//        height += (1 + 2) * (lh + sp); // AttackType, AttackAngle

//        // --- マルチ攻撃設定 ---
//        if (attackType == AttackType.Multi)
//        {
//            height += (1 + 4) * (lh + sp);
//        }

//        // --- 挙動フラグ ---
//        height += (1 + 1) * (lh + sp);

//        return height + 10f;
//    }

//    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//    {
//        EditorGUI.BeginProperty(position, label, property);

//        float y = position.y;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;
//        float fullWidth = position.width;

//        void Draw(string prop, string text)
//        {
//            var p = property.FindPropertyRelative(prop);
//            float ph = EditorGUI.GetPropertyHeight(p, true);
//            EditorGUI.PropertyField(new Rect(position.x, y, fullWidth, ph), p, new GUIContent(text), true);
//            y += ph + sp;
//        }

//        GUI.Box(position, GUIContent.none);

//        // --- 基本設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "基本設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("adventurerName", "Adventurer Name");
//        Draw("maxHP", "Max HP");
//        Draw("moveSpeed", "Move Speed");
//        Draw("attackPower", "Attack Power");
//        Draw("attackRange", "Attack Range");

//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType != AttackType.Multi)
//        {
//            Draw("attackCount", "Attack Count");
//            Draw("attackCooldown", "Attack Cooldown");
//        }

//        // --- 行動設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "行動設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("patrolActionRange", "Patrol Action Range");
//        Draw("patrolRange", "Patrol Range");
//        Draw("spawnTime", "Spawn Time");
//        Draw("adventurerPrefab", "Adventurer Prefab");

//        // --- ターゲット設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "ターゲット設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("targetTags", "Target Tags");
//        Draw("targetMode", "Target Select Mode");

//        // --- 攻撃設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "攻撃設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("attackType", "Attack Type");
//        Draw("attackAngle", "Attack Angle");

//        // --- マルチ攻撃設定（AttackType == Multi の場合のみ） ---
//        if (attackType == AttackType.Multi)
//        {
//            EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "マルチ攻撃設定", EditorStyles.boldLabel);
//            y += lh + sp;
//            Draw("multiAttackMode", "Multi Attack Mode");
//            Draw("multiAttackCount", "Multi Attack Count");
//            Draw("multiAttackDuration", "Multi Attack Duration");
//            Draw("multiAttackCooldown", "Multi Attack Cooldown");
//        }

//        // --- 挙動フラグ ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "挙動フラグ", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("canMoveWhileAttacking", "Can Move While Attacking");

//        EditorGUI.EndProperty();
//    }
//}


//------------------------------連打あり
//using UnityEngine;
//using UnityEditor;

//[CustomPropertyDrawer(typeof(AdventurerData))]
//public class AdventurerDataDrawer : PropertyDrawer
//{
//    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
//    {
//        float height = 0f;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;

//        // --- 基本設定 ---
//        height += (1 + 5) * (lh + sp); // Name, MaxHP, MoveSpeed, AttackPower, AttackRange
//        // AttackType をチェック
//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType != AttackType.Multi)
//        {
//            // 通常攻撃のみ AttackCount, AttackCooldown を追加
//            height += 2 * (lh + sp);
//        }

//        // --- 行動設定 ---
//        height += (1 + 4) * (lh + sp);

//        // --- ターゲット設定 ---
//        height += (1) * (lh + sp); // label "ターゲット設定"
//        SerializedProperty targetTagsProp = property.FindPropertyRelative("targetTags");
//        height += EditorGUI.GetPropertyHeight(targetTagsProp, true) + sp;
//        height += (1) * (lh + sp); // targetMode

//        // --- 攻撃設定 ---
//        height += (1 + 2) * (lh + sp); // AttackType, AttackAngle

//        // --- マルチ攻撃設定 ---
//        if (attackType == AttackType.Multi)
//        {
//            height += (1 + 4) * (lh + sp);
//        }

//        // --- 挙動フラグ ---
//        height += (1 + 1) * (lh + sp);

//        return height + 10f;
//    }

//    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//    {
//        EditorGUI.BeginProperty(position, label, property);

//        float y = position.y;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;
//        float fullWidth = position.width;

//        void Draw(string prop, string text)
//        {
//            var p = property.FindPropertyRelative(prop);
//            float ph = EditorGUI.GetPropertyHeight(p, true);
//            EditorGUI.PropertyField(new Rect(position.x, y, fullWidth, ph), p, new GUIContent(text), true);
//            y += ph + sp;
//        }

//        GUI.Box(position, GUIContent.none);

//        // --- 基本設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "基本設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("adventurerName", "Adventurer Name");
//        Draw("maxHP", "Max HP");
//        Draw("moveSpeed", "Move Speed");
//        Draw("attackPower", "Attack Power");
//        Draw("attackRange", "Attack Range");

//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType != AttackType.Multi)
//        {
//            Draw("attackCount", "Attack Count");
//            Draw("attackCooldown", "Attack Cooldown");
//        }

//        // --- 行動設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "行動設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("patrolActionRange", "Patrol Action Range");
//        Draw("patrolRange", "Patrol Range");
//        Draw("spawnTime", "Spawn Time");
//        Draw("adventurerPrefab", "Adventurer Prefab");

//        // --- ターゲット設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "ターゲット設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("targetTags", "Target Tags");
//        Draw("targetMode", "Target Select Mode");

//        // --- 攻撃設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "攻撃設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("attackType", "Attack Type");
//        Draw("attackAngle", "Attack Angle");

//        // --- マルチ攻撃設定（AttackType == Multi の場合のみ） ---
//        if (attackType == AttackType.Multi)
//        {
//            EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "マルチ攻撃設定", EditorStyles.boldLabel);
//            y += lh + sp;
//            Draw("multiAttackMode", "Multi Attack Mode");
//            Draw("multiAttackCount", "Multi Attack Count");
//            Draw("multiAttackDuration", "Multi Attack Duration");
//            Draw("multiAttackCooldown", "Multi Attack Cooldown");
//        }

//        // --- 挙動フラグ ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "挙動フラグ", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("canMoveWhileAttacking", "Can Move While Attacking");

//        EditorGUI.EndProperty();
//    }
//}


//------------------------------連打あり
//using UnityEngine;
//using UnityEditor;

//[CustomPropertyDrawer(typeof(AdventurerData))]
//public class AdventurerDataDrawer : PropertyDrawer
//{
//    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
//    {
//        float height = 0f;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;

//        // --- 基本設定 ---
//        height += (1 + 5) * (lh + sp); // Name, MaxHP, MoveSpeed, AttackPower, AttackRange
//        // AttackType をチェック
//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType != AttackType.Multi)
//        {
//            // 通常攻撃のみ AttackCount, AttackCooldown を追加
//            height += 2 * (lh + sp);
//        }

//        // --- 行動設定 ---
//        height += (1 + 4) * (lh + sp);

//        // --- ターゲット設定 ---
//        height += (1) * (lh + sp); // label "ターゲット設定"
//        SerializedProperty targetTagsProp = property.FindPropertyRelative("targetTags");
//        height += EditorGUI.GetPropertyHeight(targetTagsProp, true) + sp;
//        height += (1) * (lh + sp); // targetMode

//        // --- 攻撃設定 ---
//        height += (1 + 2) * (lh + sp); // AttackType, AttackAngle

//        // --- マルチ攻撃設定 ---
//        if (attackType == AttackType.Multi)
//        {
//            height += (1 + 4) * (lh + sp);
//        }

//        // --- 挙動フラグ ---
//        height += (1 + 1) * (lh + sp);

//        return height + 10f;
//    }

//    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//    {
//        EditorGUI.BeginProperty(position, label, property);

//        float y = position.y;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;
//        float fullWidth = position.width;

//        void Draw(string prop, string text)
//        {
//            var p = property.FindPropertyRelative(prop);
//            float ph = EditorGUI.GetPropertyHeight(p, true);
//            EditorGUI.PropertyField(new Rect(position.x, y, fullWidth, ph), p, new GUIContent(text), true);
//            y += ph + sp;
//        }

//        GUI.Box(position, GUIContent.none);

//        // --- 基本設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "基本設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("adventurerName", "Adventurer Name");
//        Draw("maxHP", "Max HP");
//        Draw("moveSpeed", "Move Speed");
//        Draw("attackPower", "Attack Power");
//        Draw("attackRange", "Attack Range");

//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType != AttackType.Multi)
//        {
//            Draw("attackCount", "Attack Count");
//            Draw("attackCooldown", "Attack Cooldown");
//        }

//        // --- 行動設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "行動設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("patrolActionRange", "Patrol Action Range");
//        Draw("patrolRange", "Patrol Range");
//        Draw("spawnTime", "Spawn Time");
//        Draw("adventurerPrefab", "Adventurer Prefab");

//        // --- ターゲット設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "ターゲット設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("targetTags", "Target Tags");
//        Draw("targetMode", "Target Select Mode");

//        // --- 攻撃設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "攻撃設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("attackType", "Attack Type");
//        Draw("attackAngle", "Attack Angle");

//        // --- マルチ攻撃設定（AttackType == Multi の場合のみ） ---
//        if (attackType == AttackType.Multi)
//        {
//            EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "マルチ攻撃設定", EditorStyles.boldLabel);
//            y += lh + sp;
//            Draw("multiAttackMode", "Multi Attack Mode");
//            Draw("multiAttackCount", "Multi Attack Count");
//            Draw("multiAttackDuration", "Multi Attack Duration");
//            Draw("multiAttackCooldown", "Multi Attack Cooldown");
//        }

//        // --- 挙動フラグ ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "挙動フラグ", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("canMoveWhileAttacking", "Can Move While Attacking");

//        EditorGUI.EndProperty();
//    }
//}


//------------------------------連打あり
//using UnityEngine;
//using UnityEditor;

//[CustomPropertyDrawer(typeof(AdventurerData))]
//public class AdventurerDataDrawer : PropertyDrawer
//{
//    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
//    {
//        float height = 0f;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;

//        // --- 基本設定 ---
//        height += (1 + 5) * (lh + sp); // Name, MaxHP, MoveSpeed, AttackPower, AttackRange
//        // AttackType をチェック
//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType != AttackType.Multi)
//        {
//            // 通常攻撃のみ AttackCount, AttackCooldown を追加
//            height += 2 * (lh + sp);
//        }

//        // --- 行動設定 ---
//        height += (1 + 4) * (lh + sp);

//        // --- ターゲット設定 ---
//        height += (1) * (lh + sp); // label "ターゲット設定"
//        SerializedProperty targetTagsProp = property.FindPropertyRelative("targetTags");
//        height += EditorGUI.GetPropertyHeight(targetTagsProp, true) + sp;
//        height += (1) * (lh + sp); // targetMode

//        // --- 攻撃設定 ---
//        height += (1 + 2) * (lh + sp); // AttackType, AttackAngle

//        // --- マルチ攻撃設定 ---
//        if (attackType == AttackType.Multi)
//        {
//            height += (1 + 4) * (lh + sp);
//        }

//        // --- 挙動フラグ ---
//        height += (1 + 1) * (lh + sp);

//        return height + 10f;
//    }

//    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//    {
//        EditorGUI.BeginProperty(position, label, property);

//        float y = position.y;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;
//        float fullWidth = position.width;

//        void Draw(string prop, string text)
//        {
//            var p = property.FindPropertyRelative(prop);
//            float ph = EditorGUI.GetPropertyHeight(p, true);
//            EditorGUI.PropertyField(new Rect(position.x, y, fullWidth, ph), p, new GUIContent(text), true);
//            y += ph + sp;
//        }

//        GUI.Box(position, GUIContent.none);

//        // --- 基本設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "基本設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("adventurerName", "Adventurer Name");
//        Draw("maxHP", "Max HP");
//        Draw("moveSpeed", "Move Speed");
//        Draw("attackPower", "Attack Power");
//        Draw("attackRange", "Attack Range");

//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType != AttackType.Multi)
//        {
//            Draw("attackCount", "Attack Count");
//            Draw("attackCooldown", "Attack Cooldown");
//        }

//        // --- 行動設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "行動設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("patrolActionRange", "Patrol Action Range");
//        Draw("patrolRange", "Patrol Range");
//        Draw("spawnTime", "Spawn Time");
//        Draw("adventurerPrefab", "Adventurer Prefab");

//        // --- ターゲット設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "ターゲット設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("targetTags", "Target Tags");
//        Draw("targetMode", "Target Select Mode");

//        // --- 攻撃設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "攻撃設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("attackType", "Attack Type");
//        Draw("attackAngle", "Attack Angle");

//        // --- マルチ攻撃設定（AttackType == Multi の場合のみ） ---
//        if (attackType == AttackType.Multi)
//        {
//            EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "マルチ攻撃設定", EditorStyles.boldLabel);
//            y += lh + sp;
//            Draw("multiAttackMode", "Multi Attack Mode");
//            Draw("multiAttackCount", "Multi Attack Count");
//            Draw("multiAttackDuration", "Multi Attack Duration");
//            Draw("multiAttackCooldown", "Multi Attack Cooldown");
//        }

//        // --- 挙動フラグ ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "挙動フラグ", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("canMoveWhileAttacking", "Can Move While Attacking");

//        EditorGUI.EndProperty();
//    }
//}


//------------------------------連打あり
//using UnityEngine;
//using UnityEditor;

//[CustomPropertyDrawer(typeof(AdventurerData))]
//public class AdventurerDataDrawer : PropertyDrawer
//{
//    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
//    {
//        float height = 0f;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;

//        // --- 基本設定 ---
//        height += (1 + 5) * (lh + sp); // Name, MaxHP, MoveSpeed, AttackPower, AttackRange
//        // AttackType をチェック
//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType != AttackType.Multi)
//        {
//            // 通常攻撃のみ AttackCount, AttackCooldown を追加
//            height += 2 * (lh + sp);
//        }

//        // --- 行動設定 ---
//        height += (1 + 4) * (lh + sp);

//        // --- ターゲット設定 ---
//        height += (1) * (lh + sp); // label "ターゲット設定"
//        SerializedProperty targetTagsProp = property.FindPropertyRelative("targetTags");
//        height += EditorGUI.GetPropertyHeight(targetTagsProp, true) + sp;
//        height += (1) * (lh + sp); // targetMode

//        // --- 攻撃設定 ---
//        height += (1 + 2) * (lh + sp); // AttackType, AttackAngle

//        // --- マルチ攻撃設定 ---
//        if (attackType == AttackType.Multi)
//        {
//            height += (1 + 4) * (lh + sp);
//        }

//        // --- 挙動フラグ ---
//        height += (1 + 1) * (lh + sp);

//        return height + 10f;
//    }

//    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//    {
//        EditorGUI.BeginProperty(position, label, property);

//        float y = position.y;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 4f;
//        float fullWidth = position.width;

//        void Draw(string prop, string text)
//        {
//            var p = property.FindPropertyRelative(prop);
//            float ph = EditorGUI.GetPropertyHeight(p, true);
//            EditorGUI.PropertyField(new Rect(position.x, y, fullWidth, ph), p, new GUIContent(text), true);
//            y += ph + sp;
//        }

//        GUI.Box(position, GUIContent.none);

//        // --- 基本設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "基本設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("adventurerName", "Adventurer Name");
//        Draw("maxHP", "Max HP");
//        Draw("moveSpeed", "Move Speed");
//        Draw("attackPower", "Attack Power");
//        Draw("attackRange", "Attack Range");

//        var attackType = (AttackType)property.FindPropertyRelative("attackType").enumValueIndex;
//        if (attackType != AttackType.Multi)
//        {
//            Draw("attackCount", "Attack Count");
//            Draw("attackCooldown", "Attack Cooldown");
//        }

//        // --- 行動設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "行動設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("patrolActionRange", "Patrol Action Range");
//        Draw("patrolRange", "Patrol Range");
//        Draw("spawnTime", "Spawn Time");
//        Draw("adventurerPrefab", "Adventurer Prefab");

//        // --- ターゲット設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "ターゲット設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("targetTags", "Target Tags");
//        Draw("targetMode", "Target Select Mode");

//        // --- 攻撃設定 ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "攻撃設定", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("attackType", "Attack Type");
//        Draw("attackAngle", "Attack Angle");

//        // --- マルチ攻撃設定（AttackType == Multi の場合のみ） ---
//        if (attackType == AttackType.Multi)
//        {
//            EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "マルチ攻撃設定", EditorStyles.boldLabel);
//            y += lh + sp;
//            Draw("multiAttackMode", "Multi Attack Mode");
//            Draw("multiAttackCount", "Multi Attack Count");
//            Draw("multiAttackDuration", "Multi Attack Duration");
//            Draw("multiAttackCooldown", "Multi Attack Cooldown");
//        }

//        // --- 挙動フラグ ---
//        EditorGUI.LabelField(new Rect(position.x, y, fullWidth, lh), "挙動フラグ", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("canMoveWhileAttacking", "Can Move While Attacking");

//        EditorGUI.EndProperty();
//    }
//}

