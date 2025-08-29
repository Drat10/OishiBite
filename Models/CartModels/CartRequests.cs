namespace OishiBite.Models.CartModels
{
        public class CartUpdateRequest
        {
            public int M_Id { get; set; }
            public int Quantity { get; set; }
        }

        // Used when removing an item from the cart
        public class CartRemoveRequest
        {
            public int M_Id { get; set; }
        }
    }