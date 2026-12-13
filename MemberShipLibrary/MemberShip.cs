namespace MembershipLibrary
{
    public abstract class MemberShip
    {
        public static int Id { get; set; }
        public int id { get; private set; } // id ClientName StartDate
        private string _clientName;
        public string ClientName {
            get { 
                return _clientName;
            }
            set {
                if (value.Length == 0){
                    throw new ArgumentException($"то что вы ввели ->{value}<-");
                }
                else {
                    _clientName = value;
                }
            } 
        }
        public DateTime StartDate {get; private set;}
        public DateTime EndDate { get; private set; }
        private decimal _basePrice;
        public decimal BasePrice
        {
            get {
                return _basePrice;
            }
            set {
                if (value <= 0)
                {
                    throw new ArgumentException($"то что вы ввели ->{value}<-");
                }
                else {
                    _basePrice = value;
                }
            }
        }
        private decimal _finalPrice;
        public decimal FinalPrice
        {
            get
            {
                return _finalPrice;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException($"то что вы ввели ->{value}<-");
                }
                else
                {
                    _finalPrice = value;
                }
            }
        }

        public MemberShip(
            bool userStandart = false, 
            bool userVip = false, 
            string clientName = "default", 
            DateTime startDate = default, 
            DateTime endDate = default, 
            decimal basePrice = 0)
        {
            if (startDate == default)
                startDate = DateTime.Today;
            else
                StartDate = startDate;

            if (endDate == default)
                endDate = new DateTime(
                    DateTime.Today.Year, 
                    DateTime.Today.Month, 
                    DateTime.Today.Day+1);
            else
                EndDate = endDate;

            id = Id++;
            ClientName = clientName;
            BasePrice = basePrice;
        }
        public abstract decimal CalculateFinalPrice();
    }
}
