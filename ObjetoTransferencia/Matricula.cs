namespace ObjetoTransferencia
{
    public class Matricula
    {
        public int Id { get; set; }
        public Aluno Aluno { get; set; }
        public Curso Curso { get; set; }

        //Construtor
        public Matricula(int id, Aluno aluno, Curso curso)
        {
           Id = id;
           Aluno = aluno;
           Curso = curso;
        }
    }
}
public enum TipoOperacaoMatricula
{
    Inserir,
    Alterar,
    Excluir
}

