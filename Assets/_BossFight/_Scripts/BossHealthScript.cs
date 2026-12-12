using System.Collections;
using UnityEngine;

public class BossHealthScript : MonoBehaviour
{
    BossControlScript BCS;
    Animator anim;
    public int bossHealth = 300;
    public int hitDamage = 10;

    [Header("Skin Mesh")]
    public SkinnedMeshRenderer skin;
    public Material baseMat;
    public Material hitFlashMat;

    [Header("Stun Timer")]
    public float stunTimer = 0.25f;
    [SerializeField] private float _stun;

    private void Awake()
    {
        skin = GetComponentInChildren<SkinnedMeshRenderer>();
        anim = GetComponentInChildren<Animator>();
        BCS = GetComponent<BossControlScript>();
    }

    private void Update()
    {
        if (_stun > 0) _stun -= Time.deltaTime;
        else _stun = 0;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "SwordHitVolume" && _stun <= 0)
        {
            _stun = stunTimer;
            StartCoroutine(TakeDamage());
        } 
    }

    IEnumerator TakeDamage()
    {
        bossHealth -= hitDamage;
        if(bossHealth > 0)
        {
            skin.material = hitFlashMat;
            yield return new WaitForSeconds(0.1f);
            skin.material = baseMat;
        }
        else
        {
            BCS.enabled = false;
            anim.SetTrigger("Dead");
        }
    }
}
