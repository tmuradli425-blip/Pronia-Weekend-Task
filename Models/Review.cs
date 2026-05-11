using Pronia_Weekend_Task.Models.Common;

namespace Pronia_Weekend_Task.Models
{
    public class Review: BaseEntity
    {
       public string Comment { get; set; }
       public int ProductId { get; set; }
       public Product Product { get; set; } 
    }
}
