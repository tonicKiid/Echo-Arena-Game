using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuizManager : MonoBehaviour
{
    public QuestionData[] questions;
    private int currentQuestion = 0;

    public Text mainQuestionText;
    public Text levelText;

    public Text[] podiumQuestions;
    public Text[] answerA;
    public Text[] answerB;
    public Text[] answerC;
    public Text[] answerD;

    public Text mainScreenOptionA;
    public Text mainScreenOptionB;
    public Text mainScreenOptionC;
    public Text mainScreenOptionD;

    public AudioSource countdownTick;

    public Button[] buttonA;
    public Button[] buttonB;
    public Button[] buttonC;
    public Button[] buttonD;

    private float answerTimeLimit = 10f;
    private float timer;
    private bool timerRunning = false;

    public Text[] playerScoresText;

    private bool questionActive = true;
    private int activePlayer = -1;

    private int[] playerScores = new int[4];

    public Text winnerText;

    public CameraManager camManager;

    void Start()
    {
        DisplayQuestion();
        UpdateScoresUI();

        for (int i = 0; i < 4; i++)
        {
            int index = i;
            HideAllButtons();
            buttonA[i].onClick.AddListener(() => OnButtonClicked(index, 0));
            buttonB[i].onClick.AddListener(() => OnButtonClicked(index, 1));
            buttonC[i].onClick.AddListener(() => OnButtonClicked(index, 2));
            buttonD[i].onClick.AddListener(() => OnButtonClicked(index, 3));
        }

    }

    void Update()
    {
        // BUZZER INPUT
        if (questionActive)
        {
            if (Input.GetKeyDown(KeyCode.T)) PlayerBuzzed(0);
            if (Input.GetKeyDown(KeyCode.P)) PlayerBuzzed(1);
            if (Input.GetKeyDown(KeyCode.Z)) PlayerBuzzed(2);
            if (Input.GetKeyDown(KeyCode.M)) PlayerBuzzed(3);
        }

        // TIMER + ANSWER INPUT
        if (activePlayer != -1 && timerRunning)
        {
            // TIMER COUNTS DOWN
            timer -= Time.deltaTime;

            if (Input.GetKeyDown(KeyCode.Alpha1)) SelectAnswer(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) SelectAnswer(1);
            if (Input.GetKeyDown(KeyCode.Alpha3)) SelectAnswer(2);
            if (Input.GetKeyDown(KeyCode.Alpha4)) SelectAnswer(3);

            if (timer <= 0f)
            {
                timerRunning = false;

                if (countdownTick.isPlaying)
                    countdownTick.Stop();

                Debug.Log("Player " + (activePlayer + 1) + " ran out of time!");
                MissedAnswer();
            }
        }
    }

    void DisplayQuestion()
    {

        ShowQuestionUI(true);
        HideAllButtons();
        QuestionData q = questions[currentQuestion];
        levelText.text = "Level: " + q.level;
        mainQuestionText.text = q.question;

        mainScreenOptionA.text = "A. " + q.optionA;
        mainScreenOptionB.text = "B. " + q.optionB;
        mainScreenOptionC.text = "C. " + q.optionC;
        mainScreenOptionD.text = "D. " + q.optionD;

        for (int i = 0; i < podiumQuestions.Length; i++)
        {
            podiumQuestions[i].text = q.question;
            answerA[i].text = "A. " + q.optionA;
            answerB[i].text = "B. " + q.optionB;
            answerC[i].text = "C. " + q.optionC;
            answerD[i].text = "D. " + q.optionD;
        }

        questionActive = true;
        activePlayer = -1;

    }

   void PlayerBuzzed(int playerIndex)
{
    questionActive = false;
    activePlayer = playerIndex;

    Debug.Log("Player " + (playerIndex + 1) + " buzzed!");

    // Camera
    SwitchCamera(playerIndex);

    // HIDE QUESTION HERE
    ShowQuestionUI(false);

    EnableAllButtons(false);
    ShowButtonsForPlayer(playerIndex);

    buttonA[playerIndex].interactable = true;
    buttonB[playerIndex].interactable = true;
    buttonC[playerIndex].interactable = true;
    buttonD[playerIndex].interactable = true;

    timer = answerTimeLimit;
    timerRunning = true;

    if (countdownTick != null)
    {
        countdownTick.Stop();
        countdownTick.Play();
    }
}

    void ShowButtonsForPlayer(int playerIndex)
    {
    for (int i = 0; i < 4; i++)
    {
        bool show = (playerIndex != -1 && i == playerIndex);

        buttonA[i].gameObject.SetActive(show);
        buttonB[i].gameObject.SetActive(show);
        buttonC[i].gameObject.SetActive(show);
        buttonD[i].gameObject.SetActive(show);
    }
}

    void OnButtonClicked(int playerIndex, int optionIndex)
    {
        if (activePlayer == playerIndex)
        {
            SelectAnswer(optionIndex);
        }
    }

    void SelectAnswer(int optionIndex)
    {
        // STOP TIMER + SOUND IMMEDIATELY
        timerRunning = false;

        if (countdownTick.isPlaying)
            countdownTick.Stop();

        QuestionData q = questions[currentQuestion];
        string answerText = "";

        switch (optionIndex)
        {
            case 0: answerText = q.optionA; break;
            case 1: answerText = q.optionB; break;
            case 2: answerText = q.optionC; break;
            case 3: answerText = q.optionD; break;
        }

        switch (optionIndex)
        {
            case 0: answerA[activePlayer].text = "A. " + answerText + " <- Selected"; break;
            case 1: answerB[activePlayer].text = "B. " + answerText + " <- Selected"; break;
            case 2: answerC[activePlayer].text = "C. " + answerText + " <- Selected"; break;
            case 3: answerD[activePlayer].text = "D. " + answerText + " <- Selected"; break;
        }

        if (optionIndex + 1 == q.correctAnswer)
        {
            Debug.Log("Player " + (activePlayer + 1) + " is CORRECT!");
            playerScores[activePlayer] += 1;
            podiumQuestions[activePlayer].text += "  ✅";
        }
        else
        {
            Debug.Log("Player " + (activePlayer + 1) + " is WRONG!");
            podiumQuestions[activePlayer].text += "  ❌";
        }

        UpdateScoresUI();
        ShowAnswer(optionIndex);

        ShowQuestionUI(true);

        HideAllButtons();

        StartCoroutine(ReturnToMainCam(2f));

        StartCoroutine(WaitAndNextQuestion(2f));
        activePlayer = -1;

       // camManager.ShowMainCamera();//
    }

    void ShowAnswer(int selectedOption)
    {
        QuestionData q = questions[currentQuestion];

        string correctAnswerText =
            q.correctAnswer == 1 ? q.optionA :
            q.correctAnswer == 2 ? q.optionB :
            q.correctAnswer == 3 ? q.optionC :
            q.optionD;

        mainQuestionText.text = q.question + "\n(Correct Answer: " + correctAnswerText + ")";

        timerRunning = false;

        if (countdownTick.isPlaying)
            countdownTick.Stop();
    }

    void MissedAnswer()
    {
        podiumQuestions[activePlayer].text += "  ❌ (Time's up!)";

        ShowAnswer(-1);

        ShowQuestionUI(true);

        HideAllButtons();

        StartCoroutine(ReturnToMainCam(2f));

        activePlayer = -1;

        StartCoroutine(WaitAndNextQuestion(2f));

        //.ShowMainCamera();
    }

    void EnableAllButtons(bool enable)
    {
        for (int i = 0; i < 4; i++)
        {
            buttonA[i].interactable = enable;
            buttonB[i].interactable = enable;
            buttonC[i].interactable = enable;
            buttonD[i].interactable = enable;
        }
    }

    void UpdateScoresUI()
    {
        for (int i = 0; i < playerScores.Length; i++)
        {
            if (playerScoresText != null && i < playerScoresText.Length)
            {
                playerScoresText[i].text = "Player " + (i + 1) + ": " + playerScores[i];
            }
        }
    }

    IEnumerator WaitAndNextQuestion(float delay)
    {
        yield return new WaitForSeconds(delay);
        NextQuestion();
    }

    public void NextQuestion()
    {
        currentQuestion++;

        if (currentQuestion < questions.Length)
        {
            DisplayQuestion();
        }
        else
        {
            Debug.Log("Quiz Finished!");
            ShowFinalScores();
        }
    }

    void ShowFinalScores()
    {
        int highestScore = -1;
        List<int> winners = new List<int>();

        for (int i = 0; i < playerScores.Length; i++)
        {
            if (playerScores[i] > highestScore)
            {
                highestScore = playerScores[i];
                winners.Clear();
                winners.Add(i + 1);
            }
            else if (playerScores[i] == highestScore)
            {
                winners.Add(i + 1);
            }
        }

        string winnerMessage;

        if (winners.Count == 1)
        {
            winnerMessage = "Winner: Player " + winners[0] + " with score " + highestScore + "!";
        }
        else
        {
            string tiePlayers = string.Join(", ", winners);
            winnerMessage = "It's a tie between players: " + tiePlayers + " with score " + highestScore + "!";
        }

        if (winnerText != null)
            winnerText.text = winnerMessage;

        Debug.Log(winnerMessage);
    }

    void HideAllButtons()
     {
    ShowButtonsForPlayer(-1);
    EnableAllButtons(false);
    }

    void SwitchCamera(int playerIndex)
    {
    switch (playerIndex)
    {
        case 0:
            camManager.ShowPlayer1();
            break;
        case 1:
            camManager.ShowPlayer2();
            break;
        case 2:
            camManager.ShowPlayer3();
            break;
        case 3:
            camManager.ShowPlayer4();
            break;
    }
  }

  IEnumerator ReturnToMainCam(float delay)
   {
    yield return new WaitForSeconds(delay);
    camManager.ShowMainCamera();
   }

   void ShowQuestionUI(bool show)
   {
    mainQuestionText.gameObject.SetActive(show);
    levelText.gameObject.SetActive(show);

    mainScreenOptionA.gameObject.SetActive(show);
    mainScreenOptionB.gameObject.SetActive(show);
    mainScreenOptionC.gameObject.SetActive(show);
    mainScreenOptionD.gameObject.SetActive(show);
   }


}