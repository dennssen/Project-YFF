using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SimpleCameraFollow : MonoBehaviour
{
    public Vector3 offset;

    [Range(1f, 2f)]
    public float playerToMouseRatio = 1.1f;

    private void Start()
    {
        QualitySettings.vSyncCount = 1;
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.Delete))
        {
            SceneManager.LoadScene(SceneManager.GetSceneByName("TestScene").buildIndex);
        }
    }

    void LateUpdate()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3 middlePosition = mousePosition + UtilityClass.GetForward(mousePosition, transform.position) * ((mousePosition - (Vector2)transform.position).magnitude / playerToMouseRatio);

        Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, middlePosition + offset, 10 * Time.deltaTime);
    }
}
