using Godot;
using System;
using static InteractionComponent;

public partial class InteractionController : Node
{
	private Node _interactionController;
	private Area3D _playerVicinity;
	private Marker3D _playerHand;
	private Node _interactionComponent;
    public RigidBody3D currentObject;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
		_interactionController = GetNode<Node>("%InteractionController");
		_playerVicinity = GetNode<Area3D>("%PlayerVicinity");
		_playerHand = GetNode<Marker3D>("%PlayerHand");
	}

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        if (currentObject != null)
        {
            var component = currentObject.GetNodeOrNull<InteractionComponent>("%InteractionComponent");

            component?.Interact();

            if (Input.IsActionPressed("shoot"))
            {
                if (component != null)
                {
                    component.PreInteract(InteractionType.SHOOTBALL);
                    component.Interact();

                    currentObject = null;
                }
            }

            if (Input.IsActionPressed("drop"))
            {
                if (component != null)
                {
                    component.PostInteract();
                    currentObject = null;
                }
            }
        }

        var bodies = _playerVicinity.GetOverlappingBodies();

        foreach (var body in bodies)
        {
            if (body is RigidBody3D rb3d)
            {
                GD.Print("There is rigidbody");
                var component = rb3d.GetNodeOrNull<InteractionComponent>("%InteractionComponent");

                if (component == null || !component.interactable)
                    continue;

                currentObject = rb3d;
                component.PreInteract();
                break;
            }
        }
    }
}
