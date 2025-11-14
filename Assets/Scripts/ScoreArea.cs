using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class ScoreArea : MonoBehaviour
{
    [Header("各エリアの得点を個別に設定")]
    [SerializeField] private int ScoreValue;

    [Header("再トリガーまでの時間")]
    [SerializeField] private float triggerCooldown = 0.3f;
    private bool triggered = true;

    private void OnTriggerEnter(Collider other)
    {
        if (!triggered) return;
        if (!other.CompareTag("Ball")) return;

        Debug.Log("Scoreエリアに入りました");

        if (GameManager.instance != null)
        {
            GameManager.instance.AddScore(ScoreValue);
        }


        if (ScoreValue == 0)
        {
            // 0点の場合カメラを揺らす
            var shake = FindAnyObjectByType<CinemachineImpulseSource>();
            if (shake != null) shake.GenerateImpulse();
        }

        StartCoroutine(ResetTrigger());
    }

    // 連続判定を防ぐ
    private IEnumerator ResetTrigger()
    {
        triggered = false;
        yield return new WaitForSeconds(0.3f);
        triggered = true;
    }
}
