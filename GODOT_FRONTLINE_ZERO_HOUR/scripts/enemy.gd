extends CharacterBody3D

@export var move_speed := 2.0
@export var max_health := 100
var health := 100
var attack_timer := 0.0

func _ready() -> void:
    health = max_health
    var collision = CollisionShape3D.new()
    var shape = CapsuleShape3D.new()
    shape.radius = 0.42
    shape.height = 1.8
    collision.shape = shape
    collision.position.y = 0.9
    add_child(collision)
    var mesh_instance = MeshInstance3D.new()
    var mesh = CapsuleMesh.new()
    mesh.radius = 0.42
    mesh.height = 1.8
    mesh_instance.mesh = mesh
    mesh_instance.position.y = 0.9
    var material = StandardMaterial3D.new()
    material.albedo_color = Color(0.34, 0.12, 0.10)
    mesh_instance.material_override = material
    add_child(mesh_instance)

func _physics_process(delta: float) -> void:
    attack_timer = maxf(0.0, attack_timer - delta)
    var player = get_tree().get_first_node_in_group("player")
    if player == null:
        return
    var offset = player.global_position - global_position
    var distance = offset.length()
    if distance < 28.0 and distance > 2.0:
        var direction = offset.normalized()
        velocity.x = direction.x * move_speed
        velocity.z = direction.z * move_speed
        look_at(Vector3(player.global_position.x, global_position.y, player.global_position.z))
    else:
        velocity.x = move_toward(velocity.x, 0.0, move_speed * delta * 3.0)
        velocity.z = move_toward(velocity.z, 0.0, move_speed * delta * 3.0)
    if not is_on_floor():
        velocity.y -= 9.8 * delta
    move_and_slide()
    if distance < 2.4 and attack_timer <= 0.0:
        attack_timer = 1.0
        if player.has_method("receive_damage"):
            player.receive_damage(8)

func take_damage(amount: int) -> void:
    health -= amount
    if health <= 0:
        queue_free()
