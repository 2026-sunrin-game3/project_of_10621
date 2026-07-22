using UnityEngine;
using System.Collections;
using UnityEngine.UI;


[System.Serializable]
public struct AttackRange
{
    public Vector2 offset, size;

    public bool drawGizmos;
}

public class PlayerBattle : MonoBehaviour
{

    
    public EntityHealth health;
    public PlayerMovement movement;
    public EntityStat stat;
    public float atkCool;

    public float mp;
    public float maxMp = 100f;
    [SerializeField] float dodgeMpCost = 35f;
    [SerializeField] float dashMpCost = 5f;
    [SerializeField] float skill1MpCost = 8f;

    [SerializeField] float mpRegenAmount = 10f;
    [SerializeField] float mpRegenInterval = 5f;
    float mpRegenTimer;

    [SerializeField] float mpIdleRegenPerSec = 3f;
    [SerializeField] float mpIdleRegenDelay = 2f;
    float lastSkillUseTimer;

    [SerializeField] float skill1MpRegenPerSec = 1f;

    public AttackRange defaultAttack;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] LayerMask enemyMask;
    [SerializeField] float dashPower,dashTime;
    [SerializeField] DamageIndicator indicator;
    [SerializeField] Slider healthbar;
    [SerializeField] Slider mpbar;
    public bool inDash;
    public bool skill1Active;

    void Start()
    {
        health = GetComponent<EntityHealth>();
        stat = GetComponent<EntityStat>();
        movement = GetComponent<PlayerMovement>();

        mp = maxMp;
        lastSkillUseTimer = mpIdleRegenDelay;

        health.OnDamage(OnHurt);
    }
    void OnHurt(EntityHealth.Context ctx){
        if(inDash){
            ctx.canceled = true;
        }
        else if(UseMp(dodgeMpCost)){
            ctx.canceled = true;
        }

        if(ctx.canceled)
            return;
        indicator.IndicateDamage(ctx.damage,transform.position+new Vector3(0,1),Color.red);
    }

    void Update(){
        healthbar.value = health.health / health.maxHealth;
        mpbar.value = mp / maxMp;
        if (atkCool > 0)
            atkCool -= Time.deltaTime*(1+stat.GetResultValue("atkSpeed")/100);

        RegenMp();
    }

    void RegenMp(){
        mpRegenTimer += Time.deltaTime;
        if(mpRegenTimer >= mpRegenInterval){
            mpRegenTimer -= mpRegenInterval;
            mp = Mathf.Min(mp + mpRegenAmount, maxMp);
        }

        lastSkillUseTimer += Time.deltaTime;
        if(lastSkillUseTimer >= mpIdleRegenDelay){
            mp = Mathf.Min(mp + mpIdleRegenPerSec * Time.deltaTime, maxMp);
        }

        if(skill1Active){
            mp = Mathf.Min(mp + skill1MpRegenPerSec * Time.deltaTime, maxMp);
        }
    }

    public bool UseMp(float amount){
        if(mp < amount)
            return false;
        mp -= amount;
        return true;
    }

    public void Dash(int direction){
        if(!UseMp(dashMpCost))
            return;
        lastSkillUseTimer = 0f;
        StartCoroutine(dash_(direction));
    }
    IEnumerator dash_(int direction) {
        inDash = true;  
        movement.SetVelocity(Vector2.right * direction * dashPower);
        yield return new WaitForSeconds(dashTime);
        movement.SetVelocity(Vector2.zero);
        inDash = false;
    } 
    // Update is called once per frame
    public void Attack()
    {
        if (atkCool > 0)
            return;
        atkCool = 0.5f;

        var col = Physics2D.OverlapBoxAll((Vector2)transform.position + defaultAttack.offset,defaultAttack.size,0,enemyMask);

        foreach (var target in col)
        {
            EntityHealth hp = target.GetComponent<EntityHealth>();
            if (hp != null)
            {
                hp.GetDamage(stat.GetResultValue("attackDamage"), health);
            }
        }
    }
    public void skill1(){
        if(skill1Active)
            return;
        if(!UseMp(skill1MpCost))
            return;
        lastSkillUseTimer = 0f;
        StartCoroutine(skill1_());
    }
    IEnumerator skill1_(){
        skill1Active = true;

        var atkspeedBuf = new EntityStat.Buff{
            key="atkSpeed",
            mathType = MathType.Increase,
            Value = 100
        };
        var movespeedBuf = new EntityStat.Buff{
            key="moveSpeed",
            mathType = MathType.Increase,
            Value = 50
        };

        stat.buffs.Add(atkspeedBuf);
        stat.buffs.Add(movespeedBuf);
        stat.Calc("atkSpeed");
        stat.Calc("moveSpeed");

        yield return new WaitForSeconds(5f);

        stat.buffs.Remove(atkspeedBuf);
        stat.buffs.Remove(movespeedBuf);
        stat.Calc("atkSpeed");
        stat.Calc("moveSpeed");

        skill1Active = false;
    }
    void Draw(AttackRange range)
    {
        if (!range.drawGizmos) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube((Vector2)transform.position + range.offset, range.size);
    }
    void OnDrawGizmos() 
    {
        Draw(defaultAttack);
    }
}