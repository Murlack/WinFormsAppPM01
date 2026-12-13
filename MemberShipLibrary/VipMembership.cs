namespace MembershipLibrary
{
    public class VipMembership : MemberShip
    {
        public bool HasPersonalTrainer;
        public bool Vip;
        public VipMembership(
            string ClientName,
            DateTime StartDate,
            DateTime EndDate,
            decimal BasePrice,
            bool hasPersonalTrainer,
            bool UserVip) :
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

            decimal FinalPrice = (this.BasePrice * (DateTime.Today - this.StartDate).Days) + number;

            FinalPrice += (HasPersonalTrainer) ? 3000 : 0;

            return FinalPrice;
        }
    }
}
