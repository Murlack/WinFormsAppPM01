using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsAppPM01.Classes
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

        public MemberShip(bool userStandart = false, bool userVip = false, string clientName = "default", DateTime startDate = default, decimal basePrice = 10000)
        {
            if (startDate == default)
            {
                startDate = DateTime.Today;
            }
            else
            {
                StartDate = startDate;
            }

            id = Id++;
            ClientName = clientName;
            BasePrice = basePrice;
        }
        public abstract decimal CalculateFinalPrice();
    }
}
