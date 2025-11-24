const int underWeightMax = 11;
const int normalWeightMax = 16;

double Ci(double mass, double height)
{
    return mass / Math.Pow(height, 3);
    
}

var mass = Convert.ToDouble(Console.ReadLine());
var height = Convert.ToDouble(Console.ReadLine());

if(Ci(mass, height) <= underWeightMax)
    Console.WriteLine($"{Ci(mass, height)}") ;
else if (Ci(mass, height) <= normalWeightMax)
    Console.WriteLine($"{Ci(mass, height)}") ;
else
    Console.WriteLine($"{Ci(mass, height)}") ;
    
//man kan også bruge switch metoden. 