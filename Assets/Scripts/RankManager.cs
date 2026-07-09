using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class RankManager : MonoBehaviour
{
    public unzun player;

    public botzz npc1;
    public botzz npc2;
    public botzz npc3;
    public botzz npc4;

    public Transform[] playerChecks;

    public TMP_Text rankText;

    void Update()
    {
        List<CarRank> cars = new List<CarRank>();

        cars.Add(new CarRank("<PLAYER>", GetPlayerScore()));
        cars.Add(new CarRank("CHOROK", GetNPCScore(npc1)));
        cars.Add(new CarRank("BORA", GetNPCScore(npc2)));
        cars.Add(new CarRank("PARANG", GetNPCScore(npc3)));
        cars.Add(new CarRank("NORANG", GetNPCScore(npc4)));

        cars.Sort((a, b) => b.score.CompareTo(a.score));

        rankText.text = "";

        for (int i = 0; i < cars.Count; i++)
        {
            rankText.text += (i + 1) + ". " + cars[i].name + "\n";
        }
    }

    float GetPlayerScore()
    {
        int passedPoint = player.nextpoint - 1;

        float distance = 0f;

        if (player.nextpoint <= playerChecks.Length)
        {
            Transform target = playerChecks[player.nextpoint - 1];
            distance = Vector3.Distance(player.transform.position, target.position);
        }

        return player.lap * 100000 + passedPoint * 1000 - distance;
    }

    float GetNPCScore(botzz npc)
    {
        return npc.lap * 100000 + npc.nowGroup * 1000 - npc.GetDistanceToTarget();
    }
}
public class CarRank
{
    public string name;
    public float score;

    public CarRank(string carName, float carScore)
    {
        name = carName;
        score = carScore;
    }
}