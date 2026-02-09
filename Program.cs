// Console.WriteLine("Entre com o seu nome1: ");
// string nome=Console.ReadLine();
// Console.WriteLine("Entre com a sua idade1: ");
// int idade=int.Parse(Console.ReadLine());

// Console.WriteLine("Entre com o seu nome2: ");
// string nome2=Console.ReadLine();
// Console.WriteLine("Entre com a sua idade2: ");
// int idade2=int.Parse(Console.ReadLine());

// if (idade > idade2)
// {
//     Console.WriteLine("Idade1 mais velho!");
// }
// else if (idade == idade2)
// {
//     Console.WriteLine("Idades iguais!");
// }
// else
// {
//     Console.WriteLine("Idade2 mais velho!");
// }

// for(int i=0;i<4; i++){
// Console.WriteLine("Entre com o seu usuario: ");
// string usuario=Console.ReadLine();

// Console.WriteLine("Entre com a sua senha: ");
// int senha=int.Parse(Console.ReadLine());


// if(usuario=="admin" && senha == 1234)
// {
//     Console.WriteLine("Usuario logado!");
//     break;
// }
//     else
//     {
//         Console.WriteLine($"Usuario ou senha incorreto! tentativa de numero {i} (maximo 3)");

//     }
// } 

//1
// Console.WriteLine("Entre com o numero1");
// int numero1=int.Parse(Console.ReadLine());
// Console.WriteLine("Entre com o numero2");
// int numero2=int.Parse(Console.ReadLine());

// int soma=numero1+numero2;
// int subtracao=numero1-numero2;
// int multiplicacao=numero1*numero2;
// int divisao=numero1/numero2;

// Console.WriteLine($"soma: {soma},subtracao: {subtracao}, multiplicacao{multiplicacao},divisao: {divisao}");

// //1/2
// Console.WriteLine("Entre com um numero: ");
// int resposta=int.Parse(Console.ReadLine());

// int dobro=resposta*2;
// int triplo=resposta*3;

// Console.WriteLine($"Dobro: {dobro},Triplo: {triplo}");

// //1/3
// Console.WriteLine("Entre com o seu nome: ");
// string nome=Console.ReadLine();

// Console.WriteLine("Bom dia" +nome);

// //1/4
// Console.WriteLine("Entre com a sua idade: ");
// int idade=int.Parse(Console.ReadLine());

// Console.WriteLine($"Daqui 10 anos vc terá{idade+10}anos");

// //2
// Console.WriteLine("Entre com um numero: ");
// int numero=int.Parse(Console.ReadLine());

// if (numero % 2 == 0)
// {
//     Console.WriteLine("Par");
// }
// else
// {
//     Console.WriteLine("Impar");
// }
//2/1
// Console.WriteLine("Entre com o numero 1");
// int Numero1=int.Parse(Console.ReadLine());
// Console.WriteLine("Entre com o numero 2");
// int Numero2=int.Parse(Console.ReadLine());

// if (Numero1 > Numero2)
// {
//     Console.WriteLine($"{Numero1} é o maior");
// }
// else
// {
//     Console.WriteLine($"{Numero2} é maior");
// }


//2/2
// Console.WriteLine("Entre com a nota de um aluno:");
// int notaAluno=int.Parse(Console.ReadLine());

// double media=7;

// if (notaAluno >= media)
// {
//     Console.WriteLine("Aluno aprovado");
// }
// else if(notaAluno>5 && notaAluno < 7)
// {
//     Console.WriteLine("Aluno de recuperação!");
// }
// if (notaAluno < 5)
// {
//     Console.WriteLine("Aluno reprovado");
// }

//2/3
// Console.WriteLine("Entre com a sua idade: ");
// int idade=int.Parse(Console.ReadLine());

// if (idade > 70)
// {
//     Console.WriteLine("Idoso(a)");
// }
// else if(idade > 18 && idade<70)
// {
//     Console.WriteLine("Adulto(a)");
// }
// if (idade < 18)
// {
//     Console.WriteLine("Menor de idade");
// }

//2/4
// Console.WriteLine("Entre com um numero:");
// int numero=int.Parse(Console.ReadLine());

// if (numero > 0)
// {
//     Console.WriteLine("Numero positivo!");
// }
// if (numero == 0)
// {
//     Console.WriteLine("zero");
// }
// if (numero<0)
// {
//     Console.WriteLine("Numero negativo!");
// }

//3/1
// for (int i=0; i<=10; i++)
// {
//     Console.WriteLine(i);
// }

//3/2
// for(int i=0; i<50; i+=2)
// {
//     Console.WriteLine(i);
// }

//3/3
// Console.WriteLine("Entre com um numero:");
// int resposta=int.Parse(Console.ReadLine());

