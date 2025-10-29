namespace PrivateEntityApp.Models;

public class City
{
    public int Id { get; set; }
    public string Name { get; set; }
    
    //Navigation property
    public ICollection<PrivateEntity> PrivateEntities { get; set; } = new List<PrivateEntity>();
}