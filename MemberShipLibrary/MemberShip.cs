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
        private DateTime _startDate;
        public DateTime StartDate {
            get {
                return _startDate;
            }
            set {
                if (value.Year <= DateTime.Today.Year || (value.Day < 0 || value.Day > 32) || (value.Month > 12 || value.Month < 0))
                {
                    _startDate = value;
                }
                else
                {
                    throw new ArgumentException($"то что вы ввели ->{value}<-");
                }
            }
        }
        private DateTime _endDate;
        public DateTime EndDate
        {
            get
            {
                return _endDate;
            }
            set
            {
                if (value.Year <= DateTime.Today.Year || (value.Day < 0 || value.Day > 32) || (value.Month > 12 || value.Month < 0))
                {
                    _endDate = value;
                }
                else
                {
                    throw new ArgumentException($"то что вы ввели ->{value}<-");
                }
            }
        }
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

        private bool FindSpace(string str)
        {
            foreach (var item in str)
            {
                if (item == ' ')
                {
                    return true;
                }
            }
            return false;
        }

        public MemberShip(
            bool userStandart = false, 
            bool userVip = false, 
            string clientName = "default", 
            DateTime startDate = default, 
            DateTime endDate = default, 
            decimal basePrice = 0,
            decimal finalPrice = 0)
        {
            if (startDate == default && endDate == default)
            {
                startDate = DateTime.Today;
                endDate = DateTime.Today;
            }
            else
            {
                StartDate = startDate;
                EndDate = endDate;
            }

            id = Id++;
            ClientName = clientName;
            BasePrice = basePrice;
            FinalPrice = finalPrice;
        }
        public abstract decimal CalculateFinalPrice();
    }
}
