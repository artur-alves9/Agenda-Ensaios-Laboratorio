namespace LabEnsaios1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btCadastroEquipamento = new TabControl();
            tabPage1 = new TabPage();
            lbEnsaioID = new Label();
            tbEnsaioID = new TextBox();
            btEnsaioExcluir = new Button();
            btEnsaioAlterar = new Button();
            rbEnsaiosAlterar = new RadioButton();
            rbEnsaiosCadastrar = new RadioButton();
            label16 = new Label();
            tbIDEquipamento = new TextBox();
            label15 = new Label();
            tbIDAluno = new TextBox();
            btAtualizar = new Button();
            tbHoraFinal = new MaskedTextBox();
            tbHoraInicio = new MaskedTextBox();
            lvEnsaios = new ListView();
            label14 = new Label();
            lvAlunos = new ListView();
            lvEquipamento = new ListView();
            label9 = new Label();
            btLimpar1 = new Button();
            btCadastroEnsaio = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            tbDescricao = new TextBox();
            label1 = new Label();
            tbData = new MaskedTextBox();
            tabPage2 = new TabPage();
            btAlunoAlterar = new Button();
            rbAlunoAlterar = new RadioButton();
            btAlunoExcluir = new Button();
            tbAlunoID = new TextBox();
            lbAlunoID = new Label();
            rbAlunoExcluir = new RadioButton();
            rbAlunoCadastrar = new RadioButton();
            lbAlunoMatricula = new Label();
            tbAlunoMatricula = new TextBox();
            lbAlunoCurso = new Label();
            tbAlunoCurso = new TextBox();
            lbAlunoNome = new Label();
            tbAlunoNome = new TextBox();
            btLimpar2 = new Button();
            btCadastroAluno = new Button();
            tabPage3 = new TabPage();
            btEquipamentoExcluir = new Button();
            btEquipamentoAlterar = new Button();
            label13 = new Label();
            tbEquipamentoID = new TextBox();
            rbAlterar = new RadioButton();
            rbCadastrar = new RadioButton();
            label10 = new Label();
            tbEquipamentoStatus = new TextBox();
            label11 = new Label();
            tbEquipamentoLocal = new TextBox();
            label12 = new Label();
            tbEquipamentoNome = new TextBox();
            btLimpar3 = new Button();
            btEquipamentoCadastrar = new Button();
            btCadastroEquipamento.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            SuspendLayout();
            // 
            // btCadastroEquipamento
            // 
            btCadastroEquipamento.Controls.Add(tabPage1);
            btCadastroEquipamento.Controls.Add(tabPage2);
            btCadastroEquipamento.Controls.Add(tabPage3);
            btCadastroEquipamento.Location = new Point(17, 19);
            btCadastroEquipamento.Margin = new Padding(5, 4, 5, 4);
            btCadastroEquipamento.Name = "btCadastroEquipamento";
            btCadastroEquipamento.SelectedIndex = 0;
            btCadastroEquipamento.Size = new Size(1378, 656);
            btCadastroEquipamento.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(lbEnsaioID);
            tabPage1.Controls.Add(tbEnsaioID);
            tabPage1.Controls.Add(btEnsaioExcluir);
            tabPage1.Controls.Add(btEnsaioAlterar);
            tabPage1.Controls.Add(rbEnsaiosAlterar);
            tabPage1.Controls.Add(rbEnsaiosCadastrar);
            tabPage1.Controls.Add(label16);
            tabPage1.Controls.Add(tbIDEquipamento);
            tabPage1.Controls.Add(label15);
            tabPage1.Controls.Add(tbIDAluno);
            tabPage1.Controls.Add(btAtualizar);
            tabPage1.Controls.Add(tbHoraFinal);
            tabPage1.Controls.Add(tbHoraInicio);
            tabPage1.Controls.Add(lvEnsaios);
            tabPage1.Controls.Add(label14);
            tabPage1.Controls.Add(lvAlunos);
            tabPage1.Controls.Add(lvEquipamento);
            tabPage1.Controls.Add(label9);
            tabPage1.Controls.Add(btLimpar1);
            tabPage1.Controls.Add(btCadastroEnsaio);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(tbDescricao);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(tbData);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Margin = new Padding(5, 4, 5, 4);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(5, 4, 5, 4);
            tabPage1.Size = new Size(1370, 623);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Ensaios";
            // 
            // lbEnsaioID
            // 
            lbEnsaioID.AutoSize = true;
            lbEnsaioID.Location = new Point(62, 432);
            lbEnsaioID.Margin = new Padding(5, 0, 5, 0);
            lbEnsaioID.Name = "lbEnsaioID";
            lbEnsaioID.Size = new Size(71, 20);
            lbEnsaioID.TabIndex = 28;
            lbEnsaioID.Text = "ID Ensaio";
            // 
            // tbEnsaioID
            // 
            tbEnsaioID.Location = new Point(157, 429);
            tbEnsaioID.Name = "tbEnsaioID";
            tbEnsaioID.Size = new Size(125, 27);
            tbEnsaioID.TabIndex = 27;
            // 
            // btEnsaioExcluir
            // 
            btEnsaioExcluir.Location = new Point(157, 567);
            btEnsaioExcluir.Margin = new Padding(5, 4, 5, 4);
            btEnsaioExcluir.Name = "btEnsaioExcluir";
            btEnsaioExcluir.Size = new Size(121, 38);
            btEnsaioExcluir.TabIndex = 26;
            btEnsaioExcluir.Text = "Excluir Ensaio";
            btEnsaioExcluir.UseVisualStyleBackColor = true;
            btEnsaioExcluir.Click += btEnsaioExcluir_Click;
            // 
            // btEnsaioAlterar
            // 
            btEnsaioAlterar.Location = new Point(66, 472);
            btEnsaioAlterar.Margin = new Padding(5, 4, 5, 4);
            btEnsaioAlterar.Name = "btEnsaioAlterar";
            btEnsaioAlterar.Size = new Size(126, 73);
            btEnsaioAlterar.TabIndex = 25;
            btEnsaioAlterar.Text = "Alterar Ensaio";
            btEnsaioAlterar.UseVisualStyleBackColor = true;
            btEnsaioAlterar.Click += btEnsaioAlterar_Click;
            // 
            // rbEnsaiosAlterar
            // 
            rbEnsaiosAlterar.AutoSize = true;
            rbEnsaiosAlterar.Location = new Point(232, 32);
            rbEnsaiosAlterar.Name = "rbEnsaiosAlterar";
            rbEnsaiosAlterar.Size = new Size(75, 24);
            rbEnsaiosAlterar.TabIndex = 24;
            rbEnsaiosAlterar.TabStop = true;
            rbEnsaiosAlterar.Text = "Alterar";
            rbEnsaiosAlterar.UseVisualStyleBackColor = true;
            rbEnsaiosAlterar.CheckedChanged += rbEnsaiosAlterar_CheckedChanged;
            // 
            // rbEnsaiosCadastrar
            // 
            rbEnsaiosCadastrar.AutoSize = true;
            rbEnsaiosCadastrar.Location = new Point(41, 32);
            rbEnsaiosCadastrar.Name = "rbEnsaiosCadastrar";
            rbEnsaiosCadastrar.Size = new Size(93, 24);
            rbEnsaiosCadastrar.TabIndex = 23;
            rbEnsaiosCadastrar.TabStop = true;
            rbEnsaiosCadastrar.Text = "Cadastrar";
            rbEnsaiosCadastrar.UseVisualStyleBackColor = true;
            rbEnsaiosCadastrar.CheckedChanged += rbEnsaiosCadastrar_CheckedChanged;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(19, 328);
            label16.Margin = new Padding(5, 0, 5, 0);
            label16.Name = "label16";
            label16.Size = new Size(117, 20);
            label16.TabIndex = 22;
            label16.Text = "ID Equipamento";
            // 
            // tbIDEquipamento
            // 
            tbIDEquipamento.Location = new Point(157, 328);
            tbIDEquipamento.Name = "tbIDEquipamento";
            tbIDEquipamento.Size = new Size(125, 27);
            tbIDEquipamento.TabIndex = 21;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(62, 386);
            label15.Margin = new Padding(5, 0, 5, 0);
            label15.Name = "label15";
            label15.Size = new Size(67, 20);
            label15.TabIndex = 20;
            label15.Text = "ID Aluno";
            // 
            // tbIDAluno
            // 
            tbIDAluno.Location = new Point(157, 383);
            tbIDAluno.Name = "tbIDAluno";
            tbIDAluno.Size = new Size(125, 27);
            tbIDAluno.TabIndex = 19;
            // 
            // btAtualizar
            // 
            btAtualizar.Location = new Point(836, 515);
            btAtualizar.Name = "btAtualizar";
            btAtualizar.Size = new Size(120, 56);
            btAtualizar.TabIndex = 18;
            btAtualizar.Text = "Atualizar Campos";
            btAtualizar.UseVisualStyleBackColor = true;
            btAtualizar.Click += button1_Click;
            // 
            // tbHoraFinal
            // 
            tbHoraFinal.CutCopyMaskFormat = MaskFormat.IncludePromptAndLiterals;
            tbHoraFinal.Location = new Point(157, 274);
            tbHoraFinal.Margin = new Padding(5, 4, 5, 4);
            tbHoraFinal.Mask = "90:00";
            tbHoraFinal.Name = "tbHoraFinal";
            tbHoraFinal.Size = new Size(121, 27);
            tbHoraFinal.TabIndex = 17;
            tbHoraFinal.ValidatingType = typeof(DateTime);
            // 
            // tbHoraInicio
            // 
            tbHoraInicio.CutCopyMaskFormat = MaskFormat.IncludePromptAndLiterals;
            tbHoraInicio.Location = new Point(157, 217);
            tbHoraInicio.Margin = new Padding(5, 4, 5, 4);
            tbHoraInicio.Mask = "90:00";
            tbHoraInicio.Name = "tbHoraInicio";
            tbHoraInicio.Size = new Size(121, 27);
            tbHoraInicio.TabIndex = 16;
            tbHoraInicio.ValidatingType = typeof(DateTime);
            tbHoraInicio.MaskInputRejected += tbHoraInicio_MaskInputRejected;
            // 
            // lvEnsaios
            // 
            lvEnsaios.Location = new Point(925, 50);
            lvEnsaios.Margin = new Padding(5, 4, 5, 4);
            lvEnsaios.Name = "lvEnsaios";
            lvEnsaios.Size = new Size(405, 432);
            lvEnsaios.TabIndex = 15;
            lvEnsaios.UseCompatibleStateImageBehavior = false;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(1112, 9);
            label14.Margin = new Padding(5, 0, 5, 0);
            label14.Name = "label14";
            label14.Size = new Size(58, 20);
            label14.TabIndex = 14;
            label14.Text = "Ensaios";
            label14.Click += label14_Click;
            // 
            // lvAlunos
            // 
            lvAlunos.Location = new Point(679, 50);
            lvAlunos.Margin = new Padding(5, 4, 5, 4);
            lvAlunos.Name = "lvAlunos";
            lvAlunos.Size = new Size(217, 432);
            lvAlunos.TabIndex = 13;
            lvAlunos.UseCompatibleStateImageBehavior = false;
            // 
            // lvEquipamento
            // 
            lvEquipamento.Location = new Point(414, 50);
            lvEquipamento.Margin = new Padding(5, 4, 5, 4);
            lvEquipamento.Name = "lvEquipamento";
            lvEquipamento.Size = new Size(217, 432);
            lvEquipamento.TabIndex = 12;
            lvEquipamento.UseCompatibleStateImageBehavior = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(41, 273);
            label9.Margin = new Padding(5, 0, 5, 0);
            label9.Name = "label9";
            label9.Size = new Size(95, 20);
            label9.TabIndex = 11;
            label9.Text = "Horario Final";
            // 
            // btLimpar1
            // 
            btLimpar1.Location = new Point(249, 472);
            btLimpar1.Margin = new Padding(5, 4, 5, 4);
            btLimpar1.Name = "btLimpar1";
            btLimpar1.Size = new Size(126, 73);
            btLimpar1.TabIndex = 9;
            btLimpar1.Text = "Limpar";
            btLimpar1.UseVisualStyleBackColor = true;
            btLimpar1.Click += btLimpar1_Click;
            // 
            // btCadastroEnsaio
            // 
            btCadastroEnsaio.Location = new Point(66, 472);
            btCadastroEnsaio.Margin = new Padding(5, 4, 5, 4);
            btCadastroEnsaio.Name = "btCadastroEnsaio";
            btCadastroEnsaio.Size = new Size(126, 73);
            btCadastroEnsaio.TabIndex = 8;
            btCadastroEnsaio.Text = "Cadastrar Ensaio";
            btCadastroEnsaio.UseVisualStyleBackColor = true;
            btCadastroEnsaio.Click += btCadastroEnsaio_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(762, 9);
            label5.Margin = new Padding(5, 0, 5, 0);
            label5.Name = "label5";
            label5.Size = new Size(54, 20);
            label5.TabIndex = 7;
            label5.Text = "Alunos";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(473, 9);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(104, 20);
            label4.TabIndex = 6;
            label4.Text = "Equipamentos";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 216);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(100, 20);
            label3.TabIndex = 5;
            label3.Text = "Horario inicio";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(62, 156);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(74, 20);
            label2.TabIndex = 3;
            label2.Text = "Descrição";
            // 
            // tbDescricao
            // 
            tbDescricao.Location = new Point(157, 153);
            tbDescricao.Margin = new Padding(5, 4, 5, 4);
            tbDescricao.Name = "tbDescricao";
            tbDescricao.Size = new Size(121, 27);
            tbDescricao.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(95, 100);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(41, 20);
            label1.TabIndex = 1;
            label1.Text = "Data";
            label1.Click += label1_Click;
            // 
            // tbData
            // 
            tbData.CutCopyMaskFormat = MaskFormat.IncludePromptAndLiterals;
            tbData.Location = new Point(157, 97);
            tbData.Margin = new Padding(5, 4, 5, 4);
            tbData.Mask = "00/00/0000";
            tbData.Name = "tbData";
            tbData.Size = new Size(121, 27);
            tbData.TabIndex = 0;
            tbData.ValidatingType = typeof(DateTime);
            tbData.MaskInputRejected += tbData_MaskInputRejected;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(btAlunoAlterar);
            tabPage2.Controls.Add(rbAlunoAlterar);
            tabPage2.Controls.Add(btAlunoExcluir);
            tabPage2.Controls.Add(tbAlunoID);
            tabPage2.Controls.Add(lbAlunoID);
            tabPage2.Controls.Add(rbAlunoExcluir);
            tabPage2.Controls.Add(rbAlunoCadastrar);
            tabPage2.Controls.Add(lbAlunoMatricula);
            tabPage2.Controls.Add(tbAlunoMatricula);
            tabPage2.Controls.Add(lbAlunoCurso);
            tabPage2.Controls.Add(tbAlunoCurso);
            tabPage2.Controls.Add(lbAlunoNome);
            tabPage2.Controls.Add(tbAlunoNome);
            tabPage2.Controls.Add(btLimpar2);
            tabPage2.Controls.Add(btCadastroAluno);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Margin = new Padding(5, 4, 5, 4);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(5, 4, 5, 4);
            tabPage2.Size = new Size(1370, 623);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Alunos";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btAlunoAlterar
            // 
            btAlunoAlterar.Location = new Point(92, 352);
            btAlunoAlterar.Name = "btAlunoAlterar";
            btAlunoAlterar.Size = new Size(117, 73);
            btAlunoAlterar.TabIndex = 18;
            btAlunoAlterar.Text = "Alterar Aluno";
            btAlunoAlterar.UseVisualStyleBackColor = true;
            btAlunoAlterar.Click += btAlunoAlterar_Click;
            // 
            // rbAlunoAlterar
            // 
            rbAlunoAlterar.AutoSize = true;
            rbAlunoAlterar.Location = new Point(447, 25);
            rbAlunoAlterar.Name = "rbAlunoAlterar";
            rbAlunoAlterar.Size = new Size(75, 24);
            rbAlunoAlterar.TabIndex = 17;
            rbAlunoAlterar.TabStop = true;
            rbAlunoAlterar.Text = "Alterar";
            rbAlunoAlterar.UseVisualStyleBackColor = true;
            rbAlunoAlterar.CheckedChanged += rbAlunoAlterar_CheckedChanged;
            // 
            // btAlunoExcluir
            // 
            btAlunoExcluir.Location = new Point(92, 352);
            btAlunoExcluir.Name = "btAlunoExcluir";
            btAlunoExcluir.Size = new Size(117, 73);
            btAlunoExcluir.TabIndex = 16;
            btAlunoExcluir.Text = "Excluir Aluno";
            btAlunoExcluir.UseVisualStyleBackColor = true;
            btAlunoExcluir.Click += btAlunoExcluir_Click;
            // 
            // tbAlunoID
            // 
            tbAlunoID.Location = new Point(185, 82);
            tbAlunoID.Name = "tbAlunoID";
            tbAlunoID.Size = new Size(132, 27);
            tbAlunoID.TabIndex = 15;
            // 
            // lbAlunoID
            // 
            lbAlunoID.AutoSize = true;
            lbAlunoID.Location = new Point(91, 85);
            lbAlunoID.Name = "lbAlunoID";
            lbAlunoID.Size = new Size(67, 20);
            lbAlunoID.TabIndex = 14;
            lbAlunoID.Text = "ID Aluno";
            // 
            // rbAlunoExcluir
            // 
            rbAlunoExcluir.AutoSize = true;
            rbAlunoExcluir.Location = new Point(268, 25);
            rbAlunoExcluir.Name = "rbAlunoExcluir";
            rbAlunoExcluir.Size = new Size(73, 24);
            rbAlunoExcluir.TabIndex = 13;
            rbAlunoExcluir.TabStop = true;
            rbAlunoExcluir.Text = "Excluir";
            rbAlunoExcluir.UseVisualStyleBackColor = true;
            rbAlunoExcluir.CheckedChanged += rbAlunoExcluir_CheckedChanged;
            // 
            // rbAlunoCadastrar
            // 
            rbAlunoCadastrar.AutoSize = true;
            rbAlunoCadastrar.Location = new Point(92, 25);
            rbAlunoCadastrar.Name = "rbAlunoCadastrar";
            rbAlunoCadastrar.Size = new Size(93, 24);
            rbAlunoCadastrar.TabIndex = 12;
            rbAlunoCadastrar.TabStop = true;
            rbAlunoCadastrar.Text = "Cadastrar";
            rbAlunoCadastrar.UseVisualStyleBackColor = true;
            rbAlunoCadastrar.CheckedChanged += rbAlunoCadastrar_CheckedChanged;
            // 
            // lbAlunoMatricula
            // 
            lbAlunoMatricula.AutoSize = true;
            lbAlunoMatricula.Location = new Point(87, 259);
            lbAlunoMatricula.Margin = new Padding(5, 0, 5, 0);
            lbAlunoMatricula.Name = "lbAlunoMatricula";
            lbAlunoMatricula.Size = new Size(71, 20);
            lbAlunoMatricula.TabIndex = 11;
            lbAlunoMatricula.Text = "Matricula";
            // 
            // tbAlunoMatricula
            // 
            tbAlunoMatricula.Location = new Point(185, 252);
            tbAlunoMatricula.Margin = new Padding(5, 4, 5, 4);
            tbAlunoMatricula.Name = "tbAlunoMatricula";
            tbAlunoMatricula.Size = new Size(132, 27);
            tbAlunoMatricula.TabIndex = 10;
            // 
            // lbAlunoCurso
            // 
            lbAlunoCurso.AutoSize = true;
            lbAlunoCurso.Location = new Point(112, 192);
            lbAlunoCurso.Margin = new Padding(5, 0, 5, 0);
            lbAlunoCurso.Name = "lbAlunoCurso";
            lbAlunoCurso.Size = new Size(46, 20);
            lbAlunoCurso.TabIndex = 9;
            lbAlunoCurso.Text = "Curso";
            // 
            // tbAlunoCurso
            // 
            tbAlunoCurso.Location = new Point(185, 189);
            tbAlunoCurso.Margin = new Padding(5, 4, 5, 4);
            tbAlunoCurso.Name = "tbAlunoCurso";
            tbAlunoCurso.Size = new Size(132, 27);
            tbAlunoCurso.TabIndex = 8;
            // 
            // lbAlunoNome
            // 
            lbAlunoNome.AutoSize = true;
            lbAlunoNome.Location = new Point(112, 135);
            lbAlunoNome.Margin = new Padding(5, 0, 5, 0);
            lbAlunoNome.Name = "lbAlunoNome";
            lbAlunoNome.Size = new Size(50, 20);
            lbAlunoNome.TabIndex = 7;
            lbAlunoNome.Text = "Nome";
            // 
            // tbAlunoNome
            // 
            tbAlunoNome.Location = new Point(185, 132);
            tbAlunoNome.Margin = new Padding(5, 4, 5, 4);
            tbAlunoNome.Name = "tbAlunoNome";
            tbAlunoNome.Size = new Size(132, 27);
            tbAlunoNome.TabIndex = 6;
            // 
            // btLimpar2
            // 
            btLimpar2.Location = new Point(346, 352);
            btLimpar2.Margin = new Padding(5, 4, 5, 4);
            btLimpar2.Name = "btLimpar2";
            btLimpar2.Size = new Size(118, 73);
            btLimpar2.TabIndex = 1;
            btLimpar2.Text = "Limpar";
            btLimpar2.UseVisualStyleBackColor = true;
            btLimpar2.Click += btLimpar2_Click;
            // 
            // btCadastroAluno
            // 
            btCadastroAluno.Location = new Point(91, 352);
            btCadastroAluno.Margin = new Padding(5, 4, 5, 4);
            btCadastroAluno.Name = "btCadastroAluno";
            btCadastroAluno.Size = new Size(118, 73);
            btCadastroAluno.TabIndex = 0;
            btCadastroAluno.Text = "Cadastrar Aluno";
            btCadastroAluno.UseVisualStyleBackColor = true;
            btCadastroAluno.Click += btCadastroAluno_Click;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(btEquipamentoExcluir);
            tabPage3.Controls.Add(btEquipamentoAlterar);
            tabPage3.Controls.Add(label13);
            tabPage3.Controls.Add(tbEquipamentoID);
            tabPage3.Controls.Add(rbAlterar);
            tabPage3.Controls.Add(rbCadastrar);
            tabPage3.Controls.Add(label10);
            tabPage3.Controls.Add(tbEquipamentoStatus);
            tabPage3.Controls.Add(label11);
            tabPage3.Controls.Add(tbEquipamentoLocal);
            tabPage3.Controls.Add(label12);
            tabPage3.Controls.Add(tbEquipamentoNome);
            tabPage3.Controls.Add(btLimpar3);
            tabPage3.Controls.Add(btEquipamentoCadastrar);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Margin = new Padding(5, 4, 5, 4);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(1370, 623);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Equipamentos";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // btEquipamentoExcluir
            // 
            btEquipamentoExcluir.Location = new Point(558, 359);
            btEquipamentoExcluir.Name = "btEquipamentoExcluir";
            btEquipamentoExcluir.Size = new Size(118, 68);
            btEquipamentoExcluir.TabIndex = 23;
            btEquipamentoExcluir.Text = "Excluir equipamento";
            btEquipamentoExcluir.UseVisualStyleBackColor = true;
            btEquipamentoExcluir.Click += btEquipamentoExcluir_Click;
            // 
            // btEquipamentoAlterar
            // 
            btEquipamentoAlterar.Location = new Point(171, 357);
            btEquipamentoAlterar.Margin = new Padding(5, 4, 5, 4);
            btEquipamentoAlterar.Name = "btEquipamentoAlterar";
            btEquipamentoAlterar.Size = new Size(118, 73);
            btEquipamentoAlterar.TabIndex = 22;
            btEquipamentoAlterar.Text = "Alterar Equipamento";
            btEquipamentoAlterar.UseVisualStyleBackColor = true;
            btEquipamentoAlterar.Click += btEquipamentoAlterar_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(127, 88);
            label13.Margin = new Padding(5, 0, 5, 0);
            label13.Name = "label13";
            label13.Size = new Size(117, 20);
            label13.TabIndex = 21;
            label13.Text = "ID equipamento";
            // 
            // tbEquipamentoID
            // 
            tbEquipamentoID.Location = new Point(267, 83);
            tbEquipamentoID.Margin = new Padding(5, 4, 5, 4);
            tbEquipamentoID.Name = "tbEquipamentoID";
            tbEquipamentoID.Size = new Size(132, 27);
            tbEquipamentoID.TabIndex = 20;
            // 
            // rbAlterar
            // 
            rbAlterar.AutoSize = true;
            rbAlterar.Location = new Point(267, 20);
            rbAlterar.Margin = new Padding(5, 4, 5, 4);
            rbAlterar.Name = "rbAlterar";
            rbAlterar.Size = new Size(75, 24);
            rbAlterar.TabIndex = 19;
            rbAlterar.TabStop = true;
            rbAlterar.Text = "Alterar";
            rbAlterar.UseVisualStyleBackColor = true;
            rbAlterar.CheckedChanged += rbAlterar_CheckedChanged;
            // 
            // rbCadastrar
            // 
            rbCadastrar.AutoSize = true;
            rbCadastrar.Location = new Point(32, 20);
            rbCadastrar.Margin = new Padding(5, 4, 5, 4);
            rbCadastrar.Name = "rbCadastrar";
            rbCadastrar.Size = new Size(93, 24);
            rbCadastrar.TabIndex = 18;
            rbCadastrar.TabStop = true;
            rbCadastrar.Text = "Cadastrar";
            rbCadastrar.UseVisualStyleBackColor = true;
            rbCadastrar.CheckedChanged += rbCadastrar_CheckedChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(186, 261);
            label10.Margin = new Padding(5, 0, 5, 0);
            label10.Name = "label10";
            label10.Size = new Size(49, 20);
            label10.TabIndex = 17;
            label10.Text = "Status";
            // 
            // tbEquipamentoStatus
            // 
            tbEquipamentoStatus.Location = new Point(267, 257);
            tbEquipamentoStatus.Margin = new Padding(5, 4, 5, 4);
            tbEquipamentoStatus.Name = "tbEquipamentoStatus";
            tbEquipamentoStatus.Size = new Size(132, 27);
            tbEquipamentoStatus.TabIndex = 16;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(168, 199);
            label11.Margin = new Padding(5, 0, 5, 0);
            label11.Name = "label11";
            label11.Size = new Size(87, 20);
            label11.TabIndex = 15;
            label11.Text = "Localização";
            // 
            // tbEquipamentoLocal
            // 
            tbEquipamentoLocal.Location = new Point(267, 193);
            tbEquipamentoLocal.Margin = new Padding(5, 4, 5, 4);
            tbEquipamentoLocal.Name = "tbEquipamentoLocal";
            tbEquipamentoLocal.Size = new Size(132, 27);
            tbEquipamentoLocal.TabIndex = 14;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(120, 148);
            label12.Margin = new Padding(5, 0, 5, 0);
            label12.Name = "label12";
            label12.Size = new Size(143, 20);
            label12.TabIndex = 13;
            label12.Text = "Nome Equipamento";
            // 
            // tbEquipamentoNome
            // 
            tbEquipamentoNome.Location = new Point(267, 137);
            tbEquipamentoNome.Margin = new Padding(5, 4, 5, 4);
            tbEquipamentoNome.Name = "tbEquipamentoNome";
            tbEquipamentoNome.Size = new Size(132, 27);
            tbEquipamentoNome.TabIndex = 12;
            // 
            // btLimpar3
            // 
            btLimpar3.Location = new Point(379, 357);
            btLimpar3.Margin = new Padding(5, 4, 5, 4);
            btLimpar3.Name = "btLimpar3";
            btLimpar3.Size = new Size(118, 73);
            btLimpar3.TabIndex = 3;
            btLimpar3.Text = "Limpar";
            btLimpar3.UseVisualStyleBackColor = true;
            btLimpar3.Click += btLimpar3_Click;
            // 
            // btEquipamentoCadastrar
            // 
            btEquipamentoCadastrar.Location = new Point(171, 357);
            btEquipamentoCadastrar.Margin = new Padding(5, 4, 5, 4);
            btEquipamentoCadastrar.Name = "btEquipamentoCadastrar";
            btEquipamentoCadastrar.Size = new Size(118, 73);
            btEquipamentoCadastrar.TabIndex = 2;
            btEquipamentoCadastrar.Text = "Cadastrar Equipamento";
            btEquipamentoCadastrar.UseVisualStyleBackColor = true;
            btEquipamentoCadastrar.Click += btEquipamentoCadastrar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1409, 692);
            Controls.Add(btCadastroEquipamento);
            Margin = new Padding(5, 4, 5, 4);
            Name = "Form1";
            Text = "Form1";
            btCadastroEquipamento.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ResumeLayout(false);

        }




        #endregion

        private System.Windows.Forms.TabControl btCadastroEquipamento;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MaskedTextBox tbData;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbDescricao;
        private System.Windows.Forms.Button btLimpar1;
        private System.Windows.Forms.Button btCadastroEnsaio;
        private System.Windows.Forms.Button btLimpar2;
        private System.Windows.Forms.Button btCadastroAluno;
        private System.Windows.Forms.Button btLimpar3;
        private System.Windows.Forms.Button btEquipamentoCadastrar;
        private System.Windows.Forms.Label lbAlunoCurso;
        private System.Windows.Forms.TextBox tbAlunoCurso;
        private System.Windows.Forms.Label lbAlunoNome;
        private System.Windows.Forms.TextBox tbAlunoNome;
        private System.Windows.Forms.Label lbAlunoMatricula;
        private System.Windows.Forms.TextBox tbAlunoMatricula;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tbEquipamentoStatus;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox tbEquipamentoLocal;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox tbEquipamentoNome;
        private System.Windows.Forms.Button btEquipamentoAlterar;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox tbEquipamentoID;
        private System.Windows.Forms.RadioButton rbAlterar;
        private System.Windows.Forms.RadioButton rbCadastrar;
        private System.Windows.Forms.ListView lvAlunos;
        private System.Windows.Forms.ListView lvEquipamento;
        private System.Windows.Forms.ListView lvEnsaios;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.MaskedTextBox tbHoraFinal;
        private System.Windows.Forms.MaskedTextBox tbHoraInicio;
        private Button btAtualizar;
        private Label label16;
        private Label label15;
        private TextBox tbIDEquipamento;
        private TextBox tbIDAluno;
        private RadioButton rbAlunoExcluir;
        private RadioButton rbAlunoCadastrar;
        private TextBox tbAlunoID;
        private Label lbAlunoID;
        private Button btAlunoExcluir;
        private RadioButton rbAlunoAlterar;
        private Button btAlunoAlterar;
        private Button btEquipamentoExcluir;
        private Label lbEnsaioID;
        private TextBox tbEnsaioID;
        private Button btEnsaioExcluir;
        private Button btEnsaioAlterar;
        private RadioButton rbEnsaiosAlterar;
        private RadioButton rbEnsaiosCadastrar;
    }
}

