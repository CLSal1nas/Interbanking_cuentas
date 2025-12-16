using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using RestSharp;
using Interbanking;
using System.IO;
using Microsoft.Data.SqlClient;
using System.Data;

string accounts = "";
string movements = "";
string accounttype = "";
int banknumber = 0;
string currency = "";
string customerid = "";
string datesince = "";
string dateuntil = "";
string access_token = "";

string conector_a_base = "server=172.30.9.81;uid=Axoft;pwd=Axoft;database=SIANE_PRODUCCION;trustservercertificate=true"; 
string cadena = "select access_token,MOV_accounts, MOV_movements, [MOV_accounttype] as acc_ty, [MOV_bank-number] as banco, MOV_currency, [customerid] as customer, [date-since] as desde, [date-until] as hasta from  TA_SIANE_IB_PARAM";
SqlConnection myconnection = new SqlConnection(conector_a_base);
myconnection.Open();
SqlCommand mycommand = new SqlCommand(cadena, myconnection);
SqlDataReader data = mycommand.ExecuteReader();
while (data.Read())
{
    accounts = data.GetString("MOV_accounts");//ok
    movements = data.GetString("MOV_movements"); //ok
    accounttype = data.GetString("acc_ty"); //ok
    banknumber = data.GetInt32("banco"); //ok
    currency = data.GetString("MOV_currency"); //ok
    customerid = data.GetString("customer"); //ok
    datesince = data.GetString("desde"); //ok
    dateuntil = data.GetString("hasta"); //ok
    access_token = data.GetString("access_token");
}


string direccion;

direccion = "/accounts?&customer-id=" + customerid;// + "&date-since=" + date_since + "&date-until=" + date_to;

if (banknumber != 0)
{
    direccion = direccion + "&bank-number=" + banknumber;
}

if (accounttype != "")
{
    direccion = direccion + "&account-type=" + accounttype;
}

if (currency != "")
{
    direccion = direccion + "&currency=" + currency;
}

direccion = direccion + "&limit=10000";
myconnection.Close();

//https://api-gw.interbanking.com.ar/api/prod/v1/accounts/REPLACE_ACCOUNT-NUMBER/movements/REPLACE_MOVEMENT-TYPE? bank-number=065&
var options = new RestClientOptions("https://api-gw.interbanking.com.ar/api/prod/v1")
{
    MaxTimeout = -1,
};
var client_saldo = new RestClient(options);
var request_saldo = new RestRequest(direccion, Method.Get);
request_saldo.AddHeader("Accept", "application/json");
request_saldo.AddHeader("Content-Type", "application/json");
request_saldo.AddHeader("client_id", "fLaDw1D1WoQdCeRCFBTrKL7S4DBPCYCC4LnS");
request_saldo.AddHeader("Authorization", "Bearer " + access_token);
//valor.token_type + " " + valor.access_token);
//"Bearer AT-84078-VS9UEaEBrChpqpfYGZSa5EwuGWCaVZjU");
//request_saldo.AddHeader("Cookie", "incap_ses_110_2895101=Rl1+UeSI2FmyxcSlt8yGAaA2XmUAAAAANLc24u8F6RLa9Dnk+psIuw==; incap_ses_110_3001666=nr1XHdXpdEbdJcmlt8yGAQo/XmUAAAAAi/hERB3i2IKu1EL2jj2XnQ==; incap_ses_1208_2935514=VDqeCL3KLGJl43yJ0a7DEK02XmUAAAAAy5Hw40GuvZau063/DqXt+Q==; visid_incap_2895101=4+jlzYSwRkSaRKJ7HEkZ1+TgXGUAAAAAQUIPAAAAAAD7Usn9qERD9yn9V2m4RxpS; visid_incap_2935514=yFDDeBtOTG2W6vCO8x0U0vw1XmUAAAAAQUIPAAAAAACGMhvfTySpOJ7asH+7TRxM; visid_incap_3001666=9FwPrGgsSUyWjXsnnmKgpJniXGUAAAAAQUIPAAAAAACR5CuXVphbq8lFLHQgkgSw; e7d4fbe69419aa837d8275b1e14b687f=1d0661ff5cad6a6a2cfed12e34ced2cf");

RestResponse response_saldo = await client_saldo.ExecuteAsync(request_saldo);
response_saldo.ContentType = "application/json";
FileStream ostrm;
StreamWriter writer;
TextWriter oldOut = Console.Out;

if (File.Exists(@"c:/SianeApp/temp/cuenta.json"))
{
    File.Delete(@"c:/SianeApp/temp/cuenta.json");
}

try
{

    ostrm = new FileStream("c:/SianeApp/temp/cuenta.json", FileMode.OpenOrCreate, FileAccess.Write);
    writer = new StreamWriter(ostrm);
}
catch (Exception e)
{
    Console.WriteLine("No se puede utilizar el archivo");
    Console.WriteLine(e.Message);
    return;
}


var sw = new StringWriter();
Console.SetOut(sw);
Console.SetError(sw);
Console.WriteLine(response_saldo.Content);
string result = sw.ToString();

var t = result;
var obj = Newtonsoft.Json.JsonConvert.DeserializeObject(t);
var resultado = Newtonsoft.Json.JsonConvert.SerializeObject(obj, Newtonsoft.Json.Formatting.Indented);

myconnection.Open();
SqlCommand sql_cmnd = new SqlCommand("SP_SIANE_JSON_CUENTAS", myconnection);
sql_cmnd.CommandType = CommandType.StoredProcedure;
//sql_cmnd.Parameters.AddWithValue("@VAR", SqlDbType.Text).Value = System.IO.File.ReadAllText(@"c:/SianeApp/temp/movimientos.json");
sql_cmnd.Parameters.Add("@Jsonstring", SqlDbType.Text);
//JsonConvert.SerializeObject(this, Formatting.Indented);
sql_cmnd.Parameters["@Jsonstring"].Value = resultado;//JsonConvert.SerializeObject(result, Formatting.Indented); 
sql_cmnd.ExecuteNonQuery();
myconnection.Close();

