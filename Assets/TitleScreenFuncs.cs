using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleScreenFuncs : MonoBehaviour {

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	public void StartGame() {
		UnityEngine.SceneManagement.SceneManager.LoadScene ("MainScene");
	}

	public void OManual() {
		GameObject.FindGameObjectWithTag ("Canv").transform.Find ("Pan").gameObject.SetActive (true);
	}

	public void CManual() {
		GameObject.FindGameObjectWithTag ("Canv").transform.Find ("Pan").gameObject.SetActive (false);
	}
}
