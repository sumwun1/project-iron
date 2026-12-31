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
    public TMP_Text lateText;
    public BranchSO onTimeBranch;
    public BranchSO lateBranch;
    public bool[] askableQuestions;
    GameObject[] questionButtons;
    float timeUntilFerry;
    float offset;
    int timeLeft;
    int minute;
    bool waiting;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        questionButtons = new GameObject[12];
        timeUntilFerry = 30f * 60f;
        offset = Random.Range(-20f, 20f);
        timeLeft = 8;
        minute = 30;

        for(int a = 0; 12 > a; a++)
        {
            questionBranches[a].SetLock(a);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (waiting)
        {
            timeUntilFerry -= Time.deltaTime;
            lateText.text = "The ferry will arrive in roughly " + minute + " minutes.";
            //Debug.Log(((minute - 1f) * 60f + offset) + " " + timeUntilFerry);

            if((minute - 1f) * 60f + offset > timeUntilFerry && 1 < minute)
            {
                minute--;
                offset = Random.Range(-20f, 20f);
            }

            if(0 > timeUntilFerry)
            {
                waiting = false;
                lateText.text = "Left click to turn the page";
            }
        }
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
                button.transform.SetParent(questionParent.transform);
                button.transform.GetChild(0).GetComponent<TMP_Text>().text = questionBranches[a].buttonText;
                RectTransform buttonRect = button.GetComponent<RectTransform>();
                buttonRect.anchorMin = new Vector2(x, (5f - activeButtons) / 8f);
                buttonRect.anchorMax = new Vector2(x, (5f - activeButtons) / 8f);
                activeButtons++;
                buttonRect.anchoredPosition = Vector2.zero;
                button.GetComponent<BranchButton>().SetBranch(questionBranches[a]);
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

        leaveButton.SetActive(0 >= timeLeft);
        questionParent.SetActive(true);
    }

    public void DisableQuestionParent()
    {
        for(int a = 0; 12 > a; a++)
        {
            Destroy(questionButtons[a]);
        }

        questionParent.SetActive(false);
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
        //Debug.Log("called UndoQuestion, unlocking " + question.GetLock());
        askableQuestions[question.GetLock()] = true;
        timeLeft++;

        for (int a = 0; question.unlockQuestions.Length > a; a++)
        {
            //Debug.Log("locking " + question.unlockQuestions[a]);
            askableQuestions[question.unlockQuestions[a]] = false;
        }
    }

    public void Leave()
    {
        if(0 == timeLeft)
        {
            Manager.instance.SetBranch(onTimeBranch);
        }
        else if(0 > timeLeft)
        {
            Manager.instance.SetBranch(lateBranch);
        }
        else
        {
            Debug.Log("leave button was active when timeLeft was " + timeLeft);
        }
    }

    public void StartWaiting()
    {
        waiting = true;
        lateText.gameObject.SetActive(true);
    }

    public bool IsWaiting()
    {
        return waiting;
    }
}
