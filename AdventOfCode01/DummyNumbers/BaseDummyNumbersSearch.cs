using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode01.DummyNumbers;

public abstract class BaseDummyNumbersSearch
{
    public abstract bool IsDummyNumber(long number);

    public long GetDummyNumbersSum(Interval interval)
    {
        long sum = 0;
        for (var i = interval.Start; i <= interval.End; ++i)
        {
            if (IsDummyNumber(i))
            {
                sum += i;
            }
        }

        return sum;
    }
}