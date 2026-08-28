/* 1- Atividade*/

// Console.WriteLine("Insira a primeira numeração");
// double n1 = double.Parse(Console.ReadLine()!);

// Console.WriteLine("Insira a segunda numeração");
// double n2 = double.Parse(Console.ReadLine()!);

// if(n1 > n2)
// {
//     Console.WriteLine("O Primero numero é maior");
// }
// else if(n1 == n2)
// {
//     Console.WriteLine("Os numeros são iguais");
// }
// else{
//     Console.WriteLine("O segundo numero é Maior");
// }

/*2 - Atividade*/

// Console.WriteLine("Digite sua Numeração");
// double N1 = double.Parse(Console.ReadLine()!);

// if(N1 % 2 == 0)
// {
//     Console.WriteLine("Este numero é Par");
// }
// else
// {
//     Console.WriteLine("Este numero é ímpar");
// }


/*3- Atividade*/

// using System.Diagnostics;

// Console.WriteLine("Digite seu primeiro numero");
// double n1 = double.Parse(Console.ReadLine()!);

// Console.WriteLine("Digite seu segundo numero");
// double n2 = double.Parse(Console.ReadLine()!);

// Console.WriteLine("Digite a operação que deseja fazer : \n");
// Console.Write("1- Multiplicação \n");
// Console.Write("2- Divisão \n");
// Console.Write("3 - Soma \n");
// Console.Write("4 - Subtrair \n");
// string opcao = Console.ReadLine()!;

// double Media = 0;

// if(opcao == "1")
// {
//     Media = n1 * n2;
//     Console.WriteLine(Media);
// }
// else if (opcao == "2"){
//     Media = n1 / n2;
//     Console.WriteLine(Media);
// }
// else if (opcao == "3")
// {
//     Media = n1 + n2;
//     Console.WriteLine(Media);
// }
// else if(opcao == "4")
// {
//     Media = n1 - n2;
//     Console.WriteLine(Media);
// }
// else
// {
//     Console.WriteLine("Esta opção não existe");
// }

/* 4 - Atividade*/

// using System.Runtime.InteropServices;

// Console.WriteLine("Digite o numero que deseja");
// int n1 = int.Parse(Console.ReadLine()!);

// for(int i = 1; i < 11; i++)
// {
//     int resultado = n1 * i;
//     Console.WriteLine(n1 + " X " + i + " = " + resultado);
// }

/* 5 - Atividade*/

// double soma = 0;
// double maior = 0;
// double menor = 10;

// for(int i = 1; i <= 10; i++)
// {
//     Console.WriteLine("Digite a nota do aluno " + i);
//     double nota = double.Parse(Console.ReadLine()!);

//     soma = soma + nota;

//     if(nota > maior)
//     {
//         maior = nota;
//     }

//     if(nota < menor)
//     {
//         menor = nota;
//     }
// }

// double media = soma / 10;

// Console.WriteLine("Média da turma: " + media);
// Console.WriteLine("Maior nota: " + maior);
// Console.WriteLine("Menor nota: " + menor);

/* 6 - Atividade*/

// Console.WriteLine("Digite uma frase");
// string frase = Console.ReadLine()!.ToLower();

// int quantidade = 0;

// for(int i = 0; i < frase.Length; i++)
// {
//     if(frase[i] == 'a' ||
//        frase[i] == 'e' ||
//        frase[i] == 'i' ||
//        frase[i] == 'o' ||
//        frase[i] == 'u')
//     {
//         quantidade++;
//     }
// }

// Console.WriteLine("Quantidade de vogais: " + quantidade);

/* 7 - Atividade*/

// Console.WriteLine("Digite o número secreto");
// int numero = int.Parse(Console.ReadLine()!);

// int tentativa = 0;
// int quantidadeTentativas = 0;

// while(tentativa != numero)
// {
//     Console.WriteLine("Digite sua tentativa");
//     tentativa = int.Parse(Console.ReadLine()!);

//     quantidadeTentativas++;

//     if(tentativa > numero)
//     {
//         Console.WriteLine("Menor");
//     }
//     else if(tentativa < numero)
//     {
//         Console.WriteLine("Maior");
//     }
//     else
//     {
//         Console.WriteLine("Você acertou!");
//         Console.WriteLine("Quantidade de tentativas: " + quantidadeTentativas);
//     }
// }

/* 8 - Atividade*/

// int[] numeros = new int[5];

// for(int i = 0; i < 5; i++)
// {
//     Console.WriteLine("Digite o " + (i + 1) + "º número");
//     numeros[i] = int.Parse(Console.ReadLine()!);
// }

// for(int i = 0; i < 5; i++)
// {
//     for(int j = i + 1; j < 5; j++)
//     {
//         if(numeros[i] > numeros[j])
//         {
//             int aux = numeros[i];
//             numeros[i] = numeros[j];
//             numeros[j] = aux;
//         }
//     }
// }

