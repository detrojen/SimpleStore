using System.ComponentModel.DataAnnotations;

namespace SimpleStore.Entities;
public class Product
{
    public int productId {get;set;}
    [Range(10,100)]
    public int price {get;set;}

    public int stock {get;set;}
    [Required]
    // [AllowedValues("Fashion", "Electronics", "Watch")]
    public string category {get;set;}
    [Required]
    [MinLength(3, ErrorMessage ="name should be 3 char long")]
    [MaxLength(10, ErrorMessage ="name should be not containg more then 10 char long")]
    public string name {get;set;}
}