namespace AdventOfCode.Day_1
{
    public class SafeCounter
    {
        private int _startingNumber = 50;
        private int _maxNumber = 99;
        private int _minNumber = 0;

        private int _currentNumber;

        private int _countOfZeros = 0;

        public SafeCounter()
        {
            _currentNumber = _startingNumber;
        }

        public void Run()
        {
            var filePath = "Day_1/input.txt";
            var rotations = File.ReadAllLines(filePath);

            Console.WriteLine($"The dial starts by pointing at {_startingNumber}");
            foreach (var rotation in rotations)
            {
                var result = RotationStringToInt(rotation);
                Rotate(result);
                Console.WriteLine($"The dial is rotated {rotation} to point at {_currentNumber}.");
            }
            Console.WriteLine($"Number of Zeros: {_countOfZeros}");
        }

        public int RotationStringToInt(string rotation)
        {
            var direction = rotation[0];
            switch (direction)
            {
                case 'L':
                    return -int.Parse(rotation[1..]);
                case 'R':
                    return int.Parse(rotation[1..]);
                default:
                    throw new ArgumentException("Invalid rotation direction");
            }
        }

        public int Rotate(int rotation)
        {
            var simplifiedRotation = rotation % (_maxNumber + 1);
            _currentNumber += simplifiedRotation;

            if (_currentNumber > _maxNumber)
            {
                _currentNumber = _minNumber + (_currentNumber - _maxNumber - 1);
            }
            else if (_currentNumber < _minNumber)
            {
                _currentNumber = _maxNumber - (_minNumber - _currentNumber - 1);
            }

            if (_currentNumber == 0)
            {
                _countOfZeros++;
            }

            return _currentNumber;

        }
    }

}
