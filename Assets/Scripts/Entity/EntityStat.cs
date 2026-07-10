using System.Collections.Generic;
using UnityEngine;

public enum MathType{
    Increase,
    Decrease,
    Add,
    Remove
}

public class EntityStat : MonoBehaviour
{
    Dictionary<string, float> baseValue = new();
    Dictionary<string, float> resultValue = new();
    public List<Buf> bufs = new();
    public struct Buf{
        public string key;
        public MathType mathType;
        public float Value;
    }
    struct StatValue{
        public string Key;
        public float Value;
    }
    [SerializeField]
    List<StatValue> defaultStat = new(){
        new StatValue{Key="attackDamage",Value=3},
        new StatValue{Key="defense",Value=0},
        new StatValue{Key="increaseDamage",Value=0},
        new StatValue{Key="critPer",Value=0},
        new StatValue{Key="critMul",Value=0},
        new StatValue{Key="hurtDamage",Value=0},
        new StatValue{Key="atkSpeed",Value=0},
        new StatValue{Key="moveSpeed",Value=0},
    };
    // 공격력 방어력, 가하는 피해 증가 치명타 확률 / 피해, 받는 피해 중가, 공격 속도, 이동속도
    public float attackDamage, defense, increaseDamage;
    public float critPer, critMul, hurtDamage, atkSpeed, moveSpeed;

    void Start(){
        foreach (StatValue val in defaultStat){
            baseValue[val.Key] = val.Value;
            Calc(val.Key);
        }
    }
    public float GetResultValue(string key){
        return resultValue[key];
    }

    public float Calc(string key){
        float value = baseValue[key];
        float increase = 1;
        foreach (Buf buf in bufs){
            switch (buf.mathType){
                case MathType.Increase:
                    increase += buf.Value;
                    break;
                case MathType.Decrease:
                    increase -= buf.Value;
                    break;
                case MathType.Add:
                    value += buf.Value;
                    break;
                case MathType.Remove:
                    value -= buf.Value;
                    break;
            }
        }
        return resultValue[key] = value * increase * 0.01f;
    }
}