// for(int i=0; i<11; i++)
// {
//     Console.WriteLine($"{resposta*i}");
// }

//3/4

// int soma=0;
// while (true)
// {
//     Console.WriteLine("Entre com numeros (0 pra sair)");
//     int resposta=int.Parse(Console.ReadLine());


//     if (resposta == 0)
//     {
//         Console.WriteLine(soma);
//         break;
//     }
//     soma+=resposta;
// }

//3/5

// int quantidadePositivos=0;
// int tentativas=0;
// while (tentativas<=5)
// {
//     Console.WriteLine("Entre com um numero:");
//     int reposta=int.Parse(Console.ReadLine());

//     if (reposta>0)
//     {
//         quantidadePositivos++;
//         tentativas++;
//     }
//     else
//     {
//         tentativas++;
//     }
//     Console.WriteLine($"Quantidade de positivos: {quantidadePositivos}");
// }

//4/1

// Console.WriteLine("Entre com um numero: ");
// int numero1=int.Parse(Console.ReadLine());

// Console.WriteLine("Entre com um numero 2: ");
// int numero2=int.Parse(Console.ReadLine());

// Console.WriteLine("\n 1 Somar\n 2 subtrair \n 3 multiplicar \n 4 dividir");
// int opcao=int.Parse(Console.ReadLine());

// switch(opcao){
//     case 1:
//     Console.WriteLine(numero1+numero2);
//     break;
    
//     case 2:
//     Console.WriteLine(numero1-numero2);
//     break;
    
//     case 3:
//     Console.WriteLine(numero1*numero2);
//     break;
    
//     case 4:
//     Console.WriteLine(numero1/numero2);
//     break;

// }

//4/2

// Console.WriteLine("Entre com um numero de 1 a 7");
// int resposta=int.Parse(Console.ReadLine());

// switch (resposta)
// {
//     case 1: Console.WriteLine("DOMINGO-FEIRA");
//     break;
//     case 2: Console.WriteLine("Segunda");
//     break;
//     case 3: Console.WriteLine("Terça");
//     break;
//     case 4: Console.WriteLine("Quarta");
//     break;
//     case 5: Console.WriteLine("Quinta");
//     break;
//     case 6: Console.WriteLine("Sexta");
//     break;
//     case 7: Console.WriteLine("Sabado");
//     break;

// }

//4/3

// Console.WriteLine("Digite o codigo do produto");
// int resposta=int.Parse(Console.ReadLine());

// switch (resposta)
// {
//     case 1:Console.WriteLine("Alimento!");
//     break;
//     case 2:Console.WriteLine("Bebida!");
//     break;
//     case 3:Console.WriteLine("limpeza");
//     break;
// }

//5
// Console.WriteLine("Entre com 10 numeros: ");

// int soma5 = 0;
// int maior = int.MinValue;

// for (int i = 0; i < 10; i++)
// {
//     int n5 = int.Parse(Console.ReadLine());
//     soma += n2;
//     if (n5 > maior)
//         maior = n5;
// }

// Console.WriteLine("Soma: " + soma5);
// Console.WriteLine("Média: " + soma5 / 10);
// Console.WriteLine("Maior: " + maior);
// b
// int soma2 = 0, cont = 0, idade;

// while (true)
// {
//     idade = int.Parse(Console.ReadLine());
//     if (idade < 0) break;

//     soma2 += idade;
//     cont++;
// }

// Console.WriteLine("Média: " + (soma2 / cont));

// c
// int par = 0, impar = 0;
// int n22;

// while (true)
// {
//     n22 = int.Parse(Console.ReadLine());
//     if (n22 == 0) break;  
//     if (n22 % 2 == 0)
//         par++;
//     else
//         impar++;
// }

// Console.WriteLine("Pares: " + par);
// Console.WriteLine("Ímpares: " + impar);

// 6 desafios 

// int n6 = int.Parse(Console.ReadLine());
// bool primo = true;

// for (int i = 2; i < n6; i++)
// {
//     if (n6 % i == 0)
//         primo = false;
// }

// Console.WriteLine(primo ? "Primo" : "Não é primo");
// b
// int n7 = int.Parse(Console.ReadLine());
// int fat = 1;

// for (int i = 1; i <= n7; i++)
//     fat *= i;

// Console.WriteLine(fat);

// 6 c
// int tentativas = 0;
// string senha;

// while (tentativas < 3)
// {
//     senha = Console.ReadLine();
//     if (senha == "123")
//     {
//         Console.WriteLine("Acesso permitido");
//         break;
//     }
//     tentativas++;
// }
//d
// int saldo = 1000;

// while (saldo > 0)
// {
//     int saque = int.Parse(Console.ReadLine());
//     if (saque <= saldo)
//         saldo -= saque;
//     else
//         Console.WriteLine("Saldo insuficiente");
// }



