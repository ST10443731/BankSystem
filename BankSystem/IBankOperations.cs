using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    interface IBankOperations
    {
        void Deposit(double amount);
        void Withdraw(double amount);
        void CheckBalance();
    }
}
