using UnityEngine;
using UnityEngine.SceneManagement;

public class TryPlayer : MonoBehaviour
{
    [SerializeField] GameObject soundPrefab;
    [SerializeField] Camera cam;
   
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            
            //Instantiate(soundPrefab, transform.position, Quaternion.identity);

            Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f));
            if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.tag == "Target")
            {
                Target target = hit.collider.gameObject.GetComponent<Target>();
                
                if (target != null)
                {
                    target.Hit();
                    Instantiate(soundPrefab, transform.position, Quaternion.identity);
                }
            }
            
           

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
