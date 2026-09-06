using UnityEngine;
using UnityEngine.SceneManagement;

public class ModeSelectManager : MonoBehaviour
{
    public void StartTimeAttack()
    {
        GameModeData.CurrentMode =
            GameModeData.GameMode.TimeAttack;

        SceneManager.LoadScene("UpStairs");
    }

    public void StartEndless()
    {
        GameModeData.CurrentMode =
            GameModeData.GameMode.Endless;

        SceneManager.LoadScene("UpStairs");
    }
}