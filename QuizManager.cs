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

    public Button[] buttonA; // 4 buttons for option A
    public Button[] buttonB; // 4 buttons for option B
    public Button[] buttonC; // 4 buttons for option C
    public Button[] buttonD; // 4 buttons for option D

    public Text[] playerScoresText; // optional Text objects to display player scores

    private bool questionActive = true; // true while waiting for a buzzer press
    private int activePlayer = -1;      // the player who buzzed

    private int[] playerScores = new int[4]; // 4 players

    void Start()
    {
        DisplayQuestion();
        UpdateScoresUI();

        // Add click listeners to all buttons
        for (int i = 0; i < 4; i++) // 4 podiums
        {
            int index = i; // local copy for closure
            buttonA[i].onClick.AddListener(() => OnButtonClicked(index, 0));
            buttonB[i].onClick.AddListener(() => OnButtonClicked(index, 1));
            buttonC[i].onClick.AddListener(() => OnButtonClicked(index, 2));
            buttonD[i].onClick.AddListener(() => OnButtonClicked(index, 3));
        }

        // Disable all buttons at start
        EnableAllButtons(false);
    }

    void Update()
    {
        // Buzzer input only active if no player has buzzed yet
        if (questionActive)
        {
            if (Input.GetKeyDown(KeyCode.Q)) { PlayerBuzzed(0); }
            if (Input.GetKeyDown(KeyCode.P)) { PlayerBuzzed(1); }
            if (Input.GetKeyDown(KeyCode.Z)) { PlayerBuzzed(2); }
            if (Input.GetKeyDown(KeyCode.M)) { PlayerBuzzed(3); }
        }

        // Answer input only active for the player who buzzed
        if (activePlayer != -1)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) SelectAnswer(0); // A
            if (Input.GetKeyDown(KeyCode.Alpha2)) SelectAnswer(1); // B
            if (Input.GetKeyDown(KeyCode.Alpha3)) SelectAnswer(2); // C
            if (Input.GetKeyDown(KeyCode.Alpha4)) SelectAnswer(3); // D
        }
    }

    void DisplayQuestion()
    {
        QuestionData q = questions[currentQuestion];

        // Main screen
        mainQuestionText.text = q.question;
        levelText.text = "Level: " + q.level;

        // Podium screens
        for (int i = 0; i < podiumQuestions.Length; i++)
        {
            podiumQuestions[i].text = q.question;
            answerA[i].text = "A. " + q.optionA;
            answerB[i].text = "B. " + q.optionB;
            answerC[i].text = "C. " + q.optionC;
            answerD[i].text = "D. " + q.optionD;
        }

        questionActive = true; // enable buzzer
        activePlayer = -1;     // reset active player

        EnableAllButtons(false); // disable all buttons until a player buzzes
    }

    void PlayerBuzzed(int playerIndex)
    {
        questionActive = false; // stop others from buzzing
        activePlayer = playerIndex;

        Debug.Log("Player " + (playerIndex + 1) + " buzzed! Waiting for answer...");

        // Enable buttons only for active player
        EnableAllButtons(false);
        buttonA[playerIndex].interactable = true;
        buttonB[playerIndex].interactable = true;
        buttonC[playerIndex].interactable = true;
        buttonD[playerIndex].interactable = true;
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
        QuestionData q = questions[currentQuestion];
        string answerText = "";

        switch (optionIndex)
        {
            case 0: answerText = q.optionA; break;
            case 1: answerText = q.optionB; break;
            case 2: answerText = q.optionC; break;
            case 3: answerText = q.optionD; break;
        }

        // Highlight the chosen answer on the player's podium
        switch (optionIndex)
        {
            case 0: answerA[activePlayer].text = "A. " + answerText + " <- Selected"; break;
            case 1: answerB[activePlayer].text = "B. " + answerText + " <- Selected"; break;
            case 2: answerC[activePlayer].text = "C. " + answerText + " <- Selected"; break;
            case 3: answerD[activePlayer].text = "D. " + answerText + " <- Selected"; break;
        }

        // Check if correct
        if (optionIndex == q.correctAnswer)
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

        // Show feedback without hiding options
        ShowAnswer(optionIndex);

        // Disable buttons after selection
        EnableAllButtons(false);

        // Reset for next question after a delay
        StartCoroutine(WaitAndNextQuestion(2f));
        activePlayer = -1;
    }

    //void ShowAnswer(int selectedOption)
    //{
    //    QuestionData q = questions[currentQuestion];

    //    // Just highlight the correct option on the main screen
    //    // Main screen stays as question + options
    //    string correctAnswerText = q.correctAnswer == 0 ? q.optionA :
    //                               q.correctAnswer == 1 ? q.optionB :
    //                               q.correctAnswer == 2 ? q.optionC :
    //                               q.optionD;

    //    // Optional: add small feedback line below question
    //    mainQuestionText.text = q.question + "\n(Correct Answer: " + correctAnswerText + ")";
    //}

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
            if (playerScoresText != null && i < playerScoresText.Length && playerScoresText[i] != null)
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
        for (int i = 0; i < playerScores.Length; i++)
        {
            Debug.Log("Player " + (i + 1) + " final score: " + playerScores[i]);
        }
    }

    void ShowAnswer(int selectedOption)
    {
        QuestionData q = questions[currentQuestion];

        // Get the correct answer text
        string correctAnswerText = q.correctAnswer == 0 ? q.optionA :
                                   q.correctAnswer == 1 ? q.optionB :
                                   q.correctAnswer == 2 ? q.optionC :
                                   q.optionD;

        // Main screen shows question + correct answer feedback
        mainQuestionText.text = q.question + "\n(Correct Answer: " + correctAnswerText + ")";

        // Optionally, you can mark the player's selected option with "<- Selected"
        // without hiding anything else
        switch (selectedOption)
        {
            case 0:
                answerA[activePlayer].text = "A. " + q.optionA + " <- Selected";
                break;
            case 1:
                answerB[activePlayer].text = "B. " + q.optionB + " <- Selected";
                break;
            case 2:
                answerC[activePlayer].text = "C. " + q.optionC + " <- Selected";
                break;
            case 3:
                answerD[activePlayer].text = "D. " + q.optionD + " <- Selected";
                break;
        }

        // Do NOT hide any buttons or texts here — leave everything visible
    }
}