using System;

// This program checks if a given number of new flowers can be planted in a flowerbed without violating the rule that no two flowers can be adjacent to each other.
Console.Write("Enter the number of plots: ");
int size = Convert.ToInt32(Console.ReadLine());

// Initialize the flowerbed array with the specified size
int[] flowerbed = new int[size];

// Prompt the user to enter the values for each plot in the flowerbed
Console.WriteLine("Enter the flowerbed values using 0 or 1:");

// 0 represents an empty plot, and 1 represents a plot with a flower
for (int i = 0; i < size; i++)
{
    // Prompt the user to enter the value for each plot
    Console.Write($"Plot {i}: ");
    flowerbed[i] = Convert.ToInt32(Console.ReadLine());
}

// Prompt the user to enter the number of new flowers they want to plant
Console.Write("Enter the number of new flowers to plant: ");
int n = Convert.ToInt32(Console.ReadLine());

// Call the CanPlaceFlowers function to check if the new flowers can be planted
bool result = CanPlaceFlowers(flowerbed, n);

// Output the result to the console
Console.WriteLine("Output: " + result);

// Function to check if n new flowers can be planted in the flowerbed
static bool CanPlaceFlowers(int[] flowerbed, int n)
{
    // Initialize a counter for the number of flowers planted
    int flowersPlanted = 0;

    // Iterate through each plot in the flowerbed
    for (int i = 0; i < flowerbed.Length; i++)
    {
        bool leftIsEmpty =
            i == 0 || flowerbed[i - 1] == 0;

        bool currentIsEmpty =
            flowerbed[i] == 0;

        bool rightIsEmpty =
            i == flowerbed.Length - 1 ||
            flowerbed[i + 1] == 0;

        if (leftIsEmpty && currentIsEmpty && rightIsEmpty)
        {
            flowerbed[i] = 1;
            flowersPlanted++;

            if (flowersPlanted >= n)
            {
                return true;
            }
        }
    }

    return flowersPlanted >= n;
}