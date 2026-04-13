namespace Teste.Entities
{
    public class Laptop : Device
    {
        public override string GetBrandName()
        { 
            return "Apple";
        }

        public string GetModel()
        {
            var isConnected = IsConnected();
            if (isConnected)
                return "Macbook";

            return "Unknow";
        }
    }
}
