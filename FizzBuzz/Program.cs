using FizzBuzz;

string input = @"Mary had a little lamb
Little lamb, little lamb
Mary had a little lamb
It's fleece was white as snow";
FizzBuzzDetector detector = new FizzBuzzDetector();

FizzBuzzResult result = detector.getOverlappings(input);

Console.WriteLine("result => ");
Console.WriteLine(result._Result);

Console.WriteLine("Count =>  " + result._Count);