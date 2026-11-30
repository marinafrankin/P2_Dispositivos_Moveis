# Registro do uso de IA

Esta prova foi desenvolvida com apoio de IA, conforme permite a instrução I do PDF.

## Prompts utilizados

1. `Prompt.txt` — solicitação original contendo as diretrizes de entendimento do PDF, exploração dos exemplos das aulas, arquitetura MVVM, C# idiomático e validação/execução.
2. Confirmação da chave da API Open Weather: `dbf1a5c328bfc458aab4b2579c0d5903`.
3. Correção da chave da API Open Weather: `6135072afe7f6cec1537d5cb08a5a1a2` (substitui a chave informada anteriormente).
4. Autorização para executar o plano: "faça".
5. Pedido de refatoração: o projeto da pasta `Prova` deve seguir a mesma estrutura e o mesmo estilo de código dos projetos dentro de `Estudo - Dispositivos Moveis/Projetos do Leonardo`, mantendo a mesma chave da API.
6. Confirmação de que o padrão dos exemplos prevalece sobre a diretriz MVVM do prompt original: "Seguir os exemplos por completo", "Sim, replicar" e "Sim, usar JObject".
7. Autorização para executar a refatoração: "pode começar".

## Conversa

A conversa ocorreu localmente no OpenCode, na sessão deste projeto. Não há link público de compartilhamento.

## Arquivos de configuração relevantes

- `MauiAppProvaMarina/MauiAppProvaMarina.csproj` — dependências `sqlite-net-pcl` e `Newtonsoft.Json`, mesmas versões usadas nos exemplos `MauiAppMinhasCompras` e `MauiAppTempoAgora`.
- `MauiAppProvaMarina/MauiAppProvaMarina/Services/DataService.cs` — chave da API e consulta à Open Weather.
