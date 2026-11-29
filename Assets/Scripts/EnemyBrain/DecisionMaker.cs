using System;
using UnityEngine;

public class DecisionMaker : MonoBehaviour
{

    [SerializeField] private GridManager board;

    [SerializeField] private Hand hand;

    private const int DEFENSE_COST = 20;

    private const int ATTACK_COST = 1;

    private const int MAX_DEPTH = 5;

    private const int EVALUTION_OPTIONS = 3;

    private const int WAVE_INCREMENT = 3;

    private const int PATH_POINTS = -2;

    private const int VALUE_MULTIPLIER_POINTS = -1;

    private int attackMoney = 0;

    private int defenseMoney = 0;


    private int getCost(ICardBase card)
    {
        if(card.isDefensiveCard())
        {
            return getDefenseCost(card);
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

    private int getDefenseCost(ICardBase card)
    {
        int cost = 0;

        int range = ((IDefensiveCard)card).place().GetComponent<TowerBase>().getRange(); // gets the cards range

        //Vector3

        return cost;
    }

    private Vector3 getBestPos(int range)
    {
        Vector3 pos = new Vector3(); // the position of the best spot

        int sum = -1; // the amount of paths on the best spot

        GameObject[,] grid = board.getItemsInGrid();

        for (int i = 0; i < grid.GetLength(0); i++)
        {
            for(int j = 0; j < grid.GetLength(1); j++)
            {
                Vector3 check = new Vector3(i, 0, j);
                if(!board.isOccupied(check))
                {
                    int paths = getPaths(check, range, grid);
                    if(sum < paths)
                    {
                        sum = paths;
                        pos = check;
                    }
                    
                }
            }
        }

        pos.y = sum; // im doing this for storage of the sum

        return pos;
    }

    private int getPaths(Vector3 pos, int range, GameObject[,] grid)
    {
        int numPaths = 0;

        for (int i = 0; i < range; i++)
        {
            int maxDist = (int)Math.Sqrt(Math.Pow(range-i,2) + i*i); // using pythagorean theorm to get the range that is left
            for(int j = 0; j < maxDist; j++)
            {
                if(board.isOccupied(new Vector3(i, 0, j)) && !(grid[i,j] is TowerBase))
                {
                    numPaths++;
                }
            }
        }

        return numPaths;
    }


}
