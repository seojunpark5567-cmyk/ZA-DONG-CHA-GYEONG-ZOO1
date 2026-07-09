using UnityEngine;

public class botzz : MonoBehaviour
{
    public Transform wayGroups;

    float maxspeed = 12f;
    float minspeed = 8f;
    float turnspeed = 15f;
    public int nowGroup = 0;
    float speed;
    float speedChange;
    public int lap = 0;
    bool racestarted = false;
    bool finished = false;
    bool canlap = false;
    Transform target;

    void Start()
    {
        speed = Random.Range(minspeed, maxspeed);
        PickTarget();
        speedChange = Random.Range(1f, 3f);
    }

    void Update()
    {
        if(finished)
        {
            speed = Mathf.Lerp(speed, 0, 2f * Time.deltaTime);
            if (speed < 0.05f)
                speed = 0;
            if(speed==0)
            {
                enabled = false;
            }
        }

        if (samyiill.canMove == false)
        {
           return;
        }
        speedChange -= Time.deltaTime;
        if (speedChange <= 0)
        {
            speed = Random.Range(minspeed, maxspeed);
            speedChange = Random.Range(1f, 3f);
        }
        if (nowGroup > 0)
        {
            racestarted = true;
        }
        Vector3 dir = target.position - transform.position;
        dir.z = 0;
        if (dir.magnitude < 0.7f)
        {
            nowGroup++;
            if (nowGroup >= wayGroups.childCount)
            {
                nowGroup = 0;
                canlap = true;
            }
            PickTarget();
            return;
        }
        transform.position += dir.normalized * speed * Time.deltaTime;
        transform.position = new Vector3(transform.position.x, transform.position.y, -1f);
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, angle - 90), turnspeed * Time.deltaTime);
    }

    void PickTarget()
    {
        Transform group = wayGroups.GetChild(nowGroup);
        int randomIndex = Random.Range(0, group.childCount);
        target = group.GetChild(randomIndex);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "finishline")
        {
            if (racestarted&&canlap)
            {
                lap++;
                canlap = false;
                if(lap>=3)
                {
                    finished=true;
                }
            }
        }
    }
    public float GetDistanceToTarget()
    {
        return Vector3.Distance(transform.position, target.position);
        
    }
}
