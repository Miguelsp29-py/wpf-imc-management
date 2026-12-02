# WPF-IMC-CRUD

Aplicação desktop desenvolvida em C# com WPF para gerenciamento de registros de IMC (Índice de Massa Corporal).

O sistema implementa as operações CRUD (Create, Read, Update e Delete), permitindo cadastrar, consultar, alterar e excluir registros. Os dados são armazenados em um arquivo JSON, cuja manipulação foi implementada manualmente, sem o uso de bibliotecas específicas de serialização.

Além disso, a aplicação gera relatórios em HTML, apresentando os dados cadastrados em formato de tabela e gráfico.

## Tecnologias Utilizadas

- [C#](https://learn.microsoft.com/pt-br/dotnet/csharp/) — Linguagem utilizada no desenvolvimento.
- [WPF](https://learn.microsoft.com/pt-br/dotnet/desktop/wpf/) — Framework utilizado para construção da interface gráfica.
- [JSON](https://www.json.org/json-pt.html) — Formato utilizado para armazenamento dos dados.
- [HTML](https://developer.mozilla.org/pt-BR/docs/Web/HTML) — Utilizado na geração dos relatórios.
- [CSS](https://developer.mozilla.org/pt-BR/docs/Web/CSS) — Utilizado na estilização dos relatórios, caso aplicável.

## Dependências e Versões Necessárias

- .NET 10 ou superior
- Visual Studio 2026 (versão 18.10.0 ou superior, recomendado para desenvolvimento).

## Como rodar o projeto ✅

1. Clone este repositório:

```bash
git clone https://github.com/Miguelsp29-py/wpf-imc-management.git
```

2. Abra a solução (`.sln`) no Visual Studio.
3. Aguarde o carregamento das dependências.
4. Execute a aplicação utilizando o botão **Iniciar** do Visual Studio.

## Como testar o projeto manualmente

A aplicação pode ser testada diretamente pela interface gráfica, verificando o funcionamento das operações e o tratamento dos dados inseridos.

Os testes podem ser realizados considerando os seguintes pontos:

- Cadastro de registros com diferentes valores de peso e altura.
- Validação de campos vazios e dados inválidos.
- Consulta de registros cadastrados e busca por IDs inexistentes.
- Alteração de informações e recálculo do IMC.
- Exclusão de registros e verificação dos dados restantes.
- Geração dos relatórios HTML e conferência das informações apresentadas na tabela e no gráfico.

## 📌 Armazenamento e geração de relatórios

- Os dados são armazenados localmente em um arquivo `banco.json`.
- A manipulação do JSON é realizada manualmente por meio de operações com arquivos e manipulação de strings.
- Os registros contêm informações utilizadas para calcular o IMC e determinar sua classificação.
- Os relatórios são gerados em arquivos HTML separados.
- A aplicação disponibiliza uma tabela e um gráfico para visualização dos dados cadastrados.

## ⚠️ Problemas enfrentados

### Validação e inserção de dados

Durante o desenvolvimento, um dos principais desafios foi garantir que os dados inseridos pelo usuário fossem válidos antes de serem armazenados.

- **Problema:** Tratar entradas inválidas, campos vazios, valores incompatíveis e números fora dos limites permitidos.
- **Solução:** Implementação de validações e estruturas `try-catch` para tratar erros de conversão, impedindo que entradas inválidas comprometessem o funcionamento da aplicação.
