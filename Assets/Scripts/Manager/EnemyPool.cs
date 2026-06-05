using System.Collections.Generic;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    public static EnemyPool Instance;

    private Queue<GameObject> pool = new Queue<GameObject>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 怪物死亡时调用，放回池子
    /// </summary>
    /// <param name="enemy">怪物物体</param>
    /// <param name="isDead">是否死亡（true=放入死亡池，false=只是暂时隐藏）</param>
    public void ReturnToPool(GameObject enemy)
    {
        if (enemy == null) return;

        enemy.SetActive(false);
        pool.Enqueue(enemy);

    }

    /// <summary>
    /// 获取怪物
    /// </summary>
    public GameObject Get(GameObject prefab, Vector3 pos, Quaternion rot) {
        GameObject obj;

        if (pool.Count > 0)
        {
            obj = pool.Dequeue();
            obj.transform.SetPositionAndRotation(pos, rot);
            obj.SetActive(true);
        }
        else
        {
            obj = Instantiate(prefab, pos, rot);
        }

        return obj;
    }
}
