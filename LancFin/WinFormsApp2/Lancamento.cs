using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp2
{
    internal class Lancamento
    {
        public int id;
        public string descricao;
        public double valor;
        public DateTime dataLanc;
        public string tipo;
        public string banco;

        public bool gravarLancamento()
        {
            Banco banco = new Banco();

            SqlConnection cn = banco.abrirConexao();
            SqlTransaction tran = cn.BeginTransaction();
            SqlCommand command = new SqlCommand();

            command.Connection = cn;
            command.Transaction = tran;
            command.CommandType = CommandType.Text;

            command.CommandText = "insert into lancamentos " +
                "values (@descricao, @valor, @dataLanc, @tipo);";
            command.Parameters.Add("@descricao", SqlDbType.VarChar);
            command.Parameters.Add("@valor", SqlDbType.Float);
            command.Parameters.Add("@dataLanc", SqlDbType.Date);
            command.Parameters.Add("@tipo", SqlDbType.VarChar);
            command.Parameters[0].Value = descricao;
            command.Parameters[1].Value = valor;
            command.Parameters[2].Value = dataLanc;
            command.Parameters[3].Value = tipo;


            try
            {
                command.ExecuteNonQuery();
                tran.Commit();
                return true;
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return false;
            }
            finally
            {
                banco.fecharConexao();
            }
        }

        public bool excluirLancamento()
        {
            Banco bd = new Banco();

            SqlConnection cn = bd.abrirConexao();
            SqlTransaction tran = cn.BeginTransaction();
            SqlCommand command = new SqlCommand();

            command.Connection = cn;
            command.Transaction = tran;
            command.CommandType = CommandType.Text;
            command.CommandText = "delete from lancamentos where id = @id";
            command.Parameters.Add("@id", SqlDbType.Int);
            command.Parameters[0].Value = id;

            try
            {
                command.ExecuteNonQuery();
                tran.Commit();
                return true;
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return false;
            }
            finally
            {
                bd.fecharConexao();
            }
        }

        public bool atualizarLancamento()
        {
            Banco bd = new Banco();

            SqlConnection cn = bd.abrirConexao();
            SqlTransaction tran = cn.BeginTransaction();

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.Transaction = tran;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "update lancamentos set descricao = @descricao, " +
                "valor = @valor, dataLanc = @dataLanc, tipo = @tipo where id = @id";
            cmd.Parameters.Add("@descricao", SqlDbType.VarChar);
            cmd.Parameters.Add("@valor", SqlDbType.Float);
            cmd.Parameters.Add("@dataLanc", SqlDbType.Date);
            cmd.Parameters.Add("@tipo", SqlDbType.VarChar);
            cmd.Parameters.Add("@id", SqlDbType.Int);
            cmd.Parameters[0].Value = descricao;
            cmd.Parameters[1].Value = valor;
            cmd.Parameters[2].Value = dataLanc;
            cmd.Parameters[3].Value = tipo;
            cmd.Parameters[4].Value = id;

            try
            {
                cmd.ExecuteNonQuery();
                tran.Commit();
                return true;
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return false;
            }
            finally
            {
                bd.fecharConexao();
            }
        }

        


    }
}
