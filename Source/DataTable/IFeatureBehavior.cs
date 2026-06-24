namespace C42.DataTable;

public interface IFeatureBehavior
{
    DataGridFeature Feature { get; }

    void Enable();
    void Disable();
}
