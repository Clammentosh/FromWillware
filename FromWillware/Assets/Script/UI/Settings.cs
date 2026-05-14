using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Audio;
using System.Collections.Generic;

public class Settings : MonoBehaviour
{
    [Header("UI 引用")]
    public GameObject settingsPanel;
    // --- 新增：按键说明面板的引用 ---
    public GameObject controlsPanel; 
    // -------------------------------
    public TMP_Dropdown displayModeDropdown;
    public TMP_Dropdown resolutionDropdown;
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;

    [Header("音频设置")]
    public AudioMixer audioMixer;

    [Header("游戏控制")]
    public bool pauseGameOnSettingsOpen = true; // 是否在打开设置时暂停游戏

    private PlayerInputHandler inputHandler;
    // 预设的三个分辨率
    private Vector2[] resolutions = new Vector2[]
    {
        new Vector2(1920, 1080),
        new Vector2(2560, 1440),
        new Vector2(3840, 2160)
    };

    private float originalTimeScale; // 用于存储游戏暂停前的Time.timeScale
    private bool isGamePausedBySettings = false; // 标记是否是设置界面暂停了游戏

    void Awake() 
    {
        // 确保设置面板在游戏开始时是隐藏的
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        // --- 新增：确保按键说明面板在游戏开始时也是隐藏的 ---
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
        }
        // --------------------------------------------------

