using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Controla la escena de menú principal del complejo Sector 05.
public class MenuPrincipalUI : MonoBehaviour
{
    public Button botonJugar;
    public Button botonSalir;
    public Transform fondoRotatorio;
    public string escenaInicial = "Sector05_EscapeRoom";

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

        if (botonJugar != null)
            botonJugar.onClick.AddListener(Jugar);
        if (botonSalir != null)
            botonSalir.onClick.AddListener(Salir);

        if (Application.isMobilePlatform)
        {
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.LandscapeLeft;

            Transform ctrlMenu = transform.Find("ControlesMenu");
            if (ctrlMenu != null)
                ctrlMenu.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (fondoRotatorio != null)
            fondoRotatorio.Rotate(new Vector3(8f, 22f, 5f) * Time.deltaTime, Space.Self);
    }

    public void Jugar()
    {
        EstadoProgreso.Reiniciar();
        SceneManager.LoadScene(escenaInicial);
    }

    public void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
