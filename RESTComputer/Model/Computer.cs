namespace RESTComputer.Model
{
    public class Computer
    {
        public int ID { get; set; }
        public string? Model { get; set; }
        public int Price { get; set; }
        
        public override string ToString()
        {
            return $"ID: {ID}, Model: {Model}, Price: {Price}";
        }
    }
}
