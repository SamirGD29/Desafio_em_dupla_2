# Desafio_em_dupla_2
Jogo RPG (Batalha por turnos) desenvolvido em C#

# ⚔️ BATTLE OF DETERMINATION

**Um RPG de batalha por turnos desenvolvido em C#**

BATTLE OF DETERMINATION é um jogo de batalha por turnos no qual o jogador controla **Zwinglianius**, um guerreiro que precisa enfrentar três inimigos: Satanel, Penteca e Arminio.

Durante a jornada, o jogador deverá utilizar estratégias de combate, administrar suas poções e escolher o nível de dificuldade para conseguir derrotar todos os adversários.

---

## 🎮 Sobre o projeto

Este projeto foi desenvolvido em dupla como atividade de aprendizagem de programação, utilizando a linguagem **C#**.

O objetivo é aplicar conceitos fundamentais de programação por meio da criação de um jogo interativo executado no console.

## 👥 Integrantes

- **Integrante 1:** Alef [https://github.com/Alefe99]
- **Integrante 2:** Samir [https://github.com/SamirGD29]

## 🛠️ Tecnologias utilizadas

- C#
- .NET
- Visual Studio / Visual Studio Code
- Git e GitHub

## 🕹️ Funcionalidades

O jogo possui diferentes mecânicas para tornar as batalhas mais estratégicas:

### ⚔️ Sistema de combate
- Ataques normais com dano aleatório entre 10 e 20.
- 20% de chance de realizar um ataque crítico.
- Ataques críticos causam o dobro de dano.
- Ataque especial com dano entre 35 e 50, disponível uma vez por partida.

### 🧪 Sistema de poções

O jogador começa com seis poções:

- **3 poções de cura:** recuperam 30 pontos de vida, respeitando o limite de 100 HP.
- **3 poções de ataque:** causam 25 pontos de dano ao inimigo.

### 🎒 Inventário
- Consulta da quantidade de poções disponíveis.
- Separação entre poções de cura e de ataque.
- Atualização automática após a utilização.

### 🎯 Níveis de dificuldade

O jogador pode escolher entre três dificuldades:

| Dificuldade | Vida dos inimigos | Dano dos inimigos |
|---|---|---|
| Fácil | 55, 70 e 85 HP | 3 a 12 |
| Normal | 70, 90 e 110 HP | 5 a 12, 15 ou 18 |
| Difícil | 90, 120 e 150 HP | 8 a 16, 20 ou 24 |

### 🔄 Sistema de replay
- Possibilidade de jogar novamente após uma vitória ou derrota.
- Restauração da vida do jogador.
- Recuperação das poções utilizadas.
- Reativação do ataque especial.
- Restauração da vida dos inimigos.
- Nova escolha de dificuldade.

## 👹 Inimigos

O jogador deverá enfrentar três adversários durante sua jornada:

1. **Satanel**
2. **Penteca**
3. **Arminio**

Cada inimigo possui atributos próprios de vida e dano, que variam conforme a dificuldade selecionada.

## ❤️ Objetivo do jogo

Derrotar os três inimigos sem perder todos os pontos de vida.

O jogador deverá administrar seus recursos e utilizar as habilidades disponíveis estrategicamente para alcançar a vitória.

## ▶️ Como executar o projeto

1. Instale o [.NET SDK](https://dotnet.microsoft.com/download).
2. Clone este repositório ou baixe os arquivos.
3. Abra o projeto no Visual Studio ou Visual Studio Code.
4. Execute o programa pelo terminal.

Se estiver utilizando um projeto .NET, execute:

```bash
dotnet run
```

## 📚 Conceitos de programação utilizados

Durante o desenvolvimento, foram aplicados os seguintes conceitos:

- Variáveis e tipos de dados.
- Estruturas condicionais (`if`, `else` e `switch`).
- Estruturas de repetição (`while` e `for`).
- Listas (`List`).
- Números aleatórios (`Random`).
- Operadores lógicos e aritméticos.
- Controle de fluxo e lógica de programação.

---

## 🏆 BATTLE OF DETERMINATION

*Prepare-se para a batalha. Sua determinação será colocada à prova!*

**Projeto acadêmico desenvolvido em dupla utilizando C#.**
