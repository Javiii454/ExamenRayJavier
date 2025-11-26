using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Raycast : MonoBehaviour
{
    InputAction _positionAction;

    InputAction _clickAction;

    Vector2 _mousePosition;

    public Text text;

    

    void Awake()
    {
       
        _clickAction = InputSystem.actions["Attack"];
        _positionAction = InputSystem.actions["MousePosition"];
    }

    // Update is called once per frame
    void Update()
    {
        _mousePosition = _positionAction.ReadValue<Vector2>();

        if(_clickAction.WasPerformedThisFrame())
        {
            ShootRaycast();
        }
    }

    void ShootRaycast()
    {
        Ray ray = Camera.main.ScreenPointToRay(_mousePosition);
        RaycastHit hit;
        if(Physics.Raycast(ray, out hit, Mathf.Infinity))
        {
            if(hit.transform.gameObject.layer == 3)
            {
                StopAllCoroutines();
                StartCoroutine(Delay1());

                
            }
            if(hit.transform.gameObject.layer == 6)
            {
                StopAllCoroutines();
                StartCoroutine(Delay2());

                
            }
            if(hit.transform.gameObject.layer == 7)
            {
                StopAllCoroutines();
                StartCoroutine(Delay3());

                
                
            }
        }
    }

    IEnumerator Delay3()
    {
        text.text = "5";
        yield return new WaitForSeconds(1);
        text.text = "4";
        yield return new WaitForSeconds(1);
        text.text = "3";
        yield return new WaitForSeconds(1);
        text.text = "2";
        yield return new WaitForSeconds(1);
        text.text = "1";
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(2);
        
    }
    IEnumerator Delay1()
    {
        text.text = "5";
        yield return new WaitForSeconds(1);
        text.text = "4";
        yield return new WaitForSeconds(1);
        text.text = "3";
        yield return new WaitForSeconds(1);
        text.text = "2";
        yield return new WaitForSeconds(1);
        text.text = "1";
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(1);

       
    }
    IEnumerator Delay2()
    {   
      
        text.text = "5";
        yield return new WaitForSeconds(1);
        text.text = "4";
        yield return new WaitForSeconds(1);
        text.text = "3";
        yield return new WaitForSeconds(1);
        text.text = "2";
        yield return new WaitForSeconds(1);
        text.text = "1";
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(3);
        
    }
}
