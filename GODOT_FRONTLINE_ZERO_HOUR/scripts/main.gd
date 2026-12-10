extends Node3D

const PlayerScript = preload("res://scripts/player.gd")
const EnemyScript = preload("res://scripts/enemy.gd")
const HudScript = preload("res://scripts/hud.gd")

func _ready() -> void:
    _build_world()
    var player = CharacterBody3D.new()
    player.name = "Player"
    player.set_script(PlayerScript)
    player.position = Vector3(0, 1.0, 12)
    add_child(player)
    player.add_to_group("player")
    for i in range(5):
        var enemy = CharacterBody3D.new()
        enemy.name = "Hostile_%02d" % (i + 1)
        enemy.set_script(EnemyScript)
        enemy.position = Vector3(-12.0 + float(i) * 6.0, 1.0, -10.0 - float(i % 2) * 5.0)
        add_child(enemy)
    var hud = CanvasLayer.new()
    hud.set_script(HudScript)
    add_child(hud)

func _build_world() -> void:
    var world_env = WorldEnvironment.new()
    var env = Environment.new()
    env.background_mode = Environment.BG_SKY
    env.sky = Sky.new()
    env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
    env.ambient_light_color = Color(0.52, 0.60, 0.68)
    env.ambient_light_energy = 0.7
    world_env.environment = env
    add_child(world_env)
    var sun = DirectionalLight3D.new()
    sun.rotation_degrees = Vector3(-48, -32, 0)
    sun.light_energy = 1.15
    sun.shadow_enabled = true
    add_child(sun)
    _add_box("Ground", Vector3(0, -0.5, 0), Vector3(70, 1, 70), Color(0.20, 0.25, 0.22))
    _add_box("NorthWall", Vector3(0, 2, -34), Vector3(70, 4, 1), Color(0.30, 0.32, 0.31))
    _add_box("SouthWall", Vector3(0, 2, 34), Vector3(70, 4, 1), Color(0.30, 0.32, 0.31))
    _add_box("WestWall", Vector3(-34, 2, 0), Vector3(1, 4, 70), Color(0.30, 0.32, 0.31))
    _add_box("EastWall", Vector3(34, 2, 0), Vector3(1, 4, 70), Color(0.30, 0.32, 0.31))
    for i in range(12):
        var x = -20.0 + float((i * 7) % 40)
        var z = -22.0 + float((i * 11) % 42)
        _add_box("Cover_%02d" % i, Vector3(x, 0.8, z), Vector3(2.6, 1.6, 2.2), Color(0.34, 0.29, 0.21))
    _add_box("CommandBuilding", Vector3(0, 2.0, -22), Vector3(12, 4, 7), Color(0.25, 0.29, 0.28))
    _add_box("CommandRoof", Vector3(0, 4.2, -22), Vector3(13, 0.4, 8), Color(0.16, 0.20, 0.19))

func _add_box(object_name: String, at: Vector3, dimensions: Vector3, tint: Color) -> void:
    var body = StaticBody3D.new()
    body.name = object_name
    body.position = at
    var mesh_instance = MeshInstance3D.new()
    var mesh = BoxMesh.new()
    mesh.size = dimensions
    mesh_instance.mesh = mesh
    var material = StandardMaterial3D.new()
    material.albedo_color = tint
    material.roughness = 0.92
    mesh_instance.material_override = material
    body.add_child(mesh_instance)
    var collision = CollisionShape3D.new()
    var shape = BoxShape3D.new()
    shape.size = dimensions
    collision.shape = shape
    body.add_child(collision)
    add_child(body)
