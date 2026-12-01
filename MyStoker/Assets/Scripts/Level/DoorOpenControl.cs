using UnityEngine;

public class DoorOpenControl : MonoBehaviour
{
    private HingeJoint hinge;

    private void Awake()
    {
        hinge = GetComponent<HingeJoint>();
    }

    private void OnEnable()
    {
        EffectSignals.OnDoorOpen += DoorOpen;
    }

    private void OnDisable()
    {
        EffectSignals.OnDoorOpen -= DoorOpen;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void DoorOpen(float delay)
    {
        hinge.useMotor = true;
        Invoke("DoorClose", delay);
    }

    private void DoorClose()
    {
        hinge.useMotor = false;
    }
}
