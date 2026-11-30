# Como o app funciona

## Estrutura (mesma dos exemplos das aulas)

- **Models**: `Tempo.cs` representa a consulta salva no SQLite, com as propriedades em minúsculas iguais às do exemplo `MauiAppTempoAgora` (`lat`, `lon`, `temp`, `temp_min`, `temp_max`, `feels_like`, `visibility`, `description`, `icon`, `sunrise`, `sunset`) e os demais campos recebidos do web service.
- **Services**: `DataService.cs` faz a requisição à Open Weather com `HttpClient`, lê o JSON com `JObject` (Newtonsoft.Json) e devolve um `Tempo`.
- **Helpers**: `SQLiteDatabaseHelper.cs` centraliza `Insert`, `Select`, `Search` e `Delete`, seguindo o padrão do `MauiAppMinhasCompras`.
- **Views**: `MainPage` (tela inicial) e `Busca` (filtro por cidade e período). A lógica fica nos eventos do code-behind, como nos exemplos.
- **App**: expõe `App.Db`, instância única do `SQLiteDatabaseHelper`, também como no exemplo das aulas.

Não há pasta `ViewModels` nem injeção de dependência: a opção foi reproduzir exatamente o estilo dos projetos `MauiAppTempoAgora` e `MauiAppMinhasCompras`, conforme solicitado depois da primeira versão.

## Fluxo dos requisitos

1. **Consulta e histórico**: em `MainPage`, `Button_Clicked_Previsao` chama `DataService.GetTempo`. A chave usada é `6135072afe7f6cec1537d5cb08a5a1a2`, com `units=metric` e `lang=pt_br`. Se cidade, temperatura ou ícone estiverem ausentes, o método retorna `null` e nada é gravado. Antes de salvar, `RemoverNulos` apaga do `JObject` todos os valores nulos; o JSON resultante fica em `dados_json` e os campos úteis vão para colunas próprias de `Tempo`, gravadas por `App.Db.Insert`.
2. **Apresentação customizada**: o método `Customizar` da `MainPage` usa o prefixo do ícone (`01` limpo, `02/03/04` nublado, `09/10` chuva, `11` tempestade, `13` neve, `50` névoa) para mudar o título e a cor da barra fina do card. A imagem vem de `https://openweathermap.org/img/wn/{icon}@2x.png`.
3. **Busca**: na tela `Busca`, `Button_Clicked_Buscar` monta início e fim com `DatePicker` + `TimePicker` e chama `App.Db.Search`. O período é filtrado no SQLite com `BETWEEN`; a cidade é comparada em C# depois de remover acentos e converter para minúsculas, então `jau` encontra `Jaú` e `sao paulo` encontra `São Paulo`. Campo de cidade vazio retorna todas as consultas do período.
4. **Tela inicial**: ao abrir, o construtor de `MainPage` carrega o histórico e preenche a `ListView` `lst_tempos` com data da consulta, cidade, descrição, ícone e temperatura.
5. **Remoção**: o `MenuItem` em `ViewCell.ContextActions` chama `MenuItem_Clicked`, que confirma a ação e executa `App.Db.Delete(t.Id)`.

## Visual

As telas usam uma paleta neutra com acento verde suave (sage), definida em `Resources/Styles/Colors.xaml` e aplicada por estilos compactos em `Resources/Styles/Styles.xaml`. Não há bordas aparentes, sombras nem negritos em excesso: a hierarquia vem de tamanho de fonte, espaçamento e texto secundário. Tanto o tema claro quanto o escuro são suportados via `AppThemeBinding`. As duas `ListView` usam o mesmo modelo de item para manter consistência.

## Banco de dados

O arquivo `historico_clima.db3` fica em `Environment.SpecialFolder.LocalApplicationData`. A tabela `Tempo` é criada no construtor de `SQLiteDatabaseHelper` quando `App.Db` é acessado pela primeira vez.
