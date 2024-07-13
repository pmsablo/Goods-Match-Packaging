namespace Packing.Gameplay
{
    public interface IOrderHandler
    {
        void VerifyOrder();
        void RevelOrder();
        void HideOrder();
        void CallOrder();
    }
} 

