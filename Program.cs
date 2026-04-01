double a1 = 10;
double a2 = 30;
double a3 = 22;
SimpleDataBase<double> db = new SimpleDataBase<double>();
db.AddNewData(a1);
db.AddNewData(a2);
db.AddNewData(a3);
db.PrintAllData();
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