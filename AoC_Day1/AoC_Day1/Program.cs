// Solution to the day 1 puzzle for Advent of Code 2025

int startingDial = 50; // This is what the dial starts at
int password = 0; // This will hold the final password value
int distance = 0;
int i = 0;

string direction;


// Extract L or R as the first chars for direction

// Extract the distance as the remaining chars

// Reads the input.txt file
string filePath = Path.Combine(Environment.CurrentDirectory, "input.txt");
string[] input = File.ReadAllLines(filePath);
foreach (var line in input)
{
    if (string.IsNullOrWhiteSpace(line) || line.Length < 2)
        continue;

    // Take the first character as direction
    char directionChar = line[0];

    // Take the remainder as distance
    if (int.TryParse(line.Substring(1), out int lineDistance))
    {
        direction = directionChar.ToString();
        distance = lineDistance;

        if (direction == "R")
        {

            i = 0;
            while (i < lineDistance)
            {
                startingDial += 1; // Adding 1 as I want to track each tick and check if its equal to 0
                startingDial = (startingDial + 100) % 100;
                i++;

                if (startingDial == 0)
                {
                    password++;
                    Console.WriteLine(password);
                }
            }
        }
        else
        {
            i = 0;
            while (i < lineDistance)
            {
                startingDial -= 1; // Subtracting 1 as I want to track each tick and check if its equal to 0
                startingDial = (startingDial + 100) % 100;
                i++;

                if (startingDial == 0)
                {
                    password++;
                    Console.WriteLine(password);
                }
            }

        }

    }


}

