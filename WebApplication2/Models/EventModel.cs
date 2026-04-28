using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models;

public class EventModel
{
    public int Id { get; set; }
    public string Ime { get; set; }
    
    [MinLength(5)]
    [MaxLength(30)]
    public string Lokacija {get; set;}
}