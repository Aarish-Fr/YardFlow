Console.Write("Container Number: ");
string? inputContainerNumber = Console.ReadLine();
Console.Write("Container Size(ft): ");
string? inputContainerSize = Console.ReadLine();
if (!int.TryParse(inputContainerSize, out int parsedContainerSize))
{
    Console.WriteLine("Container size need to be a valid number.");
    return;
}
Console.Write("Container Type: ");
string? inputContainerType = Console.ReadLine();

List<string> errors = ValidateContainer(inputContainerNumber, parsedContainerSize, inputContainerType);

if (errors.Count == 0)
{
    Console.WriteLine("Container Registration is valid.");
}
else
{
    foreach (string error in errors)
    {
        Console.WriteLine($"- {error}");
    }
}


// ==== Container Registration validator ====
static List<string> ValidateContainer(string? containerNumber, int sizeFeet, string? containerType)
{
    List<string> errors = new();

    if (string.IsNullOrWhiteSpace(containerNumber))
    {
        errors.Add("Container number cannot be null or empty spaces.");
    }
    else
    {
        string normalizedNumber = containerNumber.Trim().ToUpperInvariant();

        if (normalizedNumber.Length != 11)
        {
            errors.Add("Container number must be exactly 11 characters long.");
        }
        else
        {
            for (int i = 0; i < 4; i++)
            {
                if (!char.IsAsciiLetter(normalizedNumber[i]))
                {
                    errors.Add("The first four characters of the container number must be letters.");
                    break;
                }
            }

            for (int i = 4; i < 11; i++)
            {
                if (!char.IsAsciiDigit(normalizedNumber[i]))
                {
                    errors.Add("The last seven characters of the container number must be digits.");
                    break;
                }
            }
        }
    }

    bool isValidSize = sizeFeet == 20 || sizeFeet == 40;
    if (!isValidSize)
    {
        errors.Add("Container size must be either 20ft or 40ft.");
    }

    if (string.IsNullOrWhiteSpace(containerType))
    {
        errors.Add("Container type cannot be null or empty spaces.");
    }
    else
    {
        string normalizedType = containerType.Trim();
        bool isValidType =
            string.Equals(normalizedType, "standard", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalizedType, "reefer", StringComparison.OrdinalIgnoreCase);

        if (!isValidType)
        {
            errors.Add("Container type must be either standard or reefer.");
        }
    }

    return errors;
}