// Console.WriteLine("Números em ordem crescente:");

// for(int i = 0; i < 5; i++)
// {
//     Console.WriteLine(numeros[i]);
// }

/* 9 - Atividade*/

// string[] produtos = new string[5];
// double[] precos = new double[5];

// double soma = 0;
// int maior = 0;
// int menor = 0;

// for(int i = 0; i < 5; i++)
// {
//     Console.WriteLine("Digite o nome do produto " + (i + 1));
//     produtos[i] = Console.ReadLine()!;

//     Console.WriteLine("Digite o preço do produto");
//     precos[i] = double.Parse(Console.ReadLine()!);

//     soma = soma + precos[i];

//     if(precos[i] > precos[maior])
//     {
//         maior = i;
//     }

//     if(precos[i] < precos[menor])
//     {
//         menor = i;
//     }
// }

// double media = soma / 5;

// Console.WriteLine("Produto mais caro: " + produtos[maior]);
// Console.WriteLine("Preço: R$ " + precos[maior]);

// Console.WriteLine("Produto mais barato: " + produtos[menor]);
// Console.WriteLine("Preço: R$ " + precos[menor]);

// Console.WriteLine("Média dos preços: R$ " + media);

/*10 - Atividade*/

using Dia_07._08;

CaixaEletronico caixa = new CaixaEletronico();

int opcao = 0;
int tentativasSaque = 0;

while(opcao != 5)
{
    Console.WriteLine("\n===== CAIXA ELETRÔNICO =====");
    Console.WriteLine("1 - Consultar saldo");
    Console.WriteLine("2 - Depositar");
    Console.WriteLine("3 - Sacar");
    Console.WriteLine("4 - Extrato");
    Console.WriteLine("5 - Sair");
    Console.WriteLine("6 - Desfazer última operação");
    Console.WriteLine("7 - Total movimentado no dia");

    Console.WriteLine("Digite uma opção:");
    opcao = int.Parse(Console.ReadLine()!);


    if(opcao == 1)
    {
        Console.WriteLine("Seu saldo é: R$ " + caixa.Saldo);
    }


    else if(opcao == 2)
    {
        Console.WriteLine("Digite o valor que deseja depositar:");
        double valor = double.Parse(Console.ReadLine()!);

        if(valor > 0)
        {
            caixa.Depositar(valor);

            Console.WriteLine("Depósito realizado com sucesso.");

            tentativasSaque = 0;
        }
        else
        {
            Console.WriteLine("O valor deve ser maior que zero.");
        }
    }


    else if(opcao == 3)
    {
        Console.WriteLine("Digite o valor que deseja sacar:");
        double valor = double.Parse(Console.ReadLine()!);

        if(valor <= 0)
        {
            Console.WriteLine("O valor deve ser maior que zero.");

            tentativasSaque++;
        }
        else if(valor > caixa.Saldo)
        {
            Console.WriteLine("Saldo insuficiente.");

            tentativasSaque++;
        }
        else
        {
            caixa.Sacar(valor);

            Console.WriteLine("Saque realizado com sucesso.");

            tentativasSaque = 0;
        }

        if(tentativasSaque == 3)
        {
            Console.WriteLine("Você atingiu 3 tentativas de saque inválidas.");

            tentativasSaque = 0;
        }
    }


    else if(opcao == 4)
    {
        Console.WriteLine("\n===== EXTRATO =====");

        if(caixa.QuantidadeOperacoes == 0)
        {
            Console.WriteLine("Nenhuma operação realizada.");
        }
        else
        {
            for(int i = 0; i < caixa.QuantidadeOperacoes; i++)
            {
                Console.WriteLine(
                    caixa.Operacoes[i].Tipo +
                    " - R$ " +
                    caixa.Operacoes[i].Valor +
                    " - " +
                    caixa.Operacoes[i].Data
                );
            }
        }

        Console.WriteLine("Saldo final: R$ " + caixa.Saldo);
    }


    else if(opcao == 5)
    {
        Console.WriteLine("Sistema encerrado.");
    }


    else if(opcao == 6)
    {
        bool desfeito = caixa.Desfazer();

        if(desfeito == true)
        {
            Console.WriteLine("Última operação desfeita.");
        }
        else
        {
            Console.WriteLine("Não existe operação para desfazer.");
        }
    }


    else if(opcao == 7)
    {
        double total = 0;

        for(int i = 0; i < caixa.QuantidadeOperacoes; i++)
        {
            total = total + caixa.Operacoes[i].Valor;
        }

        Console.WriteLine("Total movimentado no dia: R$ " + total);
    }


    else
    {
        Console.WriteLine("Opção inválida.");
    }
}