using System.Collections.Generic;

public static class TestCardFactory
{
    public static List<CardData> CreateTestDeck()
    {
        List<CardData> deck = new List<CardData>();

        // 6张 1费 1/2 不屈
        for (int i = 0; i < 6; i++)
        {
            deck.Add(new CardData
            {
                cardName = "渗透者",
                cost = 1,
                power = 1,
                health = 2,
                cardType = CardType.Creature,
                keywords = new List<string> { "Tenacious" }
            });
        }

        // 6张 2费 2/2 支援
        for (int i = 0; i < 6; i++)
        {
            deck.Add(new CardData
            {
                cardName = "数据劫掠者",
                cost = 2,
                power = 2,
                health = 2,
                cardType = CardType.Creature,
                keywords = new List<string> { "Support" }
            });
        }

        // 6张 3费 法术
        for (int i = 0; i < 6; i++)
        {
            deck.Add(new CardData
            {
                cardName = "脉冲扫描",
                cost = 3,
                cardType = CardType.Spell,
                description = "消灭一路所有力量<=2的敌方生物"
            });
        }

        // 6张 4费 4/5 守护
        for (int i = 0; i < 6; i++)
        {
            deck.Add(new CardData
            {
                cardName = "攻城泰坦",
                cost = 4,
                power = 4,
                health = 5,
                cardType = CardType.Creature,
                keywords = new List<string> { "Guard" }
            });
        }

        return deck;
    }
}