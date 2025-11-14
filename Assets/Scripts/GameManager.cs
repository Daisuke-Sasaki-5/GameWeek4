using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NUnit.Framework.Interfaces;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    [Header("スコア管理")]
    [SerializeField] private int score = 0;
    [SerializeField] private TMP_Text scoreText;

    [Header("制限時間")]
    [SerializeField] private float timeLimit = 60f; // 制限時間
    [SerializeField] private TMP_Text timetext;
    private float timer;
    private bool isGameOver = false;
    private bool isStarted = false; // ゲーム開始済みフラグ

    [Header("スタートUI")]
    [SerializeField] private TextMeshProUGUI starttext;

    private Coroutine startRoutine;

    private void Awake()
    {
        if (instance != null && instance == null)
        {
            Destroy(gameObject);
        }
        instance = this;
    }

    private void Start()
    {
        if(SceneManager.GetActiveScene().name  == "GameScene")
        {
            StartCoroutine(WaitForFadeThenInit());
        }
    }

    private IEnumerator WaitForFadeThenInit()
    {
        // フェード完了を待つ
        if(FadeManager.instance != null)
        {
            while(!FadeManager.instance.IsFadeComplete) yield return null;
        }
        InitGame();
    }

    /// <summary>
    ///  ゲームの初期化
    /// </summary>
    private void InitGame()
    {
        // 現在のシーンをチェック
        if (SceneManager.GetActiveScene().name != "GameScene") return;

        timer = timeLimit;
        isGameOver = false;
        isStarted = false;

        UpdateScoreUI();
        UpdateTimeUI();

        if (starttext != null)
        {
            starttext.gameObject.SetActive(true);
            StartCoroutine(ShowStarTextRoutine());
        }

        // ゲーム停止中
        Time.timeScale = 0f;
    }

    private void OnStartButtonPressed()
    {
        if(isStarted) return;
        isStarted = true;

        // ボタン・テキスト非表示
        starttext?.gameObject.SetActive(false);

        // UI有効化
        scoreText?.gameObject.SetActive(true);
        timetext?.gameObject.SetActive(true);

        // ゲーム再開
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (isGameOver) return;

        // ==== スペースキーでゲームスタート ====
        if(!isStarted && Input.GetKeyUp(KeyCode.Space))
        {
            OnStartButtonPressed();
        }

        if (!isStarted) return;

        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            timer = 0;
            GameOver();
        }
        UpdateTimeUI();
    }

    /// <summary>
    /// スタートテキストを表示、スペースキーが押されるまで待機
    /// </summary>
    private IEnumerator ShowStarTextRoutine()
    {
        if(starttext != null)
        {
            starttext.gameObject.SetActive(true);
        }

        while(!Input.GetKeyDown(KeyCode.Space))
        {
            yield return null;
        }

        // 押されたらスタートする
        OnStartButtonPressed ();

        yield break;
    }

    // ==== スコア関連 ====
    public void AddScore(int amont)
    {
        // ScoreManagerにスコアを送る
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.AddScore(amont);
            score = ScoreManager.instance.Score;
        }
        UpdateScoreUI();
    }

    /// <summary>
    /// スコアテキスト変更
    /// </summary>
    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score:" + score;
        }
    }

    /// <summary>
    /// スコアリセット
    /// </summary>
    public void ResetScore()
    {
        score = 0;
        UpdateScoreUI();

        if (ScoreManager.instance != null) ScoreManager.instance.ResetScore();
    }


    // ==== 時間表示 ====
    private void UpdateTimeUI()
    {
        if (timetext != null)
        {
            timetext.text = "Time:" + timer.ToString("F1");
        }
    }

    /// <summary>
    /// ゲームオーバー処理
    /// </summary>
    public void GameOver()
    {
        if(isGameOver) return;
        isGameOver = true;
        Debug.Log("ゲームオーバー");
        Time.timeScale = 1f;
        //FadeManager.instance.FadeToScene("Result");

        if (FadeManager.instance != null)
        {
            Debug.Log("FadeManager 経由でリザルトへ遷移します");
            FadeManager.instance.FadeToScene("Result");
        }
        else
        {
            Debug.LogWarning("FadeManager が見つからないため、直接シーン遷移します");
            SceneManager.LoadScene("Result");
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoad;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoad;
    }

    // ==== シーンリセット ====
    private void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "GameScene")
        {
            scoreText = GameObject.Find("Score")?.GetComponent<TMP_Text>();
            timetext = GameObject.Find("Timer")?.GetComponent<TMP_Text>();
            starttext = GameObject.Find("StartText")?.GetComponent<TextMeshProUGUI>();
            StartCoroutine(WaitForFadeThenInit());
        }
        else
        {
            if (scoreText != null) scoreText.gameObject.SetActive(false);
            if (timetext != null) timetext.gameObject.SetActive(false);
            if (starttext != null) starttext.gameObject.SetActive(false);
            Time.timeScale = 1;
        }
    }
}
