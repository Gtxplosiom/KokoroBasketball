using Godot;
using System;

public partial class InteractionComponent : Node
{
	public enum InteractionType
	{
		HOLDBALL,
		SHOOTBALL,
		DROPBALL
	}

    [Export] public Node3D objectRef;
    [Export] public InteractionType interactionType = InteractionType.HOLDBALL;

	public bool interactable = true;
	public bool isInteracting = false;

	public Marker3D playerHand;
	public Marker3D playerInitialShot;

    public override void _Ready()
	{
		return;
	}

	public void PreInteract(InteractionType interType = InteractionType.HOLDBALL)
	{
		GD.Print("Pre interacting");

		interactionType = interType;

		isInteracting = true;

		switch (interType)
		{
			case InteractionType.HOLDBALL:
				GD.Print(interType);
				playerHand = GetTree().Root.FindChild("PlayerHand", true, false) as Marker3D;
				break;
			case InteractionType.SHOOTBALL:
                GD.Print(interType);
                playerInitialShot = GetTree().Root.FindChild("PlayerInitialShot", true, false) as Marker3D;
				break;
			case InteractionType.DROPBALL:
                GD.Print(interType);
                break;
		}
	}

	public void Interact()
	{
		if (!interactable) return;

		GD.Print("Interacting");

        switch (interactionType)
        {
            case InteractionType.HOLDBALL:
				HoldBall();
				break;
			case InteractionType.SHOOTBALL:
				ShootBall();
				break;
			case InteractionType.DROPBALL:
				DropBall();
				break;
        }
    }

	public void PostInteract()
	{
		GD.Print("Post interacting");
        isInteracting = false;
    }

	private void HoldBall()
	{
		if (objectRef == null || playerHand == null)
		{
            GD.Print(objectRef, playerHand);
            return;
        }

        Vector3 objectCurrentPosition = objectRef.GlobalTransform.Origin;
		Vector3 playerHandPosition = playerHand.GlobalTransform.Origin;
		Vector3 objectDistance = playerHandPosition - objectCurrentPosition;

		RigidBody3D rigidBody3d = objectRef as RigidBody3D;

		if (rigidBody3d != null) 
		{
			GD.Print("Holding ball");
			rigidBody3d.SetLinearVelocity((objectDistance) * (5/rigidBody3d.Mass));
		}
	}

	private void ShootBall()
	{
        if (objectRef == null || playerHand == null || playerInitialShot == null)
        {
            GD.Print(objectRef, playerHand, playerInitialShot);
            return;
        }

        Vector3 objectCurrentPosition = objectRef.GlobalTransform.Origin;
        Vector3 playerInitialShotPosition = playerInitialShot.GlobalTransform.Origin;
        Vector3 objectDistance = playerInitialShotPosition - objectCurrentPosition;

        RigidBody3D rigidBody3d = objectRef as RigidBody3D;

        if (rigidBody3d != null)
        {
            GD.Print("Lining up shot ball");
            rigidBody3d.SetLinearVelocity((objectDistance) * (5));
        }
    }

	private void DropBall()
	{
		return;
	}

	private void Input(InputEvent e)
	{
        if (objectRef == null || playerHand == null)
        {
            GD.Print(objectRef, playerHand);
            return;
        }
    }
}
