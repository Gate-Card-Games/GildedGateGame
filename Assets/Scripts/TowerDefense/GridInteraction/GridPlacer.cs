//I would need matt to do this ones docs also

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class GridPlacer : MonoBehaviour
{
    public GameObject boxTest;
    public Transform title;
    public GridManager grid;
    public LayerMask placementLayer;

    [SerializeField] DislpayHand dHand;

    [SerializeField] Hand hand;

    [SerializeField] GameManager gameManager;

    private HashSet<Vector3> occupiedPosition = new HashSet<Vector3>();


    public void changePlacer(GameObject newObj)
    {
        boxTest = newObj;
    }

    private void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, placementLayer))
        {
            Vector3 snappedWorldPos = grid.getCellCenter(hit.point);
            snappedWorldPos.y += grid.getCellSize();

            if(!grid.isOccupied(snappedWorldPos))
                title.position = snappedWorldPos;
            if (Input.GetMouseButtonDown(0))
            {
                // Sees if the card is defensive and then plays it
                if (dHand != null)
                {
                    var t = hand.playCard(dHand.getCardOn());

                    if (t != null)
                    {
                        GameObject card = t as GameObject;

                        if (gameManager.getEnergy() <= card.GetComponent<ICardBase>().getCost())
                        {

                            gameManager.changeEnergy(card.GetComponent<ICardBase>().getCost());
                            var work = grid.placeObject(card, snappedWorldPos);
                            gameManager.addTower(work.GetComponent<TowerBase>());
                            occupiedPosition.Add(work.transform.position);
                            dHand.removeCardOn();
                            dHand.setCardOn(-1);
                            
                        }

                    }
                }
                

            }
        }

    }

}
