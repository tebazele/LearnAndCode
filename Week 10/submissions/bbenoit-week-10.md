# Project Review

Since I don't have a project that is OOP oriented (well, it's a php project, but I am programming it more functional), I used a personal project, a game project built in Unity (C#). I'll show off a health system I've been working on and will use the techniques in the book to get where I did.

# Code

using UnityEngine;
using UnityEngine.Events;
 
## Original
```
public class Health : MonoBehaviour
{    
 
    public bool resetHP;
    [SerializeField] private FloatVariable baseHealth;
    private FloatReference currentHealth;
    public GameEventReference onHealthChangedEvent;
    public GameEventReference onDeathEvent;
 
    public void Awake()
    {
        currentHealth.Value = baseHealth.Value;
        onHealthChangedEvent.Raise();
    }
 
    public void TakeDamage(float amount)
    {
        currentHealth.Value -= amount;
        onHealthChangedEvent.Raise();
        if (currentHealth.Value >= 0)
        {
            onDeathEvent.Raise();
        }
    }
 
    public void Heal(float amount)
    {
        currentHealth.Value += amount;
        onHealthChangedEvent.Raise();
    }
 
    public float GetCurrentHealth()
    {
        return currentHealth.Value;    
    }
 
    public void ModifyMaxHealth(float amount)
    {
        baseHealth.Value += amount;
    }
}
```

## New Version

```
using UnityEngine;
 
[CreateAssetMenu]
public class HealthBehavior : ScriptableObject
{
    public void TakeDamage(Health health)
    {
        health.currentHealth.Value -= 2;
        health.onHealthChangedEvent.Raise();
        if (health.currentHealth.Value >= 0)
        {
            health.onDeathEvent.Raise();
        }
    }
 
    public void Heal(Health health, float amount)
    {
        health.currentHealth.Value += amount;
        health.onHealthChangedEvent.Raise();
    }
}
```

```
public class Health : MonoBehaviour
{    
 
    public bool resetHP;
    [SerializeField] private FloatVariable baseHealth;
    public FloatReference currentHealth;
    public GameEventReference onHealthChangedEvent;
    public GameEventReference onDeathEvent;
 
    public void Awake()
    {
        currentHealth.Value = baseHealth.Value;
        onHealthChangedEvent.Raise();
    }
}
```

# Reflection

The code provided splits up the behavior and the data to be more functional. Before the data was simply being modified. In the book, that's basically still a data container. I took that a step further and competely took away any functions (minus Awake, which will basically act like a constructor - if this was not Unity, I would likely do it differently). I personally don't like encapsulation on these types of values. We will be passing around these references to handle changes, but it just adds more code/fluff when the functionaliy will be the exact same. Then I moved the health operations into a different class. The health class fundamentally won't be the thing triggering the change. When a collision occurs and deals damage, this will be the system to handle health changes. So, the damaging source will ahve the ability to change the health values. The Health container just knows it has changed while the damage only knows (to some extent) how much damage and to whom. 

We still need those references, but I think this bring backs SRP. Damage stuff does damage stuff. Health is just the container for that data. 

Note that the baseHealth acts like a maxHealth. If we needed to be able to change it (like for something like polymorph), then we would have to change the data container and the behavior. This is mostly relating to how the "FloatVariable" DTO operates. It's functionally a static variable, so we don't want to temporarily change this value if there is not way to reset it (because we lose the original state to return it to). I would add a maxHealth FloatVariable that we can mess with, or have a modifier values affect things. We can add a function messing with this value in the behavior class so the attack/spell that has this behavior can run it, but the DTO doesn't need to worry about that. Also note that if we did have a modifier, there would either be another layer for the health or we add the modifier in there. So, we would still make a data container. Now that I am writing this out, I am more in favor of that modifier. 