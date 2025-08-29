using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

class Program {
  static async Task Main() {
    var http = new HttpClient();

    var read = await http.GetStringAsync("http://127.0.0.1:5050/CardService/ReadConsumerCard");
    System.Console.WriteLine("ReadConsumerCard => " + read);

    var body = @"{\"CustomerNo\":\"1034\",\"MeterNo\":\"1003061\",\"CardType\":240}";
    var write = await http.PostAsync("http://127.0.0.1:5050/CardService/WriteCard",
      new StringContent(body, Encoding.UTF8, "application/json"));
    System.Console.WriteLine("WriteCard => " + await write.Content.ReadAsStringAsync());

    var clear = await http.PostAsync("http://127.0.0.1:5050/CardService/ClearCard", null);
    System.Console.WriteLine("ClearCard => " + await clear.Content.ReadAsStringAsync());

    var creditBody = @"{\"OperationType\":1,\"Credit\":50.0}";
    var credit = await http.PostAsync("http://127.0.0.1:5050/CardService/CreditOperation",
      new StringContent(creditBody, Encoding.UTF8, "application/json"));
    System.Console.WriteLine("CreditOperation => " + await credit.Content.ReadAsStringAsync());
  }
}
