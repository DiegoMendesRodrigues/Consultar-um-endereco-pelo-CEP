using Consultar_um_endereço_pelo_CEP.Classes;

namespace Consultar_um_endereço_pelo_CEP;

/// <summary>
/// Formulário principal da aplicação que consulta endereços na internet, através de um CEP, utilizando o serviço na web ViaCEP.
/// </summary>
public partial class Form_Principal : Form
{
    /// <summary>
    /// Método construtor.
    /// </summary>
    public Form_Principal()
    {
        InitializeComponent();
        LimparCamposDoFormulario(limparCep: true);
    }

    /// <summary>
    /// Limpar todos os campos do formulário.
    /// </summary>
    /// <param name="limparCep">Caso seja informado true, o campo CEP também será limpo.</param>
    public void LimparCamposDoFormulario(bool limparCep = false)
    {
        if (limparCep == true) 
        { 
            Mtx_Cep.Text = string.Empty;
        }
        Txt_Logradouro.Text = string.Empty;
        Txt_Complemento.Text = string.Empty;
        Txt_Bairro.Text = string.Empty;
        Txt_Localidade.Text = string.Empty;
        Txt_Uf.Text = string.Empty;
        Txt_Estado.Text = string.Empty;
        Txt_Regiao.Text = string.Empty;
        Txt_Ddd.Text = string.Empty;
    }

    /// <summary>
    /// Limpar o formulário, e depois, consultar a API para buscar as informações do endereço.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    /// <exception cref="NotImplementedException"></exception>
    private void Mtx_Cep_Leave(object sender, EventArgs e)
    {
        string cepBuscado = Mtx_Cep.Text.Trim().Replace("-", "");
        if (cepBuscado.Length < 8) {
            return;
        }
        
        this.Cursor = Cursors.WaitCursor;
        LimparCamposDoFormulario();

        try
        {
            var jsonCep = BuscarEnderecoUsandoCep.BuscarJsonEndereco(cepBuscado);
            Cep.Unit cep = Cep.DesSerializedClassUnit(jsonCep);
            
            if (cep.logradouro.Length > 0)
            {
                Txt_Logradouro.Text = cep.logradouro.Trim();
                Txt_Complemento.Text = cep.complemento.Trim();
                Txt_Bairro.Text = cep.bairro.Trim();
                Txt_Localidade.Text = cep.localidade.Trim();
                Txt_Uf.Text = cep.uf.Trim();
                Txt_Estado.Text = cep.estado.Trim();
                Txt_Regiao.Text = cep.regiao.Trim();
                Txt_Ddd.Text = cep.ddd.Trim();
            }
            
            this.Cursor = Cursors.Default;
        }
        catch (Exception ex) {
            this.Cursor = Cursors.Default;
            MessageBox.Show($"Falha ao buscar o CEP {cepBuscado}, tente novamente.\r\n{ex.Message}", "Endereço",
                MessageBoxButtons.OK, MessageBoxIcon.Question);
            Mtx_Cep.Select();
        }
    }
}
