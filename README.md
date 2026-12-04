# FizzBuzz Coding Task

A C# implementation of the FizzBuzz word replacement task.

## What it does

`FizzBuzzDetector.getOverlappings(string input)` walks through the input text, counts every word, and replaces words by their position:

- every 3rd word becomes `Fizz`
- every 5th word becomes `Buzz`
- every 15th word becomes `FizzBuzz`

Everything else is kept as it is. Punctuation and spaces stay in place, and only letters and digits count as part of a word.

It returns a `FizzBuzzResult` with the new text (`_Result`) and the number of words that were replaced (`_Count`).

## Approach

One pass over the string using two pointers. `r` scans forward; when it reaches a letter or digit it marks the word start in `l` and keeps moving `r` until the word ends, so each word is taken as one unit and the punctuation between words is copied through untouched. Words are counted with a single counter, and the replacement is chosen by checking `% 15` first, then `% 3` and `% 5`.

Time complexity is O(n), and space is O(n) for the output string.

## How to run

```
dotnet run --project FizzBuzz
```

The input text is set in `Program.cs`.

## How to run the tests

```
dotnet test
```

The tests in `FizzBuzzDetectorTests` cover the 3rd, 5th and 15th word cases and punctuation preservation.

## Requirements

.NET 10 SDK
