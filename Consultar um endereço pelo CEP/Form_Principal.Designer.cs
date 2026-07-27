namespace Consultar_um_endereço_pelo_CEP;

partial class Form_Principal
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        Lbl_Titulo = new Label();
        Lbl_Cep = new Label();
        Lbl_Logradouro = new Label();
        Lbl_Complemento = new Label();
        Lbl_Bairro = new Label();
        Lbl_Localidade = new Label();
        Lbl_Estado = new Label();
        Lbl_Regiao = new Label();
        Lbl_Ddd = new Label();
        Mtx_Cep = new MaskedTextBox();
        Txt_Logradouro = new TextBox();
        Txt_Complemento = new TextBox();
        Txt_Bairro = new TextBox();
        Txt_Localidade = new TextBox();
        Txt_Uf = new TextBox();
        Txt_Estado = new TextBox();
        Txt_Regiao = new TextBox();
        Txt_Ddd = new TextBox();
        SuspendLayout();
        // 
        // Lbl_Titulo
        // 
        Lbl_Titulo.AutoSize = true;
        Lbl_Titulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        Lbl_Titulo.Location = new Point(25, 20);
        Lbl_Titulo.Name = "Lbl_Titulo";
        Lbl_Titulo.Size = new Size(659, 28);
        Lbl_Titulo.TabIndex = 0;
        Lbl_Titulo.Text = "Consultar um endereço pelo CEP, utilizando o serviço na web ViaCEP";
        // 
        // Lbl_Cep
        // 
        Lbl_Cep.AutoSize = true;
        Lbl_Cep.Location = new Point(30, 80);
        Lbl_Cep.Name = "Lbl_Cep";
        Lbl_Cep.Size = new Size(40, 23);
        Lbl_Cep.TabIndex = 1;
        Lbl_Cep.Text = "CEP";
        // 
        // Lbl_Logradouro
        // 
        Lbl_Logradouro.AutoSize = true;
        Lbl_Logradouro.Location = new Point(30, 120);
        Lbl_Logradouro.Name = "Lbl_Logradouro";
        Lbl_Logradouro.Size = new Size(99, 23);
        Lbl_Logradouro.TabIndex = 2;
        Lbl_Logradouro.Text = "Logradouro";
        // 
        // Lbl_Complemento
        // 
        Lbl_Complemento.AutoSize = true;
        Lbl_Complemento.Location = new Point(30, 160);
        Lbl_Complemento.Name = "Lbl_Complemento";
        Lbl_Complemento.Size = new Size(119, 23);
        Lbl_Complemento.TabIndex = 3;
        Lbl_Complemento.Text = "Complemento";
        // 
        // Lbl_Bairro
        // 
        Lbl_Bairro.AutoSize = true;
        Lbl_Bairro.Location = new Point(30, 200);
        Lbl_Bairro.Name = "Lbl_Bairro";
        Lbl_Bairro.Size = new Size(55, 23);
        Lbl_Bairro.TabIndex = 4;
        Lbl_Bairro.Text = "Bairro";
        // 
        // Lbl_Localidade
        // 
        Lbl_Localidade.AutoSize = true;
        Lbl_Localidade.Location = new Point(30, 240);
        Lbl_Localidade.Name = "Lbl_Localidade";
        Lbl_Localidade.Size = new Size(91, 23);
        Lbl_Localidade.TabIndex = 5;
        Lbl_Localidade.Text = "Localidade";
        // 
        // Lbl_Estado
        // 
        Lbl_Estado.AutoSize = true;
        Lbl_Estado.Location = new Point(380, 240);
        Lbl_Estado.Name = "Lbl_Estado";
        Lbl_Estado.Size = new Size(61, 23);
        Lbl_Estado.TabIndex = 6;
        Lbl_Estado.Text = "Estado";
        // 
        // Lbl_Regiao
        // 
        Lbl_Regiao.AutoSize = true;
        Lbl_Regiao.Location = new Point(30, 280);
        Lbl_Regiao.Name = "Lbl_Regiao";
        Lbl_Regiao.Size = new Size(62, 23);
        Lbl_Regiao.TabIndex = 7;
        Lbl_Regiao.Text = "Região";
        // 
        // Lbl_Ddd
        // 
        Lbl_Ddd.AutoSize = true;
        Lbl_Ddd.Location = new Point(380, 280);
        Lbl_Ddd.Name = "Lbl_Ddd";
        Lbl_Ddd.Size = new Size(46, 23);
        Lbl_Ddd.TabIndex = 8;
        Lbl_Ddd.Text = "DDD";
        // 
        // Mtx_Cep
        // 
        Mtx_Cep.Location = new Point(170, 78);
        Mtx_Cep.Mask = "00000-000";
        Mtx_Cep.Name = "Mtx_Cep";
        Mtx_Cep.Size = new Size(512, 30);
        Mtx_Cep.TabIndex = 9;
        Mtx_Cep.Leave += Mtx_Cep_Leave;
        // 
        // Txt_Logradouro
        // 
        Txt_Logradouro.Location = new Point(170, 118);
        Txt_Logradouro.Name = "Txt_Logradouro";
        Txt_Logradouro.Size = new Size(512, 30);
        Txt_Logradouro.TabIndex = 10;
        // 
        // Txt_Complemento
        // 
        Txt_Complemento.Location = new Point(170, 158);
        Txt_Complemento.Name = "Txt_Complemento";
        Txt_Complemento.Size = new Size(512, 30);
        Txt_Complemento.TabIndex = 11;
        // 
        // Txt_Bairro
        // 
        Txt_Bairro.Location = new Point(170, 198);
        Txt_Bairro.Name = "Txt_Bairro";
        Txt_Bairro.Size = new Size(512, 30);
        Txt_Bairro.TabIndex = 12;
        // 
        // Txt_Localidade
        // 
        Txt_Localidade.Location = new Point(170, 238);
        Txt_Localidade.Name = "Txt_Localidade";
        Txt_Localidade.Size = new Size(181, 30);
        Txt_Localidade.TabIndex = 13;
        // 
        // Txt_Uf
        // 
        Txt_Uf.Location = new Point(460, 238);
        Txt_Uf.MaxLength = 2;
        Txt_Uf.Name = "Txt_Uf";
        Txt_Uf.Size = new Size(54, 30);
        Txt_Uf.TabIndex = 14;
        // 
        // Txt_Estado
        // 
        Txt_Estado.Location = new Point(536, 238);
        Txt_Estado.Name = "Txt_Estado";
        Txt_Estado.Size = new Size(146, 30);
        Txt_Estado.TabIndex = 15;
        // 
        // Txt_Regiao
        // 
        Txt_Regiao.Location = new Point(170, 278);
        Txt_Regiao.Name = "Txt_Regiao";
        Txt_Regiao.Size = new Size(181, 30);
        Txt_Regiao.TabIndex = 16;
        // 
        // Txt_Ddd
        // 
        Txt_Ddd.Location = new Point(460, 278);
        Txt_Ddd.MaxLength = 2;
        Txt_Ddd.Name = "Txt_Ddd";
        Txt_Ddd.Size = new Size(54, 30);
        Txt_Ddd.TabIndex = 17;
        // 
        // Form_Principal
        // 
        AutoScaleDimensions = new SizeF(9F, 23F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(722, 348);
        Controls.Add(Txt_Ddd);
        Controls.Add(Txt_Regiao);
        Controls.Add(Txt_Estado);
        Controls.Add(Txt_Uf);
        Controls.Add(Txt_Localidade);
        Controls.Add(Txt_Bairro);
        Controls.Add(Txt_Complemento);
        Controls.Add(Txt_Logradouro);
        Controls.Add(Mtx_Cep);
        Controls.Add(Lbl_Ddd);
        Controls.Add(Lbl_Regiao);
        Controls.Add(Lbl_Estado);
        Controls.Add(Lbl_Localidade);
        Controls.Add(Lbl_Bairro);
        Controls.Add(Lbl_Complemento);
        Controls.Add(Lbl_Logradouro);
        Controls.Add(Lbl_Cep);
        Controls.Add(Lbl_Titulo);
        Font = new Font("Segoe UI", 10F);
        MaximizeBox = false;
        Name = "Form_Principal";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Consultar um endereço pelo CEP";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label Lbl_Titulo;
    private Label Lbl_Cep;
    private Label Lbl_Logradouro;
    private Label Lbl_Complemento;
    private Label Lbl_Bairro;
    private Label Lbl_Localidade;
    private Label Lbl_Estado;
    private Label Lbl_Regiao;
    private Label Lbl_Ddd;
    private MaskedTextBox Mtx_Cep;
    private TextBox Txt_Logradouro;
    private TextBox Txt_Complemento;
    private TextBox Txt_Bairro;
    private TextBox Txt_Localidade;
    private TextBox Txt_Uf;
    private TextBox Txt_Estado;
    private TextBox Txt_Regiao;
    private TextBox Txt_Ddd;
}
