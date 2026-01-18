using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance;

    [Header("Dark Settings")]
    [SerializeField]
    private float LighitingSpeed;
    [SerializeField]
    private float ShadingSpeed;

    [Header("UI Settings")]
    [SerializeField]
    private GameObject _canvas;
    [SerializeField]
    private Image _dark; 

    [HideInInspector]
    public int LevelName;


    private float _startedVolume;

    private DarkStates darkState = DarkStates.Lighiting;

    private enum DarkStates
    {
        Shading,
        Lighiting, 
        Idle
    }

    public void GoToLevel(int levelId)
    {
        LevelName = levelId;
        darkState = DarkStates.Shading;
    }

    public void RestartLevel()
    {
        LevelName = SceneManager.GetActiveScene().buildIndex + 0;
        darkState = DarkStates.Shading;
    }

    private void LoadScene() => SceneManager.LoadScene(LevelName);

    private void Shading()
    {
        float alpha = _dark.color.a;

        if (_canvas.gameObject.active == false)
        {
            _canvas.gameObject.SetActive(true);
            return;
        }

        if (alpha < 1)
        {
            _dark.color = new Color(0, 0, 0, alpha + ShadingSpeed);
            return;
        }

        if (alpha >= 1)
        {
            darkState = DarkStates.Idle;
            LoadScene();
            return;
        } 
    }

    private void Lighiting()
    {
        float alpha = _dark.color.a;

        if (_canvas.gameObject.active == false)
        {
            _canvas.gameObject.SetActive(true);
            return;
        }

        if (alpha > 0)
        {
            _dark.color = new Color(0, 0, 0, alpha - LighitingSpeed); 
            return;
        } 

        if(alpha <= 0)
        {
            darkState = DarkStates.Idle;
            _canvas.gameObject.SetActive(false);
            return;
        }
    }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;

        if (_canvas.gameObject.active == false)
        {
            _canvas.gameObject.SetActive(true);
            return;
        }
    }


    private void FixedUpdate()
    {
        if (darkState == DarkStates.Lighiting)
            Lighiting();
        if (darkState == DarkStates.Shading)
            Shading();
    }
}
