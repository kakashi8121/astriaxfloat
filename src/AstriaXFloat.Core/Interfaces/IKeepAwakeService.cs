namespace AstriaXFloat.Core.Interfaces;

public interface IKeepAwakeService
{
    bool IsKeepAwakeActive { get; }
    void SetKeepAwake(bool active);
    void Toggle();
}
