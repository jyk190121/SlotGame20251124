using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

//[RequireComponent(typeof(TextMeshPro))]
//[RequireComponent(typeof(Image))]
public class StartManager : MonoBehaviour
{
    public Button gameStartBtn;     //게임시작버튼
    public Button endBtn;
    public Button endY;
    public Button endN;
    public Button settingBtn;
    public static StartManager start;
    //public GameManager gameManagerPrefab;
    public Image EndImg;                //종료 이미지
    public Image volSetImg;             //볼륨조절 이미지
    public Button setCloseBtn;          //볼륨조절 닫기 버튼
    public Slider volumeSlider;
    public bool restart;

    private void Awake()
    {
        //if (start == null)
        //{
        //    start = this;
        //    DontDestroyOnLoad(gameObject);
        //}
        //else
        //{
        //    Destroy(gameObject);
        //}
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (gameStartBtn != null)
        {
            gameStartBtn.onClick.AddListener(GameStart);
            endBtn.onClick.AddListener(GameEndYorN);
            endY.onClick.AddListener(EndGame);
            endN.onClick.AddListener(EnterGame);

            settingBtn.onClick.AddListener(AudioImg);
            setCloseBtn.onClick.AddListener(EnterGame);

        }

        EndImg.gameObject.SetActive(false);
        volSetImg.gameObject.SetActive(false);

       
        AudioManager.audioManager.PlayBGM("Intro");
        //SetBGMVol(volumeSlider.value);
    }
    private void Update()
    {
        if (AudioManager.audioManager.IsPlaying("Battle"))
        {
            AudioManager.audioManager.StopBGM();
            AudioManager.audioManager.PlayBGM("Intro");
        }

        if (Input.GetKeyDown(KeyCode.Return) && gameStartBtn != null ||
            Input.GetKeyDown(KeyCode.Space) && gameStartBtn != null)
        {
            GameStart();
        }

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            GameEndYorN();
        }

    }
    public void GameStart()
    {
        //currentScene = SceneManager.GetActiveScene().buildIndex;
        //SceneManager.LoadScene(currentScene + 1);
        //SceneManager.LoadScene("BattleScene", LoadSceneMode.Additive);
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene("BattleScene", LoadSceneMode.Single);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "BattleScene")
        {
            if (GameManager.instance == null)
            {
                GameManager gameManager = FindFirstObjectByType<GameManager>();
                if (gameManager != null)
                {
                    GameManager.instance = gameManager;
                    DontDestroyOnLoad(gameManager.gameObject);
                    SceneManager.sceneLoaded -= OnSceneLoaded; // 다시 실행되지 않도록 제거
                }
                else
                {
                    Debug.LogError("GameManager가 없습니다!");
                }
            }
        }
    }

    void GameEndYorN()
    {
        volSetImg.gameObject.SetActive(false);

        if (!EndImg.gameObject.activeSelf)
        {
            EndImg.gameObject.SetActive(true);
        }
        else
        {
            EndImg.gameObject.SetActive(false);
        }
    }

    void EndGame()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    void EnterGame()
    {
        EndImg.gameObject.SetActive(false);
        volSetImg.gameObject.SetActive(false);
    }

    void AudioImg()
    {
        EndImg.gameObject.SetActive(false);

        if (!volSetImg.gameObject.activeSelf)
        {
            volSetImg.gameObject.SetActive(true);
        }
        else
        {
            volSetImg.gameObject.SetActive(false);
        }
    }

    //public void SetBGMVol(float value)
    //{
    //    AudioManager.audioManager.SetBGMOnlyVol(volumeSlider.value);
    //}

    public void OnSliderChanged()
    {
        AudioManager.audioManager.SetBGMOnlyVol(volumeSlider.value);
        AudioManager.audioManager.bgmVolume = volumeSlider.value;
    }


}
