using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LinqExamplesController : ControllerBase
    {
        private static readonly List<int> Numbers = Enumerable.Range(1, 100).ToList();
        private static readonly List<string> Words = new()
        {
            "apple", "banana", "cherry", "date", "elderberry",
            "fig", "grape", "honeydew", "kiwi", "lemon",
            "mango", "nectarine", "orange", "papaya", "quince"
        };

        // LINQ Example 1: Range and Repeat
        [HttpGet("sequences")]
        public IActionResult GetSequences()
        {
            var range = Enumerable.Range(1, 10).ToList();
            var repeated = Enumerable.Repeat("LINQ", 5).ToList();
            var evenNumbers = Enumerable.Range(1, 20).Where(n => n % 2 == 0).ToList();
            
            return Ok(new
            {
                Range = range,
                Repeated = repeated,
                EvenNumbers = evenNumbers
            });
        }

        // LINQ Example 2: SequenceEqual - Compare sequences
        [HttpGet("sequence-comparison")]
        public IActionResult CompareSequences()
        {
            var list1 = new List<int> { 1, 2, 3, 4, 5 };
            var list2 = new List<int> { 1, 2, 3, 4, 5 };
            var list3 = new List<int> { 5, 4, 3, 2, 1 };
            
            return Ok(new
            {
                List1EqualsLis2 = list1.SequenceEqual(list2),
                List1EqualsLis3 = list1.SequenceEqual(list3),
                List1EqualsLis3Sorted = list1.SequenceEqual(list3.OrderBy(x => x))
            });
        }

        // LINQ Example 3: Contains and index operations
        [HttpGet("word-operations")]
        public IActionResult WordOperations([FromQuery] string searchTerm = "apple")
        {
            var contains = Words.Contains(searchTerm, StringComparer.OrdinalIgnoreCase);
            var index = Words.FindIndex(w => w.Equals(searchTerm, StringComparison.OrdinalIgnoreCase));
            var wordsStartingWith = Words.Where(w => w.StartsWith(searchTerm[0])).ToList();
            
            return Ok(new
            {
                SearchTerm = searchTerm,
                Contains = contains,
                Index = index,
                WordsStartingWithSameLetter = wordsStartingWith
            });
        }

        // LINQ Example 4: Partition operations - Chunk
        [HttpGet("chunked-numbers")]
        public IActionResult GetChunkedNumbers([FromQuery] int chunkSize = 10)
        {
            var chunked = Numbers.Chunk(chunkSize).Select((chunk, index) => new
            {
                ChunkNumber = index + 1,
                Numbers = chunk.ToList(),
                Sum = chunk.Sum(),
                Average = chunk.Average()
            }).ToList();
            
            return Ok(chunked);
        }

        // LINQ Example 5: Reverse
        [HttpGet("reversed")]
        public IActionResult GetReversed()
        {
            var reversedNumbers = Numbers.Take(10).Reverse().ToList();
            var reversedWords = Words.Take(5).Reverse().ToList();
            
            return Ok(new
            {
                OriginalNumbers = Numbers.Take(10).ToList(),
                ReversedNumbers = reversedNumbers,
                OriginalWords = Words.Take(5).ToList(),
                ReversedWords = reversedWords
            });
        }

        // LINQ Example 6: Empty and DefaultIfEmpty
        [HttpGet("empty-handling")]
        public IActionResult HandleEmpty()
        {
            var emptyList = Enumerable.Empty<int>();
            var withDefault = emptyList.DefaultIfEmpty(42).ToList();
            var nonEmptyWithDefault = new List<int> { 1, 2, 3 }.DefaultIfEmpty(42).ToList();
            
            return Ok(new
            {
                EmptyList = emptyList.ToList(),
                EmptyWithDefault = withDefault,
                NonEmptyWithDefault = nonEmptyWithDefault
            });
        }

        // LINQ Example 7: Mathematical operations
        [HttpGet("math-operations")]
        public IActionResult MathOperations()
        {
            var first20 = Numbers.Take(20).ToList();
            
            return Ok(new
            {
                Numbers = first20,
                Sum = first20.Sum(),
                Average = Math.Round(first20.Average(), 2),
                Min = first20.Min(),
                Max = first20.Max(),
                Count = first20.Count,
                EvenCount = first20.Count(n => n % 2 == 0),
                OddCount = first20.Count(n => n % 2 != 0),
                SumOfSquares = first20.Sum(n => n * n),
                Product = first20.Take(5).Aggregate(1, (acc, n) => acc * n)
            });
        }

        // LINQ Example 8: String operations with LINQ
        [HttpGet("string-analysis")]
        public IActionResult StringAnalysis()
        {
            var analysis = new
            {
                TotalWords = Words.Count,
                ShortWords = Words.Where(w => w.Length <= 5).ToList(),
                LongWords = Words.Where(w => w.Length > 7).ToList(),
                AverageLength = Math.Round(Words.Average(w => w.Length), 2),
                LongestWord = Words.OrderByDescending(w => w.Length).First(),
                ShortestWord = Words.OrderBy(w => w.Length).First(),
                WordsByLength = Words.GroupBy(w => w.Length)
                    .Select(g => new { Length = g.Key, Count = g.Count(), Words = g.ToList() })
                    .OrderBy(x => x.Length)
                    .ToList(),
                AlphabeticallySorted = Words.OrderBy(w => w).ToList()
            };
            
            return Ok(analysis);
        }

        // LINQ Example 9: Conditional aggregation
        [HttpGet("conditional-stats")]
        public IActionResult ConditionalStats()
        {
            var stats = new
            {
                SumOfEvens = Numbers.Where(n => n % 2 == 0).Sum(),
                SumOfOdds = Numbers.Where(n => n % 2 != 0).Sum(),
                CountDivisibleBy5 = Numbers.Count(n => n % 5 == 0),
                CountDivisibleBy10 = Numbers.Count(n => n % 10 == 0),
                AverageOfMultiplesOf3 = Math.Round(Numbers.Where(n => n % 3 == 0).Average(), 2),
                NumbersEndingIn5 = Numbers.Where(n => n % 10 == 5).ToList(),
                PerfectSquares = Numbers.Where(n => Math.Sqrt(n) == (int)Math.Sqrt(n)).ToList()
            };
            
            return Ok(stats);
        }

        // LINQ Example 10: Complex transformations
        [HttpGet("transformations")]
        public IActionResult Transformations()
        {
            var transformations = new
            {
                NumberToWords = Numbers.Take(10).Select(n => new
                {
                    Number = n,
                    IsEven = n % 2 == 0,
                    Square = n * n,
                    Cube = n * n * n,
                    IsPrime = IsPrime(n)
                }).ToList(),
                
                WordTransforms = Words.Take(5).Select(w => new
                {
                    Original = w,
                    Uppercase = w.ToUpper(),
                    Reversed = new string(w.Reverse().ToArray()),
                    Length = w.Length,
                    FirstLetter = w.First(),
                    LastLetter = w.Last()
                }).ToList()
            };
            
            return Ok(transformations);
        }

        // LINQ Example 11: Set operations demonstration
        [HttpGet("set-operations")]
        public IActionResult SetOperations()
        {
            var set1 = Enumerable.Range(1, 20).ToList();
            var set2 = Enumerable.Range(10, 20).ToList();
            
            return Ok(new
            {
                Set1 = set1,
                Set2 = set2,
                Union = set1.Union(set2).OrderBy(n => n).ToList(),
                Intersect = set1.Intersect(set2).OrderBy(n => n).ToList(),
                Except_Set1MinusSet2 = set1.Except(set2).OrderBy(n => n).ToList(),
                Except_Set2MinusSet1 = set2.Except(set1).OrderBy(n => n).ToList(),
                SymmetricDifference = set1.Except(set2).Union(set2.Except(set1)).OrderBy(n => n).ToList()
            });
        }

        // LINQ Example 12: Custom comparisons and conversions
        [HttpGet("fibonacci")]
        public IActionResult Fibonacci([FromQuery] int count = 15)
        {
            var fibonacci = GenerateFibonacci(count);
            
            return Ok(new
            {
                Count = count,
                Sequence = fibonacci,
                Sum = fibonacci.Sum(),
                EvenNumbers = fibonacci.Where(n => n % 2 == 0).ToList(),
                OddNumbers = fibonacci.Where(n => n % 2 != 0).ToList(),
                Ratios = fibonacci.Skip(1).Zip(fibonacci, (current, previous) => 
                    new { 
                        Current = current, 
                        Previous = previous, 
                        Ratio = previous != 0 ? Math.Round((double)current / previous, 4) : 0 
                    }).ToList()
            });
        }

        // Helper method to generate Fibonacci sequence
        private static List<long> GenerateFibonacci(int count)
        {
            var fibonacci = new List<long> { 0, 1 };
            for (int i = 2; i < count; i++)
            {
                fibonacci.Add(fibonacci[i - 1] + fibonacci[i - 2]);
            }
            return fibonacci.Take(count).ToList();
        }

        // Helper method to check if a number is prime
        private static bool IsPrime(int number)
        {
            if (number < 2) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;
            
            for (int i = 3; i <= Math.Sqrt(number); i += 2)
            {
                if (number % i == 0) return false;
            }
            return true;
        }
    }
}
