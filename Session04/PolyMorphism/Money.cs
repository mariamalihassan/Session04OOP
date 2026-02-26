using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session04.PolyMorphism
{
	internal class Money
	{
		public decimal Amount {  get; set; }
		public string Currency { get; set; }

		public Money(decimal amount , string currency)
		{
			Amount = amount;
			Currency = currency;

		}

		public override string ToString()
		{
			return $"{Amount} {Currency}";
		}

		//operator overloading

		public static Money operator +(Money left ,Money right)
		{
			if(left.Currency != right.Currency)
				throw new InvalidOperationException("Cannot add money with different currencies");

			return new Money(left.Amount + right.Amount, left.Currency);
		}
	}
}
