using Godot;

// Pause menu with a settings panel. Opens with Esc or the controller Start (plus) button.
public partial class PauseMenu : CanvasLayer
{
	private Control _menu;
	private Control _mainPanel;
	private Control _settingsPanel;
	private Button _resumeButton;
	private Button _settingsButton;
	private Button _quitButton;
	private Button _backButton;
	private HSlider _mouseSlider;
	private HSlider _controllerSlider;
	private HSlider _distanceSlider;
	private CheckBox _invertCheck;
	private Label _mouseLabel;
	private Label _controllerLabel;
	private Label _distanceLabel;
	private bool _paused;

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;

		_menu = GetNode<Control>("Menu");
		_mainPanel = GetNode<Control>("Menu/Center/MainPanel");
		_settingsPanel = GetNode<Control>("Menu/Center/SettingsPanel");

		_resumeButton = GetNode<Button>("Menu/Center/MainPanel/Margin/VBox/ResumeButton");
		_settingsButton = GetNode<Button>("Menu/Center/MainPanel/Margin/VBox/SettingsButton");
		_quitButton = GetNode<Button>("Menu/Center/MainPanel/Margin/VBox/QuitButton");
		_backButton = GetNode<Button>("Menu/Center/SettingsPanel/Margin/VBox/BackButton");

		_mouseSlider = GetNode<HSlider>("Menu/Center/SettingsPanel/Margin/VBox/MouseRow/MouseSlider");
		_controllerSlider = GetNode<HSlider>("Menu/Center/SettingsPanel/Margin/VBox/ControllerRow/ControllerSlider");
		_distanceSlider = GetNode<HSlider>("Menu/Center/SettingsPanel/Margin/VBox/DistanceRow/DistanceSlider");
		_invertCheck = GetNode<CheckBox>("Menu/Center/SettingsPanel/Margin/VBox/InvertRow/InvertCheck");
		_mouseLabel = GetNode<Label>("Menu/Center/SettingsPanel/Margin/VBox/MouseRow/MouseLabel");
		_controllerLabel = GetNode<Label>("Menu/Center/SettingsPanel/Margin/VBox/ControllerRow/ControllerLabel");
		_distanceLabel = GetNode<Label>("Menu/Center/SettingsPanel/Margin/VBox/DistanceRow/DistanceLabel");

		_resumeButton.Pressed += Resume;
		_settingsButton.Pressed += OpenSettings;
		_quitButton.Pressed += Quit;
		_backButton.Pressed += CloseSettings;

		_mouseSlider.ValueChanged += OnMouseChanged;
		_controllerSlider.ValueChanged += OnControllerChanged;
		_distanceSlider.ValueChanged += OnDistanceChanged;
		_invertCheck.Toggled += OnInvertToggled;

		_menu.Visible = false;
		_settingsPanel.Visible = false;
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event.IsActionPressed("pause"))
		{
			if (_paused)
			{
				Resume();
			}
			else
			{
				Pause();
			}
			GetViewport().SetInputAsHandled();
		}
	}

	public void Pause()
	{
		_paused = true;
		GetTree().Paused = true;
		_menu.Visible = true;
		_settingsPanel.Visible = false;
		_mainPanel.Visible = true;
		Input.MouseMode = Input.MouseModeEnum.Visible;
		_resumeButton.GrabFocus();
	}

	public void Resume()
	{
		_paused = false;
		GetTree().Paused = false;
		_menu.Visible = false;
		_settingsPanel.Visible = false;
		_mainPanel.Visible = true;
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	private void Quit()
	{
		GetTree().Quit();
	}

	private void OpenSettings()
	{
		LoadSettingsToUi();
		_mainPanel.Visible = false;
		_settingsPanel.Visible = true;
		_mouseSlider.GrabFocus();
	}

	private void CloseSettings()
	{
		_settingsPanel.Visible = false;
		_mainPanel.Visible = true;
		_settingsButton.GrabFocus();
	}

	private void LoadSettingsToUi()
	{
		_mouseSlider.SetValueNoSignal(Settings.MouseSensitivity);
		_controllerSlider.SetValueNoSignal(Settings.ControllerSensitivity);
		_distanceSlider.SetValueNoSignal(Settings.CameraDistance);
		_invertCheck.SetPressedNoSignal(Settings.InvertY);
		UpdateLabels();
	}

	private void UpdateLabels()
	{
		_mouseLabel.Text = $"Mouse sensitivity: {Settings.MouseSensitivity:0.0000}";
		_controllerLabel.Text = $"Controller sensitivity: {Settings.ControllerSensitivity:0.0}";
		_distanceLabel.Text = $"Camera distance: {Settings.CameraDistance:0.0}";
	}

	private void OnMouseChanged(double value)
	{
		Settings.MouseSensitivity = (float)value;
		UpdateLabels();
	}

	private void OnControllerChanged(double value)
	{
		Settings.ControllerSensitivity = (float)value;
		UpdateLabels();
	}

	private void OnDistanceChanged(double value)
	{
		Settings.CameraDistance = (float)value;
		UpdateLabels();
	}

	private void OnInvertToggled(bool pressed)
	{
		Settings.InvertY = pressed;
	}
}
