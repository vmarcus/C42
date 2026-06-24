using System.Collections.ObjectModel;

namespace C42.Services;

public interface IPreviewDataProvider
{
    ObservableCollection<T> GetCollection<T>(PreviewDataSet dataSet);
}