        // 初始化UI元素，使其反映当前游戏状态或上次保存的设置
        InitializeUI();
        LoadSettings(); // 加载保存的设置
        inputHandler = FindAnyObjectByType<PlayerInputHandler>();
    }

    void Update()
    {
        // 监听Esc键
        if (inputHandler != null && inputHandler.escPressed)
        {
            ToggleSettingsPanel(); // 切换设置面板的显示/隐藏
        }
    }

    public void ToggleSettingsPanel()
    {
        if (settingsPanel == null) return;

        bool currentlyActive = settingsPanel.activeSelf;
        settingsPanel.SetActive(!currentlyActive); // 切换状态

        if (!currentlyActive) // 如果面板现在要被打开 (之前是inactive)
        {
            Cursor.visible = true; 
            Cursor.lockState = CursorLockMode.None; // 解除鼠标锁定

            if (pauseGameOnSettingsOpen)
            {
                originalTimeScale = Time.timeScale; // 记录当前时间尺度
                Time.timeScale = 0f; // 暂停游戏
                isGamePausedBySettings = true;
            }
        }
        else // 如果面板现在要被关闭 (之前是active)
        {
            // --- 新增：如果关闭设置主界面，把按键说明面板也一并关闭 ---
            if (controlsPanel != null && controlsPanel.activeSelf)
            {
                controlsPanel.SetActive(false);
            }
            // -----------------------------------------------------

            if (pauseGameOnSettingsOpen)
            {
                if (isGamePausedBySettings) // 只有当是设置界面暂停了游戏时才恢复
                {
                    Time.timeScale = originalTimeScale; // 恢复之前的时间尺度
                    isGamePausedBySettings = false;
                }
            }
        }
    }

    // --- 新增：打开按键说明面板的方法 ---
    public void OpenControlsPanel()
    {
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(true);
        }
    }

    // --- 新增：关闭按键说明面板的方法 ---
    public void CloseControlsPanel()
    {
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
        }
    }
    // ---------------------------------

    // 1. 设置显示模式 
    public void SetDisplayMode(int index)
    {
        bool isFullscreen = (index == 0);
        Screen.fullScreenMode = isFullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        PlayerPrefs.SetInt("DisplayMode", index); 
        PlayerPrefs.Save();
    }

    // 2. 设置分辨率
    public void SetResolution(int index)
    {
        if (index >= 0 && index < resolutions.Length)
        {
            Screen.SetResolution((int)resolutions[index].x, (int)resolutions[index].y, Screen.fullScreenMode);
            PlayerPrefs.SetInt("ResolutionIndex", index); 
            PlayerPrefs.Save();
        }
    }

    // 3. 设置主音量 
    public void SetMasterVolume(float volume)
    {
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("MasterVolume", volume); 
        PlayerPrefs.Save();
    }

    // 4. 设置音乐音量
    public void SetMusicVolume(float volume)
    {
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("MusicVolume", volume); 
        PlayerPrefs.Save();
    }

    // 5. 退出游戏
    public void QuitGame()
    {
        Debug.Log("准备退出游戏！");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; 
#else
        Application.Quit(); 
#endif
    }

    // 6. 关闭设置界面
    public void CloseSettings()
    {
        if (settingsPanel.activeSelf)
        {
            ToggleSettingsPanel();
        }
    }

    // 7. 打开设置界面
    public void OpenSettings()
    {
        if (!settingsPanel.activeSelf)
        {
            ToggleSettingsPanel();
        }
    }

    // 初始化UI元素
    private void InitializeUI()
    {
        displayModeDropdown.ClearOptions();
        List<string> displayOptions = new List<string> { "全屏", "窗口化" };
        displayModeDropdown.AddOptions(displayOptions);
        displayModeDropdown.value = (Screen.fullScreenMode == FullScreenMode.FullScreenWindow || Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen) ? 0 : 1;
        displayModeDropdown.RefreshShownValue();
        displayModeDropdown.onValueChanged.AddListener(SetDisplayMode); 

        resolutionDropdown.ClearOptions();
        List<string> resolutionOptions = new List<string>();
        int currentResolutionIndex = 0;
        for (int i = 0; i < resolutions.Length; i++)
        {
            resolutionOptions.Add(resolutions[i].x + "x" + resolutions[i].y);
            if (Screen.currentResolution.width == resolutions[i].x && Screen.currentResolution.height == resolutions[i].y)
            {
                currentResolutionIndex = i;
            }
        }
        resolutionDropdown.AddOptions(resolutionOptions);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();
        resolutionDropdown.onValueChanged.AddListener(SetResolution); 

        masterVolumeSlider.minValue = 0.0001f; 
        masterVolumeSlider.maxValue = 1f;
        musicVolumeSlider.minValue = 0.0001f;
        musicVolumeSlider.maxValue = 1f;

        masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
    }

    // 加载保存的设置
    private void LoadSettings()
    {
        if (PlayerPrefs.HasKey("DisplayMode"))
        {
            int displayMode = PlayerPrefs.GetInt("DisplayMode");
            displayModeDropdown.value = displayMode;
            SetDisplayMode(displayMode); 
        }
        else
        {
            SetDisplayMode(displayModeDropdown.value);
        }

        if (PlayerPrefs.HasKey("ResolutionIndex"))
        {
            int resIndex = PlayerPrefs.GetInt("ResolutionIndex");
            resolutionDropdown.value = resIndex;
            SetResolution(resIndex); 
        }
        else
        {
            SetResolution(resolutionDropdown.value);
        }

        if (PlayerPrefs.HasKey("MasterVolume"))
        {
            float volume = PlayerPrefs.GetFloat("MasterVolume");
            masterVolumeSlider.value = volume;
            SetMasterVolume(volume); 
        }
        else
        {
            float currentVolDB;
            if (audioMixer.GetFloat("MasterVolume", out currentVolDB))
            {
                 masterVolumeSlider.value = Mathf.Pow(10, currentVolDB / 20f);
            }
            else
            {
                masterVolumeSlider.value = 0.75f; 
            }
            SetMasterVolume(masterVolumeSlider.value);
        }

        if (PlayerPrefs.HasKey("MusicVolume"))
        {
            float volume = PlayerPrefs.GetFloat("MusicVolume");
            musicVolumeSlider.value = volume;
            SetMusicVolume(volume); 
        }
        else
        {
            float currentVolDB;
            if (audioMixer.GetFloat("MusicVolume", out currentVolDB))
            {
                 musicVolumeSlider.value = Mathf.Pow(10, currentVolDB / 20f);
            }
            else
            {
                musicVolumeSlider.value = 0.75f; 
            }
            SetMusicVolume(musicVolumeSlider.value);
        }

        displayModeDropdown.RefreshShownValue();
        resolutionDropdown.RefreshShownValue();
    }
}