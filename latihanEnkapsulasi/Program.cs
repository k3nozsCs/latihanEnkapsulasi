RekeningBank newRekening = new RekeningBank("1234567890");

string pilihan;
double jumlah;
while (true)
{
    Console.Clear();

    Console.WriteLine("Selamat Datang di ATM Bank Satu");
    Console.WriteLine("1. Info Rekening");
    Console.WriteLine("2. Setor Uang");
    Console.WriteLine("3. Tarik Uang");
    Console.WriteLine("4. Keluar");
    Console.WriteLine("Pilihan Anda: ");
    pilihan = Console.ReadLine();

    if (pilihan == "1")
    {
        newRekening.DisplayInfo();
    }
    else if (pilihan == "2")
    {
        Console.Write("\nMasukkan Jumlah Uang");
        jumlah = double.Parse(Console.ReadLine());
        newRekening.SetorUang(jumlah);
    }
    else if (pilihan == "3")
    {
        Console.Write("\nMasukkan Jumlah Uang");
        jumlah = double.Parse(Console.ReadLine());
        newRekening.TarikUang(jumlah);
    }
    else if (pilihan == "4")
    {
        Console.WriteLine("Terima Kasih Telah Menggunakan ATM Bank Satu");
        break;
    }
    else Console.WriteLine("Pilihan Tidak Valid!");

    Console.ReadLine();
}

public class RekeningBank
{
    private double _saldo;
    private string _norek;

    public double Saldo
    {
        get { return _saldo; }
        set 
        { 
            if (value >= 0) _saldo = value;
            else Console.WriteLine("Saldo Tidak Boleh Negatif");
        }
    }

    public string Norek
    {
        get { return _norek; }
        set 
        { 
            
        }
    }

    public RekeningBank(string norek)
    {
        _saldo = 100000;
        _norek = norek;
    }

    public void TarikUang(double jumlah)
    {
        if (jumlah > 0)
        {
            if (Saldo >= jumlah)
            {
                Saldo -= jumlah;
                Console.WriteLine("Berhasil Tarik Uang!");
            }
            else Console.WriteLine("Saldo Tidak Mencukupi!");
        }
        else Console.WriteLine("Jumlah Uang Tidak Valid!");
    }

    public void SetorUang(double jumlah)
    {
        if (jumlah > 0)
        {
            Saldo += jumlah;
            Console.WriteLine("Berhasil Setor Uang!");
        }
        else Console.WriteLine("Jumlah Uang Tidak Valid!");
    }

    public void DisplayInfo()
    {
        Console.WriteLine("\nInfo Rekening");
        Console.WriteLine($"Norek: {Norek}");
        Console.WriteLine($"Saldo: Rp{Saldo}");
    }
}