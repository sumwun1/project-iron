using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Unity.Multiplayer.Center.Common;

public class Manager : MonoBehaviour
{
	public static Manager instance;
	public GameObject textButtonPrefab;
	public GameObject imageButtonPrefab;
	public GameObject titleScreen;
    public GameObject bottomButtons;
    public GameObject nicePanel;
    public GameObject resultScreen;
    //public GameObject questionParent;
	public Transform canvas;
    public QuestionManager questionManager;
	public BranchSO startBranch;
	//public Image[] layers;
	public Image firstPanel;
    Stack<BranchSO> history;
	GameObject[] buttons;
    BranchSO branch;
	int[] points;
	int pageNumber;
	//int layerNumber;
	//int mode;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        history = new Stack<BranchSO>();
        buttons = new GameObject[0];
		points = new int[3];
		points[0] = 0;
        points[1] = 0;
        points[2] = 0;
        pageNumber = 0;
        //layerNumber = 0;
        instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
	
	/*public void Next()
	{
	    if(2 == mode)
		{
			NextPage();
		}
	}*/

	public void StartGame()
	{
		titleScreen.SetActive(false);
        bottomButtons.SetActive(true);
		SetBranch(startBranch);
    }

	public void DisplayPage()
	{
        firstPanel.sprite = branch.GetPage(pageNumber);
        //Debug.Log(branch.GetLength() + " " + pageNumber + " " + branch.type);

        if (branch.GetLength() <= pageNumber + 1 && (1 == branch.type))
        {
            //Debug.Log("ending branch");
            buttons = new GameObject[branch.GetBranchCount()];

            for (int a = 0; branch.GetBranchCount() > a; a++)
            {
                Transform button = null;
                //Debug.Log("button type: " + branch.buttonType);

                if (2 == branch.buttonType)
                {
                    //Debug.Log("instantiating image buttons");
                    button = Instantiate(imageButtonPrefab).transform;
                    button.GetChild(0).GetComponent<Image>().sprite = branch.GetBranch(a).buttonSprite;
                }
                else
                {
                    //Debug.Log("instantiating text buttons");
                    button = Instantiate(textButtonPrefab).transform;
                    button.GetChild(0).GetComponent<TMP_Text>().text = branch.GetBranch(a).buttonText;
                }

                button.SetParent(canvas);
                RectTransform buttonRect = button.GetComponent<RectTransform>();

                if (1 == branch.buttonType)
                {
                    buttonRect.anchorMin = new Vector2(2f / 3f, 0.5f - (a + 1f) / (branch.GetBranchCount() * 2f + 2f));
                    buttonRect.anchorMax = new Vector2(2f / 3f, 0.5f - (a + 1f) / (branch.GetBranchCount() * 2f + 2f));
                }
                else
                {
                    buttonRect.anchorMin = new Vector2(1f / 6f + (a * 2f + 1f) / (branch.GetBranchCount() * 3f), 0.25f);
                    buttonRect.anchorMax = new Vector2(1f / 6f + (a * 2f + 1f) / (branch.GetBranchCount() * 3f), 0.25f);
                }

                buttonRect.anchoredPosition = Vector2.zero;
                button.GetComponent<BranchButton>().SetBranch(branch.GetBranch(a));
                buttons[a] = button.gameObject;
            }
        }

        if (4 == branch.type)
        {
            questionManager.SetUpQuestionParent();
        }
        else
        {
            questionManager.DisableQuestionParent();
        }

        if(6 == branch.type)
        {
            int choiceCount = 0;

            foreach(BranchSO pastBranch in history)
            {
                if(0 < pastBranch.buttonText.Length)
                {
                    choiceCount++;
                }
            }

            string[] choices = new string[choiceCount];
            string choicesA = "";
            string choicesB = "";

            foreach (BranchSO pastBranch in history)
            {
                if (0 < pastBranch.buttonText.Length)
                {
                    choiceCount--;
                    choices[choiceCount] = pastBranch.buttonText;
                }
            }

            for(int a = 0; (int)Mathf.Ceil(choices.Length / 2f) > a; a++)
            {
                if(0 < a)
                {
                    choicesA = choicesA + '\n';
                }

                choicesA = choicesA + choices[a];
            }

            for (int a = (int)Mathf.Ceil(choices.Length / 2f); choices.Length > a; a++)
            {
                if ((int)Mathf.Ceil(choices.Length / 2f) < a)
                {
                    choicesB = choicesB + '\n';
                }

                choicesB = choicesB + choices[a];
            }

            resultScreen.transform.GetChild(2).GetComponent<TMP_Text>().text = "A: " + points[0] + " B: " + points[1] + " C: " + points[2];
            resultScreen.transform.GetChild(3).GetComponent<TMP_Text>().text = choicesA;
            resultScreen.transform.GetChild(4).GetComponent<TMP_Text>().text = choicesB;
            resultScreen.SetActive(true);
        }
    }

