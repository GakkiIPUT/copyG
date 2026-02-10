//using UnityEngine;
//using UnityEditor;

//[CustomPropertyDrawer(typeof(MonsterData))]
//public class MonsterDataDrawer : PropertyDrawer
//{
//    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
//    {
//        // Base lines = section headers + fixed fields
//        // Headers(5): Basic Info / Attack / Patrol / Spawn / On Death Effect
//        // Basic Info: 3
//        // Attack: 5 (Power, Range, Angle, Count, Cooldown)
//        // Patrol: 4 (ActionRange, ActionAngle, Range, Angle)
//        // Spawn: 2
//        // On Death: 7 (Type, UseRange, Range, Angle, UseDuration, Duration, Prefab)
//        int lines = 26;

//        var effectType = (DeathEffectType)property.FindPropertyRelative("deathEffectType").enumValueIndex;
//        switch (effectType)
//        {
//            case DeathEffectType.Heal:
//                lines += 4; // Header + Amount + Repeat + Interval
//                break;
//            case DeathEffectType.Slow:
//                lines += 3; // Header + Value + UseDuration
//                if (property.FindPropertyRelative("useSlowDuration").boolValue)
//                    lines += 1; // Duration
//                break;
//            case DeathEffectType.Poison:
//                lines += 4; // Header + Damage + Count + Interval
//                break;
//        }

//        float lineHeight = EditorGUIUtility.singleLineHeight;
//        float spacing = 6f; // wider line spacing
//        return lines * (lineHeight + spacing);
//    }

//    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//    {
//        EditorGUI.BeginProperty(position, label, property);
//        float y = position.y;
//        float lh = EditorGUIUtility.singleLineHeight;
//        float sp = 6f; // match spacing used in GetPropertyHeight

//        void Draw(string prop, string text)
//        {
//            var p = property.FindPropertyRelative(prop);
//            EditorGUI.PropertyField(new Rect(position.x, y, position.width, lh), p, new GUIContent(text));
//            y += lh + sp;
//        }

//        GUI.Box(position, GUIContent.none);

//        // Basic Info
//        EditorGUI.LabelField(new Rect(position.x, y, position.width, lh), "Basic Info", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("monsterName", "Monster Name");
//        Draw("maxHP", "Max HP");
//        Draw("moveSpeed", "Move Speed");

//        // Attack
//        EditorGUI.LabelField(new Rect(position.x, y, position.width, lh), "Attack", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("attackPower", "Attack Power");
//        Draw("attackRange", "Attack Range (radius)");
//        Draw("attackAngle", "Attack Angle (deg)");      // slider (Range) + value
//        Draw("attackCount", "Attack Count");
//        Draw("attackCooldown", "Attack Cooldown");

//        // Patrol
//        EditorGUI.LabelField(new Rect(position.x, y, position.width, lh), "Patrol", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("patrolActionRange", "Patrol Action Range (radius)");
//        Draw("patrolActionAngle", "Patrol Action Angle (deg)");
//        Draw("patrolRange", "Patrol Range (radius)");
//        Draw("patrolAngle", "Patrol Angle (deg)");

//        // Spawn
//        EditorGUI.LabelField(new Rect(position.x, y, position.width, lh), "Spawn", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("spawnTime", "Spawn Time");
//        Draw("monsterPrefab", "Monster Prefab");

//        // On Death Effect
//        EditorGUI.LabelField(new Rect(position.x, y, position.width, lh), "On Death Effect", EditorStyles.boldLabel);
//        y += lh + sp;
//        Draw("deathEffectType", "Effect Type");
//        Draw("enableEffectRange", "Use Effect Range");
//        Draw("effectRange", "Effect Range (radius)");
//        Draw("effectAngle", "Effect Angle (deg)");
//        Draw("enableEffectDuration", "Use Effect Duration");
//        Draw("effectDuration", "Effect Duration (sec)");
//        Draw("deathEffectPrefab", "Effect Prefab");

//        var effectType = (DeathEffectType)property.FindPropertyRelative("deathEffectType").enumValueIndex;
//        switch (effectType)
//        {
//            case DeathEffectType.Heal:
//                EditorGUI.LabelField(new Rect(position.x, y, position.width, lh), "Heal Settings", EditorStyles.boldLabel);
//                y += lh + sp;
//                Draw("healAmount", "Heal Amount");
//                Draw("healRepeatCount", "Repeat Count");
//                Draw("healInterval", "Interval (sec)");
//                break;

