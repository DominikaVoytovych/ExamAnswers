using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet3;

public class BankAccount
{
    private decimal _balance;

    public decimal Balance
    {
        get => _balance;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Баланс не може бути від'ємним.");
            }

            _balance = value;
        }
    }

    public BankAccount(decimal initialBalance = 0)
    {
        // Присвоєння через властивість гарантує валідацію і при створенні об'єкта
        Balance = initialBalance;
    }
}
