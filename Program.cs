PemrosesanData pd = new PemrosesanData();
double a1 = 10;
double a2 = 30;
double a3 = 22;
Console.WriteLine(pd.DapatkanNilaiTerbesar(a1, a2, a3));

class PemrosesanData
{
    public T DapatkanNilaiTerbesar<T>(T satu, T dua, T tiga) {
        dynamic temp1 = (dynamic)satu;
        if (dua > temp1)
        {
            temp1 = dua;
        }
        if (tiga > temp1)
        {
            temp1 = tiga;
        }
        return temp1;
    }
}