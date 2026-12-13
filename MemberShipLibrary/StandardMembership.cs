namespace MembershipLibrary
{
    public class StandardMembership : MemberShip
    {
        public StandardMembership(
            string ClientName, 
            DateTime StartDate, 
            DateTime EndDate, 
            decimal BasePrice) : 
            base(
                clientName : ClientName, 
                startDate : StartDate,
                endDate : EndDate,
                basePrice : BasePrice)
        {
            FinalPrice = CalculateFinalPrice();
        }
        public override decimal CalculateFinalPrice()
        {
            const int number = 500;

            return (BasePrice * (EndDate - StartDate).Days) + number;
        }
    }
}
