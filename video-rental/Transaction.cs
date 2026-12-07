using System;

	namespace video_rental
{
    internal class Transaction
    {
        private int transactionID;
        private int customerID;
        private int inventoryItemID;
        private double total;
        private DateTime dateCheckedOut;
        private DateTime dateDue;
        private bool returned;
        public int TransactionID
        {
            get { return transactionID; }
            set { transactionID = value; }
        }
        public int CustomerID
        {
            get { return customerID; }
            set { customerID = value; }
        }
        public int InventoryItemID
        {
            get { return inventoryItemID; }
            set { inventoryItemID = value; }
        }
        public double Total 
        {
            get { return total; }
            set { total = value; }
        }
        public DateTime DateCheckedOut
        {
            get { return dateCheckedOut; }
            set { dateCheckedOut = value; }
        }
        public DateTime DateDue
        {
            get { return dateDue; }
            set { dateDue = value; }
        }
        public bool Returned 
        { 
            get { return returned; } 
            set { returned = value; } 
        }
    }
}
