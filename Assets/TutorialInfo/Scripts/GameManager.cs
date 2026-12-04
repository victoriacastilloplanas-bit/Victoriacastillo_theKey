using UnityEngine;

public class GameManager : MonoBehaviour
   
 
{
    [SerializeField] private Transform collectableCount;
    public int coinsToCollect;


    public int CoinsCollected;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        UpdateCollectableUI();
    }

    // Update is called once per frame
    public void CollectCoin()
    {
        CoinsCollected++;
        UpdateCollectableUI();

    }

    private void UpdateCollectableUI()

    {
        if (collectableCount == null)
            return;
        for (int i = 0; i < collectableCount.childCount; i++)
        {
            var image = collectableCount.GetChild(i)
           .GetComponent<UnityEngine.UI.Image>();

            Color color = image.color;
            color.a = i < CoinsCollected ? 1f : 0.2f;
            image.color = color;


        }

    }
}
