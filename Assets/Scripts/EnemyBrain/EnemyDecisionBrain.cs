using UnityEngine;

public class EnemyDecisionBrain : MonoBehaviour
{
    /*[SerializeField] private GridManager board;

      [SerializeField] private Hand hand;

      private const int DEFENSE_COST = 20;

      private const int ATTACK_COST = 1;

      private PriorityQueue<EnemyBrainHelper> defenseCards;

      private PriorityQueue<EnemyBrainHelper> attackCards;
      private const int PATH_POINTS = -2;

      private const int VALUE_MULTIPLIER_POINTS = -1;

      private const int DEFENSE_BUDGET = 3;

      private int attackMoney = 0;

      private int defenseMoney = 0;


      public void addAttackMoney(int addedAmount)
      { 
          attackMoney += addedAmount;
      }

      public void setDefenseMoney()
      {
          defenseMoney = DEFENSE_BUDGET;
      }


      public void playCards()
      {
          for(int i = 0; i < hand.getHandSize(); i++)
          {
              getCost(hand.getItem(i) , i);
          }
          while ((defenseCards.peek() != default(EnemyBrainHelper) && defenseMoney >= defenseCards.peek().getCard().getCost()) || (attackCards.peek() != default(EnemyBrainHelper) && attackMoney >= attackCards.peek().getCard().getCost() ))
          {
              if((defenseCards.peek() != default(EnemyBrainHelper) && defenseMoney >= defenseCards.peek().getCard().getCost())) //short circuting the algorithm so it doesn't run if pq is empty
              {
                  EnemyBrainHelper item = defenseCards.poll();

                  GameObject objVar = hand.playCard(item.getSlot());

                  GameObject obj = Instantiate(objVar,item.getPosition(), Quaternion.identity);

                  board.placeObject(objVar, item.getPosition());

                  defenseMoney -= item.getCard().getCost();
              }
              else
              {
                  EnemyBrainHelper item = attackCards.poll();

                  hand.playCard(item.getSlot());

                  attackMoney -= item.getCard().getCost();
              }
          }

          defenseCards.clear();
          attackCards.clear();
      }
      private int getCost(ICardBase card, int slot)
      {
          if(card.isDefensiveCard())
          {
              return getDefenseCost(card, slot);
          }
          else
          {
              return getAttackCost(card, slot);
          }
      }

      private int getAttackCost(ICardBase card, int slot)
      {

          int cost = card.getCost() * ATTACK_COST + card.getValueMult() * VALUE_MULTIPLIER_POINTS;

          EnemyBrainHelper helper = new EnemyBrainHelper();

          helper.setCard(card);

          helper.setCost(cost);

          helper.setPosition(new Vector3());

          helper.setSlot(slot);

          attackCards.add(helper);

          return cost;
      }

      private int getDefenseCost(ICardBase card, int slot)
      {
          int cost = 0;

          int range = ((IDefensiveCard)card).place().GetComponent<TowerBase>().getRange(); // gets the cards range

          Vector3 pos = getBestPos(range);

          cost += (int)pos.y * PATH_POINTS;

          cost += card.getCost() * DEFENSE_COST + card.getValueMult() * VALUE_MULTIPLIER_POINTS;

          pos.y = board.getCellSize();

          EnemyBrainHelper helper = new EnemyBrainHelper();

          helper.setCard(card);

          helper.setCost(cost);

          helper.setPosition(pos);

          helper.setSlot(slot);

          defenseCards.add(helper);

          return cost;
      }

      private Vector3 getBestPos(int range) //Can be optimized into O(N^2) by giving the A* path and branching off from it to add 1 to each item in range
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
                  if(board.isOccupied(new Vector3(i, 0, j)) && !(grid[i,j].GetComponent<TowerBase>() == default(TowerBase)))
                  {
                      numPaths++;
                  }
              }
          }

          return numPaths;
      }

      */
}
