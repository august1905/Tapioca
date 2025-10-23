using System.ComponentModel.DataAnnotations;

namespace tapioca.Models;

public class TypingTest
{
    public int Id { get; set; }
    public string? Title { get; set; }


    [DataType(DataType.Date)]
    public DateTime TestTakenDate { get; set; }
    public string? Difficulty { get; set; }
}