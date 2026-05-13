using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    [Header("Battle Manager")]
    public BattleManager battleManager;

    [Header("Top Bar - Player")]
    public Text playerNameText;
    public Text playerEnergyText;
    public Text playerDeckText;

    [Header("Top Bar - Enemy")]
    public Text enemyNameText;
    public Text enemyEnergyText;
    public Text enemyDeckText;

    [Header("Hand Area")]
    public Transform handContent;
    public GameObject cardPrefab;

    [Header("Lane Zones")]
    public Transform[] lanePlayerZones;
    public Transform[] laneEnemyZones;

    [Header("Lane Power Texts")]
    public Text[] lanePlayerPowerTexts;
    public Text[] laneEnemyPowerTexts;

    [Header("Creature Prefab")]
    public GameObject creaturePrefab;

    [Header("Lane Buttons")]
    public Button[] laneButtons;

    [Header("Buttons")]
    public Button endTurnButton;
    public Button surrenderButton;

    [Header("Card Detail Panel")]
    public GameObject detailPanel;
    public Text detailNameText;
    public Text detailCostText;
    public Text detailStatsText;
    public Text detailDescText;

    private List<GameObject> handCardObjects = new List<GameObject>();
    private CardData selectedCard;
    private GameObject selectedCardObject;

    private Dictionary<int, List<GameObject>> creatureIconsPerLane = new Dictionary<int, List<GameObject>>();

    void Start()
    {
        for (int i = 0; i < 3; i++)
            creatureIconsPerLane[i] = new List<GameObject>();

        endTurnButton.onClick.AddListener(OnEndTurnClicked);
        surrenderButton.onClick.AddListener(OnSurrenderClicked);

        for (int i = 0; i < laneButtons.Length; i++)
        {
            int laneIndex = i;
            laneButtons[i].onClick.RemoveAllListeners();
            laneButtons[i].onClick.AddListener(() => OnLaneClicked(laneIndex));
        }

        // 初始隐藏详情面板
        if (detailPanel) detailPanel.SetActive(false);
    }

    public void RefreshAll(PlayerData player, PlayerData enemy)
    {
        // 顶部信息...（保持不变）
        if (playerNameText) playerNameText.text = player.playerName;
        if (playerEnergyText) playerEnergyText.text = $"能量：{player.currentEnergy}/{player.maxEnergy}";
        if (playerDeckText) playerDeckText.text = $"牌库：{player.deck.Count}";
        if (enemyNameText) enemyNameText.text = enemy.playerName;
        if (enemyEnergyText) enemyEnergyText.text = $"能量：{enemy.currentEnergy}/{enemy.maxEnergy}";
        if (enemyDeckText) enemyDeckText.text = $"牌库：{enemy.deck.Count}";

        RefreshHand(player.hand);

        for (int i = 0; i < 3; i++)
        {
            RefreshCreatureIcons(i, player.lanes[i], enemy.lanes[i]);

            int playerPower = 0;
            foreach (var c in player.lanes[i]) playerPower += c.currentPower;
            int enemyPower = 0;
            foreach (var c in enemy.lanes[i]) enemyPower += c.currentPower;

            if (lanePlayerPowerTexts != null && lanePlayerPowerTexts[i] != null)
                lanePlayerPowerTexts[i].text = $"我方力量：{playerPower}";
            if (laneEnemyPowerTexts != null && laneEnemyPowerTexts[i] != null)
                laneEnemyPowerTexts[i].text = $"敌方力量：{enemyPower}";
        }

        // 刷新UI时如果仍有选中卡牌，也更新详情面板（比如回合开始自动刷新时）
        if (selectedCard != null)
            ShowCardDetail(selectedCard);
    }

    void RefreshCreatureIcons(int laneIndex, List<CreatureOnBoard> playerCreatures, List<CreatureOnBoard> enemyCreatures)
    {
        if (creatureIconsPerLane.ContainsKey(laneIndex))
        {
            foreach (var icon in creatureIconsPerLane[laneIndex]) Destroy(icon);
            creatureIconsPerLane[laneIndex].Clear();
        }

        if (lanePlayerZones != null && lanePlayerZones[laneIndex] != null)
        {
            foreach (var creature in playerCreatures)
            {
                GameObject icon = Instantiate(creaturePrefab, lanePlayerZones[laneIndex]);
                SetupCreatureIcon(icon, creature, true);
                creatureIconsPerLane[laneIndex].Add(icon);
            }
        }

        if (laneEnemyZones != null && laneEnemyZones[laneIndex] != null)
        {
            foreach (var creature in enemyCreatures)
            {
                GameObject icon = Instantiate(creaturePrefab, laneEnemyZones[laneIndex]);
                SetupCreatureIcon(icon, creature, false);
                creatureIconsPerLane[laneIndex].Add(icon);
            }
        }
    }

    void SetupCreatureIcon(GameObject icon, CreatureOnBoard creature, bool isPlayer)
    {
        Text[] texts = icon.GetComponentsInChildren<Text>();
        if (texts.Length >= 2)
        {
            texts[0].text = creature.currentPower.ToString();
            texts[1].text = creature.currentHealth.ToString();
        }
        Image bg = icon.GetComponent<Image>();
        if (bg != null)
            bg.color = isPlayer ? new Color(0.2f, 0.6f, 1f, 0.8f) : new Color(1f, 0.3f, 0.3f, 0.8f);
    }

    void RefreshHand(List<CardData> hand)
    {
        foreach (var obj in handCardObjects) Destroy(obj);
        handCardObjects.Clear();

        foreach (var card in hand)
        {
            GameObject cardGO = Instantiate(cardPrefab, handContent);
            Text[] texts = cardGO.GetComponentsInChildren<Text>();
            if (texts.Length >= 3)
            {
                texts[0].text = card.cardName;
                texts[1].text = card.cost.ToString();
                texts[2].text = card.cardType == CardType.Creature ? $"{card.power}/{card.health}" : "法术";
            }

            Button btn = cardGO.GetComponent<Button>();
            if (btn != null)
            {
                CardData capturedCard = card;
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => OnCardClicked(capturedCard, cardGO));
            }

            handCardObjects.Add(cardGO);
        }

        ClearSelection();
    }

    void OnCardClicked(CardData card, GameObject cardObj)
    {
        if (battleManager == null || !battleManager.isPlayerTurn) return;
        if (card.cost > battleManager.player.currentEnergy) return;

        selectedCard = card;
        selectedCardObject = cardObj;

        // 高亮选中卡牌
        cardObj.transform.localScale = Vector3.one * 1.2f;
        Image img = cardObj.GetComponent<Image>();
        if (img != null) img.color = Color.yellow;

        // 显示详细信息面板
        ShowCardDetail(card);
    }

    void ShowCardDetail(CardData card)
    {
        if (detailPanel == null) return;

        detailPanel.SetActive(true);
        if (detailNameText) detailNameText.text = card.cardName;
        if (detailCostText) detailCostText.text = $"费用：{card.cost}";
        if (detailStatsText)
        {
            if (card.cardType == CardType.Creature)
                detailStatsText.text = $"攻击：{card.power}  生命：{card.health}";
            else
                detailStatsText.text = "法术";
        }
        if (detailDescText)
        {
            string desc = card.description;
            // 如果有词条，把它们也加到描述中
            if (card.keywords != null && card.keywords.Count > 0)
            {
                desc += "\n词条：" + string.Join("、", card.keywords);
            }
            detailDescText.text = desc;
        }
    }

    void OnLaneClicked(int laneIndex)
    {
        if (battleManager == null || selectedCard == null) return;

        // 打出卡牌后会自动清除选中，这里先记录卡牌
        battleManager.PlayCard(selectedCard, laneIndex);
        RefreshAll(battleManager.player, battleManager.enemy);
        // RefreshAll 里会调用 ClearSelection 隐藏详情面板
    }

    void ClearSelection()
    {
        if (selectedCardObject != null)
        {
            selectedCardObject.transform.localScale = Vector3.one;
            Image img = selectedCardObject.GetComponent<Image>();
            if (img != null) img.color = Color.white;
        }
        selectedCard = null;
        selectedCardObject = null;

        // 隐藏详情面板
        if (detailPanel) detailPanel.SetActive(false);
    }

    void OnEndTurnClicked()
    {
        ClearSelection();
        if (battleManager != null) battleManager.EndTurn();
    }

    void OnSurrenderClicked()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
    }
}