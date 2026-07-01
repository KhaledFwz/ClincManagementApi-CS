namespace ClincManagementApi.Models
{
    public class Medicine
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }


        public ICollection<Presciption> Presciption { get; set; } = new List<Presciption>();
    }
}
