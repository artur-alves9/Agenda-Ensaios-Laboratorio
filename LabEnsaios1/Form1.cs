using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabEnsaios1
{
    public partial class Form1 : Form
    {
        private readonly AlunoRepository alunoRepository = new AlunoRepository();
        private readonly EquipamentosRepository equipamentosRepository = new EquipamentosRepository();
        private readonly EnsaiosRepository ensaiosRepository = new EnsaiosRepository();
        public Form1()
        {
            InitializeComponent();
            rbCadastrar.Checked = true;
            rbAlunoCadastrar.Checked = true;
            rbEnsaiosCadastrar.Checked = true;
            GerarLvAluno();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void tbData_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void btLimpar1_Click(object sender, EventArgs e)
        {
            tbData.Text = string.Empty;
            tbDescricao.Text = string.Empty;
            tbHoraInicio.Text = string.Empty;
            tbHoraFinal.Text = string.Empty;
        }

        private void btLimpar2_Click(object sender, EventArgs e)
        {
            tbAlunoNome.Text = string.Empty;
            tbAlunoCurso.Text = string.Empty;
            tbAlunoMatricula.Text = string.Empty;
        }

        private void btLimpar3_Click(object sender, EventArgs e)
        {
            tbEquipamentoID.Text = string.Empty;
            tbEquipamentoLocal.Text = string.Empty;
            tbEquipamentoNome.Text = string.Empty;
            tbEquipamentoStatus.Text = string.Empty;
        }

        private void rbCadastrar_CheckedChanged(object sender, EventArgs e)
        {
            tbEquipamentoID.Visible = false;
            label13.Visible = false;
            btCadastroEnsaio.Visible = true;
            btEquipamentoAlterar.Visible = false;
            btEquipamentoExcluir.Visible = false;
        }

        private void rbAlterar_CheckedChanged(object sender, EventArgs e)
        {
            tbEquipamentoID.Visible = true;
            label13.Visible = true;
            btCadastroEnsaio.Visible = false;
            btEquipamentoAlterar.Visible = true;
            btEquipamentoExcluir.Visible = true;
        }

        private void tbHoraInicio_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void btCadastroAluno_Click(object sender, EventArgs e)
        {
            if (Validar_Aluno())
            {
                Aluno a1 = new Aluno(Convert.ToString(tbAlunoNome.Text), Convert.ToString(tbAlunoCurso.Text), Convert.ToString(tbAlunoMatricula.Text));
                alunoRepository.Cadastrar(a1);
                MessageBox.Show("Aluno cadastrado!");
            }


        }

        private bool Validar_Aluno()
        {

            if (tbAlunoNome.Text == string.Empty)
            {
                MessageBox.Show("Preencha o Nome");
                return false;
            }
            if (tbAlunoCurso.Text == string.Empty)
            {
                MessageBox.Show("Preencha o Curso");
                return false;
            }
            if (tbAlunoMatricula.Text == string.Empty)
            {
                MessageBox.Show("Preencha a Matricula");
                return false;
            }
            else return true;
        }

        public void GerarLvAluno()
        {
            // ===== Alunos =====
            lvAlunos.View = View.Details;
            lvAlunos.FullRowSelect = true;
            lvAlunos.Columns.Clear();
            lvAlunos.Columns.Add("ID", 60, HorizontalAlignment.Center);
            lvAlunos.Columns.Add("Nome", 180, HorizontalAlignment.Left);

            // ===== Equipamentos =====
            lvEquipamento.View = View.Details;
            lvEquipamento.FullRowSelect = true;
            lvEquipamento.Columns.Clear();
            lvEquipamento.Columns.Add("ID", 60, HorizontalAlignment.Center);
            lvEquipamento.Columns.Add("Nome", 60, HorizontalAlignment.Left);
            lvEquipamento.Columns.Add("Status", 50, HorizontalAlignment.Center);

            // ===== Ensaios =====
            lvEnsaios.View = View.Details;
            lvEnsaios.FullRowSelect = true;
            lvEnsaios.Columns.Clear();
            lvEnsaios.Columns.Add("ID", 50, HorizontalAlignment.Left);
            lvEnsaios.Columns.Add("Equipamento", 80, HorizontalAlignment.Left);
            lvEnsaios.Columns.Add("Data", 50, HorizontalAlignment.Center);
            lvEnsaios.Columns.Add("Início", 60, HorizontalAlignment.Center);
            lvEnsaios.Columns.Add("Fim", 40, HorizontalAlignment.Center);
            lvEnsaios.Columns.Add("Aluno", 60, HorizontalAlignment.Left);


            /* string[] rowData = { mkCPFCNPJ.Text, tbNOME.Text, tbCIDADE.Text, tbFILHOSFUNCIONARIOS.Text, tbSALARIOFATURAMENTO.Text, Convert.ToString(p1.CalcCredito()) };
             ListViewItem newItem = new ListViewItem(rowData);
             lvPF.Items.Add(newItem);*/
        }

        private void button1_Click(object sender, EventArgs e)
        {
            alunoRepository.ConsultarTodosEExibir(lvAlunos);
            equipamentosRepository.ConsultarTodosEExibir(lvEquipamento);
            ensaiosRepository.AtualizarListView(lvEnsaios);
        }

        private bool Validar_Equipamento()
        {


            if (rbCadastrar.Checked && tbEquipamentoNome.Text == string.Empty)
            {
                MessageBox.Show("Preencha o Nome");
                return false;
            }
            if (rbCadastrar.Checked && tbEquipamentoLocal.Text == string.Empty)
            {
                MessageBox.Show("Preencha o local");
                return false;
            }
            if (rbCadastrar.Checked && tbEquipamentoStatus.Text == string.Empty)
            {
                MessageBox.Show("Preencha o status");
                return false;
            }

            if (!rbCadastrar.Checked && tbEquipamentoID.Text == string.Empty)
            {
                MessageBox.Show("Preencha o ID para alterar");
                return false;
            }
            else
            {
                return true;
            }
        }

        private void btEquipamentoCadastrar_Click(object sender, EventArgs e)
        {
            if (Validar_Equipamento())
            {
                Equipamento e1 = new Equipamento(tbEquipamentoNome.Text, tbEquipamentoLocal.Text, tbEquipamentoStatus.Text);
                equipamentosRepository.Cadastrar(e1);
                MessageBox.Show("Equipamento Cadastrado!");
            }
        }
        private void btCadastroEnsaio_Click(object sender, EventArgs e)
        {
            try
            {
                // Suponha que você tenha DateTimePickers e ComboBoxes
                DateTime data = DateTime.Parse(tbData.Text);
                TimeSpan inicio = TimeSpan.Parse(tbHoraInicio.Text);
                TimeSpan fim = TimeSpan.Parse(tbHoraFinal.Text);
                int idAluno = Convert.ToInt32(tbIDAluno.Text);
                int idEquip = Convert.ToInt32(tbIDEquipamento.Text);
                string descricao = tbDescricao.Text;
                ensaiosRepository.CadastrarEnsaio(data, inicio, fim, idAluno, idEquip, descricao);
                MessageBox.Show("Ensaio cadastrado com sucesso!");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Conflito de horário", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar: " + ex.Message);
            }
        }

        private void btEquipamentoAlterar_Click(object sender, EventArgs e)
        {
            if (Validar_Equipamento())
            {
                try
                {
                    equipamentosRepository.AlterarEquipamento(Convert.ToInt32(tbEquipamentoID.Text),
                    tbEquipamentoNome.Text, tbEquipamentoStatus.Text, tbEquipamentoLocal.Text.Trim());
                    MessageBox.Show("Equipamento atualizado com sucesso!");
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao atualizar: " + ex.Message,
                       "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void rbAlunoCadastrar_CheckedChanged(object sender, EventArgs e)
        {
            tbAlunoID.Visible = false;
            lbAlunoID.Visible = false;

            btCadastroAluno.Visible = true;
            btAlunoExcluir.Visible = false;
            btAlunoAlterar.Visible = false;

            tbAlunoNome.Visible = true;
            tbAlunoMatricula.Visible = true;
            tbAlunoCurso.Visible = true;
            lbAlunoNome.Visible = true;
            lbAlunoMatricula.Visible = true;
            lbAlunoCurso.Visible = true;
        }

        private void rbAlunoExcluir_CheckedChanged(object sender, EventArgs e)
        {
            tbAlunoID.Visible = true;
            lbAlunoID.Visible = true;

            tbAlunoNome.Visible = false;
            tbAlunoMatricula.Visible = false;
            tbAlunoCurso.Visible = false;
            lbAlunoNome.Visible = false;
            lbAlunoMatricula.Visible = false;
            lbAlunoCurso.Visible = false;

            btAlunoExcluir.Visible = true;
            btCadastroAluno.Visible = false;
            btAlunoAlterar.Visible = false;
        }

        private void rbAlunoAlterar_CheckedChanged(object sender, EventArgs e)
        {
            tbAlunoID.Visible = true;
            lbAlunoID.Visible = true;

            tbAlunoNome.Visible = true;
            tbAlunoMatricula.Visible = true;
            tbAlunoCurso.Visible = true;
            lbAlunoNome.Visible = true;
            lbAlunoMatricula.Visible = true;
            lbAlunoCurso.Visible = true;

            btCadastroAluno.Visible = false;
            btAlunoExcluir.Visible = false;
            btAlunoAlterar.Visible = true;
        }

        private void btAlunoExcluir_Click(object sender, EventArgs e)
        {
            if (tbAlunoID.Text == string.Empty)
            {
                MessageBox.Show("Preencha o ID do aluno!");
            }
            else
            {
                try
                {
                    alunoRepository.Excluir(Convert.ToInt32(tbAlunoID.Text));
                    MessageBox.Show("Aluno Excluido com sucesso!");
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao atualizar: " + ex.Message,
                       "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btAlunoAlterar_Click(object sender, EventArgs e)
        {
            if (Validar_Aluno() && !(tbAlunoID.Text == string.Empty))
            {
                try
                {
                    alunoRepository.Alterar(Convert.ToInt32(tbAlunoID.Text), tbAlunoNome.Text,
                        tbAlunoCurso.Text, tbAlunoMatricula.Text);
                    MessageBox.Show("Aluno Alterado com Sucesso!");

                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao atualizar: " + ex.Message,
                       "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Preencha o ID do aluno!");
            }
        }

        private void btEquipamentoExcluir_Click(object sender, EventArgs e)
        {
            if (tbEquipamentoID.Text == string.Empty)
            {
                MessageBox.Show("Insira o ID do equipamento");
            }
            else
            {
                try
                {
                    equipamentosRepository.Excluir(Convert.ToInt32(tbEquipamentoID.Text));
                    MessageBox.Show("Equipamento Excluido!");
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao atualizar: " + ex.Message,
                       "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void rbEnsaiosAlterar_CheckedChanged(object sender, EventArgs e)
        {
            btEnsaioAlterar.Visible = true;
            btEnsaioExcluir.Visible = true;
            btCadastroEnsaio.Visible = false;
            tbEnsaioID.Visible = true;
            lbEnsaioID.Visible = true;
        }

        private void rbEnsaiosCadastrar_CheckedChanged(object sender, EventArgs e)
        {
            btEnsaioAlterar.Visible = false;
            btEnsaioExcluir.Visible = false;
            btCadastroEnsaio.Visible = true;
            tbEnsaioID.Visible = false;
            lbEnsaioID.Visible = false;
        }

        private void btEnsaioExcluir_Click(object sender, EventArgs e)
        {
            if (tbEnsaioID.Text == string.Empty)
            {
                MessageBox.Show("Preencha o ID do ensaio para exlcui-lo!");
            }
            else
            {
                try
                {
                    ensaiosRepository.Excluir(Convert.ToInt32(tbEnsaioID.Text));
                    MessageBox.Show("Ensaio Excluido!");
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao atualizar: " + ex.Message,
                       "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btEnsaioAlterar_Click(object sender, EventArgs e)
        {
            try
            {
                // Suponha que você tenha DateTimePickers e ComboBoxes
                DateTime data = DateTime.Parse(tbData.Text);
                TimeSpan inicio = TimeSpan.Parse(tbHoraInicio.Text);
                TimeSpan fim = TimeSpan.Parse(tbHoraFinal.Text);
                int idAluno = Convert.ToInt32(tbIDAluno.Text);
                int idEquip = Convert.ToInt32(tbIDEquipamento.Text);
                int idEnsaio = Convert.ToInt32(tbEnsaioID.Text);
                string descricao = tbDescricao.Text;
                ensaiosRepository.AlterarEnsaio(idEnsaio,idAluno,idEquip,data,descricao,inicio,fim);
                MessageBox.Show("Ensaio Alterado com sucesso!");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Conflito de horário", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar: " + ex.Message);
            }
        }
    }
}

