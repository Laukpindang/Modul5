PemrosesanData pd = new PemrosesanData();
double a1 = 10;
double a2 = 30;
double a3 = 22;
Console.WriteLine(pd.DapatkanNilaiTerbesar(a1, a2, a3)+"\n");
SimpleDataBase<double> db = new SimpleDataBase<double>();
db.AddNewData(a1);
db.AddNewData(a2);
db.AddNewData(a3);
db.PrintAllData();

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

public class SimpleDataBase<T>
{
    List<T> storedData;
    List<DateTime> inputDates;
    public SimpleDataBase()
    {
        storedData = new List<T>();
        inputDates = new List<DateTime>();
    }
    public void AddNewData(T data)
    {
        storedData.Add(data);
        DateTime date = DateTime.Now;
        inputDates.Add(date);
    }
    public void PrintAllData()
    {
        for (int i = 0; i < storedData.Count; i++)
        {
            Console.WriteLine("Data " + (i + 1) + " berisi: " + storedData[i] + ", yang disimpan pada waktu UTC: " + inputDates[i]);
        }
    }
}