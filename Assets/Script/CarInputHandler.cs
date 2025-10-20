using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CarInputHandler : MonoBehaviour
{
    public int playerNumber = 1;
    // Components
    TopDownCarController topDownCarController;
    void Awake()
    {
        topDownCarController = GetComponent<TopDownCarController>();
    }
    void Update()
    {
        Vector2 inputVector = Vector2.zero;

        switch (playerNumber)
        {
            case 1:
            //get input from unity input manager for player 1
            inputVector.x = Input.GetAxis("Horizontal_P1");
            inputVector.y = Input.GetAxis("Vertical_P1");
             break;

            case 2:
            //get input from unity input manager for player 2
            inputVector.x = Input.GetAxis("Horizontal_P2");
            inputVector.y = Input.GetAxis("Vertical_P2");
            break;
            case 3:
            //get input from unity input manager for player 3
            inputVector.x = Input.GetAxis("Horizontal_P3");
            inputVector.y = Input.GetAxis("Vertical_P3");
            break;
        case 4:
            //get input from unity input manager for player 4
            inputVector.x = Input.GetAxis("Horizontal_P4");
            inputVector.y = Input.GetAxis("Vertical_P4");
            break;

        }

        topDownCarController.SetInputVector(inputVector);

    }
    
}
