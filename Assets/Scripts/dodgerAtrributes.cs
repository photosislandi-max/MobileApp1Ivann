using UnityEngine;

public class dodgerAtrributes
{
    public int playerHealth;
    public int playerMaxHealth;
    public int score;

public dodgerAtrributes(int currplayerHealth, int currplayerMaxHealth, int currscore)
    {
        this.playerHealth = currplayerHealth;
        this.playerMaxHealth = currplayerMaxHealth;
        this.score = currscore;
    }
public int getplayerHealth()
{
    return playerHealth;
}

public int getplayerMaxHealth()
{
    return playerMaxHealth; 

}  
public int getScore()
{
    return score;
}

public void settingHealth(int newHealth)
    {
        playerHealth = newHealth;
    }
public void settingScore(int newScore)
    {
        score = newScore;
    }

}