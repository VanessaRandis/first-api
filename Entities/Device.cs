namespace Teste.Entities
{
    public abstract class Device
    {
        protected bool IsConnected() => true;

        public abstract string GetBrandName();
    }
}
