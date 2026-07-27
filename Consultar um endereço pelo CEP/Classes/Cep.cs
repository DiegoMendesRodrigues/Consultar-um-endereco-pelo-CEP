using Newtonsoft.Json;

namespace Consultar_um_endereço_pelo_CEP.Classes;

/// <summary>
/// Classe com as informações recebidas da API ViaCEP.
/// </summary>
public class Cep
{
    public class Unit
    {
        public string cep { get; set; }
        public string logradouro { get; set; }
        public string complemento { get; set; }
        public string unidade { get; set; }
        public string bairro { get; set; }
        public string localidade { get; set; }
        public string uf { get; set; }
        public string estado { get; set; }
        public string regiao { get; set; }
        public string ibge { get; set; }
        public string gia { get; set; }
        public string ddd { get; set; }
        public string siafi { get; set; }
    }

    /// <summary>
    /// Desserializar o JSON.
    /// </summary>
    /// <param name="vJson"></param>
    /// <returns>JSON desserializado</returns>
    public static Unit DesSerializedClassUnit(string vJson)
    {
        return JsonConvert.DeserializeObject<Unit>(vJson);
    }

    /// <summary>
    /// Serializar o JSON.
    /// </summary>
    /// <param name="unit"></param>
    /// <returns>JSON serializado</returns>
    public static string SerializedClassUnit(Unit unit)
    {
        return JsonConvert.SerializeObject(unit);
    }
}