//            case DeathEffectType.Slow:
//                EditorGUI.LabelField(new Rect(position.x, y, position.width, lh), "Slow Settings", EditorStyles.boldLabel);
//                y += lh + sp;
//                Draw("slowValue", "Slow Factor (0–1)");
//                Draw("useSlowDuration", "Use Duration");
//                if (property.FindPropertyRelative("useSlowDuration").boolValue)
//                    Draw("slowDuration", "Duration (sec)");
//                break;

//            case DeathEffectType.Poison:
//                EditorGUI.LabelField(new Rect(position.x, y, position.width, lh), "Poison Settings", EditorStyles.boldLabel);
//                y += lh + sp;
//                Draw("poisonDamage", "Damage per Tick");
//                Draw("poisonTickCount", "Tick Count");
//                Draw("poisonInterval", "Tick Interval (sec)");
//                break;
//        }

//        EditorGUI.EndProperty();
//    }
//}


////using UnityEngine;
////using UnityEditor;

////[CustomPropertyDrawer(typeof(MonsterData))]
////public class MonsterDataDrawer : PropertyDrawer
////{
////    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
////    {
////        int lines = 22;

////        var effectType = (DeathEffectType)property.FindPropertyRelative("deathEffectType").enumValueIndex;
////        switch (effectType)
////        {
////            case DeathEffectType.Heal:
////                lines += 3; // 回復量、回数、間隔
////                break;
////            case DeathEffectType.Slow:
////                lines += 2; // 遅くなる値、トグル
////                if (property.FindPropertyRelative("useSlowDuration").boolValue)
////                    lines += 1; // 遅くなる効果時間
////                break;
////            case DeathEffectType.Poison:
////                lines += 3; // ダメージ, 回数, 間隔
////                break;
////        }

////        return lines * (EditorGUIUtility.singleLineHeight + 2f);
////    }

////    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
////    {
////        EditorGUI.BeginProperty(position, label, property);
////        float y = position.y;
////        float lineHeight = EditorGUIUtility.singleLineHeight;
////        float spacing = 2f;

////        void Draw(string propName, string displayName = null)
////        {
////            SerializedProperty prop = property.FindPropertyRelative(propName);
////            EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), prop, new GUIContent(displayName ?? propName));
////            y += lineHeight + spacing;
////        }

////        GUI.Box(position, GUIContent.none);

////        EditorGUI.LabelField(new Rect(position.x, y, position.width, lineHeight), "基本情報", EditorStyles.boldLabel);
////        y += lineHeight + spacing;
////        Draw("monsterName", "名前");
////        Draw("maxHP", "最大HP");
////        Draw("moveSpeed", "移動速度");
////        Draw("attackPower", "攻撃力");
////        Draw("attackRange", "攻撃範囲");
////        Draw("attackCount", "攻撃回数");
////        Draw("attackCooldown", "攻撃クールタイム");

////        EditorGUI.LabelField(new Rect(position.x, y, position.width, lineHeight), "索敵・巡回", EditorStyles.boldLabel);
////        y += lineHeight + spacing;
////        Draw("patrolActionRange", "巡回範囲");
////        Draw("patrolRange", "索敵範囲");

////        EditorGUI.LabelField(new Rect(position.x, y, position.width, lineHeight), "スポーン情報", EditorStyles.boldLabel);
////        y += lineHeight + spacing;
////        Draw("spawnTime", "スポーン時間");
////        Draw("monsterPrefab", "プレハブ");

////        EditorGUI.LabelField(new Rect(position.x, y, position.width, lineHeight), "死亡時の効果", EditorStyles.boldLabel);
////        y += lineHeight + spacing;
////        Draw("deathEffectType", "効果タイプ");
////        Draw("enableEffectRange", "効果範囲を使用");
////        Draw("effectRange", "効果範囲（半径）");
////        Draw("enableEffectDuration", "効果時間を使用");
////        Draw("effectDuration", "効果時間（秒）");
////        Draw("deathEffectPrefab", "エフェクトPrefab");

////        var effectType = (DeathEffectType)property.FindPropertyRelative("deathEffectType").enumValueIndex;

////        switch (effectType)
////        {
////            case DeathEffectType.Heal:
////                EditorGUI.LabelField(new Rect(position.x, y, position.width, lineHeight), "Heal設定", EditorStyles.boldLabel);
////                y += lineHeight + spacing;
////                Draw("healAmount", "回復量");
////                Draw("healRepeatCount", "回復回数");
////                Draw("healInterval", "何秒ごとに回復");
////                break;

