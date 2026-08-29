// Check for -r flag to enable product code reading
bool readProductCodes = args.Contains("-r");

if (readProductCodes)
{
    if (Console.IsInputRedirected)
    {
        using StreamReader reader = new(Console.OpenStandardInput(), Console.InputEncoding);
        string pipedData = reader.ReadToEnd();

        if(null != pipedData)
        {
            // Find and extract all product codes (GUIDs) from the input
            List<string> productCodes = new();
            int index = 0;
            
            while ((index = pipedData.IndexOf("{", index)) >= 0)
            {
                index += 1;
                if (index + 36 <= pipedData.Length)
                {
                    string prodCode = pipedData.Substring(index, 36);
                    // Validate it's a proper GUID format (contains hyphens in expected positions)
                    if (prodCode[8] == '-' && prodCode[13] == '-' && prodCode[18] == '-' && prodCode[23] == '-')
                    {
                        productCodes.Add(prodCode);
                    }
                }
            }

            if (productCodes.Count > 0)
            {
                foreach (string code in productCodes)
                {
                    Console.WriteLine(code);
                }
            }
            else
            {
                Console.Error.WriteLine("Could not parse any product codes from the supplied value");
            }
        }
        else
        {
            Console.Error.WriteLine("No data supplied");    
        }
    }
    else
    {
        Console.Error.WriteLine("No piped input detected. Use -r flag with piped input to read product codes.");
    }
}
else
{
    Console.Error.WriteLine("Usage: ppc -r");
    Console.Error.WriteLine("  -r  Read and return product codes from piped input");
}



