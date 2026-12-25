using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestionManager : MonoBehaviour
{
    public BranchSO[] questionBranches;
    public GameObject questionParent;
    public GameObject leaveButton;
    public GameObject buttonPrefab;
    public Transform canvas;
    public TMP_Text topText;
    public BranchSO onTimeBranch;
    public BranchSO lateBranch;
    public bool[] askableQuestions;
    GameObject[] questionButtons;
    int timeLeft;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        questionButtons = new GameObject[8];
        timeLeft = 8;

        for(int a = 0; 12 > a; a++)
        {
            questionBranches[a].SetLock(a);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetButtons(int startIndex, int endIndex, float x)
    {
        int activeButtons = 0;
        
        for (int a = startIndex; endIndex > a; a++)
        {
            if (askableQuestions[a])
            {
                GameObject button = Instantiate(buttonPrefab);
                questionButtons[a] = button;
                button.transform.SetParent(canvas);
                button.transform.GetChild(0).GetComponent<Text>().text = questionBranches[a].buttonText;
                RectTransform buttonRect = button.GetComponent<RectTransform>();
                buttonRect.anchorMin = new Vector2(x, (5f - activeButtons) / 8f);
                buttonRect.anchorMax = new Vector2(x, (5f - activeButtons) / 8f);
                activeButtons++;
                buttonRect.anchoredPosition = Vector2.zero;
            }
        }
    }

    public void SetUpQuestionParent()
    {
        if(0 > timeLeft)
        {
            topText.text = "If you leave now, you still might be able to catch the ferry. (you probably won't)";
        }
        else
        {
            if(0 == timeLeft)
            {
                topText.text = "If you ask one more question, you will miss the ferry.";
            }
            else
            {
                topText.text = "You have time for " + timeLeft + " more questions.";
            }
                
            SetButtons(0, 6, 1f / 3f);
            SetButtons(6, 12, 2f / 3f);
        }

        leaveButton.SetActive(0 <= timeLeft);
        questionParent.SetActive(true);
    }

    public void SetQuestion(BranchSO question)
    {
        askableQuestions[question.GetLock()] = false;
        timeLeft--;

        for(int a = 0; question.unlockQuestions.Length > a; a++)
        {
            askableQuestions[question.unlockQuestions[a]] = true;
        }
    }

    public void UndoQuestion(BranchSO question)
    {
        askableQuestions[question.GetLock()] = true;
        timeLeft++;

        for (int a = 0; question.unlockQuestions.Length > a; a++)
        {
            askableQuestions[question.unlockQuestions[a]] = false;
        }
    }
}
