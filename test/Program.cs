using System.Numerics;



Console.WriteLine("ile jest kart:");
int liczbakart =Convert.ToInt32( Console.ReadLine());

Console.WriteLine("ile jest kart koloru który chcesz uzyskać:");
int sprzyjajace = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("ile potrzebujesz kart tego koloru:");
int ilesprzyjaj = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("ile jest razy próbujesz uzyskać te karty:");
int ile = Convert.ToInt32(Console.ReadLine());

BigRational licznik = new BigRational(0);
BigRational mianownik = new BigRational(1);

for(int i = ilesprzyjaj;i<=ile;i++)
{
    BigInteger iloraz = 1;
    

    for(int j = 0;j<i;j++)
    {
        iloraz *= sprzyjajace - j;
    }
    for(int k =0;k<ile-i;k++)
    {
        iloraz *= (liczbakart-sprzyjajace) - k;
    }
    
    iloraz *= kombinacje(i, ile);
    licznik += iloraz;
}
for(int i = 0; i<ile;i++)
{
    mianownik *= liczbakart - i;
}
BigRational wynik = licznik/mianownik;

Console.WriteLine(wynik);



BigInteger kombinacje(int x,int y)
{
    // x jest ilością powtórzonych 
    // y jest ilością wyciągnięć 
    
    BigInteger gora = 1;
    
    

    for (int i = 0; i < x; i++)
    {
        gora *= y - i;
    }
    BigInteger wynik = gora / silnia(x);


    return  wynik;
}


BigInteger silnia(int x)
{
    BigInteger y = 1;
    for(int i = x; i>1;i--) 
    {
        y *= i;
    }
    return y;
}