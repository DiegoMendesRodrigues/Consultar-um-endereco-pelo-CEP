namespace Consultar_um_endereço_pelo_CEP;

/// <summary>
/// Consultar as infomações de um endereço, através de um CEP, utilizando o serviço na web ViaCEP.
/// </summary>
internal static class Program
{
    /// <summary>
    ///  Entrada principal da aplicação.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new Form_Principal());
    }
}