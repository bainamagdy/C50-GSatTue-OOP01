namespace C50_GSatTue_OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region  Q01
            //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            // The value is copied, not the reference. Modifying the copied variable does not affect the original variable.            

            //b) What happens when a Customer variable is copied into another variable and one variable modifies the object
            //It is a reference type, so the reference is copied.Both variables refer to the same object in the heap. Modifying the object through one variable affects the same object seen by the other variable
            #endregion
        }
    }
}
