using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ObjectiveManager : MonoBehaviour
{
    private GameObject objectiveObj;
    private ObjectiveTrigger objectiveTrigger;
    public Vector2 objectivePosition;
    public Transform cornerTopRight;
    public Transform cornerBottomLeft;

    // Start is called before the first frame update
    void Start()
    {
        objectiveObj = transform.GetChild(0).gameObject;
        objectiveTrigger = objectiveObj.GetComponent<ObjectiveTrigger>();
        MoveObjective();
    }

    // Update is called once per frame
    void Update()
    {
        if (objectiveTrigger.triggered)
        {
            objectiveTrigger.triggered = false;
            if (SessionData.LevelIndex == -1)
            {
                SceneManager.LoadScene(0, LoadSceneMode.Single); // Mothership
            }
            else
            {
                SceneManager.LoadScene(SessionData.LevelIndex, LoadSceneMode.Single);
            }
        }
    }

    private void MoveObjective()
    {
        objectivePosition = UtilityClass.RandomVector2(cornerBottomLeft.position, cornerTopRight.position);
        objectiveObj.transform.position = objectivePosition;

        BoxCollider2D objectiveCollider = objectiveObj.GetComponent<BoxCollider2D>();
    }
}
