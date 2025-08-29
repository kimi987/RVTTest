using System;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class UIControl : MonoBehaviour
{
    public Button upBtn;
    public Button downBtn;
    public Button leftBtn;
    public Button rightBtn;

    public StarterAssetsInputs inputModule;
    
    private Vector2 playMoveDir;
    
    private void Start()
    {
        upBtn.onClick.AddListener(() =>
        {
            playMoveDir = Vector2.up * 3;
        });
        downBtn.onClick.AddListener(() =>
        {
            playMoveDir = Vector2.down* 3;
        });
        leftBtn.onClick.AddListener(() =>
        {
            playMoveDir = Vector2.left* 3;
        });
        
        rightBtn.onClick.AddListener(() =>
        {
            playMoveDir = Vector2.right* 3;
        });
    }

    private void Update()
    {
        inputModule.move = playMoveDir;
        // if (Input.touchCount > 0)
        // {
        //     
        // } else 
        //     inputModule.move = Vector2.zero;
    }
}
