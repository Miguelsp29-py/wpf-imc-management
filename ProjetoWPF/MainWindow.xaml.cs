using System;
using System.IO;
using System.Windows;

namespace ProjetoWPF
{
    public partial class MainWindow : Window
    {
        int id = 1;
        string caminhoBanco = @"../../../docs/banco.json";
        string caminhoGrafico = @"../../../docs/grafico.html";
        string caminhoTabela = @"../../../docs/tabela.html";
        String definirClassificacao(double IMC)
        {
            String classificacao = "";

            if (IMC < 18.5)
                classificacao = "Magreza";
            else if (IMC >= 18.5 && IMC <= 24.9)
                classificacao = "Saudável";
            else if (IMC >= 25 && IMC <= 29.9)
                classificacao = "Sobrepeso";
            else if (IMC >= 30 && IMC <= 34.9)
                classificacao = "Obesidade Grau I";
            else if (IMC >= 35 && IMC <= 39.9)
                classificacao = "Obesidade Grau II";
            else
                classificacao = "Obesidade Grau III";

            return classificacao;
        }

        private void Cadastrar_Click(object sender, RoutedEventArgs e)
        {
            
            String[] conteudo = File.ReadAllLines(caminhoBanco);
            int tamanho = conteudo.Length;

            if (tamanho == 0)
            {
                File.WriteAllText(caminhoBanco, "[\n]");
                conteudo = File.ReadAllLines(caminhoBanco);
                tamanho = conteudo.Length;
            }

            String[] novoConteudo = new string[conteudo.Length + 8];
            String[] registro = new string[9];

            String nome;
            double peso;
            double altura;
            try
            {
                if (Nome.Text.Trim() == "")
                {
                    MessageBox.Show("Erro: Dados inválidos!");
                    return;
                }
                nome = Nome.Text.Trim();
                peso = Double.Parse(Peso.Text.Trim());
                altura = Double.Parse(Altura.Text.Trim());
            }catch (Exception)
            {
                MessageBox.Show("Erro: Dados inválidos!");
                return;
            }

            if (peso <= 0 || altura <= 0)
            {
                MessageBox.Show("Erro: Peso e altura devem ser maiores que zero!");
                return;
            }


            double IMC = peso / (altura * altura);
            String classificacao = definirClassificacao(IMC);

            if (tamanho > 2)
                conteudo[tamanho - 2] += ",";

            registro[0] = "    {";
            registro[1] = String.Format("       \"Id\": {0},", id);
            registro[2] = String.Format("       \"Nome\": \"{0}\",", nome);
            registro[3] = String.Format("       \"Peso (Kg)\": {0},", peso.ToString().Replace(",", "."));
            registro[4] = String.Format("       \"Altura (m)\": {0},", altura.ToString().Replace(",", "."));
            registro[5] = String.Format("       \"IMC\": {0:F2}", IMC).Replace(",", ".") + ",";
            registro[6] = String.Format("       \"Classificação\": \"{0}\"", classificacao);
            registro[7] = "    }";
            registro[8] = "]";

            for (int x = 0; x < tamanho - 1; x++)
                novoConteudo[x] = conteudo[x];

            for (int y = 0; y < registro.Length; y++)
                novoConteudo[tamanho - 1 + y] = registro[y];

            MessageBox.Show("Cadastro realizado com sucesso!");
            File.WriteAllLines(caminhoBanco, novoConteudo);

            id++;
        }

