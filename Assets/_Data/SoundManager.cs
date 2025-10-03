using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip musicClip;

    [SerializeField] private Button toggleSoundButton;
    [SerializeField] private Image buttonImage;

    [SerializeField] private Sprite soundOnSprite;
    [SerializeField] private Sprite soundOffSprite;

    private bool isMusicPlaying = true;
    private static SoundManager instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        if (musicClip != null)
        {
            audioSource.clip = musicClip;
            audioSource.Play();
        }

        isMusicPlaying = PlayerPrefs.GetInt("MusicOn", 1) == 1;

        UpdateMusicState();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(SetupButtonNextFrame());
    }

    private System.Collections.IEnumerator SetupButtonNextFrame()
    {
        yield return null;

        GameObject buttonObj = GameObject.Find("ToggleSoundButton");

        if (buttonObj != null)
        {
            toggleSoundButton = buttonObj.GetComponent<Button>();
            buttonImage = buttonObj.GetComponent<Image>();

            AssignButtonEvent();
            UpdateButtonState();
        }
    }

    private void AssignButtonEvent()
    {
        if (toggleSoundButton != null)
        {
            toggleSoundButton.onClick.RemoveAllListeners();
            toggleSoundButton.onClick.AddListener(ToggleMusic);
        }
    }

    public void ToggleMusic()
    {
        isMusicPlaying = !isMusicPlaying;

        if (isMusicPlaying)
            audioSource.Play();
        else
            audioSource.Pause();

        PlayerPrefs.SetInt("MusicOn", isMusicPlaying ? 1 : 0);
        PlayerPrefs.Save();

        UpdateButtonState();
    }

    private void UpdateMusicState()
    {
        if (isMusicPlaying)
        {
            audioSource.Play();
        }
        else
        {
            audioSource.Pause();
        }
    }

    private void UpdateButtonState()
    {
        if (buttonImage != null)
        {
            buttonImage.sprite = isMusicPlaying ? soundOnSprite : soundOffSprite;
        }
    }
}
