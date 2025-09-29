namespace ConvertAndValidate
{
    //Micah Spencer
    //RCET2265
    //Fall 25
    //Convert and Validate Program
    //https://github.com/micahspencer-png/ConvertAndValidate.git
    internal class Program
    {
        static void Main(string[] args)
        {

            int number = 0;
            string userInput;
            bool quitProgram = false;

            do
            {
                //prompts user for input
                Console.WriteLine("Please Input a Whole Number. Press Q to Quit");
                userInput = Console.ReadLine();

                //runs input through method and returns a number and a boolean
                ConvertandValidate(userInput, ref number);

                //sets program to quit when q is typed
                if (userInput == "q" || userInput == "Q")
                {
                    quitProgram = true;
                }

                //displays result to console
                else
                {
                    //shows an equation if true
                    if (ConvertandValidate(userInput, ref number) == true)
                    {
                        Console.WriteLine($"{number} + 5 = {number + 5}");
                    }

                    //tells user if mistake was made
                    else
                    {
                        Console.WriteLine($"{userInput} isn't a whole number");
                    }


                }
            } while (quitProgram == false);
            
            //pauses and prompts the user to exit
            Console.WriteLine("Press Enter to Quit");
            Console.Read();
        }

        static bool ConvertandValidate(string userInput, ref int number)
        {
            //returns a true bool if value is a whole number
            try
            {
                number = int.Parse(userInput);
                return true;
            }

            //returns a false bool if value isn't a whole number
            catch (Exception)
            {
                return false;
            }
        }
    }
}
