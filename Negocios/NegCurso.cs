using AcessoDados;
using Microsoft.Data.SqlClient;
using ObjetoTransferencia;
using System.ComponentModel;
using System.Data;

namespace Negocios
{
    public class NegCurso
    {
        private ConexaoSqlServer sqlServer = new ConexaoSqlServer();

        //Buscar Curso por Nome
        public BindingList<Curso> BuscarCursoPorNome(string nome)
        {
            try
            {
                DataTable tabelaResultado;
                BindingList<Curso> cursos = new BindingList<Curso>();
                sqlServer.LimparParametros();
                sqlServer.AdicionarParametro(new SqlParameter("@Nome", nome));
                string comando = "exec uspListarCursos @Nome";
                tabelaResultado = sqlServer.ExecutarConsulta(comando, CommandType.Text);

                foreach (DataRow row in tabelaResultado.Rows)
                {
                    Curso curso = new Curso
                        (

                        Convert.ToInt32(row["Id"]),
                        row["NomeCurso"].ToString()

                        );
                    cursos.Add( curso );
                }
                return cursos;
            }
            catch (Exception ex)
            {
                throw new Exception("Não foi possível realizar busca dos cursos" + ex.Message);
            }
        }
    }
}
