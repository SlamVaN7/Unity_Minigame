using UnityEngine;
using UnityEngine.Timeline;

public class ParticleScript : MonoBehaviour
{
    public ParticleSystem ps;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ps.Stop();
        ps.Clear();

        var main = ps.main;
        main.prewarm = true;

        ps.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
