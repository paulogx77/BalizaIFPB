using UnityEngine;

public class Fase1Manager : MonoBehaviour
{
    [Header("Cameras (GameObjects)")]
    public GameObject camOverviewGO; // arraste o objeto VcamOverview
    public GameObject camFollowGO;   // arraste o objeto VcamFollow

    [Header("UI")]
    public GameObject panelStart;

    [Header("Player")]
    public MonoBehaviour carController; // CarController2D

    void Start()
    {
        if (carController != null) carController.enabled = false;

        if (camOverviewGO != null) camOverviewGO.SetActive(true);
        if (camFollowGO != null) camFollowGO.SetActive(false);
    }

    public void OnClickPlay()
    {

        Debug.Log("Cliquei em jogar");
        
        if (panelStart != null) panelStart.SetActive(false);
        if (carController != null) carController.enabled = true;

        if (camOverviewGO != null) camOverviewGO.SetActive(false);
        if (camFollowGO != null) camFollowGO.SetActive(true);
    }
}