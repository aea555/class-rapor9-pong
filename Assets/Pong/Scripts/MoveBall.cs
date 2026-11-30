using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveBall : MonoBehaviour {

	Vector3 ballStartPosition;
	Rigidbody2D rb;
	float speed = 400;
	public AudioSource blip;
	public AudioSource blop;
	public Brain brain;  // yakalanan ve kaçırılan topları saymak için eklendi

	// Use this for initialization
	void Start () {
		rb = this.GetComponent<Rigidbody2D>();
		ballStartPosition = this.transform.position;
		ResetBall();
	}

	void OnCollisionEnter2D(Collision2D col)
	{
		if(col.gameObject.tag == "backwall")
		{
			blop.Play();
			brain.numMissed++;
		}
		else
		{
			blip.Play();
			if(col.gameObject.name == "Paddle")
				brain.numSaved++;
		}
	}

	public void ResetBall()
	{
		this.transform.position = ballStartPosition;
		rb.linearVelocity = Vector3.zero;
		Vector3 dir = new Vector3(Random.Range(100,300),Random.Range(-100,100),0).normalized;
		rb.AddForce(dir*speed);
	}
	
	// Update is called once per frame
	void Update () {

		if(Input.GetKeyDown("space"))
		{
			ResetBall();
		}
	}
}