////            case DeathEffectType.Slow:
////                EditorGUI.LabelField(new Rect(position.x, y, position.width, lineHeight), "Slow設定", EditorStyles.boldLabel);
////                y += lineHeight + spacing;
////                Draw("slowValue", "遅くなる数値（0〜1）");
////                Draw("useSlowDuration", "効果時間を使う");
////                if (property.FindPropertyRelative("useSlowDuration").boolValue)
////                {
////                    Draw("slowDuration", "遅くなる時間（秒）");
////                }
////                break;

////            case DeathEffectType.Poison:
////                EditorGUI.LabelField(new Rect(position.x, y, position.width, lineHeight), "Poison設定", EditorStyles.boldLabel);
////                y += lineHeight + spacing;
////                Draw("poisonDamage", "1回のダメージ");
////                Draw("poisonTickCount", "回数（tick数）");
////                Draw("poisonInterval", "tick間隔（秒）");
////                break;
////        }

////        EditorGUI.EndProperty();
////    }
////}



////----------------------------設定未完成　№1
////using UnityEngine;
////using UnityEditor;

////[CustomPropertyDrawer(typeof(MonsterData))]
////public class MonsterDataDrawer : PropertyDrawer
////{
////    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
////    {
////        int lines = 30; // 基本項目数

////        DeathEffectType effectType = (DeathEffectType)property.FindPropertyRelative("deathEffectType").enumValueIndex;

////        // 効果タイプによって追加する行数
////        switch (effectType)
////        {
////            case DeathEffectType.Heal:
////                lines += 1;
////                break;
////            case DeathEffectType.Slow:
////                lines += 1;
////                break;
////            case DeathEffectType.Poison:
////                lines += 2;
////                break;
////        }

////        return lines * (EditorGUIUtility.singleLineHeight + 2);
////    }

////    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
////    {
////        EditorGUI.BeginProperty(position, label, property);
////        float y = position.y;
////        float lineHeight = EditorGUIUtility.singleLineHeight;
////        float spacing = 2f;

////        void Draw(string propName, string displayName = null)
////        {
////            SerializedProperty prop = property.FindPropertyRelative(propName);
////            EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), prop, new GUIContent(displayName ?? propName));
////            y += lineHeight + spacing;
////        }

////        GUI.Box(position, GUIContent.none); // 枠線を描く

////        EditorGUI.LabelField(new Rect(position.x, y, position.width, lineHeight), "基本情報", EditorStyles.boldLabel);
////        y += lineHeight + spacing;
////        // 基本情報
////        Draw("monsterName", "名前");
////        Draw("maxHP", "最大HP");
////        Draw("moveSpeed", "移動速度");
////        Draw("attackPower", "攻撃力");
////        Draw("attackRange", "攻撃範囲");
////        Draw("attackCount", "攻撃回数");
////        Draw("attackCooldown", "攻撃クールタイム");

////        EditorGUI.LabelField(new Rect(position.x, y, position.width, lineHeight), "索敵・巡回", EditorStyles.boldLabel);
////        y += lineHeight + spacing;
////        // 索敵・巡回
////        Draw("patrolActionRange", "巡回範囲");
////        Draw("patrolRange", "索敵範囲");

////        EditorGUI.LabelField(new Rect(position.x, y, position.width, lineHeight), "スポーン情報", EditorStyles.boldLabel);
////        y += lineHeight + spacing;
////        // スポーン
////        Draw("spawnTime", "スポーン時間");
////        Draw("monsterPrefab", "プレハブ");

////        // 死亡時の効果共通
////        EditorGUI.LabelField(new Rect(position.x, y, position.width, lineHeight), "死亡時の効果", EditorStyles.boldLabel);
////        y += lineHeight + spacing;

////        Draw("deathEffectType", "効果タイプ");
////        Draw("enableEffectRange", "効果範囲を使用");
////        Draw("effectRange", "効果範囲（半径）");
////        Draw("enableEffectDuration", "効果時間を使用");
////        Draw("effectDuration", "効果時間（秒）");
////        Draw("deathEffectPrefab", "エフェクトPrefab");

////        // 選択された効果ごとの追加項目
////        var effectType = (DeathEffectType)property.FindPropertyRelative("deathEffectType").enumValueIndex;

////        switch (effectType)
////        {
////            case DeathEffectType.Heal:
////                EditorGUI.LabelField(new Rect(position.x, y, position.width, lineHeight), "Heal設定", EditorStyles.boldLabel);
////                y += lineHeight + spacing;
////                Draw("healAmount", "回復量");
////                break;

////            case DeathEffectType.Slow:
////                EditorGUI.LabelField(new Rect(position.x, y, position.width, lineHeight), "Slow設定", EditorStyles.boldLabel);
////                y += lineHeight + spacing;
////                Draw("slowFactor", "遅くなる割合（0〜1）");
////                break;

