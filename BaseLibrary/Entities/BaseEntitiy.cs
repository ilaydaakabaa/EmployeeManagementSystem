

using System.Text.Json.Serialization;

namespace BaseLibrary.Entities
{
    public  class BaseEntitiy
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        [JsonIgnore]  //Relationsship : One to Many    
        public List<Employee>? Employees { get; set; }
    }
}
