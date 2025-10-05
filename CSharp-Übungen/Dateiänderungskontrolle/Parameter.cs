using clics.Batch.Core.ParameterList;

namespace Dateiänderungskontrolle
{
    internal class Parameter : ParameterListBase
    {
        [FromParameter(0)] public string HalloText { get; set; }
    }
}