
string nome = "Valdir";

int idade = 17;

//tipo de variavel para valores decimas: 1.5, 2.5 e etc
float altura = 1.75f;
double preco = 17.5;
decimal saldo = 1000.50m;

//tipo de variavel para valores logicos: true ou false
bool estudante = true;  

//tipo de variavel para valores unicos: 'A', 'B' e etc
char genero = 'M';

//tipo de variavel para valores constantes: PI = 3.14
const double PI = 3.14;

Console.WriteLine(nome);

Console.WriteLine($"O {nome} tem {idade} anos.");

Console.WriteLine("O " +nome+ " tem " +idade+ " anos.");

// Utilizando /n para pular uma linha
// Semalhante ao <br> do HTML que já utilizamos
Console.WriteLine($"\n O vvalor de pi é: {PI}");


