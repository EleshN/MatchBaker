using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

//Manages inputs for the rest of the game.
//Controller support is possible and I(Noah) have code for it.
//But I assumed we would not really be using it for game jam games.
//If you want controller support, ask Noah.
public class InputManager : MonoBehaviour
{
    public static InputManager instance;
    private PlayerInput _playerInput;

    [Header("Player Overworld Actions")]
    private InputAction _moveHorizontal;
    private InputAction _moveVertical;
    private InputAction _meleeAttack;
    private InputAction _projectileAttack;
    private InputAction _jump;
    private InputAction _anyInput;
    private InputAction _click;
    private InputAction _rightClick;
    [Header("Menu Actions")]
    private InputAction _menuSelect;
    //Negative option on the menu
    //It's assumed that this input also pauses the game
    //Menu moving is handled automatically, thanks unity bae ;P
    private InputAction _menuBack;

    [Header("Public Input Access")]
    //Basic Actions

    public Vector2 MoveInput { get; private set; }
    public bool JumpJustPressed { get; private set; }
    public bool JumpBeingHeld { get; private set; }
    public bool JumpReleased { get; private set; }
    public bool MeleeAttackInput { get; private set; }
    public bool ProjectileAttackInput { get; private set; }
    //CheckInput is for checkables and npcs etc,
    //  they won't be in every game.
    public bool CheckInput { get; private set; }
    public bool AnyInput { get; private set; }

    public bool MenuSelectInput { get; private set; }
    public bool MenuBackInput { get; private set; }

    public bool ClickInput { get; private set; }
    public bool ClickHeld { get; private set; }
    public bool RightClickInput { get; private set; }
    public bool RightClickHeld { get; private set; }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(this.gameObject);

        _playerInput = GetComponent<PlayerInput>();

        SetupInputActions();
    }

    private void SetupInputActions()
    {
        _moveHorizontal = _playerInput.actions["MoveHorizontal"];
        _moveVertical = _playerInput.actions["MoveVertical"];
        _meleeAttack = _playerInput.actions["MeleeAttack"];
        _projectileAttack = _playerInput.actions["ProjectileAttack"];
        _jump = _playerInput.actions["Jump"];
        _anyInput = _playerInput.actions["AnyKey"];
        _click = _playerInput.actions["Click"];
        _rightClick = _playerInput.actions["RightClick"];

        _menuSelect = _playerInput.actions["Select"];
        _menuBack = _playerInput.actions["Deselect"];
    }

    // Update is called once per frame
    void Update()
    {
        UpdateInputs();
    }

    private void UpdateInputs()
    {
        MoveInput = new Vector2(_moveHorizontal.ReadValue<float>(), _moveVertical.ReadValue<float>());

        JumpJustPressed = _jump.WasPressedThisFrame();
        JumpBeingHeld = _jump.IsPressed();
        JumpReleased = _jump.WasReleasedThisFrame();

        MeleeAttackInput = _meleeAttack.WasPressedThisFrame();
        ProjectileAttackInput = _projectileAttack.WasPressedThisFrame();

        CheckInput = MoveInput.y > 0;

        ClickInput = _click.WasPressedThisFrame();
        RightClickInput = _rightClick.WasPressedThisFrame();
        ClickHeld = _click.IsPressed();
        RightClickHeld = _rightClick.IsPressed();

        AnyInput = _anyInput.WasPressedThisFrame();

        MenuSelectInput = _menuSelect.WasPressedThisFrame();
        MenuBackInput = _menuBack.WasPressedThisFrame();
    }
}
