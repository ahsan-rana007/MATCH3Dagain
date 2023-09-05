using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public  class Toast : MonoBehaviour{
	public static Toast current;

	private Text toast_Text;
	private CanvasGroup  _canvasGroup;

	void Awake(){
		current = this;
		_canvasGroup = GetComponent<CanvasGroup>();
		toast_Text = GetComponentInChildren<Text>();
		_canvasGroup.alpha = 0;
	}
	public void Show(string message,float hideDelay = 1.5f){
		toast_Text.text = message;
		_canvasGroup.alpha = 1;
		Invoke("Hide",hideDelay);
	}
	private void Hide(){
		_canvasGroup.alpha = 0;
	}
}
