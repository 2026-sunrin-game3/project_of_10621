using UnityEngine;
using System.Collections;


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


    public AttackRange defaultAttack;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] LayerMask enemyMask;
    [SerializeField] float dashPower,dashTime;
    [SerializeField] DamageIndicator indicator;
    public bool inDash;
    void Start()
    {
        health = GetComponent<EntityHealth>();
        stat = GetComponent<EntityStat>();
        movement = GetComponent<PlayerMovement>();

        health.OnDamage(OnHurt);
    }
    void OnHurt(EntityHealth.Context ctx){
        if(inDash)
            ctx.canceled = true;
        if(ctx.canceled)
            return;
        indicator.IndicateDamage(ctx.damage,transform.position+new Vector3(0,1),Color.red);
    }

    void Update(){
        if (atkCool > 0)
            atkCool -= Time.deltaTime*(1+stat.GetResultValue("atkSpeed")/100);
    }
    public void Dash(int direction){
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
        StartCoroutine(skill1_());
    }
    IEnumerator skill1_(){
        var atkspeedBuf = new EntityStat.Buff{
            key="atkSpeed",
            mathType = MathType.Add,
            Value = 90
        };
        stat.buffs.Add(atkspeedBuf);
        stat.Calc("atkSpeed");
        yield return new WaitForSeconds(5);

        stat.buffs.Remove(atkspeedBuf);
        stat.Calc("atkSpeed");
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