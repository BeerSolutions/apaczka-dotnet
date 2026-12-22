namespace BeerSolutions.Apaczka;

/// <summary>
/// <see cref="Template"/> goes to logs and exceptions; <see cref="Route"/> may contain a waybill number and must not.
/// </summary>
internal sealed class Endpoint
{
    public Endpoint(string template)
    {
        Template = template;
        Route = template;
    }

    public Endpoint(string template, string segment)
    {
        Template = template;
        Route = string.Concat(template.AsSpan(0, template.IndexOf('{')), segment, "/");
    }

    public string Template { get; }

    public string Route { get; }
}
