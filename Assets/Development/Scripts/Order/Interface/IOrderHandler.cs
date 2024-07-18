namespace Packing.Gameplay
{
    public interface IOrderHandler
    {
        bool VerifyOrder();
        void RevelOrder();
        void HideOrder();
        void CallOrder();
       
    }
} 

