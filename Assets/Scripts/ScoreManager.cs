//using UnityEngine;

//public class ScoreManager : MonoBehaviour
//{
//    public static ScoreManager instance;
//    public TargetShooter1 targetShooter1;
//    public float currentScore = targetShooter1._score;

//    // スコアを保存する変数

//    private void Awake()
//    {
//        if (targetShooter1 == null) targetShooter1 = FindAnyObjectByType<TargetShooter1>();
//        // シングルトンの作成（すでに存在していれば削除し、自身を保持する）
//        if (instance == null)
//        {
//            instance = this;
//            DontDestroyOnLoad(gameObject); // シーン遷移時に消さない
//        }
//        else
//        {
//            Destroy(gameObject);
//        }
//    }
//    private void Start()
//    {
        
//    }



//}
