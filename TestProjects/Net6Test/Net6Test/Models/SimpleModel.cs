namespace Net6Test.Models
{
    public class SimpleModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Type { get; set; }
    }

    public class SmpModel
    {
        public int Id { get; set; }
        public string Key {  get; set; }
        public int Attemp { get; set; } = 1;
        public override string ToString()
        {
            return $"{Id} - {Key} - {Attemp}";
        }
    }
}
