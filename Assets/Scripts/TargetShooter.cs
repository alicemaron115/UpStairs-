using UnityEngine;

public class TargetShooter : MonoBehaviour
{
    [SerializeField] GameObject soundPrefab;
    [SerializeField] GameObject soundPrefab2;
    [SerializeField] GameObject soundPrefab3;
    [SerializeField] GameObject soundPrefab4;
    [SerializeField] GameObject soundPrefab5;
    [SerializeField] Camera cam;
    bool oneKill = true;
    bool twoKill = false;
    bool threeKill = false;
    bool fourKill = false;
    bool fiveKill = false;
    void Start()
    {
        oneKill = true;
        twoKill = false;
        threeKill = false;
        fourKill = false;
        fiveKill = false;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            //Instantiate(soundPrefab, transform.position, Quaternion.identity);

            Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f));
            if (Physics.Raycast(ray, out RaycastHit hit) && oneKill == true && hit.collider.tag == "Target")
            {
                Target target = hit.collider.gameObject.GetComponent<Target>();
                oneKill = false;
                twoKill = true;
                if (target != null)
                {
                    target.Hit();
                    Instantiate(soundPrefab, transform.position, Quaternion.identity);
                }
            }
            else if (Physics.Raycast(ray, out hit) && twoKill == true && hit.collider.tag == "Target")
            {
                Target target = hit.collider.gameObject.GetComponent<Target>();
                twoKill = false;
                threeKill = true;
                if (target != null)
                {
                    target.Hit();
                    Instantiate(soundPrefab2, transform.position, Quaternion.identity);
                }
            }
            else if (Physics.Raycast(ray, out hit) && threeKill == true && hit.collider.tag == "Target")
            {
                Target target = hit.collider.gameObject.GetComponent<Target>();
                threeKill = false;
                fourKill = true;
                if (target != null)
                {
                    target.Hit();
                    Instantiate(soundPrefab3, transform.position, Quaternion.identity);
                }
            }
            else if (Physics.Raycast(ray, out hit) && fourKill == true && hit.collider.tag == "Target"  )
            {
                Target target = hit.collider.gameObject.GetComponent<Target>();
                fourKill = false;
                fiveKill = true;
                if (target != null)
                {
                    target.Hit();
                    Instantiate(soundPrefab4, transform.position, Quaternion.identity);
                }
            }
            else if (Physics.Raycast(ray, out hit) && fiveKill == true && hit.collider.tag == "Target")
            {
                Target target = hit.collider.gameObject.GetComponent<Target>();
                if (target != null)
                {
                    target.Hit();
                    Instantiate(soundPrefab5, transform.position, Quaternion.identity);
                }
            }
            else if (Physics.Raycast(ray, out hit) )
            {
                if (hit.collider.tag == "stone")
                {
                    oneKill = true;
                    twoKill = false;
                    threeKill = false;
                    fourKill = false;
                    fiveKill = false;
                }
            }
        }
}
}

//using UnityEngine;

//public class TargetShooter : MonoBehaviour
//{
//    [SerializeField] GameObject soundPrefab;
//    [SerializeField] Camera cam;
//    void Update()
//    {
//        if (Input.GetMouseButtonDown(0))
//        {
//            //Instantiate(soundPrefab, transform.position, Quaternion.identity);

//            Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f));
//            if (Physics.Raycast(ray, out RaycastHit hit))
//            {
//                Target target = hit.collider.gameObject.GetComponent<Target>();

//                if (target != null)
//                {
//                    target.Hit();
//                    Instantiate(soundPrefab, transform.position, Quaternion.identity);
//                }
//            }
//        }
//    }
//}
