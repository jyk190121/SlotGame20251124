using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlotSpinner : MonoBehaviour
{
    public float speed;
    public bool isSpinning;

    public List<Sprite> slotSprites;

    [HideInInspector]
    public SpriteRenderer spriteRenderer;

    int slotItemCount;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        slotItemCount = 11;
        speed = 50f;

        spriteRenderer = GetComponent<SpriteRenderer>();

    }

    public void StartSpin()
    {
        StartCoroutine(SpinCoroutine());
    }

    public void StopSpin()
    {
        StartCoroutine(StopWithBounce());
    }

    IEnumerator SpinCoroutine()
    {
        //RectTransform childPos = transform.GetChild(0).GetComponent<RectTransform>(); //첫번째 자식 가져오기

        while (isSpinning)
        {
            // 스프라이트 변경
            slotItemCount = (slotItemCount + 1) % slotSprites.Count;
            spriteRenderer.sprite = slotSprites[slotItemCount];

            yield return new WaitForSeconds(speed * Time.deltaTime);
        }

    }

    IEnumerator StopWithBounce()
    {

        // 마지막으로 멈출 때의 이미지로 변경
        spriteRenderer.sprite = slotSprites[slotItemCount];

        // 슬롯 멈출 때 덜컹 효과
        float bounceTime = 1f;
        float elapsed = 0f;

        // 덜컹 (위아래로 흔들리는 모션)
        while (elapsed < bounceTime)
        {
            elapsed += Time.deltaTime; 
            float bounce = Mathf.Sin(elapsed * Mathf.PI * 3) * 3f; // 3회 진동
            transform.localPosition = new Vector3(transform.localPosition.x, -254.88f + bounce, 0);
            yield return null;
        }

        // 위치 복구
        transform.localPosition = new Vector3(transform.localPosition.x, -254.88f, 0);

    }
}
