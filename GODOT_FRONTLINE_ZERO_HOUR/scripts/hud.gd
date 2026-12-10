extends CanvasLayer

var player: Node3D
var health_label: Label

func _ready() -> void:
    player = get_tree().get_first_node_in_group("player")
    var ui = Control.new()
    ui.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    add_child(ui)
    var title = Label.new()
    title.text = "FRONTLINE: ZERO HOUR  |  OPERATION: FIRST STRIKE"
    title.position = Vector2(22, 16)
    title.add_theme_font_size_override("font_size", 22)
    ui.add_child(title)
    health_label = Label.new()
    health_label.text = "HEALTH  100"
    health_label.position = Vector2(22, 48)
    health_label.add_theme_font_size_override("font_size", 20)
    ui.add_child(health_label)
    _make_button(ui, "CAMERA", Vector2(24, 92), Vector2(132, 54), _camera_pressed, false)
    _make_button(ui, "FIRE", Vector2(-164, -100), Vector2(140, 72), _fire_pressed, true)
    _make_button(ui, "UP", Vector2(100, -190), Vector2(76, 58), _up_down, true)
    _make_button(ui, "DOWN", Vector2(100, -66), Vector2(76, 58), _down_down, true)
    _make_button(ui, "LEFT", Vector2(20, -128), Vector2(76, 58), _left_down, true)
    _make_button(ui, "RIGHT", Vector2(180, -128), Vector2(76, 58), _right_down, true)

func _process(_delta: float) -> void:
    if is_instance_valid(player) and health_label:
        health_label.text = "HEALTH  %d" % player.health

func _make_button(parent: Control, caption: String, pos: Vector2, dimensions: Vector2, callback: Callable, bottom_right: bool) -> void:
    var button = Button.new()
    button.text = caption
    button.size = dimensions
    if bottom_right:
        button.anchor_left = 1.0
        button.anchor_right = 1.0
        button.anchor_top = 1.0
        button.anchor_bottom = 1.0
    button.position = pos
    button.add_theme_font_size_override("font_size", 18)
    parent.add_child(button)
    button.pressed.connect(callback)

func _camera_pressed() -> void:
    if is_instance_valid(player):
        player.toggle_camera()

func _fire_pressed() -> void:
    if is_instance_valid(player):
        player.fire_weapon()

func _set_axis(axis: Vector2) -> void:
    if is_instance_valid(player):
        player.set_move_axis(axis)

func _up_down() -> void:
    _set_axis(Vector2(0, -1))
func _down_down() -> void:
    _set_axis(Vector2(0, 1))
func _left_down() -> void:
    _set_axis(Vector2(-1, 0))
func _right_down() -> void:
    _set_axis(Vector2(1, 0))
