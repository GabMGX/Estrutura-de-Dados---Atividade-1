int[][] notas_alunos = new int[3][];

notas_alunos[0] = new int[] { 70, 80, 90 };
notas_alunos[1] = new int[] { 60, 45 };
notas_alunos[2] = new int[] { 80, 95, 100, 88 };


Console.WriteLine("Estrutura de notas:");
int count = 0;
foreach (int[] aluno in notas_alunos)
{
    Console.Write($"Aluno {count}: ");
    count++;
    foreach (int nota in aluno)
    {
        Console.Write(nota + " ");
    }
    Console.WriteLine();
}


static bool LinearSearch(int[][] alunos, int valor)
{
    foreach (int[] aluno in alunos)
    {
        foreach (int nota in aluno)
        {
            if (nota == valor) {
                return true;
            }
        }
    }

    return false;
}


while (true)
{
    Console.Write("\n\nDigite uma nota para buscar: ");

    int notaBusca = int.Parse(Console.ReadLine());

    bool encontrada = LinearSearch(notas_alunos, notaBusca);

    if (encontrada)
        Console.WriteLine($"A nota {notaBusca} foi encontrada no sistema.");
    else
        Console.WriteLine($"A nota {notaBusca} NÃO consta nos registros.");
}