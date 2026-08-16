namespace Assignment4_OOP
{
    public class Driver
    {
        public string Name { get; set; }

        public Driver(string name)
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Unknown" : name;
        }
    }
}