using UnityEngine;
using UnityEngine.SceneManagement;

public class TargetShooter1 : MonoBehaviour
{
    [SerializeField] GameObject soundPrefab;
    [SerializeField] Camera cam;
    public float _score;
    private float click;
    private float hitNumber;
    public float successRate;
    public float intRate;
    public float finalScore;
    public GameObject ButtonStart;
    public static TargetShooter1 instance;


    private void Awake()
    {
        // シングルトンの作成（すでに存在していれば削除し、自身を保持する）
        if (instance == null)
        {
            instance = this;
            //DontDestroyOnLoad(gameObject); // シーン遷移時に消さない
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        _score = 0;
        click = 0;
        hitNumber = 0;
        successRate = 100;
        finalScore = 100;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !ButtonStart.activeSelf)
        {
            click++;
            //Instantiate(soundPrefab, transform.position, Quaternion.identity);

            Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f));
            if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.tag == "Target")
            {
                Target target = hit.collider.gameObject.GetComponent<Target>();
                hitNumber++;
                _score += intRate * finalScore;
                finalScore += 10;
                if (target != null)
                {
                    target.Hit();
                    Instantiate(soundPrefab, transform.position, Quaternion.identity);
                }
            }
            else
            {
                finalScore = 100;
            }
            
            //if (hit.collider.tag == "Finish")
            //{
            //    SceneManager.LoadScene("TitleScene");
            //    Debug.Log("sine");
            //}
            successRate = hitNumber / click;
            intRate = Mathf.FloorToInt(successRate * 100);
           
        }

        //if (Input.GetMouseButtonDown(0))
        //{
        //    Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        //    Debug.Log("sine");
        //    if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.tag == "Finish")
        //    {
        //        SceneManager.LoadScene("TitleScene");
                
        //    }
        //}
    }
    //void OnEnable()
    //{
    //    // シーンが読み込まれた時に呼ばれる関数を登録
    //    SceneManager.sceneLoaded += OnSceneLoaded;
    //}

    //void OnDisable()
    //{
    //    // 登録を解除（メモリリークや重複防止のため）
    //    SceneManager.sceneLoaded -= OnSceneLoaded;
    //}

    //// シーン遷移後に実行したい処理
    //void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    //{
    //    Debug.Log("シーンが遷移しました！ここで初期化処理を行います。");


    //    _score = 0;
    //    click = 0;
    //    hitNumber = 0;
    //    successRate = 100;
    //    finalScore = 100;
    //}


}
