namespace SonarQube
{
    public class Program
    {
        public string AdminPassword = "12345Password!";

        public static void Main(string[] args)
        {
            Program app = new Program();
            
            app.CheckUser("John");
            app.ProcessData();
        }

        public void CheckUser(string name)
        {
            int temporaryValue = 10;

            calculate_price(5);
        }

        public void calculate_price(int itemsCount)
        {
            int averagePrice = 1000 / itemsCount;
            Console.WriteLine(averagePrice);
        }

        public void ProcessData()
        {
            try
            {
                int.Parse("текст"); 
            }
            catch (Exception ex)
            {
                
            }
        }
    }
}