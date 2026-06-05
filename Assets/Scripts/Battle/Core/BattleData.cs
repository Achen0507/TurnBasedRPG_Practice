using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 战斗数据（用于场景间传递）
/// </summary>
public static class BattleData 
{
    //地图类型（迷宫、城镇）
    public static string currentSceneType = "Maze";   // "Maze" 或 "Town"
    public static string lastMazeScene;
    public static string currentBattleFieldScene = "";  // 战斗发生的大地图场景
    public static string bossSceneName = "";

    //敌人数据
    public static EnemyData enemyData;  
    public static CharacterStats playerStats; 
    public static int monsterId;

    public static Vector3 playerPosition; 
    public static bool hasSavedPosition = false;

    public static int triggerMonsterId; // 触发战斗的那只怪（大地图上的）
    public static EnemyData triggerEnemyData; // 触发战斗的怪的数据
    public static List<EnemyData> enemyList;  // 战斗中所有的敌人
    public static List<int> enemyIds;          // 战斗中敌人的临时 ID

    // 战斗判定
    public static bool isFirstStrike = true; // 是否我方先手
    public static bool isBoss = false;
    public static bool isBossBattle = false;

    // 回调（战斗结束后执行）
    public static Action<bool> OnBattleEnd;

    // 清理数据（防止残留）
    public static void Clear()
    {
        enemyData = null;
        monsterId = 0;
        isFirstStrike = false;
        isBoss = false;
        OnBattleEnd = null;
        enemyList = null;
        triggerMonsterId = 0;
        triggerEnemyData = null;
    }
}
