namespace ObjetoTransferencia
{
    public class Curso
    {
        public int Id { get; set; }
        public string NomeCurso { get; set; }


        //Construtor
        public Curso(int id, string name)
        {
            Id = id;
            NomeCurso = name;
        }
    }
}
    public enum TipoOperacaoCurso
{
    Inserir,
    Alterar,
    Excluir
}

