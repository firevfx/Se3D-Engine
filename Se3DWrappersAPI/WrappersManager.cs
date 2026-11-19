
public abstract class Se3DScript : Se3DScriptDefinition
{
    public ObjectWrappers Object { get; } = new ObjectWrappers();
    public CollisionWrappers Collision { get; } = new CollisionWrappers();
    public PhysicsWrappers Physics { get; } = new PhysicsWrappers();
    public CameraWrappers Camera { get; private set; }

    void Se3DScriptDefinition.InitSystems(Se3DSystems systems)
    {
        Camera = new CameraWrappers(systems.Camera);
        PhysicsWorld.Set(systems.PhysicsWorld);
    }
    
    public virtual void Start() { }
    public virtual void Update(float deltaTime) { }

}
