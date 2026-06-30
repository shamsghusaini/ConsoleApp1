namespace codeline;

class Program
{
    static void Main(string[] args)
    {
        //Part One
        Console.WriteLine("Please Enter Your Name:");
        String userName =   Console.ReadLine();
        
        Console.WriteLine("Please Enter Your Age:");
        int userAge = int.Parse(Console.ReadLine());
        
        Console.WriteLine("Please enter your Salary:");
        float userSalary = float.Parse(Console.ReadLine());
        
        Console.WriteLine("Hello " + userName + " Welcome to SparkToCode");
        
        //Comment not run 
        /*
         write more than 
         one line
         */
        
        // Part 2
        Console.WriteLine("Enter first number:");
        float firstNumber = float.Parse(Console.ReadLine());
        
        Console.WriteLine("Enter Second number:");
        float secondNumber = float.Parse(Console.ReadLine());
        
        float additionResult = firstNumber + secondNumber;
        float subtractionResult = firstNumber - secondNumber;
        float multiplicationResult = firstNumber * secondNumber;
        float divisionResult = firstNumber / secondNumber;
        float reminder = firstNumber % secondNumber;
        bool comparison = firstNumber == secondNumber;

        bool testResult = !(5 > 10);//false
        
        Console.WriteLine("Addition Result: " + additionResult);
        Console.WriteLine("Subtraction Result: " + subtractionResult);
        Console.WriteLine("Multiplication Result: " + multiplicationResult);
        Console.WriteLine("Division Result: " + divisionResult);
        Console.WriteLine("Reminder: " + reminder);
        Console.WriteLine("Comparison: " + comparison);
        
        // Part 3
        Console.WriteLine("Enter your degree: ");
        float degree = float.Parse(Console.ReadLine());
        
        if (degree < 50)
            {
            Console.WriteLine("You failed");
            
            }
        else if(degree >= 50 && degree < 60)
        {
            Console.WriteLine("You passed with Grade : D");
        }
        else if (degree >= 60 && degree < 70) 

        {
            Console.WriteLine("You passed with Grade : C");
        }
        else if (degree >= 80 && degree < 90) 
        {
            Console.WriteLine("You passed with Grade : B");
        }
        
        else if (degree >= 90) 

        {
            Console.WriteLine("You passed with Grade : A");
        }
        // Part 4
        Console.WriteLine("Welcome to main menu:");
            Console.WriteLine("1.Deposit");
            Console.WriteLine("2.Withdraw");
            Console.WriteLine("3.Balance check");
            
            Console.WriteLine("please choose an option:");
            int option = int.Parse( Console.ReadLine());

            switch (option)
            {
                case 1:
                    Console.WriteLine("deposited");
                    break;
                
                case 2:
                    Console.WriteLine("withdrawed");
                    break;
                
                case 3:
                    Console.WriteLine("your balance = ");
                    break; 
                
                default: 
                    Console.WriteLine("please choose a correct option");
                    break;
            }
        
    }
}