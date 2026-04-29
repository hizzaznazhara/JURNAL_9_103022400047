using System;
using.System.IO;
using System.Text.Json;

public class configData
{
    public string lang {  get; set; }
    public string transfer { get; set; }
    public int threshold { get; set; }
    public int low_fee { get; set; }
    public int high_fee { get; set; }
    public bool methods { get; set; }
    public string confirmation { get; set; }
    public string en {  get; set; }
    public string id { get; set; }  

}

public class BankTransferConfig
{
    public configData config;

    public BankTransferConfig()
    {
        LoadConfig();
    }

    private void LoadConfig()
    {
        try
        {
            string json = File.ReadAllText("bank_transfer_config");
            config = JsonSerializer.Deserialize<configData>(json);
        }
        catch
        {
            config = new configData
            {
                lang = "en",
                threshold = 2500000,
                low_fee = 6500,
                high_fee = 1500,
                methods = ["RTO", "SKN", "RTGS", "BI FAST"],
                en = "yes",
                id = "ya"
            };
        }
    }

    public 
}
