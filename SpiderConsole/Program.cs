using var httpClient = new HttpClient();

var url = "https://www.4devs.com.br/ferramentas_online.php";

httpClient.DefaultRequestHeaders.Referrer =
    new Uri("https://www.4devs.com.br/gerador_de_pessoas");

var parametros = new Dictionary<string, string>
{
    ["acao"] = "gerar_pessoa",
    ["pontuacao"] = "S",
    ["txt_qtde"] = "30"
};

using var content = new FormUrlEncodedContent(parametros);

using var response = await httpClient.PostAsync(url, content);

response.EnsureSuccessStatusCode();

string resultado = await response.Content.ReadAsStringAsync();

Console.WriteLine(resultado);