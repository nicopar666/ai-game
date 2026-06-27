namespace SceneRefactor
{
    /// <summary>
    /// Extensibility hook: add new processors by implementing this interface
    /// and registering them in <see cref="SceneRefactorRunner"/>.
    /// </summary>
    public interface ISceneRefactorProcessor
    {
        string Key { get; }
        string Name { get; }
        string Description { get; }
        void Process(SceneRefactorContext context);
    }
}
