namespace MembershipLibrary
{
    public class StandardMembership : MemberShip
    {
        public StandardMembership(
            string ClientName, 
            DateTime StartDate, 
            decimal BasePrice) : 
            base(
                clientName : ClientName, 
                startDate : StartDate,
                basePrice : BasePrice)
        { }
        public override decimal CalculateFinalPrice()
        {
            const int number = 500;

            return (this.BasePrice * (DateTime.Today - this.StartDate).Days) + number;
        }
    }
}
