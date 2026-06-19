namespace EBL.FIG.Process.Identity.Application.Dto.Response.Dashboard;

public class ChartItemResponse
{
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }

    public ChartItemResponse() { }

    public ChartItemResponse(string label, int count)
    {
        Label = label;
        Count = count;
    }
}
