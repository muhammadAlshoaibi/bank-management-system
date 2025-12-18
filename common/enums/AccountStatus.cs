using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Management_System.common.enums
{
    internal class AccountStatus
    {
        public enum Accountstatus
        {
            admin=1,
            teller=2,
            manager=3,
            viewer=4
        }
    }
}
