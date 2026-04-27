using UnityEngine;
using System.Collections;

public class Card : MonoBehaviour
{
    public GameObject front; // 앞면

    public int cardID; // 카드 번호

    public bool isMatched = false; // 이미 맞춘 카드인지

    bool isFlipped = false;
    bool isAnimating = false;

    Vector3 originalScale;

    void Start()
    {
        if (front != null)
            front.SetActive(false);

        originalScale = transform.localScale;
    }

    void OnMouseDown()
    {
        if (isMatched)
            return;

        GameManager gm =
            FindFirstObjectByType<GameManager>();

        // 카드 비교 중이면 클릭 막기
        if (gm.isChecking)
            return;

        if (!isAnimating)
        {
            StartCoroutine(FlipAnimation());

            gm.SelectCard(this);
        }
    }

    public IEnumerator FlipAnimation()
    {
        isAnimating = true;

        // 접기
        for (float i = 1; i >= 0; i -= 0.1f)
        {
            transform.localScale =
                new Vector3(originalScale.x * i,
                            originalScale.y,
                            originalScale.z);

            yield return new WaitForSeconds(0.02f);
        }

        // 앞뒤 전환
        isFlipped = !isFlipped;

        if (front != null)
            front.SetActive(isFlipped);

        // 펼치기
        for (float i = 0; i <= 1; i += 0.1f)
        {
            transform.localScale =
                new Vector3(originalScale.x * i,
                            originalScale.y,
                            originalScale.z);

            yield return new WaitForSeconds(0.02f);
        }

        isAnimating = false;
    }

    public void FlipBack()
    {
        if (!isMatched && !isAnimating)
        {
            StartCoroutine(FlipAnimation());
        }
    }
}