using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
namespace TP_MODUL9_103022400034;
public class Config
{
    public string satuan_suhu { get; set; }
    public int batas_hari_deman { get; set; }
    public string pesan_ditolak { get; set; }
    public string pesan_diterima { get; set; }

    public Config() { }

    public Config(string satuan, int batas, string ditolak, string diterima)
    {
        satuan_suhu = satuan;
        batas_hari_deman = batas;
        pesan_ditolak = ditolak;
        pesan_diterima = diterima;
    }
}

public class CovidConfig
{
    public Config config;
    private const string filePath = "covid_config.json";
    public CovidConfig()
    {
        try
        {
            ReadConfigFile();
        }
        catch (Exception)
        {
            SetDefault();
            WriteConfigFile();
        }
    }
    private void ReadConfigFile()
    {
        string jsonString = File.ReadAllText(filePath);
        config = JsonSerializer.Deserialize<Config>(jsonString);
    }
    private void WriteConfigFile()
    {
        JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
        string jsonString = JsonSerializer.Serialize(config, options);
        File.WriteAllText(filePath, jsonString);
    }
    private void SetDefault()
    {
        config = new Config("celcius", 14,
            "Anda tidak diperbolehkan masuk ke dalam gedung ini",
            "Anda dipersilahkan untuk masuk ke dalam gedung ini");
    }
    public void UbahSatuan()
    {
        config.satuan_suhu = config.satuan_suhu == "celcius" ? "fahrenheit" : "celcius";
        WriteConfigFile();
    }
}