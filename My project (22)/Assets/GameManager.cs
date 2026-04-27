using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class GameManager : MonoBehaviour
{
    public GameObject cardPrefab;

    public Sprite[] frontImages;

    [Header("페어 개수 입력")]
    public int pairCount = 4;

    List<int> cardIDs = new List<int>();

    Card firstCard = null;  // 첫 번째 카드
    Card secondCard = null; // 두 번째 카드

    public bool isChecking = false; // 카드 비교 중인지

    void Start()
    {
        CreateCards();
    }

    void CreateCards()
    {
        cardIDs.Clear();

        // 페어 만들기
        for (int i = 0; i < pairCount; i++)
        {
            cardIDs.Add(i);
            cardIDs.Add(i);
        }

        Shuffle(cardIDs);

        int rows = 2;
        int columns = Mathf.CeilToInt((float)cardIDs.Count / rows);

        float spacingX = 2f;
        float spacingY = 3f;

        float startX = -(columns - 1) * spacingX / 2f;
        float startY = spacingY / 2f;

        for (int i = 0; i < cardIDs.Count; i++)
        {
            int x = i / rows;
            int y = i % rows;

            Vector3 pos = new Vector3(
                startX + x * spacingX,
                startY - y * spacingY,
                0
            );

            GameObject card =
                Instantiate(cardPrefab, pos, Quaternion.identity);

            Card cardScript =
                card.GetComponent<Card>();

            int id = cardIDs[i];

            cardScript.cardID = id;

            cardScript.front
                .GetComponent<SpriteRenderer>().sprite
                = frontImages[id];
        }
    }

    void Shuffle(List<int> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);

            int temp = list[i];
            list[i] = list[rand];
            list[rand] = temp;
        }
    }

    public void SelectCard(Card card)
    {
        // 비교 중이면 클릭 막기
        if (isChecking)
            return;

        if (firstCard == null)
        {
            firstCard = card;
            return;
        }

        if (secondCard == null)
        {
            secondCard = card;

            isChecking = true; // 이제 잠금 시작

            StartCoroutine(CheckMatch());
        }
    }

    IEnumerator CheckMatch()
    {
        yield return new WaitForSeconds(1.2f);

        if (firstCard.cardID == secondCard.cardID)
        {
            firstCard.isMatched = true;
            secondCard.isMatched = true;
        }
        else
        {
            firstCard.FlipBack();
            secondCard.FlipBack();
        }

        firstCard = null;
        secondCard = null;

        isChecking = false; //여기 중요 (잠금 해제)
    }
}