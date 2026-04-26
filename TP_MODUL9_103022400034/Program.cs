using System;
using TP_MODUL9_103022400034;
class Program
{
    static void Main(string[] args)
    {
        CovidConfig covidConfig = new CovidConfig();
        JalankanAplikasi(covidConfig);

        Console.WriteLine("\nMengubah Satuan:");
        covidConfig.UbahSatuan();
        JalankanAplikasi(covidConfig);
    }

    static void JalankanAplikasi(CovidConfig covidConfig)
    {
        Console.Write($"Berapa suhu badan anda saat ini? Dalam nilai {covidConfig.config.satuan_suhu}: ");
        double suhu = double.Parse(Console.ReadLine());

        Console.Write("Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala demam? ");
        int hariDemam = int.Parse(Console.ReadLine());

        bool cekSuhu = false;
        if (covidConfig.config.satuan_suhu == "celcius")
        {
            cekSuhu = (suhu >= 36.5 && suhu <= 37.5);
        }
        else if (covidConfig.config.satuan_suhu == "fahrenheit")
        {
            cekSuhu = (suhu >= 97.7 && suhu <= 99.5);
        }

        bool cekHari = hariDemam < covidConfig.config.batas_hari_deman;

        if (cekSuhu && cekHari)
        {
            Console.WriteLine(covidConfig.config.pesan_diterima);
        }
        else
        {
            Console.WriteLine(covidConfig.config.pesan_ditolak);
        }
    }
}