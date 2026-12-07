using System.Collections.Generic;
using UnityEngine;

public class TurtleNode : LilyPadNode
{
    [Header("Turtle Positions")]
    [SerializeField] private Transform secondarySpot;
    [SerializeField] private List<BasicNode> primaryNeighbors = new();
    [SerializeField] private List<BasicNode> secondaryNeighbors = new();

    private Vector3 _primaryPosition;
    private bool _isAwake;
    private bool _isAtSecondarySpot;

    public override IReadOnlyList<BasicNode> Neighbors =>
        _isAtSecondarySpot ? secondaryNeighbors : primaryNeighbors;

    private void Awake()
    {
        _primaryPosition = transform.position;
    }

    public override void FrogCroakedOnPad(FrogUnit frog)
    {
        base.FrogCroakedOnPad(frog);

        if (frog != null && frog.GetLilyPadFrogOn() == this)
        {
            _isAwake = true;
        }
    }

    public override bool CanBeEnteredFrom(BasicNode source)
    {
        IReadOnlyList<BasicNode> currentNeighbors = Neighbors;
        for (int i = 0; i < currentNeighbors.Count; i++)
        {
            if (currentNeighbors[i] == source) return true;
        }

        return false;
    }

    public void DoTurtleTurn()
    {
        if (!_isAwake) return;

        if (_isAtSecondarySpot)
        {
            // Don't carry anyone backwards, wait here until the frog hops off.
            if (HasFrogOnBack()) return;

            MoveTo(_primaryPosition);
            _isAtSecondarySpot = false;
            _isAwake = false; // needs another croak to carry someone again
            return;
        }

        if (secondarySpot == null)
        {
            Debug.LogWarning($"{name} has no secondary turtle spot assigned.", this);
            return;
        }

        if (!HasFrogOnBack()) return;

        MoveTo(secondarySpot.position);
        _isAtSecondarySpot = true;
    }

    // is design supposed to "croak again to ride back"):
    // The turtle only moves after a croak, in either direction, one trip per croak.
    // If it's left empty at the secondary spot, it swims home by itself.
    /*
    public void DoTurtleTurn()
    {
        // Empty turtle stuck at the far side: swim home so others can use it.
        if (_isAtSecondarySpot && !HasFrogOnBack())
        {
            MoveTo(_primaryPosition);
            _isAtSecondarySpot = false;
            _isAwake = false;
            return;
        }

        // Only carries a frog when someone croaked on it.
        if (!_isAwake || !HasFrogOnBack()) return;

        if (_isAtSecondarySpot)
        {
            MoveTo(_primaryPosition);       // croaked again: carry back
            _isAtSecondarySpot = false;
        }
        else
        {
            if (secondarySpot == null)
            {
                Debug.LogWarning($"{name} has no secondary turtle spot assigned.", this);
                return;
            }
            MoveTo(secondarySpot.position); // carry across
            _isAtSecondarySpot = true;
        }

        _isAwake = false; // one trip per croak
    }
    */

    private bool HasFrogOnBack()
    {
        if (TurnManager.Instance == null) return false;

        List<FrogUnit> frogs = TurnManager.Instance.GetAllFrogs();
        for (int i = 0; i < frogs.Count; i++)
        {
            if (frogs[i] != null && frogs[i].GetLilyPadFrogOn() == this)
            {
                return true;
            }
        }

        return false;
    }

    private void MoveTo(Vector3 position)
    {
        Vector3 movement = position - transform.position;
        transform.position = position;

        if (TurnManager.Instance == null) return;

        List<FrogUnit> frogs = TurnManager.Instance.GetAllFrogs();
        for (int i = 0; i < frogs.Count; i++)
        {
            if (frogs[i] != null && frogs[i].GetLilyPadFrogOn() == this)
            {
                frogs[i].transform.position += movement;
            }
        }
    }
}