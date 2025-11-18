using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuController : MonoBehaviour
{
    [Header("Панели меню")]
    public GameObject mainMenuPanel;
    public GameObject optionsPanel;
    
    [Header("Настройки звука")]
    [SerializeField] private TextMeshProUGUI volumeText;
    [SerializeField] private UnityEngine.UI.Slider volumeSlider;
    
    private void Start()
    {
        // Инициализация громкости
        if (PlayerPrefs.HasKey("Volume"))
        {
            float savedVolume = PlayerPrefs.GetFloat("Volume");
            AudioListener.volume = savedVolume;
            if (volumeSlider != null) volumeSlider.value = savedVolume;
            if (volumeText != null) volumeText.text = Mathf.Round(savedVolume * 100) + "%";
        }
        
        // Показываем главное меню при старте
        ShowMainMenu();
    }
    
    // Запуск игры
    public void StartGame()
    {
        // Загружаем игровую сцену (убедитесь, что она добавлена в Build Settings)
        SceneManager.LoadScene("GameScene"); // Замените на имя вашей игровой сцены
    }
    
    // Показ главного меню
    public void ShowMainMenu()
    {
        mainMenuPanel?.SetActive(true);
        optionsPanel?.SetActive(false);
    }
    
    // Показ настроек
    public void ShowOptions()
    {
        mainMenuPanel?.SetActive(false);
        optionsPanel?.SetActive(true);
    }
    
    // Выход из игры
    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    
    // Настройка громкости
    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        if (volumeText != null) volumeText.text = Mathf.Round(volume * 100) + "%";
        PlayerPrefs.SetFloat("Volume", volume);
    }
    
    // Возврат в главное меню из игры
    public void ReturnToMainMenu()
    {
        // Загружаем сцену с главным меню (убедитесь, что она под индексом 0 в Build Settings)
        SceneManager.LoadScene(0);
    }
}