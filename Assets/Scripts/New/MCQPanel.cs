using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

[System.Serializable]
public class QuizQuestion
{
    [TextArea(2, 4)]
    public string questionText;
    public string[] answerOptions;
    public int correctAnswerIndex;
}

[RequireComponent(typeof(AudioSource))]
public class MCQPanel : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private Button[] answerButtons;
    [SerializeField] private TMP_Text resultText;

    [Header("Questions (5)")]
    [SerializeField] private QuizQuestion[] questions = new QuizQuestion[5];

    [Header("Pass/Fail")]
    [Tooltip("Minimum correct answers out of 5 to pass")]
    [SerializeField] private int passingScore = 4;
    [SerializeField] private string sceneToLoadOnPass;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip passSound;
    [SerializeField] private AudioClip failSound;
    [SerializeField][Range(0f, 1f)] private float sfxVolume = 1f;

    [Header("Editor Testing")]
    [SerializeField] private bool enableKeyboardTestShortcuts = true;

    private AudioSource audioSource;
    private int currentQuestionIndex = 0;
    private int score = 0;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;

        if (resultText != null)
            resultText.gameObject.SetActive(false);
    }

    private void Start()
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i;
            answerButtons[i].onClick.AddListener(() => OnAnswerSelected(index));
        }

        LoadQuestion(currentQuestionIndex);
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (!enableKeyboardTestShortcuts)
            return;

        if (Input.GetKeyDown(KeyCode.Alpha1) && answerButtons.Length > 0)
            OnAnswerSelected(0);

        if (Input.GetKeyDown(KeyCode.Alpha2) && answerButtons.Length > 1)
            OnAnswerSelected(1);

        if (Input.GetKeyDown(KeyCode.Alpha3) && answerButtons.Length > 2)
            OnAnswerSelected(2);

        if (Input.GetKeyDown(KeyCode.Alpha4) && answerButtons.Length > 3)
            OnAnswerSelected(3);
    }
#endif

    private void LoadQuestion(int index)
    {
        QuizQuestion q = questions[index];

        if (questionText != null)
            questionText.text = q.questionText;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            if (i < q.answerOptions.Length)
            {
                answerButtons[i].gameObject.SetActive(true);

                TMP_Text label = answerButtons[i].GetComponentInChildren<TMP_Text>();

                if (label != null)
                    label.text = q.answerOptions[i];
            }
            else
            {
                answerButtons[i].gameObject.SetActive(false);
            }
        }
    }

    private void OnAnswerSelected(int index)
    {
        QuizQuestion q = questions[currentQuestionIndex];

        if (index == q.correctAnswerIndex)
        {
            score++;
        }

        currentQuestionIndex++;

        if (currentQuestionIndex < questions.Length)
        {
            LoadQuestion(currentQuestionIndex);
        }
        else
        {
            EndQuiz();
        }
    }

    private void EndQuiz()
    {
        if (questionText != null)
            questionText.gameObject.SetActive(false);

        foreach (Button button in answerButtons)
        {
            button.gameObject.SetActive(false);
        }

        if (resultText != null)
        {
            resultText.gameObject.SetActive(true);

            if (score >= passingScore)
            {
                resultText.text =
                    "PASS\n\n" +
                    "Score: " + score + " / " + questions.Length;
            }
            else
            {
                resultText.text =
                    "FAIL\n\n" +
                    "Score: " + score + " / " + questions.Length;
            }
        }

        if (score >= passingScore)
        {
            StartCoroutine(PlaySoundThen(passSound, LoadPassScene));
        }
        else
        {
            StartCoroutine(PlaySoundThen(failSound, RestartQuiz));
        }
    }

    private void LoadPassScene()
    {
        if (!string.IsNullOrEmpty(sceneToLoadOnPass))
        {
            SceneManager.LoadScene(sceneToLoadOnPass);
        }
    }

    private void RestartQuiz()
    {
        score = 0;
        currentQuestionIndex = 0;

        if (questionText != null)
            questionText.gameObject.SetActive(true);

        foreach (Button button in answerButtons)
        {
            button.gameObject.SetActive(true);
        }

        if (resultText != null)
        {
            resultText.gameObject.SetActive(false);
        }

        LoadQuestion(currentQuestionIndex);
    }

    private IEnumerator PlaySoundThen(AudioClip clip, System.Action onComplete)
    {
        float delay = 0f;

        if (clip != null)
        {
            audioSource.PlayOneShot(clip, sfxVolume);
            delay = clip.length;
        }

        yield return new WaitForSeconds(delay);

        onComplete?.Invoke();
    }
}