//Andrew Stein
//12/5/2023
//The purpose of this program is to allow the user to create multiplication tables
const int intLengthOfTable = 9;
Console.Write("Please enter the amount of multiplication tables you want: ");
int intNumberOfTables = Convert.ToInt32(Console.ReadLine());

for (int intExternalLoop = 1; intExternalLoop <= intNumberOfTables; intExternalLoop++){
    Console.Write("Please enter the number you want for your table: ");
    int intCurrentNumber = Convert.ToInt32(Console.ReadLine());
    for (int intInternalLoop = 1; intInternalLoop <= intLengthOfTable; intInternalLoop++){
        Console.WriteLine(intInternalLoop + " * " + intCurrentNumber  + " = " + intInternalLoop * intCurrentNumber);
    }
}
