extends CharacterBody3D

@export var speed := 6.2
@export var jump_strength := 4.5
@export var mouse_sensitivity := 0.0022
var health := 100
var virtual_move := Vector2.ZERO
var yaw := 0.0
var pitch := 0.0
var third_person := false
var fire_cooldown := 0.0
var camera: Camera3D
var head: Node3D

func _ready() -> void:
    var collision = CollisionShape3D.new()
    var capsule_shape = CapsuleShape3D.new()
    capsule_shape.radius = 0.38
    capsule_shape.height = 1.8
    collision.shape = capsule_shape
    collision.position.y = 0.9
    add_child(collision)
    var body_mesh = MeshInstance3D.new()
    var capsule_mesh = CapsuleMesh.new()
    capsule_mesh.radius = 0.38
    capsule_mesh.height = 1.8
    body_mesh.mesh = capsule_mesh
    body_mesh.position.y = 0.9
    var body_mat = StandardMaterial3D.new()
    body_mat.albedo_color = Color(0.12, 0.19, 0.16)
    body_mesh.material_override = body_mat
    add_child(body_mesh)
    head = Node3D.new()
    head.position = Vector3(0, 1.58, 0)
    add_child(head)
    camera = Camera3D.new()
    camera.current = true
    head.add_child(camera)
    _apply_camera()
    Input.mouse_mode = Input.MOUSE_MODE_VISIBLE

func _physics_process(delta: float) -> void:
    fire_cooldown = maxf(0.0, fire_cooldown - delta)
    if not is_on_floor():
        velocity.y -= 9.8 * delta
    var keys = Input.get_vector("move_left", "move_right", "move_forward", "move_back")
    var move = (keys + virtual_move).limit_length()
    var direction = (global_transform.basis * Vector3(move.x, 0, move.y)).normalized()
    if direction.length() > 0.01:
        velocity.x = direction.x * speed
        velocity.z = direction.z * speed
    else:
        velocity.x = move_toward(velocity.x, 0.0, speed * delta * 5.0)
        velocity.z = move_toward(velocity.z, 0.0, speed * delta * 5.0)
    if Input.is_action_just_pressed("jump") and is_on_floor():
        velocity.y = jump_strength
    move_and_slide()
    if Input.is_action_just_pressed("fire"):
        fire_weapon()

func _unhandled_input(event: InputEvent) -> void:
    if event is InputEventMouseMotion and Input.mouse_mode == Input.MOUSE_MODE_CAPTURED:
        yaw -= event.relative.x * mouse_sensitivity
        pitch = clampf(pitch - event.relative.y * mouse_sensitivity, -1.35, 1.35)
        rotation.y = yaw
        head.rotation.x = pitch
    if event is InputEventMouseButton and event.pressed and event.button_index == MOUSE_BUTTON_RIGHT:
        Input.mouse_mode = Input.MOUSE_MODE_CAPTURED
    if event is InputEventKey and event.pressed and event.keycode == KEY_ESCAPE:
        Input.mouse_mode = Input.MOUSE_MODE_VISIBLE

func set_move_axis(axis: Vector2) -> void:
    virtual_move = axis

func toggle_camera() -> void:
    third_person = not third_person
    _apply_camera()

func _apply_camera() -> void:
    if camera == null:
        return
    if third_person:
        camera.position = Vector3(0, 1.0, 5.2)
        camera.rotation = Vector3(deg_to_rad(-12), 0, 0)
    else:
        camera.position = Vector3.ZERO
        camera.rotation = Vector3.ZERO

func fire_weapon() -> void:
    if fire_cooldown > 0.0:
        return
    fire_cooldown = 0.22
    var from = camera.global_position
    var to = from + (-camera.global_transform.basis.z * 100.0)
    var query = PhysicsRayQueryParameters3D.create(from, to)
    query.exclude = [self]
    var hit = get_world_3d().direct_space_state.intersect_ray(query)
    if not hit.is_empty():
        var target = hit.get("collider")
        if target and target.has_method("take_damage"):
            target.take_damage(34)

func receive_damage(amount: int) -> void:
    health = maxi(0, health - amount)
