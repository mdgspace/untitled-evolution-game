using UnityEngine;
using UnityEngine.InputSystem;



public class player_actions : MonoBehaviour
{   

    [SerializeField] private Animator handsAnimator;

    private InputAction attackAction;
    private InputAction interactAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerInput input = GetComponent<PlayerInput>();

        attackAction = input.actions["attack"];
        interactAction = input.actions["interact"];
    }

    // Update is called once per frame
    void Update()
    {
        if (handsAnimator.IsInTransition(0))
            return;

        if (handsAnimator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Armature|walk")){
           

            if (attackAction.WasPressedThisFrame())
            {
                handsAnimator.SetTrigger("attack");
                print("YAAAAAAAAA");
            }
            else if (interactAction.WasPressedThisFrame())
            {
                handsAnimator.SetTrigger("interact");
            }
        }
    }
}
