using UnityEngine;

public class DecisionMaker : MonoBehaviour
{

    [SerializeField] private GridManager board;

    [SerializeField] private Hand hand;

    [SerializeField] private GameObject path;

    private const int DEFENSE_COST = 20;

    private const int ATTACK_COST = 1;

    private const int MAX_DEPTH = 5;

    private const int EVALUTION_OPTIONS = 3;

    private const int WAVE_INCREMENT = 3;

    private const int PATH_POINTS = -2;

    private const int VALUE_MULTIPLIER_POINTS = -1;

    private int attackMoney = 0;

    private int defenseMoney = 0;


    private int getCost(ICardBase card, int x, int y)
    {
        if(card.isDefensiveCard())
        {
            return getDefenseCost(card, x, y);
        }
        else
        {
            return getAttackCost(card);
        }
    }

    private int getAttackCost(ICardBase card)
    {

        return card.getCost() * ATTACK_COST + card.getValueMult() * VALUE_MULTIPLIER_POINTS;
    }

    private int getDefenseCost(ICardBase card, int x, int y)
    {
        return 0;
    }

    private Vector3 getBestPos(int range)
    {
        Vector3 pos = new Vector3();

        int sum = -1;

        GameObject[,] grid = board.getItemsInGrid();

        for (int i = 0; i < grid.GetLength(0); i++)
        {
            for(int j = 0; j < grid.GetLength(1); j++)
            {
                Vector3 check = new Vector3(i, 0, j);
                if(!board.isOccupied(check))
                {
                    break;
                }
            }
        }


        return pos;
    }


}