////            case DeathEffectType.Poison:
////                EditorGUI.LabelField(new Rect(position.x, y, position.width, lineHeight), "Poison設定", EditorStyles.boldLabel);
////                y += lineHeight + spacing;
////                Draw("poisonDamagePerTick", "ダメージ/回");
////                Draw("poisonTickInterval", "tick間隔（秒）");
////                break;
////        }

////        EditorGUI.EndProperty();
////    }
////}


////-------------------------------枠ズレる
////using UnityEngine;
////using UnityEditor;

////[CustomPropertyDrawer(typeof(MonsterData))]
////public class MonsterDataDrawer : PropertyDrawer
////{
////    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
////    {
////        int lines = 15;
////        var effectType = (DeathEffectType)property.FindPropertyRelative("deathEffectType").enumValueIndex;

////        if (effectType == DeathEffectType.Heal) lines += 2;
////        else if (effectType == DeathEffectType.Slow) lines += 3;
////        else if (effectType == DeathEffectType.Poison) lines += 4;

////        return EditorGUIUtility.singleLineHeight * lines + 10;
////    }

////    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
////    {
////        EditorGUI.BeginProperty(position, label, property);
////        float y = position.y;

////        void Draw(ref float yPos, string name, string display = null)
////        {
////            var prop = property.FindPropertyRelative(name);
////            EditorGUI.PropertyField(new Rect(position.x, yPos, position.width, EditorGUIUtility.singleLineHeight), prop, new GUIContent(display ?? name));
////            yPos += EditorGUIUtility.singleLineHeight + 2;
////        }

////        GUI.Box(position, GUIContent.none); // 背景枠
////        EditorGUI.LabelField(new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight), "Monster Data", EditorStyles.boldLabel);
////        y += EditorGUIUtility.singleLineHeight + 4;

////        // 基本情報
////        Draw(ref y, "monsterName", "名前");
////        Draw(ref y, "maxHP", "最大HP");
////        Draw(ref y, "moveSpeed", "移動速度");
////        Draw(ref y, "attackPower", "攻撃力");
////        Draw(ref y, "attackRange", "攻撃範囲");
////        Draw(ref y, "attackCount", "攻撃回数");
////        Draw(ref y, "attackCooldown", "攻撃クールタイム");

////        // 索敵・巡回
////        Draw(ref y, "patrolActionRange", "巡回範囲");
////        Draw(ref y, "patrolRange", "索敵範囲");

////        // スポーン情報
////        Draw(ref y, "spawnTime", "スポーン時間");
////        Draw(ref y, "monsterPrefab", "プレハブ");

////        // 死亡時共通
////        EditorGUI.LabelField(new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight), "死亡時の効果", EditorStyles.boldLabel);
////        y += EditorGUIUtility.singleLineHeight + 2;

////        Draw(ref y, "deathEffectType", "効果の種類");
////        Draw(ref y, "enableEffectRange", "効果範囲を使用");
////        Draw(ref y, "effectRange", "効果範囲（半径）");
////        Draw(ref y, "enableEffectDuration", "効果時間を使用");
////        Draw(ref y, "effectDuration", "効果時間（秒）");
////        Draw(ref y, "deathEffectPrefab", "エフェクトプレハブ");

////        var effectType = (DeathEffectType)property.FindPropertyRelative("deathEffectType").enumValueIndex;

////        switch (effectType)
////        {
////            case DeathEffectType.Heal:
////                EditorGUI.LabelField(new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight), "Heal設定", EditorStyles.boldLabel);
////                y += EditorGUIUtility.singleLineHeight + 2;
////                Draw(ref y, "healAmount", "回復量");
////                break;

////            case DeathEffectType.Slow:
////                EditorGUI.LabelField(new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight), "Slow設定", EditorStyles.boldLabel);
////                y += EditorGUIUtility.singleLineHeight + 2;
////                Draw(ref y, "slowFactor", "遅くなる割合（0〜1）");
////                break;

////            case DeathEffectType.Poison:
////                EditorGUI.LabelField(new Rect(position.x, y, position.width, EditorGUIUtility.singleLineHeight), "Poison設定", EditorStyles.boldLabel);
////                y += EditorGUIUtility.singleLineHeight + 2;
////                Draw(ref y, "poisonDamagePerTick", "1回あたりのダメージ");
////                Draw(ref y, "poisonTickInterval", "tick間隔（秒）");
////                break;
////        }

////        EditorGUI.EndProperty();
////    }
////}