        private void Consultar_Click(object sender, RoutedEventArgs e)
        {
            String[] conteudo = File.ReadAllLines(caminhoBanco);
            int tamanho = conteudo.Length;

            String[] registro = new string[8];
            String resultado = "";

            int idConsulta;
            try
            {
                idConsulta = int.Parse(Id.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("Erro: ID inválido!");
                return;
            }

            bool encontrado = false;

            for (int x = 0; x < tamanho; x++)
            {
                if (conteudo[x].Contains(String.Format("\"Id\": {0}", idConsulta)))
                {
                    int z = 0;
                    for (int y = x - 1; y < x + 7; y++)
                    {
                        registro[z] = conteudo[y];
                        z++;
                    }

                    foreach (string k in registro)
                    {
                        resultado = resultado + k + "\n";
                    }
                    encontrado = true;
                    MessageBox.Show(resultado);
                    break;
                }
            }
            if (!encontrado)
                MessageBox.Show("Erro: Registro não encontrado!");
        }

        private void Alterar_Click(object sender, RoutedEventArgs e)
        {
                int idConsulta;

                try
                {
                    idConsulta = int.Parse(Id.Text);
                }
                catch (Exception)
                {
                    MessageBox.Show("Erro: ID inválido!");
                    return;
                }

                String[] conteudo = File.ReadAllLines(caminhoBanco);
                int tamanho = conteudo.Length;

                String nome = Nome.Text.Trim();

                if (nome == "")
                {
                    MessageBox.Show("Erro: Nome inválido!");
                    return;
                }

                double peso = 0;
                double altura = 0;

                try
                {
                    if (Peso.Text.Trim() != "")
                        peso = Double.Parse(Peso.Text.Trim());

                    if (Altura.Text.Trim() != "")
                        altura = Double.Parse(Altura.Text.Trim());
                }
                catch (Exception)
                {
                    MessageBox.Show("Erro: Dados inválidos!");
                    return;
                }

                bool encontrado = false;

                for (int x = 0; x < tamanho; x++)
                {
                    if (conteudo[x].Contains(String.Format("\"Id\": {0}", idConsulta)))
                    {
                        encontrado = true;

                        if (nome != "")
                            conteudo[x + 1] = String.Format("        \"Nome\": \"{0}\",", nome);

                        if (Peso.Text.Trim() != "")
                        {
                            if (peso <= 0)
                            {
                                MessageBox.Show("Erro: Peso deve ser maior que zero!");
                                return;
                            }

                            conteudo[x + 2] = String.Format("        \"Peso (Kg)\": {0},", peso.ToString().Replace(",", "."));
                        }

                        if (Altura.Text.Trim() != "")
                        {
                            if (altura <= 0)
                            {
                                MessageBox.Show("Erro: Altura deve ser maior que zero!");
                                return;
                            }

                            conteudo[x + 3] = String.Format("        \"Altura (m)\": {0},", altura.ToString().Replace(",", "."));
                        }

                        try
                        {
                            int posicao = conteudo[x + 2].IndexOf(':') + 1;
                            peso = Double.Parse(conteudo[x + 2].Substring(posicao).Trim().Replace(",", "").Replace(".", ","));

                            posicao = conteudo[x + 3].IndexOf(':') + 1;
                            altura = Double.Parse(conteudo[x + 3].Substring(posicao).Trim().Replace(",", "").Replace(".", ","));
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("Erro: Formato dos dados inválido!");
                            return;
                        }

                    double IMC = peso / (altura * altura);
                        string classificacao = definirClassificacao(IMC);

                        conteudo[x + 4] = String.Format("        \"IMC\": {0:F2}", IMC).Replace(",", ".") + ",";
                        conteudo[x + 5] = String.Format("        \"Classificação\": \"{0}\"", classificacao);

                        break;
                    }
                }

                if (!encontrado)
                {
                    MessageBox.Show("Erro: Registro não encontrado!");
                    return;
                }

                File.WriteAllLines(caminhoBanco, conteudo);
                MessageBox.Show("Alteração realizada com sucesso!");
        }

        private void Excluir_Click(object sender, RoutedEventArgs e)
        {
                int idConsulta;

                try
                {
                    idConsulta = int.Parse(Id.Text);
                }
                catch (FormatException)
                {
                    MessageBox.Show("Erro: ID inválido!");
                    return;
                }
                catch (OverflowException)
                {
                    MessageBox.Show("Erro: ID fora do limite!");
                    return;
                }

                String[] conteudo = File.ReadAllLines(caminhoBanco);
                int tamanho = conteudo.Length;

                if (tamanho < 10)
                {
                    MessageBox.Show("Não existem registros para excluir!");
                    return;
                }

                String[] novoConteudo = new string[conteudo.Length - 8];

                int z = 0;
                bool encontrado = false;

                for (int x = 0; x < tamanho; x++)
                {
                    if (conteudo[x].Contains(String.Format("\"Id\": {0}", idConsulta)))
                    {
                        encontrado = true;

                        if (x == 2)
                        {
                            novoConteudo[z] = conteudo[0];
                            z++;

                            for (int y = x + 7; y < tamanho; y++)
                            {
                                novoConteudo[z] = conteudo[y];
                                z++;
                            }
                        }
                        else
                        {
                            for (int y = 0; y < x - 2; y++)
                            {
                                novoConteudo[z] = conteudo[y];
                                z++;
                            }

                            for (int y = x + 6; y < tamanho; y++)
                            {
                                novoConteudo[z] = conteudo[y];
                                z++;
                            }
                        }

                        break;
                    }
                }

                if (!encontrado)
                {
                    MessageBox.Show("Erro: Registro não encontrado!");
                    return;
                }

                File.WriteAllLines(caminhoBanco, novoConteudo);
                MessageBox.Show("Exclusão realizada com sucesso!");
        }
        

        private void Relatório_Click(object sender, RoutedEventArgs e)
        {
            String[] conteudo = File.ReadAllLines(caminhoBanco);

            int quantidade = 0;

            for (int x = 0; x < conteudo.Length; x++)
            {
                if (conteudo[x].Contains("\"IMC\""))
                    quantidade++;
            }

            String[] imcs = new String[quantidade];
            String[] classificacoes = new String[quantidade];

            int indice = 0;

            String nome = "";
            String peso = "";
            String altura = "";
            String imc = "";
            String classificacao = "";

            for (int x = 0; x < conteudo.Length; x++)
            {
                if (conteudo[x].Contains("\"Nome\""))
                {
                    int posicao = conteudo[x].IndexOf(":") + 1;
                    nome = conteudo[x].Substring(posicao).Trim().TrimEnd(',').Trim('"');
                }

                if (conteudo[x].Contains("\"Peso (Kg)\""))
                {
                    int posicao = conteudo[x].IndexOf(":") + 1;
                    peso = conteudo[x].Substring(posicao).Trim().TrimEnd(',');
                }

                if (conteudo[x].Contains("\"Altura (m)\""))
                {
                    int posicao = conteudo[x].IndexOf(":") + 1;
                    altura = conteudo[x].Substring(posicao).Trim().TrimEnd(',');
                }

                if (conteudo[x].Contains("\"IMC\""))
                {
                    int posicao = conteudo[x].IndexOf(":") + 1;
                    imc = conteudo[x].Substring(posicao).Trim().TrimEnd(',');

                    imcs[indice] = imc;
                }

                if (conteudo[x].Contains("\"Classificação\""))
                {
                    int posicao = conteudo[x].IndexOf(":") + 1;
                    classificacao = conteudo[x].Substring(posicao).Trim().TrimEnd(',').Trim('"');

                    classificacoes[indice] = classificacao;

                    indice++;
                }
            }

            File.WriteAllText(caminhoGrafico, "");

            File.AppendAllText(caminhoGrafico, "<!DOCTYPE html>\n");
            File.AppendAllText(caminhoGrafico, "<html lang='pt-BR'>\n");
            File.AppendAllText(caminhoGrafico, "<head>\n");
            File.AppendAllText(caminhoGrafico, "    <meta charset='UTF-8'>\n");
            File.AppendAllText(caminhoGrafico, "    <title>Gráfico de IMC</title>\n");

            File.AppendAllText(caminhoGrafico, "    <style>\n");
            File.AppendAllText(caminhoGrafico, "        body { font-family: Arial; padding: 20px; }\n");
            File.AppendAllText(caminhoGrafico, "    </style>\n");

            File.AppendAllText(caminhoGrafico, "    <script src='https://cdn.plot.ly/plotly-2.27.0.min.js'></script>\n");
            File.AppendAllText(caminhoGrafico, "</head>\n");
            File.AppendAllText(caminhoGrafico, "<body>\n");

            File.AppendAllText(caminhoGrafico, "    <center>\n");
            File.AppendAllText(caminhoGrafico, "        <div id='myDiv' style='width: 500px; height: 500px;'>\n");
            File.AppendAllText(caminhoGrafico, "            Pesquisa de Indice de Massa Corporal\n");
            File.AppendAllText(caminhoGrafico, "        </div>\n");
            File.AppendAllText(caminhoGrafico, "    </center>\n");

            File.AppendAllText(caminhoGrafico, "    <script>\n");
            File.AppendAllText(caminhoGrafico, "        var data = [{\n");
            File.AppendAllText(caminhoGrafico, "            type: 'scatterpolar',\n");
            File.AppendAllText(caminhoGrafico, "            r: [");

            for (int x = 0; x < imcs.Length; x++)
            {
                File.AppendAllText(caminhoGrafico, imcs[x]);

                if (x < imcs.Length - 1)
                    File.AppendAllText(caminhoGrafico, ", ");
            }

            File.AppendAllText(caminhoGrafico, "],\n");
            File.AppendAllText(caminhoGrafico, "            theta: [");

            for (int x = 0; x < classificacoes.Length; x++)
            {
                File.AppendAllText(caminhoGrafico, "'" + classificacoes[x] + "'");

                if (x < classificacoes.Length - 1)
                    File.AppendAllText(caminhoGrafico, ", ");
            }

            File.AppendAllText(caminhoGrafico, "],\n");
            File.AppendAllText(caminhoGrafico, "            fill: 'toself'\n");
            File.AppendAllText(caminhoGrafico, "        }];\n");
            File.AppendAllText(caminhoGrafico, "        var layout = {\n");
            File.AppendAllText(caminhoGrafico, "            polar: {\n");
            File.AppendAllText(caminhoGrafico, "                radialaxis: {\n");
            File.AppendAllText(caminhoGrafico, "                    visible: true,\n");
            File.AppendAllText(caminhoGrafico, "                    range: [0, 50]\n");
            File.AppendAllText(caminhoGrafico, "                }\n");
            File.AppendAllText(caminhoGrafico, "            },\n");
            File.AppendAllText(caminhoGrafico, "            showlegend: false\n");
            File.AppendAllText(caminhoGrafico, "        };\n");
            File.AppendAllText(caminhoGrafico, "        Plotly.newPlot('myDiv', data, layout);\n");
            File.AppendAllText(caminhoGrafico, "    </script>\n");

            File.AppendAllText(caminhoGrafico, "</body>\n");
            File.AppendAllText(caminhoGrafico, "</html>");

            File.WriteAllText(caminhoTabela, "");

            File.AppendAllText(caminhoTabela, "<!DOCTYPE html>\n");
            File.AppendAllText(caminhoTabela, "<html lang='pt-BR'>\n");
            File.AppendAllText(caminhoTabela, "<head>\n");
            File.AppendAllText(caminhoTabela, "    <meta charset='UTF-8'>\n");
            File.AppendAllText(caminhoTabela, "    <title>Tabela de IMC</title>\n");

            File.AppendAllText(caminhoTabela, "    <style>\n");
            File.AppendAllText(caminhoTabela, "        body { font-family: Arial; padding: 20px; }\n");
            File.AppendAllText(caminhoTabela, "        table { width: 100%; border-collapse: collapse; background: #f5f5f7; margin-top: 80px; }\n");
            File.AppendAllText(caminhoTabela, "        th, td { border: 1px solid #d6d6df; padding: 10px 12px; text-align: left; }\n");
            File.AppendAllText(caminhoTabela, "        th { font-weight: bold; }\n");
            File.AppendAllText(caminhoTabela, "        tr { height: 35px; }\n");
            File.AppendAllText(caminhoTabela, "    </style>\n");

            File.AppendAllText(caminhoTabela, "</head>\n");
            File.AppendAllText(caminhoTabela, "<body>\n");

            File.AppendAllText(caminhoTabela, "    <table>\n");
            File.AppendAllText(caminhoTabela, "        <tr>\n");
            File.AppendAllText(caminhoTabela, "            <th>Nome</th>\n");
            File.AppendAllText(caminhoTabela, "            <th>Peso (kg)</th>\n");
            File.AppendAllText(caminhoTabela, "            <th>Altura (m)</th>\n");
            File.AppendAllText(caminhoTabela, "            <th>IMC</th>\n");
            File.AppendAllText(caminhoTabela, "            <th>Classificação</th>\n");
            File.AppendAllText(caminhoTabela, "        </tr>\n");

            nome = "";
            peso = "";
            altura = "";
            imc = "";
            classificacao = "";

            for (int x = 0; x < conteudo.Length; x++)
            {
                if (conteudo[x].Contains("\"Nome\""))
                {
                    int posicao = conteudo[x].IndexOf(":") + 1;
                    nome = conteudo[x].Substring(posicao).Trim().TrimEnd(',').Trim('"');
                }

                if (conteudo[x].Contains("\"Peso (Kg)\""))
                {
                    int posicao = conteudo[x].IndexOf(":") + 1;
                    peso = conteudo[x].Substring(posicao).Trim().TrimEnd(',');
                }

                if (conteudo[x].Contains("\"Altura (m)\""))
                {
                    int posicao = conteudo[x].IndexOf(":") + 1;
                    altura = conteudo[x].Substring(posicao).Trim().TrimEnd(',');
                }

                if (conteudo[x].Contains("\"IMC\""))
                {
                    int posicao = conteudo[x].IndexOf(":") + 1;
                    imc = conteudo[x].Substring(posicao).Trim().TrimEnd(',');
                }

                if (conteudo[x].Contains("\"Classificação\""))
                {
                    int posicao = conteudo[x].IndexOf(":") + 1;
                    classificacao = conteudo[x].Substring(posicao).Trim().TrimEnd(',').Trim('"');

                    File.AppendAllText(caminhoTabela, "        <tr>\n");
                    File.AppendAllText(caminhoTabela, "            <td>" + nome + "</td>\n");
                    File.AppendAllText(caminhoTabela, "            <td>" + peso + "</td>\n");
                    File.AppendAllText(caminhoTabela, "            <td>" + altura + "</td>\n");
                    File.AppendAllText(caminhoTabela, "            <td>" + imc + "</td>\n");
                    File.AppendAllText(caminhoTabela, "            <td>" + classificacao + "</td>\n");
                    File.AppendAllText(caminhoTabela, "        </tr>\n");
                }
            }

            File.AppendAllText(caminhoTabela, "    </table>\n");
            File.AppendAllText(caminhoTabela, "</body>\n");
            File.AppendAllText(caminhoTabela, "</html>");

            MessageBox.Show("Relatório gerado com sucesso!");
        }
    }
}