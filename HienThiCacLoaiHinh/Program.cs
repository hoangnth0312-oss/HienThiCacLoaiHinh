// Console.Write("Nhap chieu dai: ");
// int dai = Convert.ToInt32(Console.ReadLine());
// Console.Write("Nhap chieu rong: ");
// int rong = Convert.ToInt32(Console.ReadLine());
//
// for (int i = 0; i < dai; i++)
// {
//     for (int j = 0; j < rong; j++)
//     {
//         Console.Write("* ");
//     }
//     Console.WriteLine();
// }

Console.Write("Nhap chieu cao:");
int chieuCao = int.Parse(Console.ReadLine());

for (int i = 1; i <= chieuCao; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}