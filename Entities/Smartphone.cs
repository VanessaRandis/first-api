namespace Teste.Entities
{
    public class Smartphone : Device
    {
        public string BrandName()
        {
            return "Samsung";
        }

        public override string GetBrandName()
        {
            return "sucesso";
        }
    }
}
