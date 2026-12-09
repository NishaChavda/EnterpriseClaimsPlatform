namespace Claims.API.Diagnostics
{
    public class SingletonService
    {
        public Guid InstanceId { get; } = Guid.NewGuid();
    }

    public class ScopedService
    {
        public Guid InstanceId { get; } = Guid.NewGuid();
    }

    public class TransientService
    {
        public Guid InstanceId { get; } = Guid.NewGuid();
    }
}
