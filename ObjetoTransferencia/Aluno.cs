namespace ObjetoTransferencia
{
    public class Aluno
    {
        public int Id { get; set; }
        public string nomeAluno { get; set; }
        public int Idade { get; set; }
        public bool Ativo { get; set; }


        //Construtor
        public Aluno(int id, string name, int idade, bool ativo)
        {
            Id = id;
            nomeAluno = name;
            Idade = idade;
            Ativo = ativo;
        }
    }
}
public enum TipoOperacaoAluno
{
    Inserir,
    Alterar,
    Excluir
}
