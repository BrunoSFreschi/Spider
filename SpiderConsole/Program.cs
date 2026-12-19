using var httpClient = new HttpClient();

var url = "https://jsonplaceholder.typicode.com/users";

httpClient.DefaultRequestHeaders.Add(
    "Accept",
    "application/json"
);

httpClient.DefaultRequestHeaders.Add(
    "Accept-Language",
    "pt-BR,pt;q=0.9"
);

using var response = await httpClient.GetAsync(url);

response.EnsureSuccessStatusCode();

string resultado = await response.Content.ReadAsStringAsync();

Console.WriteLine(resultado);