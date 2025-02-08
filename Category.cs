using System.ComponentModel.DataAnnotations;

public class Category
{
    [Key]
    public int CategoryID { get; set; }

    public string? Name { get; set; }

    // Navigation property to businesses in this category
}
