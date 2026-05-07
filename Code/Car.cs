using Sandbox;
using Sandbox.Citizen;
using Sandbox.Mounting;


public sealed class Car : Component, Component.IPressable
{
	[Property] public WheelJoint FrontLeft {get;set;}
	[Property] public WheelJoint FrontRight {get;set;}
	[Property] public WheelJoint BackLeft {get;set;}
	[Property] public WheelJoint BackRight {get;set;}

	private PlayerController rider;

	protected override void OnUpdate()
	{
		if(rider == null){
			BackLeft.EnableSpinMotor = false;
			BackRight.EnableSpinMotor = false;
			return;
		}

		BackLeft.EnableSpinMotor = true;
		BackRight.EnableSpinMotor = true;

		float turnDirection = 0;
		float forwardBackward = 0;

		if( Input.Down( "Left")){
			turnDirection = -1;
		}

		if( Input.Down( "Right")){
			turnDirection = 1;
		}

		if( Input.Down( "Forward")){
			forwardBackward = 1;
		}

		if( Input.Down( "Backward")){
			forwardBackward = -1;
		}

		FrontLeft.TargetSteeringAngle = turnDirection * 30f;
		FrontRight.TargetSteeringAngle = turnDirection * 30f;

		BackLeft.SpinMotorSpeed = forwardBackward * 1000;
		BackRight.SpinMotorSpeed = forwardBackward * 1000;
	}

	public bool Press(IPressable.Event e)
	{

		if(e.Source is PlayerController player )
		{

			if(rider != null){
				player.Body.Enabled = true;
				player.ColliderObject.Enabled = true;
				player.UseAnimatorControls = true;

				rider.GameObject.SetParent(null);
				rider = null;
				return true;
			}

			player.Body.Enabled = false;
			player.ColliderObject.Enabled = false;
			player.UseAnimatorControls = false;
			player.Renderer.Set("sit", 4);

			player.GameObject.SetParent( GameObject );
			player.LocalPosition = Vector3.Up * 10;
			rider = player;
		}

		return true;
	}
}
