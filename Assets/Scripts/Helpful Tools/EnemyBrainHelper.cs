using System;
using UnityEngine;

public class EnemyBrainHelper : IComparable<EnemyBrainHelper>
{

    Vector3 position;

    int cost;

    int slot;

    ICardBase card;

    public int getSlot()
    {
        return slot;
    }
    public int getCost()
    {
        return cost;
    }

    public Vector3 getPosition()
    {
        return position;
    }

    public ICardBase getCard()
    {
        return card;
    }

    public void setCard(ICardBase newCard)
    {
        card = newCard;
    }

    public void setPosition(Vector3 newPos)
    {
        position = newPos;
    }

    public void setCost(int newCost)
    {
        cost = newCost;
    }

    public void setSlot(int newSlot)
    {
        slot = newSlot;
    }

    public int CompareTo(EnemyBrainHelper other)
    {
        return (this.cost - other.cost);
    }

}
