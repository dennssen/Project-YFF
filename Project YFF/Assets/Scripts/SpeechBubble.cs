using System.Collections;
using UnityEngine;
using TMPro;

public class SpeechBubble : MonoBehaviour
{
    private Animator _animator;
    private string localText;
    [SerializeField]
    private TextMeshPro tmp;

    private Coroutine lastCoroutine;
    private void Start()
    {
        _animator = GetComponent<Animator>();
        _animator.Play("Pop Up", -1, 0f);
        StartCoroutine(WaitForAnimationToShowText());
    }

    public void SetText(string text)
    {
        if (lastCoroutine != null)
        {
            StopCoroutine(lastCoroutine);
        }
        tmp.text = string.Empty;
        localText = string.Empty;
        lastCoroutine = StartCoroutine(SpellText(0.05f, text));
    }

    public void Delete()
    {
        _animator.Play("Pop Down", -1, 0f);
        tmp.gameObject.SetActive(false);
        StartCoroutine(WaitForAnimationToDelete());
    }

    private IEnumerator SpellText(float incrementTime, string text)
    {
        if (!tmp.gameObject.activeSelf)
        {
            yield return null;
        }

        int stringLength = text.Length;
        for (int i = 0; i < stringLength; i++)
        {
            localText += text[i];
            tmp.text = localText;
            yield return new WaitForSeconds(incrementTime);
        }
    }

    private IEnumerator WaitForAnimationToShowText()
    {
        // Wait until the current animation is no longer playing
        do
        {
            yield return null; // Wait until the next frame
        }
        while (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1 ||
               _animator.GetCurrentAnimatorStateInfo(0).loop);

        tmp.gameObject.SetActive(true);
    }

    private IEnumerator WaitForAnimationToDelete()
    {
        // Wait until the current animation is no longer playing
        do
        {
            yield return null; // Wait until the next frame
        }
        while (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1 ||
               _animator.GetCurrentAnimatorStateInfo(0).loop);

        // Destroy the GameObject
        Destroy(gameObject);
    }


}
