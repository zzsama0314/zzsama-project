using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    public PlayerData player;
    public PlayerData enemy;
    public int roundNumber = 1;
    public bool isPlayerTurn = true;
    public UIManager uiManager;

    private List<CardData> testDeckPlayer;
    private List<CardData> testDeckEnemy;
    private bool isGameOver = false; // 防止重复触发

    void Awake()
    {
        testDeckPlayer = TestCardFactory.CreateTestDeck();
        testDeckEnemy = TestCardFactory.CreateTestDeck();
    }

    void Start()
    {
        InitializeGame();
        StartPlayerTurn();
    }

    void InitializeGame()
    {
        player = new PlayerData();
        player.playerName = "You";
        player.deck = new List<CardData>(testDeckPlayer);
        ShuffleDeck(player.deck);

        enemy = new PlayerData();
        enemy.playerName = "Opponent";
        enemy.deck = new List<CardData>(testDeckEnemy);
        ShuffleDeck(enemy.deck);

        for (int i = 0; i < 3; i++)
        {
            DrawCard(player);
            DrawCard(enemy);
        }
    }

    void ShuffleDeck(List<CardData> deck)
    {
        for (int i = deck.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (deck[i], deck[j]) = (deck[j], deck[i]);
        }
    }

    public void DrawCard(PlayerData owner)
    {
        if (owner.deck.Count > 0)
        {
            CardData drawn = owner.deck[0];
            owner.deck.RemoveAt(0);
            owner.hand.Add(drawn);
        }
    }

    void StartPlayerTurn()
    {
        if (isGameOver) return;
        player.maxEnergy = Mathf.Min(roundNumber, 10);
        player.currentEnergy = player.maxEnergy;
        DrawCard(player);
        uiManager?.RefreshAll(player, enemy);
    }

    void StartEnemyTurn()
    {
        if (isGameOver) return;
        enemy.maxEnergy = Mathf.Min(roundNumber, 10);
        enemy.currentEnergy = enemy.maxEnergy;
        DrawCard(enemy);
        uiManager?.RefreshAll(player, enemy);
        Invoke(nameof(EnemyAction), 1.5f);
    }

    void EnemyAction()
    {
        if (isGameOver) return;
        List<CardData> playable = enemy.hand.FindAll(c => c.cost <= enemy.currentEnergy);
        if (playable.Count > 0 && enemy.currentEnergy > 0)
        {
            CardData chosen = playable[Random.Range(0, playable.Count)];
            int lane = Random.Range(0, 3);
            enemy.hand.Remove(chosen);
            enemy.currentEnergy -= chosen.cost;
            if (chosen.cardType == CardType.Creature)
            {
                enemy.lanes[lane].Add(new CreatureOnBoard
                {
                    baseCard = chosen,
                    currentPower = chosen.power,
                    currentHealth = chosen.health
                });
            }
        }
        uiManager?.RefreshAll(player, enemy);
        EndEnemyTurn();
    }

    void EndEnemyTurn()
    {
        ResolveCombat();
        if (isGameOver) return;
        isPlayerTurn = true;
        roundNumber++;
        StartPlayerTurn();
    }

    public void PlayCard(CardData card, int laneIndex)
    {
        if (!isPlayerTurn || isGameOver) return;
        if (card.cost > player.currentEnergy) return;

        player.hand.Remove(card);
        player.currentEnergy -= card.cost;

        if (card.cardType == CardType.Creature)
        {
            player.lanes[laneIndex].Add(new CreatureOnBoard
            {
                baseCard = card,
                currentPower = card.power,
                currentHealth = card.health
            });
        }
        uiManager?.RefreshAll(player, enemy);
    }

    public void EndTurn()
    {
        if (!isPlayerTurn || isGameOver) return;
        ResolveCombat();
        if (isGameOver) return;
        isPlayerTurn = false;
        StartEnemyTurn();
    }

    void ResolveCombat()
    {
        int playerLanesWon = 0;
        int enemyLanesWon = 0;

        for (int i = 0; i < 3; i++)
        {
            int playerPower = 0, enemyPower = 0;
            foreach (var c in player.lanes[i]) playerPower += c.currentPower;
            foreach (var c in enemy.lanes[i]) enemyPower += c.currentPower;

            if (playerPower > enemyPower) playerLanesWon++;
            else if (enemyPower > playerPower) enemyLanesWon++;

            ApplyDamage(player.lanes[i], enemyPower);
            ApplyDamage(enemy.lanes[i], playerPower);

            player.lanes[i].RemoveAll(c => c.currentHealth <= 0);
            enemy.lanes[i].RemoveAll(c => c.currentHealth <= 0);
        }

        uiManager?.RefreshAll(player, enemy);

        if (playerLanesWon >= 2)
        {
            GameOver("玩家获胜！");
            return;
        }
        else if (enemyLanesWon >= 2)
        {
            GameOver("敌方获胜！");
            return;
        }
    }

    void ApplyDamage(List<CreatureOnBoard> creatures, int damage)
    {
        if (creatures.Count == 0) return;
        int per = damage / creatures.Count;
        int rem = damage % creatures.Count;
        foreach (var c in creatures) c.currentHealth -= per;
        if (rem > 0) creatures[0].currentHealth -= rem;
    }

    void GameOver(string message)
    {
        if (isGameOver) return;
        isGameOver = true;
        Debug.Log(message);
        // 2秒后加载回主场景
        Invoke(nameof(ReturnToMain), 2f);
    }

    void ReturnToMain()
    {
        SceneManager.LoadScene("SampleScene");
    }
}