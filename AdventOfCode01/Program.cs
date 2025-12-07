// See https://aka.ms/new-console-template for more information

using AdventOfCode01.Solutions;

//const string FILE_PATH = "InputTest.txt";
const string FILE_PATH = "InputDay2.txt";

var solutionFinder = new SolutionFinder2Bis(FILE_PATH);

Console.WriteLine("Result: {0}", solutionFinder.GetResult());
