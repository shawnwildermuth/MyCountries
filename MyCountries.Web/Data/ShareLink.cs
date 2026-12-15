namespace MyCountries.Web.Data;

/// <summary>Created only when a user asks to share; the random ID is what appears in the public URL.</summary>
public class ShareLink
{
  public string OwnerId { get; set; } = "";
  public Guid ShareId { get; set; }
}
