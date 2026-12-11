using System;
using System.Collections.Generic;

class Program
{
    // Variáveis principais do jogador
    static int vida = 100;
    static bool especial = true;

    // Responsável por gerar números aleatórios
    static Random random = new Random();

    // Dano mínimo que os monstros podem causar
    static int danoMinimoMonstro = 5;

    // Lista com os nomes dos inimigos
    static List<string> monstros = new List<string>
    { "Satanel", "Penteca", "Arminio" };

    // Lista com a vida inicial de cada monstro
    static List<int> vidas = new List<int>
    { 70, 90, 110 };

    // Lista com o dano máximo de cada monstro
    static List<int> danos = new List<int>
    { 12, 15, 18 };

    // Inventário inicial: 3 poções de cura e 3 de ataque
    static List<string> pocoes = new List<string>
    {
        "Cura", "Cura", "Cura",
        "Ataque", "Ataque", "Ataque"
    };

    static void Main()
    {
        // Controla se o jogador deseja iniciar outra partida
        string jogarNovamente = "1";

        // Enquanto a resposta for 1, o jogo será reiniciado
        while (jogarNovamente == "1")
        {
            // Restaura os atributos do jogador
            vida = 100;
            especial = true;

            // Restaura todas as poções do inventário
            pocoes = new List<string>
            {
                "Cura", "Cura", "Cura",
                "Ataque", "Ataque", "Ataque"
            };

            // Restaura a vida original dos monstros
            vidas = new List<int> { 70, 90, 110 };

            Console.WriteLine("\n=== BATTLE OF DETERMINATION ===");

            // Menu para escolher a dificuldade
            Console.WriteLine("\nEscolha a dificuldade:");
            Console.WriteLine("1 - Fácil");
            Console.WriteLine("2 - Normal");
            Console.WriteLine("3 - Difícil");
            Console.Write("Escolha: ");

            string dificuldade = Console.ReadLine();

            // Verifica se a dificuldade escolhida é válida
            while (dificuldade != "1" &&
                   dificuldade != "2" &&
                   dificuldade != "3")
            {
                Console.WriteLine("Opção inválida!");
                Console.Write("Escolha novamente: ");
                dificuldade = Console.ReadLine();
            }

            // Define a vida e o dano dos monstros
            // de acordo com a dificuldade escolhida
            switch (dificuldade)
            {
                case "1":
                    Console.WriteLine("\nDificuldade FÁCIL selecionada!");

                    vidas = new List<int> { 55, 70, 85 };
                    danos = new List<int> { 12, 12, 12 };
                    danoMinimoMonstro = 3;
                    break;

                case "2":
                    Console.WriteLine("\nDificuldade NORMAL selecionada!");

                    vidas = new List<int> { 70, 90, 110 };
                    danos = new List<int> { 12, 15, 18 };
                    danoMinimoMonstro = 5;
                    break;

                case "3":
                    Console.WriteLine("\nDificuldade DIFÍCIL selecionada!");

                    vidas = new List<int> { 90, 120, 150 };
                    danos = new List<int> { 16, 20, 24 };
                    danoMinimoMonstro = 8;
                    break;
            }

            Console.WriteLine("\nZwinglianius entrou na batalha!");

            // Percorre a lista de monstros, enfrentando um de cada vez
            // A batalha termina se o jogador morrer
            for (int i = 0; i < monstros.Count && vida > 0; i++)
            {
                Console.WriteLine("\nUm inimigo apareceu: " + monstros[i]);

                // Mantém a batalha enquanto o jogador e o monstro estiverem vivos
                while (vidas[i] > 0 && vida > 0)
                {
                    // Mostra a vida atual do jogador e do inimigo
                    Console.WriteLine("\nZwinglianius HP: " + vida);
                    Console.WriteLine(monstros[i] + " HP: " + vidas[i]);

                    // Menu principal de combate
                    Console.WriteLine("\n1 - Atacar");
                    Console.WriteLine("2 - Usar poção");
                    Console.WriteLine("3 - Ataque especial");
                    Console.WriteLine("4 - Ver poções");
                    Console.Write("Escolha: ");

                    string escolha = Console.ReadLine();

                    // Controla se o monstro terá direito de atacar
                    bool turno = false;

                    switch (escolha)
                    {
                        // ATAQUE NORMAL
                        case "1":
                            // Sorteia um dano entre 10 e 20
                            int dano = random.Next(10, 21);

                            // Existe 20% de chance de causar dano crítico
                            if (random.Next(1, 101) <= 20)
                            {
                                // Duplica o dano do ataque
                                dano *= 2;
                                Console.WriteLine("ATAQUE CRÍTICO!");
                            }

                            // Retira o dano da vida do monstro
                            vidas[i] -= dano;

                            // Impede que a vida do monstro fique negativa
                            if (vidas[i] < 0)
                                vidas[i] = 0;

                            Console.WriteLine("Você causou " + dano + " de dano!");

                            // Libera o ataque do monstro
                            turno = true;
                            break;

                        // SISTEMA DE POÇÕES
                        case "2":
                            // Menu para escolher o tipo de poção
                            Console.WriteLine("\n=== POÇÕES ===");
                            Console.WriteLine("1 - Poção de cura");
                            Console.WriteLine("2 - Poção de ataque");
                            Console.WriteLine("3 - Voltar");
                            Console.Write("Escolha: ");

                            string tipo = Console.ReadLine();

                            // POÇÃO DE CURA
                            if (tipo == "1")
                            {
                                // Procura uma poção de cura no inventário
                                int posicao = pocoes.IndexOf("Cura");

                                if (posicao != -1)
                                {
                                    // Verifica se o jogador precisa de cura
                                    if (vida < 100)
                                    {
                                        // Recupera 30 pontos de vida
                                        vida += 30;

                                        // Limita a vida máxima a 100 HP
                                        if (vida > 100)
                                            vida = 100;

                                        // Remove a poção utilizada
                                        pocoes.RemoveAt(posicao);

                                        Console.WriteLine("Você recuperou 30 HP!");

                                        // O monstro poderá atacar
                                        turno = true;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Sua vida já está cheia!");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Você não tem poções de cura!");
                                }
                            }

                            // POÇÃO DE ATAQUE
                            else if (tipo == "2")
                            {
                                // Procura uma poção de ataque no inventário
                                int posicao = pocoes.IndexOf("Ataque");

                                if (posicao != -1)
                                {
                                    // Define o dano da poção
                                    int danoPocao = 25;

                                    // Retira o dano da vida do monstro
                                    vidas[i] -= danoPocao;

                                    // Impede que a vida fique negativa
                                    if (vidas[i] < 0)
                                        vidas[i] = 0;

                                    // Remove a poção utilizada
                                    pocoes.RemoveAt(posicao);

                                    Console.WriteLine("Você usou uma poção de ataque!");
                                    Console.WriteLine("O inimigo recebeu " + danoPocao + " de dano!");

                                    // O monstro poderá atacar
                                    turno = true;
                                }
                                else
                                {
                                    Console.WriteLine("Você não tem poções de ataque!");
                                }
                            }

                            // VOLTAR AO MENU
                            else if (tipo == "3")
                            {
                                Console.WriteLine("Você voltou ao menu.");
                            }
                            else
                            {
                                Console.WriteLine("Opção inválida!");
                            }

                            break;

                        // ATAQUE ESPECIAL
                        case "3":
                            // Verifica se o especial ainda está disponível
                            if (especial)
                            {
                                // Sorteia um dano entre 35 e 50
                                int danoEspecial = random.Next(35, 51);

                                // Aplica o dano ao monstro
                                vidas[i] -= danoEspecial;

                                // Impede que a vida fique negativa
                                if (vidas[i] < 0)
                                    vidas[i] = 0;

                                // Desativa o especial para o restante da partida
                                especial = false;

                                Console.WriteLine("DETERMINAÇÃO!");
                                Console.WriteLine("Dano especial: " + danoEspecial);

                                turno = true;
                            }
                            else
                            {
                                Console.WriteLine("Especial já utilizado!");
                            }

                            break;

                        // CONSULTAR INVENTÁRIO
                        case "4":
                            // Conta quantas poções de cada tipo ainda existem
                            int cura = pocoes.FindAll(p => p == "Cura").Count;
                            int ataque = pocoes.FindAll(p => p == "Ataque").Count;

                            // Exibe as quantidades disponíveis
                            Console.WriteLine("\n=== INVENTÁRIO DE POÇÕES ===");
                            Console.WriteLine("Poções de cura: " + cura);
                            Console.WriteLine("Poções de ataque: " + ataque);
                            Console.WriteLine("Total de poções: " + pocoes.Count);

                            break;

                        // OPÇÕES INVÁLIDAS
                        default:
                            Console.WriteLine("Opção inválida!");
                            break;
                    }

                    // TURNO DO MONSTRO
                    // O inimigo só ataca se o jogador realizou uma ação válida
                    // e se ainda estiver vivo
                    if (turno && vidas[i] > 0)
                    {
                        // Sorteia o dano do monstro conforme a dificuldade
                        int danoMonstro = random.Next(
                            danoMinimoMonstro,
                            danos[i] + 1
                        );

                        // Retira o dano da vida do jogador
                        vida -= danoMonstro;

                        // Impede que a vida do jogador fique negativa
                        if (vida < 0)
                            vida = 0;

                        Console.WriteLine(monstros[i] + " atacou!");
                        Console.WriteLine("Você recebeu " + danoMonstro + " de dano!");
                    }
                }

                // Verifica se o monstro foi derrotado
                if (vidas[i] <= 0)
                {
                    Console.WriteLine("\n" + monstros[i] + " foi derrotado!");
                }
            }

            // VERIFICA O RESULTADO DA PARTIDA
            if (vida > 0)
            {
                Console.WriteLine("\nZWINGLIANIUS VENCEU!");
                Console.WriteLine("VICTORY!");
            }
            else
            {
                Console.WriteLine("\nGAME OVER!");
                Console.WriteLine("Zwinglianius foi derrotado.");
            }

            // PERGUNTA SE O JOGADOR DESEJA JOGAR NOVAMENTE
            Console.WriteLine("\n=== FIM DE JOGO ===");
            Console.WriteLine("Deseja jogar novamente?");
            Console.WriteLine("1 - Sim");
            Console.WriteLine("2 - Não");
            Console.Write("Escolha: ");

            jogarNovamente = Console.ReadLine();

            // Verifica se a resposta é válida
            while (jogarNovamente != "1" && jogarNovamente != "2")
            {
                Console.WriteLine("Opção inválida!");
                Console.Write("Escolha novamente: ");
                jogarNovamente = Console.ReadLine();
            }

            // Encerra o jogo caso o jogador não queira continuar
            if (jogarNovamente == "2")
            {
                Console.WriteLine("\nObrigado por jogar!");
                Console.WriteLine("BATTLE OF DETERMINATION - FIM");
            }
        }
    }
}
