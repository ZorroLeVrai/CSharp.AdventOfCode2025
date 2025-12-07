using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode01;

public class ReadSafeInput
{
    public IEnumerable<string> Lines { get; }

    public ReadSafeInput(string filePath)
    {
        Lines = File.ReadAllLines(filePath);
    }
}
