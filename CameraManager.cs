using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public Camera mainCamera;

    public Camera player1Cam;
    public Camera player2Cam;
    public Camera player3Cam;
    public Camera player4Cam;

    void Start()
    {
        ShowMainCamera();
    }

    public void ShowMainCamera()
    {
        mainCamera.gameObject.SetActive(true);
        player1Cam.gameObject.SetActive(false);
        player2Cam.gameObject.SetActive(false);
        player3Cam.gameObject.SetActive(false);
        player4Cam.gameObject.SetActive(false);
    }

    public void ShowPlayer1()
    {
        DisableAll();
        player1Cam.gameObject.SetActive(true);
    }

    public void ShowPlayer2()
    {
        DisableAll();
        player2Cam.gameObject.SetActive(true);
    }

    public void ShowPlayer3()
    {
        DisableAll();
        player3Cam.gameObject.SetActive(true);
    }

    public void ShowPlayer4()
    {
        DisableAll();
        player4Cam.gameObject.SetActive(true);
    }

    void DisableAll()
    {
        mainCamera.gameObject.SetActive(false);
        player1Cam.gameObject.SetActive(false);
        player2Cam.gameObject.SetActive(false);
        player3Cam.gameObject.SetActive(false);
        player4Cam.gameObject.SetActive(false);
    }
}