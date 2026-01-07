//1
// double a=Convert.ToDouble(Console.ReadLine());
// if (a < 100)
// {
//     Console.WriteLine(((a*5)/100)+a);
// }
// else if (a <= 200)
// {
//     Console.WriteLine(((a*7)/100)+a);
// }
// else
// {
//      Console.WriteLine(((a*10)/100)+a);
// }
//2
// int a;
// a=Convert.ToInt32(Console.ReadLine());
// int [] nums =new int [a];
// int mult=1;
// for(int i = 0; i < nums.Length; i++)
// {
//     nums[i]=Convert.ToInt32(Console.ReadLine());
//     mult*=nums[i];
// }
// Console.WriteLine(mult);
//3
// int a;
// a=Convert.ToInt32(Console.ReadLine());
// int[] num = new int[a];
// int sum=0;
// for(int i = 0; i < num.Length; i++)
// {
//      num[i]=Convert.ToInt32(Console.ReadLine());
//      sum=num.Length-1;
// }
// Console.WriteLine(sum);
int a=Convert.ToInt32(Console.ReadLine());
var array = new int[a];
for(int i = 0; i < a; i++)
{
    array[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i=0; i<a; i++)
{
    int cnt=0;
    for(int j=0; j<a; j++)
    {
        if(array[i]==array[j]) 
        cnt++;
    }
    if (cnt == 1)
    {
        System.Console.WriteLine(array[i]);
    }
}

