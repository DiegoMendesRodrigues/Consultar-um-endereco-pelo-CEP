using System.Net;
using System.Text;

namespace Consultar_um_endereço_pelo_CEP.Classes;

/// <summary>
/// Buscar as informações de um endereço em um webservice.
/// </summary>
internal class BuscarEnderecoUsandoCep
{
    /// <summary>
    /// Realizar a busca do endereço.
    /// </summary>
    /// <param name="CEP">CEP no formato 00000000</param>
    /// <returns>JSON com as informações do endereço em uma string</returns>
    public static string BuscarJsonEndereco(string CEP)
    {
        System.Net.HttpWebRequest? requisicao = (HttpWebRequest)WebRequest.Create("https://viacep.com.br/ws/" + CEP.Trim() + "/json/");

        HttpWebResponse resposta = (HttpWebResponse)requisicao.GetResponse();

        int contador;
        byte[] buffer = new byte[1000];
        StringBuilder sb = new StringBuilder();
        string temporario;
        Stream stream = resposta.GetResponseStream();
        do
        {
            contador = stream.Read(buffer, 0, buffer.Length);
            temporario = Encoding.Default.GetString(buffer, 0, contador).Trim();
            sb.Append(temporario);

        } while (contador > 0);

        return sb.ToString();
    }
}
