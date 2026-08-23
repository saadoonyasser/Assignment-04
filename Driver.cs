using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Trying
{
    public class Driver
    {
        private string driverId;
        private string fullName;
        private string phoneNumber;
        public Driver(string driverId , string fullName , string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
        public string DriverId
        {
            get
            {
                return driverId;
            }
            set
            {
                if(!string.IsNullOrWhiteSpace(value) && !string.IsNullOrEmpty(value))
                    driverId = value;
            }
        }
        public string FullName
        {
            get
            {
                return fullName;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrEmpty(value))
                    fullName = value;
            }
        }
        public string PhoneNumber
        {
            get
            {
                return phoneNumber;
            }
            set
            {
                if ((!string.IsNullOrWhiteSpace(value) && !string.IsNullOrEmpty(value)))
                    phoneNumber = value;
            }
        }
    }
}
