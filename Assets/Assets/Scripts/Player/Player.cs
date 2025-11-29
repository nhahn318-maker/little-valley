using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Inventory inventory;

    private void Awake()
    {
        inventory = new Inventory(16); 
    }

    public void DropItem(Item item)
    {
        Vector3 spawnLocation = transform.position;

        float randX = Random.Range(-1f, 1f);
        float randY = Random.Range(-1f, 1f);

        Vector3 spawnOffset = Random.insideUnitCircle * 1.25f;

        Item dropItem = Instantiate(item, spawnLocation + spawnOffset, Quaternion.identity);

        // Giảm kích thước item khi drop
        dropItem.transform.localScale = Vector3.one * 0.7f;

        dropItem.rb.AddForce(spawnOffset * .2f, ForceMode2D.Impulse);
    }    

}
