using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsAppPM01.Classes
{
    public class VipMembership : MemberShip
    {
        public bool HasPersonalTrainer;
        public bool Vip;
        public VipMembership(
            string ClientName = "default",
            DateTime StartDate = default,
            decimal BasePrice = 100,
            bool hasPersonalTrainer = true,
            bool UserVip = true) :
            base(
                clientName: ClientName,
                startDate: StartDate,
                basePrice: BasePrice,
                userVip: UserVip)
        {
            HasPersonalTrainer = hasPersonalTrainer;
            Vip = UserVip;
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
