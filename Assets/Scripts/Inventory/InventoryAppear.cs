using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryAppear : MonoBehaviour
    {
    [SerializeField] private Canvas inventoryCanvas;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            Debug.Log("I was pressed");
            inventoryCanvas.enabled = true;
        }
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Esc was pressed");
            inventoryCanvas.enabled = false;
        }
    }
}