    public void SetBranch(BranchSO nextBranch)
    {
        for (int a = 0; buttons.Length > a; a++)
        {
            Destroy(buttons[a]);
        }

        if (null != branch)
        {
            history.Push(branch);
        }

        //Debug.Log("number of branches: " + history.Count);
        branch = nextBranch;
        pageNumber = 0;
        points[0] += branch.aPoints;
        points[1] += branch.bPoints;
        points[2] += branch.cPoints;

        if (branch.isQuestionBranch)
        {
            questionManager.SetQuestion(branch);
        }

        if(5 == branch.type)
        {
            questionManager.StartWaiting();
        }

        if (0 < branch.GetLength())
        {
            DisplayPage();
            //Debug.Log("SetBranch successful");
        }
        else
        {
            ChooseBranch();
        }
    }

    public void ChooseBranch()
    {
        if (0 == branch.type)
        {
            SetBranch(branch.GetBranch(0));
        }
        else if (1 == branch.type || 4 == branch.type || 6 == branch.type)
        {
            return;
        }
        else if (2 == branch.type)
        {
            int index = 0;

            for (int a = 1; 3 > a; a++)
            {
                if (points[a] < points[index])
                {
                    index = a;
                }
            }

            SetBranch(branch.GetBranch(index));
        }
        else if (3 == branch.type)
        {
            int index = 0;

            for (int a = 1; 3 > a; a++)
            {
                if (points[a] > points[index])
                {
                    index = a;
                }
            }

            SetBranch(branch.GetBranch(index));
        }
        else
        {
            Debug.Log(branch.type + " wasn't a valid branch type.");
            return;
        }
    }

    public void NextPage()
	{
		//Debug.Log("calling NextPage");
        //Debug.Log(branch.GetLength() + " " + pageNumber);
        if (titleScreen.activeSelf)
		{
			return;
		}

        if (questionManager.IsWaiting())
        {
            return;
        }
        else
        {
            questionManager.lateText.gameObject.SetActive(false);
        }
        /*for(int a = 0; layers.Length > a; a++)
		{
			layers[a].sprite = null;
		}*/
        //pageNumber++;
        //bool nextPage = true;

        if (branch.GetLength() <= pageNumber + 1)
        {
            //nextPage = false;
            //Debug.Log("reached end of branch and choosing next branch");
            ChooseBranch();

            while (0 >= branch.GetLength())
            {
                //Debug.Log("choosing branch again");
                ChooseBranch();
            }

            //Debug.Log("current branch length: " + branch.GetLength());
            return;
        }

        pageNumber++;
        DisplayPage();
    }

    public void Back()
    {
        if (questionManager.IsWaiting())
        {
            nicePanel.SetActive(true);
            return;
        }

        for (int a = 0; buttons.Length > a; a++)
        {
            Destroy(buttons[a]);
        }

        if (0 == pageNumber)
        {
            if (branch.isQuestionBranch)
            {
                questionManager.UndoQuestion(branch);
            }

            if (0 < history.Count)
            {
                points[0] -= branch.aPoints;
                points[1] -= branch.bPoints;
                points[2] -= branch.cPoints;
                branch = history.Pop();
                pageNumber = branch.GetLength() - 1;

                while(0 > pageNumber)
                {
                    points[0] -= branch.aPoints;
                    points[1] -= branch.bPoints;
                    points[2] -= branch.cPoints;
                    branch = history.Pop();
                    pageNumber = branch.GetLength() - 1;
                }
            }
        }
        else
        {
            pageNumber--;
        }

        resultScreen.SetActive(false);
        DisplayPage();
    }

    public void Skip()
    {
        if (questionManager.IsWaiting())
        {
            nicePanel.SetActive(true);
            return;
        }
        
        while((1 != branch.type && 4 != branch.type && 6 != branch.type && !questionManager.IsWaiting()) || branch.GetLength() > pageNumber + 1)
        {
            NextPage();
        }
    }

    public void CloseNicePanel()
    {
        nicePanel.SetActive(false);
    }
}
