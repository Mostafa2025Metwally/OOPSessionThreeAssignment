using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSessionThreeAssignment.Part_2_Practical
{
    internal class Driver
    {
        private string _driverId;
        private string _fullName;
        private string _phoneNumber;

        public string DriverId
        {
            get
            {
                return _driverId;
            }
            set
            {
                _driverId = value;
            }
        }

        public string FullName
        {
            get
            {
                return _fullName;
            }
            set
            {
                _fullName = value;
            }
        }

        public string PhoneNumber
        {
            get
            {
                return _phoneNumber;
            }
            set
            {
                _phoneNumber = value;
            }
        }
    }
}
