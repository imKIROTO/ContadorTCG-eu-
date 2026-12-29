var pikachu = new Pokemon("Pikachu", 70);

while (pikachu.PsAtual > 0)
{
    Console.Write($"Dano: ");
    string? entrada = Console.ReadLine();
    if (int.TryParse(entrada, out int dano))
    {
        if (pikachu.ReceberDano(dano))
        {
            pikachu.Consultar();
        } 
        
    }
    else
    {
        Console.WriteLine($"entrada invalida.");
    }
    
}
Console.WriteLine($"{pikachu.Nome} nocauteado!");




public class Pokemon(string nome, int psMaximo)
{
    public string Nome { get; private set; } = nome;
    public int PsMaximo { get; private set; } = psMaximo;
    public int PsAtual => Math.Max(0, PsMaximo - Dano);
    public int Dano { get; private set;}


    public void Consultar()
    {
        Console.WriteLine($"Nome: {Nome} - Vida: {PsAtual}/{PsMaximo} - Dano Recebido: {Dano}");
    }

    public bool ReceberDano(int danoRecebido)
    {
        if (danoRecebido <= 0)
        {
            Console.WriteLine("Dano invalido!");
            return false;
        }

        
        Dano += danoRecebido;
        
        return true;

    }

}

//sessão 2 - sets publicos corrigidos. dano acima da vida maxima do pokemon permitido, quero ver quanto de dano o pokemon tomou no total, caso ele tome 50 + 120 de doispokemon, gostaria de ver. ordem de vida atual e maxima alteradas. nome "dano" alterado para "danoRecebido". nome "Bater" alterado para "Apanhou" para melhor leitura. ordem "Apanhou(-20)" bloqueada, executa mas aparece mensagem de erro. variavel "pikachu" alterada para minuscula.
//sessão 3 - deposi de te pedir pra me explicar, tive que excluir o if que zera a vida se ela ficar negativa e PsAtual -= danoRecebido;.  ps atual ja atualiza a conta.