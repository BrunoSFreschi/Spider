using HtmlAgilityPack;

var url = "https://apipj.com.br/municipios/sp/rio-claro";

var http = new HttpClient();

try
{
    var html = await http.GetAsync(url).Result.Content.ReadAsStringAsync();


    var doc = new HtmlDocument();
    doc.LoadHtml(html);

    var codigoIbge = doc.DocumentNode
        .SelectSingleNode("//tr[td[normalize-space()='Código IBGE']]/td[2]")
        ?.InnerText.Trim();

    var uf = doc.DocumentNode
        .SelectSingleNode("//tr[td[normalize-space()='UF']]/td[2]")
        ?.InnerText.Trim();

    var regiao = doc.DocumentNode
        .SelectSingleNode("//tr[td[contains(normalize-space(), 'Região geográfica imediata')]]/td[2]")
        ?.InnerText.Trim();

    // Remover a tabela
    var tabela = doc.DocumentNode.SelectSingleNode(
        "//div[contains(concat(' ', normalize-space(@class), ' '), ' table-wrap ')]"
    );

    tabela?.Remove();

    html = doc.DocumentNode.OuterHtml;


    doc.LoadHtml(html);

    // Localiza o parágrafo
    var paragrafo = doc.DocumentNode.SelectSingleNode(
        "//p[contains(concat(' ', normalize-space(@class), ' '), ' lead ')]"
    );

    if (paragrafo != null)
    {
        // Obtém a quantidade de estabelecimentos (segundo strong)
        var quantidade = paragrafo.SelectSingleNode(".//strong[2]")
            ?.InnerText.Trim();

        // Obtém a atividade CNAE (texto do link)
        var cnae = paragrafo.SelectSingleNode(".//a")
            ?.InnerText.Trim();
    }

    // Atualiza o HTML
    html = doc.DocumentNode.OuterHtml;
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}