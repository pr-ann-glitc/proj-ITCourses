

namespace Domain
{
    public class StudentsPaymentDetails
    {
        public int StudentsPaymentDetailsID { get; set; }


        public string CardNumber { get; set; } // формат: XXXX-XXXX-XXXX-****
        public DateOnly ExpirationDate { get; set; }
        public int CVV { get; set; }
        public SubscriptionStatus SubscriptionStatus { get; set; }
        public virtual Student Student { get; set; }
        public int StudentID { get; set; }
    }
}
