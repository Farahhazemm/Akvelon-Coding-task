using FizzBuzz;

string input = @"Farah is studying Csharp and learning .NET ,She updates her CV and applies for jobs";
FizzBuzzDetector detector = new FizzBuzzDetector();

FizzBuzzResult result = detector.getOverlappings(input);

Console.WriteLine("result => ");
Console.WriteLine(result._Result);

Console.WriteLine("Count =>  " + result._Count);