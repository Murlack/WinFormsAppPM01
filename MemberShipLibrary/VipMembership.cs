namespace MembershipLibrary
{
    public class VipMembership : MemberShip
    {
        public bool HasPersonalTrainer;
        public bool Vip;
        public VipMembership(
            string ClientName = "VIP",
            DateTime StartDate = default,
            DateTime EndDate = default,
            decimal BasePrice = 1,
            bool hasPersonalTrainer = false,
            bool UserVip = false) :
            base(
                clientName: ClientName,
                startDate: StartDate,
                basePrice: BasePrice,
                userVip: UserVip,
                endDate: EndDate)
        {
            HasPersonalTrainer = hasPersonalTrainer;
            Vip = UserVip;
            FinalPrice = CalculateFinalPrice();
        }
        public override decimal CalculateFinalPrice()
        {
            const int number = 500;

            decimal FinalPrice = (BasePrice * (EndDate - StartDate).Days) + number;

            FinalPrice += (HasPersonalTrainer) ? 3000 : 0;

            return (FinalPrice < 1)? 0: FinalPrice;
        }
    }
}
