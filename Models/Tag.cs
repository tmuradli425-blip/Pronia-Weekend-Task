using Pronia_Weekend_Task.Models.Common;

namespace Pronia_Weekend_Task.Models
{
    public class Tag: BaseEntity
    {
       public string Name { get; set; }
       public List < Product > Products { get; set; }
    }
}
