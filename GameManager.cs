
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public SlotSpinner[] slotSpinner; //기존 배열
    SlotSpinner[] spawnedSlots;       //옮긴 배열

    public Player player;
    public GameObject[] itemEffects;//아이템임팩모음
    public GameObject itemPrefab;   //임시적으로 1개만
    public GameObject[] itemArray;
    public Enemy enemy;
    public GameObject enemyObj;


    public Button stopBtn;          //슬롯중지 버튼

    public GameObject slotParent;   //슬롯 생성위치
    int slotCount;                  //총 생성 슬롯갯수

    string[] items;                 // 내가 뽑은 아이템 목록
    public bool playerTurn;
    public bool enemyTurn;
    bool playerSlotCheck;
    bool isEnemyturnning;

    bool cri1;              //치명타
    bool cri2;              //메가치명타

    public bool stuned1;    //대검스턴
    public bool stuned2;    //고급도끼스턴

    public TextMeshProUGUI turnTxt;
    public TextMeshProUGUI statusTxt;

    Dictionary<string, int> itemActions = new Dictionary<string, int>()
        {
        {"사과", 0},
        {"포도", 0},
        {"에너지", 0},
        {"독약", 0},
        {"마법봉", 0},
        {"해골도끼", 0},
        {"마법검", 0},
        {"일반검", 0},
        {"일반도끼", 0},
        {"대검", 0},
        {"고급도끼", 0},
        };

    public static GameManager instance;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        //slotCount = 5;
        //spawnedSlots = new SlotSpinner[slotCount];
        //items = new string[slotCount];
        //itemPrefab = GetComponent<GameObject>();
        //itemArray = new GameObject[slotCount];
        //isEnemyturnning = false;
        //cri1 = false;
        //cri2 = false;

        //player.HpShildSet();
        //enemy.HpShildSet();

        //SpinSlotCreate();

        //EnemyCreate();

        //SpinStart();

        //stopBtn.onClick.AddListener(SpinSlotbySlotStop);
    }
    void Update()
    {

        if (player != null && enemy != null && stopBtn != null)
        {
            StatusTurn();

            if (Input.GetKeyDown(KeyCode.Space) && playerSlotCheck ||
                Input.GetKeyDown(KeyCode.Return) && playerSlotCheck)
            {
                SpinSlotbySlotStop();
            }


            foreach (SlotSpinner s in spawnedSlots)
            {
                if (s.isSpinning) s.StartSpin();
            }

            //플레이어 턴
            if (spawnedSlots[spawnedSlots.Length - 1].isSpinning == false && playerSlotCheck)
            {
                //ComboCount 계산
                ComboCri(ComboCount(items));

                //플레이어 아이템 발동 후 종료
                StartCoroutine(ItemEffect(items));

                //print(criCount + "\t 2? 3? 1?");

                //무한대로 돌지 않게 (슬롯다돌렸는지 체크)
                playerSlotCheck = false;

                //스탑버튼 숨기기
                stopBtn.gameObject.SetActive(false);
            }

            //적 턴
            //공격 1회 or 특수공격 1회 or 방어 or 체력회복 
            if (enemyTurn && !isEnemyturnning)
            {
                if (enemy.hp <= 0)
                {
                    //적사망(승리)
                    StartCoroutine(EnemyDeath());
                }
                else
                {
                    StartEnemyTurn();
                }
            }

            //if(Input.GetKeyDown(KeyCode.Alpha1))
            //{
            //    enemy.hp = 1;
            //    enemy.shild = 1;
            //}

            //if (Input.GetKeyDown(KeyCode.Alpha2))
            //{
            //    player.hp = 1;
            //    player.shild = 1;
            //}
        }

    }

    //콤보 확인
    string ComboCount(string[] itmes)
    {
        string lastItem = null;

        foreach (string item in itmes)
        {
            if (itemActions.TryGetValue(item, out int equalsCount))
            {
                if (item == lastItem && lastItem != null)
                {
                    itemActions[item]++;
                }
                else
                {
                    itemActions[item] = 1;
                }
            }

            //print($"지난 아이템 {lastItem} 현재 아이템 {item}");
            lastItem = item;
        }

        //치명타, 메가치명타 여부 확인
        for (int i = 0; i < items.Length; i++)
        {
            if (itemActions.TryGetValue(items[i], out int equalsCount))
            {
                //print($"{equalsCount}");
                if (equalsCount >= 3 && equalsCount != 5)
                {
                    print($"{items[i]} 치명타 ");
                    //Status($"{itmes[i]} 치명타!");
                    cri1 = true;
                    return items[i];
                }

                if (equalsCount == 5)
                {
                    print($"{items[i]} 메가치명타");
                    //Status($"{items[i]} 메가치명타!!");
                    cri2 = true;
                    return items[i];
                }
            }
        }

        //콤보갯수 초기화
        for (int i = 0; i < items.Length; i++)
        {
            itemActions[items[i]] = 1;
            //print($"{items[i]} 콤보초기화 {itemActions[items[i]]}");
        }

        return null;
    }

    void ComboCri(string item)
    {
        if (cri1 == true)
        {
            itemActions[item] = 2;
        }

        else if (cri2 == true)
        {
            itemActions[item] = 3;
        }

    }



    //플레이어 슬롯 프리팹 생성
    void SpinSlotCreate()
    {
        for (int i = 0; i < slotCount; i++)
        {
            SlotSpinner slot = Instantiate(slotSpinner[i], slotParent.transform);

            if (slot.spriteRenderer == null)
            {
                slot.spriteRenderer = slot.GetComponent<SpriteRenderer>();
                if (slot.spriteRenderer == null)
                {
                    Debug.LogError("스프라이트가 없음!");
                }
            }

            spawnedSlots[i] = slot;
            slot.transform.localPosition = new Vector3(-432f + i * 216f, -254.88f, 0);

            //spawnedSlots[i] = Instantiate(slotSpinner[i], slotParent.transform);
            //spawnedSlots[i].transform.localPosition = new Vector3(-432f + i * 216f, -254.88f, 0);

            //Debug.Log("프리팹 생성");
        }
    }

    //void SpinSlotDestroy()
    //{
    //    for (int i = 0; i < slotCount; i++)
    //    {
    //        if (spawnedSlots[i] != null)
    //        {
    //            Destroy(spawnedSlots[i].gameObject);
    //        }
    //    }
    //}

    void SpinStart()
    {
        //SpinSlotDestroy();
        //SpinSlotCreate();

        //내 턴이 시작되면 슬롯이 돌아가니
        playerTurn = true;
        enemyTurn = !playerTurn;

        playerSlotCheck = true;

        //돌리기 시작
        foreach (SlotSpinner s in spawnedSlots)
        {
            if (s != null) s.isSpinning = true;
        }

    }

    void SpinSlotbySlotStop()
    {
        //null체크
        if (spawnedSlots == null || spawnedSlots.Length == 0) return;


        for (int i = 0; i < spawnedSlots.Length; i++)
        {
            if (spawnedSlots[i] == null || spawnedSlots[i].spriteRenderer == null || spawnedSlots[i].spriteRenderer.sprite == null) continue;

            if (playerTurn)
            {
                string currentItemName = spawnedSlots[i].spriteRenderer.sprite.name;
                //print($"현재 아이템 : {currentItemName}");
                // 현재 슬롯이 돌고 있다면 멈추고
                if (spawnedSlots[i].isSpinning)
                {
                    spawnedSlots[i].isSpinning = false;
                    spawnedSlots[i].StopSpin();
                    items[i] = currentItemName;
                    break; // 한 번에 하나씩만 멈추도록
                }
                // 마지막 슬롯까지 다 멈췄다면
                else if (i == spawnedSlots.Length - 1)
                {
                    Debug.Log("슬롯 다돌림");
                    items[i] = currentItemName;
                    spawnedSlots[i].StopSpin();
                }
            }

        }

        //foreach (SlotSpinner s in spawnedSlots)
        //{
        //    if (!s.isSpinning)
        //    {
        //        s.StopSpin();
        //    }
        //}

    }

    //void playerItemCheck(string[] items)
    //{
    //    if (items != null)
    //    {
    //        foreach (string item in items)
    //        {
    //            if (itemActions.TryGetValue(item, out string message))
    //            {
    //                print(item);
    //            }
    //        }

    //    }
    //}

    //애니매이션 동작 or 파티클 넣자
    IEnumerator ItemEffect(string[] items)
    {

        //playerItemCheck(items);
        int num = 0;
        string action = "";
        int energy = 0;

        //직전 아이템이 동일한 아이템인지

        if (items != null)
        {
            foreach (string item in items)
            {
                if (itemActions.TryGetValue(item, out int equalsCount))
                {
                    //아이템 효과 발동 위치
                    Vector3 itemPos = Vector3.zero;

                    //적 데미지 받는 애니메이션
                    if (item.Equals("사과"))
                    {
                        //print("사과 : 체력 10 회복");
                        itemPrefab = itemEffects[0];
                        itemPos = player.hpBar.transform.position;
                        switch (itemActions[item])
                        {
                            //일반
                            case 1:
                                action = "체력 10 회복";
                                Apple(10, 0);

                                break;

                            //치명타
                            case 2:
                                action = $"치명타!\nMAX 체력 10증가 + 10회복";
                                Apple(10, 10);
                                cri1 = false;
                                break;
                            //메가치명타
                            case 3:
                                action = $"메가치명타!\nMAX 체력 30증가 + 30회복";
                                Apple(30, 30);
                                cri2 = false;
                                break;
                        }

                    }
                    if (item.Equals("포도"))
                    {
                        itemPrefab = itemEffects[1];
                        itemPos = player.shildBar.transform.position;
                        //print("방어도 30 회복?");
                        switch (itemActions[item])
                        {
                            //일반
                            case 1:
                                action = "방어도 30 회복";
                                Grape(30, 0);
                                break;
                            case 2:
                                action = $"{item} 치명타!\n최대방어도 30 + 방어도 30 회복";

                                Grape(30, 30);
                                cri1 = false;
                                break;
                            case 3:
                                action = $"{item} 메가치명타!\n최대방어도 100 + 방어도 50 회복";
                                Grape(50, 100);
                                cri2 = false;
                                break;

                        }

                    }
                    if (item.Equals("에너지"))
                    {
                        //print("마법공격 10상승");

                        //print($"에너지 뽑은 갯수 {energy + 1}");

                        //itemActions[item] = energy + 1;

                        for (int i = 0; i < items.Length; i++)
                        {
                            if (item == items[i])
                            {
                                int slotIndex = energy % spawnedSlots.Length;

                                // 아이템의 위치는 아이템 index(i로) 결정
                                itemPos = spawnedSlots[slotIndex].transform.position;

                                // energy 증가 (뽑힌 총 횟수)

                                itemPrefab = itemEffects[2]; // 효과
                                break;
                            }
                        }

                        switch (itemActions[item])
                        {
                            //일반
                            case 1:
                                action = "물공 10 증가";
                                //물공상승력, 마공상승력
                                Energy(10, 0);
                                break;

                            case 2:
                                action = $"{item} 치명타!\n물공/마공 10 증가";
                                //물공상승력, 마공상승력
                                Energy(10, 10);
                                cri1 = false;
                                break;

                            case 3:
                                action = $"{item} 메가치명타!\n물공/마공 30 증가";
                                Energy(30, 30);
                                cri2 = false;
                                break;
                        }
                    }

                    //밥먹고 여기서부터~

                    if (item.Equals("독약"))
                    {
                        itemPrefab = itemEffects[3];
                        itemPos = Vector3.up * 2;
                        //print("독 데미지 12");
                        switch (itemActions[item])
                        {
                            //일반
                            case 1:
                                action = "독 중독 12";
                                //적 독데미지 누적 (적 턴이 종료될 때 데미지를 받는다)
                                player.poison += 12;
                                player.UpdatePosion();
                                break;
                            case 2:
                                action = $"{item} 치명타!\n독 중독 36";
                                player.poison += 36;
                                player.UpdatePosion();
                                cri1 = false;
                                break;
                            case 3:
                                action = $"{item} 메가치명타!\n독 중독 100";
                                player.poison += 100;
                                player.UpdatePosion();
                                cri2 = false;
                                break;
                        }
                    }

                    if (item.Equals("마법봉"))
                    {
                        //print("기존 마공 30");
                        int att = 30;

                        switch (itemActions[item])
                        {
                            case 1:
                                att = 30;
                                action = $"마공 {player.att2 + att}";
                                break;
                            case 2:
                                att *= 3;
                                action = $"치명타!\n마공 {player.att2 + att}";
                                cri1 = false;
                                break;
                            case 3:
                                att *= 10;
                                action = $"메가치명타!\n마공 {player.att2 + att}";
                                cri2 = false;
                                break;
                        }

                        itemPrefab = itemEffects[4];
                        itemPos = Vector3.up * 2;

                        enemy.hp -= (player.att2 + att);

                        enemy.UpdateHpShildSet();
                       
                    }

                    if (item.Equals("해골도끼"))
                    {
                        //print("물공 20 마공 20");
                        int att1 = Random.Range(5, 35);
                        int att2 = Random.Range(5, 35);

                        switch (itemActions[item])
                        {
                            case 1:
                                att1 = 20;
                                att2 = 20;
                                action = $"물공 {player.att1 + att1} , 마공 {player.att2 + att2}";
                                break;
                            case 2:
                                att1 *= 3;
                                att2 *= 3;
                                action = $"치명타!\n물공 {player.att1 + att1} , 마공 {player.att2 + att2}";
                                cri1 = false;
                                break;
                            case 3:
                                att1 *= 10;
                                att2 *= 10;
                                action = $"메가치명타!\n물공 {player.att1 + att1} , 마공 {player.att2 + att2}";
                                cri2 = false;
                                break;
                        }

                        itemPrefab = itemEffects[5];
                        itemPos = Vector3.up * 2;

                        //물리데미지 계산
                        AttDamage(att1);

                        //마법데미지 계산
                        enemy.hp -= (player.att2 + att2);
                        enemy.UpdateHpShildSet();

                   

                    }
                    if (item.Equals("마법검"))
                    {
                        //print("마공 10");
                        int att = 10;

                        switch (itemActions[item])
                        {
                            case 1:
                                att = 10;
                                action = $"마공 {player.att2 + att}";
                                break;
                            case 2:
                                att *= 3;
                                action = $"치명타!\n마공 {player.att2 + att}";
                                cri1 = false;
                                break;
                            case 3:
                                att *= 10;
                                action = $"메가치명타\n마공 {player.att2 + att}";
                                cri2 = false;
                                break;
                        }

                        itemPrefab = itemEffects[6];
                        itemPos = Vector3.up * 2;

                        enemy.hp -= (player.att2 + att);
                        enemy.UpdateHpShildSet();
                       
                    }
                    if (item.Equals("일반검"))
                    {
                        //print("물공 10");
                        int att = 10;
                        switch (itemActions[item])
                        {
                            case 1:
                                att = 10;
                                action = $"물공 {player.att1 + att}";
                                break;
                            case 2:
                                att *= 3;
                                action = $"치명타!\n물공 {player.att1 + att}";
                                cri1 = false;
                                break;
                            case 3:
                                att *= 10;
                                action = $"메가치명타!\n물공 {player.att1 + att}";
                                cri2 = false;
                                break;
                        }

                        itemPrefab = itemEffects[7];
                        itemPos = Vector3.up * 2;

                        AttDamage(att);

                        enemy.UpdateHpShildSet();



                    }
                    if (item.Equals("일반도끼"))
                    {
                        //print("물공20 공격");
                        int att = Random.Range(5, 15);

                        switch (itemActions[item])
                        {
                            case 1:
                                att = 20;
                                action = $"물공 {player.att1 + att}";
                                break;
                            case 2:
                                att *= 3;
                                action = $"치명타!\n물공 {player.att1 + att}";
                                cri1 = false;
                                break;
                            case 3:
                                att *= 10;
                                action = $"메가치명타!\n물공 {player.att1 + att}";
                                cri2 = false;
                                break;
                        }

                        itemPrefab = itemEffects[8];
                        itemPos = Vector3.up * 2;

                        AttDamage(att);

                        enemy.UpdateHpShildSet();

                    }
                    if (item.Equals("대검"))
                    {
                        //print("물공30 공격");
                        int att = 30;
                        int r = Random.Range(40, 100);

                        switch (itemActions[item])
                        {
                            case 1:
                                att = 30;
                                action = $"물공 {player.att1 + att}";
                                break;
                            case 2:
                                att *= 3;
                                action = $"치명타!\n물공 {player.att1 + att}";
                                cri1 = false;
                                r = 99;
                                break;
                            case 3:
                                att *= 10;
                                action = $"메가치명타!\n물공 {player.att1 + att}";
                                cri2 = false;
                                r = 99;
                                break;
                        }

                        print($"기절체크 + {r > 90}");

                        if (!stuned1)
                        {
                            if (r > 90)
                            {
                                stuned1 = true;
                            }
                            else
                            {
                                stuned1 = false;
                            }
                        }


                        itemPrefab = itemEffects[9];
                        itemPos = Vector3.up * 2;

                        AttDamage(att);

                        enemy.UpdateHpShildSet();

                    }
                    if (item.Equals("고급도끼"))
                    {
                        //print("물공40 공격");
                        int att = Random.Range(20, 60);
                        int r = Random.Range(80, 100);

                        switch (itemActions[item])
                        {
                            case 1:
                                att = 40;
                                action = $"물공 {player.att1 + att}";
                                break;
                            case 2:
                                att *= 3;
                                action = $"치명타!\n물공 {player.att1 + att}";
                                cri1 = false;
                                r = Random.Range(85, 100);
                                break;
                            case 3:
                                att *= 10;
                                action = $"메가치명타!\n물공 {player.att1 + att}";
                                cri2 = false;
                                r = 99;
                                break;
                        }

                        print($"기절체크 + {r > 90}");

                        if (!stuned2)
                        {
                            if (r > 90)
                            {
                                stuned2 = true;
                            }
                            else
                            {
                                stuned2 = false;
                            }
                        }
                        itemPrefab = itemEffects[10];
                        itemPos = Vector3.up * 2;

                        AttDamage(att);

                        enemy.UpdateHpShildSet();

                    }

                    itemActions[item] = 1;

                    energy++;

                    itemArray[num] = Instantiate(itemPrefab);
                    itemArray[num].transform.position = itemPos;
                    //itemArray[num].GetComponent<SpriteRenderer>().sortingOrder = 11;

                    //적 앞에 소환
                    var effectRender = itemArray[num].GetComponent<ParticleSystemRenderer>();
                    if (effectRender != null)
                    {
                        effectRender.sortingOrder = 11;
                    }

                    if (num < itemArray.Length)
                    {
                        num++;
                        Status($"{item}\n{action}");

                    }

                    yield return new WaitForSeconds(1.5f);

                    //마지막 넘버가 넘어올 때
                    if (num == itemArray.Length)
                    {
                       
                        //턴 넘기기
                        playerTurn = false;
                        isEnemyturnning = false;
                    }

                    //생성된 임팩파괴
                    for (int i = 0; i < itemArray.Length; i++)
                    {
                        if (itemArray[i] != null)
                        {
                            Destroy(itemArray[i]);
                        }
                    }
                }
            }

        }
    }


    //턴 바뀔 때 텍스트 변경
    void StatusTurn()
    {
        enemyTurn = !playerTurn;

        if (playerTurn) turnTxt.text = "Player Turn";
        else turnTxt.text = "Enemy Turn";
    }

    //공격이나 회복 텍스트 업데이트
    void Status(string action)
    {
        if (playerTurn)
        {
            string enemyStatus = $"<color=white>적 체력 : {enemy.hp} \n적 방어도 : {enemy.shild}";
            statusTxt.color = Color.green;
            statusTxt.text = $"{action}\n\n{enemyStatus}";
        }

        else
        {
            statusTxt.color = Color.red;
            statusTxt.text = $"{action}";
        }
    }

    //적프리팹 생성
    void EnemyCreate()
    {
        GameObject newObj = Instantiate(enemyObj, enemy.transform);
        newObj.transform.position = Vector3.zero;
        newObj.transform.localScale = new Vector3(-1, 1, 1);
        print("적 유니 생성");
    }


    void StartEnemyTurn()
    {
        StartCoroutine(EnemyTurn());
    }

    IEnumerator EnemyTurn()
    {
        isEnemyturnning = true;
        enemyTurn = false;
        statusTxt.text = "";

        yield return new WaitForSeconds(1.5f);

        if (stuned1 || stuned2)
        {
            Status("기절!");
            enemy.Stuned();
            yield return new WaitForSeconds(1.5f);

            stuned1 = false;
            stuned2 = false;
        }
        else
        {
            int r = Random.Range(0, 10); //0~9
            print("적 행동 확인 " + r);
            //공격확률(0~6)
            if (r < 7)
            {
                if (r == 0)
                {
                    //특수공격
                    EnemySpecialAttack();
                }
                else
                {
                    //일반공격
                    EnermyAttack();
                }
            }
            //방어도 회복(6~7)
            else if (r > 5 && r < 8)
            {
                EnemyShildRecover();
            }
            //체력 회복(8~9)
            else
            {
                EnemyHealing();

                //독 회복
                if (player.poison > 4)
                {
                    player.poison -= 4f;
                    if (player.poison <= 0)
                    {
                        player.poison = 0;
                    }
                }
            }
        }

        yield return new WaitForSeconds(1.5f);

        //플레이어의 독뎀이 누적된 경우
        if (player.poison > 0)
        {
            enemy.hp -= player.poison;
            Status($"<color=yellow>{player.poison} 독데미지 줌");
            player.poison -= 2f;
            enemy.AnimDamage();

            enemy.UpdateHpShildSet();
            player.UpdatePosion();


            if (enemy.hp <= 0)
            {
                //적사망(승리)
                StartCoroutine(EnemyDeath());
                yield break;
            }
        }

        yield return new WaitForSeconds(1.5f);

        playerTurn = true;
        playerSlotCheck = true;
        stopBtn.gameObject.SetActive(true);
        Status(" ");

        //돌리기 시작
        foreach (SlotSpinner s in spawnedSlots)
        {
            if (s != null) s.isSpinning = true;
        }

    }

    void EnermyAttack()
    {
        //적 공격 Enermy.cs에서 작성하자 -애니메이션, 임팩트 (파티클?) 등
        enemy.Attack();
        StartCoroutine(AttackEffect());
        string action = $"물공 {enemy.att1}";
        Status(action);

        if (player.shild >= enemy.att1)
        {
            player.shild -= enemy.att1;
        }
        else if (player.shild < enemy.att1)
        {
            player.hp -= (enemy.att1 - player.shild);
            player.shild = 0;
        }
        else
        {
            player.hp -= enemy.att1;
        }

        player.UpdateHpShildSet();

        if (player.hp <= 0)
        {
            //플레이어 사망 (패배)
            StartCoroutine(playerDeath());
        }
    }
    private void EnemySpecialAttack()
    {
        enemy.SpecialAttack();
        StartCoroutine(SpecialEffect());

        string action = $"마공 {enemy.att2}";
        Status(action);

        player.hp -= enemy.att2;
        player.UpdateHpShildSet();
        if (player.hp <= 0)
        {
            //플레이어 사망 (패배)
            StartCoroutine(playerDeath());
        }
    }
    private void EnemyShildRecover()
    {
        enemy.ShildRecover();
        StartCoroutine(ShildEffect());

        string action = "방어도 200회복";
        Status(action);
        enemy.shild += 200f;
        if (enemy.shild >= enemy.maxSh)
        {
            enemy.shild = enemy.maxSh;
        }

        enemy.UpdateHpShildSet();
    }
    private void EnemyHealing()
    {
        enemy.Healing();
        StartCoroutine(HealEffect());

        string action = "체력 300회복";
        Status(action);
        enemy.hp += 300f;
        if (enemy.hp >= enemy.maxHp)
        {
            enemy.hp = enemy.maxHp;
        }

        enemy.UpdateHpShildSet();
    }

    IEnumerator AttackEffect()
    {
        GameObject enemyEffect = Instantiate(itemEffects[11]);
        enemyEffect.transform.position = player.hpBar.transform.position;

        yield return new WaitForSeconds(1.5f);

        Destroy(enemyEffect);
    }

    IEnumerator SpecialEffect()
    {
        GameObject enemyEffect = Instantiate(itemEffects[12]);
        enemyEffect.transform.position = player.hpBar.transform.position;

        yield return new WaitForSeconds(1.5f);

        Destroy(enemyEffect);
    }

    IEnumerator ShildEffect()
    {
        GameObject enemyEffect = Instantiate(itemEffects[13]);
        enemyEffect.transform.position = enemy.transform.position;

        yield return new WaitForSeconds(1.5f);

        Destroy(enemyEffect);
    }

    IEnumerator HealEffect()
    {
        GameObject enemyEffect = Instantiate(itemEffects[14]);
        enemyEffect.transform.position = enemy.transform.position;

        yield return new WaitForSeconds(1.5f);

        Destroy(enemyEffect);
    }

    IEnumerator EnemyDeath()
    {
        //Animator anim = enemy.GetComponent<Animator>();
        //anim.Play("Death");
        if (enemy.death) yield break;
        enemy.death = true;

        //적 죽는 애니메이션
        enemy.Death();

        yield return new WaitForSeconds(3f);

        playerTurn = false;
        enemyTurn = false;
        GameObject enemyEffect = Instantiate(itemEffects[15]);
        enemyEffect.transform.position = enemy.transform.position;
        Destroy(enemy.gameObject);

        //승리 모션 추가?
        yield return new WaitForSeconds(1.5f);
        Destroy(enemyEffect);

        yield return new WaitForSeconds(3f);
        AudioManager.audioManager.StopBGM();

        //Destroy(gameObject);
        SceneManager.LoadScene("StartScene", LoadSceneMode.Single);
    }

    IEnumerator playerDeath()
    {
        //player.Death();
        playerTurn = false;
        enemyTurn = false;

        yield return new WaitForSeconds(3f);

        //SceneManager.LoadScene("GameOverScene", LoadSceneMode.Additive);
        //Destroy(gameObject);

        //AudioManager.audioManager.StopBGM();
        //AudioManager.audioManager.PlayBGM("Intro");
        SceneManager.LoadScene("GameOverScene");
        //SceneManager.LoadScene("StartScene");
    }

    void Apple(int playerHp, int playerMaxHp)
    {
        player.maxHp += playerMaxHp;
        player.hp += playerHp;
        if (player.hp >= player.maxHp) player.hp = player.maxHp;
        player.UpdateHpShildSet();
    }

    void Grape(int playerSh, int playerMaxSh)
    {
        player.maxSh += playerMaxSh;
        player.shild += playerSh;
        if (player.shild >= player.maxSh) player.shild = player.maxSh;
        player.UpdateHpShildSet();
    }

    void Energy(int att1, int att2)
    {
        player.att1 += att1;
        player.att2 += att2;
    }

    void AttDamage(int att1)
    {
        if (enemy.shild > 0 && enemy.shild >= (player.att1 + att1))
        {
            enemy.shild -= (player.att1 + att1);
        }
        else if (enemy.shild > 0 && enemy.shild < (player.att1 + att1))
        {
            enemy.hp = (player.att1 + att1) - enemy.shild;
            enemy.shild = 0;
        }
        else
        {
            enemy.hp -= (player.att1 + att1);
        }
    }


    //public void ResetGame()
    //{
    //    //if(player == null)
    //    //{
    //    //    player = FindFirstObjectByType<Player>();
    //    //    DontDestroyOnLoad(player.gameObject);
    //    //}

    //    //if(enemy == null)
    //    //{
    //    //    enemy = FindFirstObjectByType<Enemy>();
    //    //    DontDestroyOnLoad(enemy.gameObject);
    //    //}
    //    //if(stopBtn == null)
    //    //{
    //    //    stopBtn = FindFirstObjectByType<Button>();
    //    //    DontDestroyOnLoad(stopBtn.gameObject);
    //    //}

    //    playerTurn = true;
    //    slotCount = 5;
    //    spawnedSlots = new SlotSpinner[slotCount];
    //    items = new string[slotCount];
    //    itemPrefab = GetComponent<GameObject>();
    //    itemArray = new GameObject[slotCount];
    //    isEnemyturnning = false;
    //    cri1 = false;
    //    cri2 = false;

    //    player.HpShildSet();
    //    enemy.HpShildSet();

    //    SpinSlotCreate();

    //    EnemyCreate();

    //    SpinStart();

    //    stopBtn.onClick.AddListener(SpinSlotbySlotStop);
    //}

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 현재 씬에서 UI와 슬롯 parent를 찾아서 다시 연결하는 함수
        InitializeSceneObjects();

    }

    void InitializeSceneObjects()
    {
        //if (AudioManager.audioManager.IsPlaying("Intro"))
        //{
        //    AudioManager.audioManager.StopBGM();
        //}
        //AudioManager.audioManager.SetBGMOnlyVol(AudioManager.audioManager.bgmSource.volume);

        float value = AudioManager.audioManager.bgmVolume;

        print("음량" + value);
        AudioManager.audioManager.PlayBGM("Battle", value);

        // UI 다시 찾기
        stopBtn = GameObject.FindWithTag("StopBtn")?.GetComponent<Button>();
        statusTxt = GameObject.FindWithTag("StatusTxt")?.GetComponent<TextMeshProUGUI>();
        turnTxt = GameObject.FindWithTag("TurnTxt")?.GetComponent<TextMeshProUGUI>();
        slotParent = GameObject.FindWithTag("Slot");

        // Player / Enemy 다시 찾기
        player = FindFirstObjectByType<Player>();
        enemy = FindFirstObjectByType<Enemy>();

        if (player == null || enemy == null || stopBtn == null)
        {
            //Debug.LogWarning("필수 오브젝트 없음!!");
            return;
        }

        //초기 배열 및 카운트 재설정
        slotCount = 5;
        items = new string[slotCount];
        itemPrefab = GetComponent<GameObject>();
        itemArray = new GameObject[slotCount];
        isEnemyturnning = false;
        cri1 = false;
        cri2 = false;
        stuned1 = false;
        stuned2 = false;

        // hp bar 등 UI가 연결돼야 EnemyTurn에서 오류 안 남음
        player.HpShildSet();
        enemy.HpShildSet();

        // 슬롯 다시 생성
        if (slotParent != null)
        {
            slotCount = 5;
            spawnedSlots = new SlotSpinner[slotCount];
            SpinSlotCreate();
        }

        EnemyCreate();

        SpinStart();

        if (stopBtn != null)
        {
            stopBtn.onClick.RemoveAllListeners();
            stopBtn.onClick.AddListener(SpinSlotbySlotStop);
        }

        // 플레이어 턴부터 시작
        playerTurn = true;
        playerSlotCheck = true;

        Debug.Log("씬 오브젝트 재초기화 완료");
    }
}
