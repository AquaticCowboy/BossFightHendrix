using UnityEngine;

public class BossMeleeVolumeScript : MonoBehaviour
{
    public GameObject meleeVolume;
    [SerializeField] private bool isActive = false;
    private void Start()
    {
        meleeVolume.SetActive(false);
    }
    public void ToggleMeleeVolume()
    {
        isActive = !isActive;
        meleeVolume.SetActive(isActive ? true : false);
    }
}
