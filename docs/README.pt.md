<p align="center">
  <a href="../README.md">简体中文</a> ·
  <a href="README.en.md">English</a> ·
  <a href="README.zh-TW.md">繁體中文</a> ·
  <a href="README.ja.md">日本語</a> ·
  <a href="README.ko.md">한국어</a> ·
  <a href="README.es.md">Español</a> ·
  <a href="README.fr.md">Français</a> ·
  <a href="README.de.md">Deutsch</a> ·
  <a href="README.ru.md">Русский</a> ·
  <strong>Português</strong> ·
  <a href="README.it.md">Italiano</a> ·
  <a href="README.ar.md">العربية</a> ·
  <a href="README.hi.md">हिन्दी</a> ·
  <a href="README.id.md">Bahasa Indonesia</a> ·
  <a href="README.vi.md">Tiếng Việt</a> ·
  <a href="README.th.md">ไทย</a> ·
  <a href="README.tr.md">Türkçe</a> ·
  <a href="README.pl.md">Polski</a> ·
  <a href="README.nl.md">Nederlands</a> ·
  <a href="README.uk.md">Українська</a>
</p>

# cleaner

**Um gerenciador de tarefas do Windows que limpa tudo e traz de volta seus aplicativos residentes logo em seguida.**

cleaner é um gerenciador de tarefas leve para Windows escrito em C# e WPF. Além de visualizar e encerrar processos, ele permite fechar com um clique os softwares indesejados seguindo uma lista de permissões, fazer uma limpeza completa antes de desligar e relançar com um único clique suas ferramentas residentes na bandeja do sistema (método de entrada, captura de tela, tradutor, controle de volume etc.) após a limpeza, poupando o trabalho de abri-las manualmente uma por uma.

## Prévia da interface

| Janela principal (Escuro) | Janela principal (Claro) |
| :---: | :---: |
| ![Janela principal escuro](images/main-dark.png) | ![Janela principal claro](images/main-light.png) |

| Interface em inglês | Diálogo de energia e limpeza | Menu rápido da bandeja |
| :---: | :---: | :---: |
| ![Interface em inglês](images/main-en.png) | ![Diálogo de energia](images/power-dialog.png) | ![Menu da bandeja](images/tray-menu.png) |

## Recursos

- **Monitoramento de processos**: agrupa os processos em execução da sessão atual por nome do aplicativo (com opção de expandir), exibindo título da janela, PID, uso de CPU (%), uso de memória física e status de proteção; clique no cabeçalho da coluna para ordenar por memória, CPU, PID ou status. Oferece busca em tempo real (`Ctrl+F`), filtro por status, seleção múltipla arrastando com o botão esquerdo, duplo clique para adicionar ou remover rapidamente da lista de permissões, menu de contexto (encerrar, adicionar/remover da lista de permissões, da lista de retenção profunda ou da proteção do sistema, copiar informações do processo, abrir local do arquivo), `Delete` para encerrar os itens selecionados (com opção de desfazer relançando rapidamente pela barra de aviso após o encerramento) e `F5` para atualizar.
- **Limpeza com um clique**: fecha com um clique todos os aplicativos que não estejam na lista de permissões nem na lista de proteção do sistema. Permite alternar entre "fechamento suave primeiro → encerramento forçado após tempo limite" (tempo de espera ajustável entre 500–4000 ms) e "encerramento forçado imediato", além de oferecer a opção de fechar todas as janelas de pastas do Explorador de Arquivos (sem reiniciar a barra de tarefas) e uma janela de prévia e confirmação antes da limpeza, exibindo o total de memória liberada ao concluir.
- **Limpeza profunda**: mantém apenas os itens da lista de retenção profunda e da proteção central do sistema (com opção de reutilizar a lista de permissões comum), ideal para liberar memória ou limpar o ambiente antes de desligar.
- **Restaurar aplicativos residentes**: inicia silenciosamente e em sequência os aplicativos residentes habilitados que não estão em execução, conforme a lista de restauração, permitindo mover itens para cima/baixo para ajustar a ordem de restauração, definir atraso escalonado de inicialização (0 / 300 / 800 / 1500 ms) e exibir um aviso claro com o aplicativo e o motivo em caso de falha ao iniciar; suporta tanto executáveis `.exe` comuns (inclusive com argumentos de inicialização) quanto aplicativos UWP (`shell:AppsFolder\...`).
- **Diálogo de limpeza e energia**: permite desligar ou reiniciar após limpar conforme a política configurada, além de oferecer atalho direto para desligar/reiniciar sem limpeza. É possível personalizar o modo de limpeza antes do desligamento (limpeza profunda / limpeza com um clique / fechar apenas pastas / sem limpeza), a contagem regressiva de segurança (0 / 3 / 5 / 10 segundos, podendo cancelar ou executar imediatamente durante o intervalo), o tempo de espera para gravação em disco após a limpeza (0 / 450 / 1000 / 2000 ms) e o uso opcional do parâmetro forçado `/f`.
- **Listas de permissões e proteção contra encerramento acidental**:
  - A lista de permissões, a lista de retenção profunda e a proteção central do sistema aceitam curingas `*` e `?`, ativação/desativação por item, importação navegando por arquivos `.exe`, edição por duplo clique, exclusão em lote e restauração para os padrões, sincronizando alterações em tempo real com os arquivos `.txt` no mesmo diretório.
  - 11 processos críticos do sistema contra tela azul (`system`, `idle`, `registry`, `smss`, `csrss`, `wininit`, `winlogon`, `services`, `lsass`, `dwm` e o próprio `cleaner`) ficam permanentemente protegidos por trava de núcleo e nunca são encerrados em nenhum modo.
- **Bandeja do sistema, atalhos globais e menu da área de trabalho**: suporta minimizar para a bandeja ao fechar, inicialização silenciosa na bandeja junto com o Windows, 5 opções de atalho global para limpeza com um clique e adição de um atalho "Limpeza profunda" ao menu de contexto de áreas vazias da área de trabalho do Windows.
- **Leveza e animações**: ao minimizar ou ocultar a janela para a bandeja do sistema, pausa automaticamente a atualização e as animações e libera a memória ociosa; inclui temas escuro e claro integrados (`Ctrl+T` para alternar suavemente; segue o sistema por padrão) e interface bilíngue em chinês simplificado e inglês (segue o idioma do sistema por padrão, podendo ser alternada nas configurações e salva em `cleaner.ini`).

### Parâmetros de linha de comando

| Parâmetro | Função |
| --- | --- |
| `--clean` / `-s` | Executa a limpeza com um clique sem interface e exibe uma notificação na bandeja ao concluir |
| `--deepclean` / `--deep` | Executa a limpeza profunda sem interface |
| `--autostart` / `--tray` | Inicia silenciosamente diretamente na bandeja do sistema |
| `--theme Light\|Dark` | Define temporariamente o tema claro ou escuro |
| `--lang zh\|en` | Define temporariamente a interface em chinês ou inglês |

## Como compilar

Ambiente de execução e compilação: Windows 10 / 11; basta o .NET Framework 4.x integrado ao sistema, sem necessidade de instalar o Visual Studio.

```powershell
powershell -ExecutionPolicy Bypass -File src\build.ps1
```

O script chama `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` e gera `cleaner.exe` na raiz do repositório. Se o arquivo de ícone `src\app.ico` estiver ausente, ele executa automaticamente `src\generate_logo.ps1` antes para gerá-lo.

## Arquivos de dados

O cleaner lê e grava os seguintes arquivos de configuração pessoais no mesmo diretório do executável (já incluídos no `.gitignore` e não enviados ao repositório):

| Arquivo | Finalidade |
| --- | --- |
| `cleaner.ini` | Configurações do aplicativo (tema, idioma, atalho, políticas de limpeza e desligamento etc.) |
| `白名单.txt` | Regras de aplicativos preservados na limpeza com um clique |
| `深度保留名单.txt` | Regras de aplicativos preservados na limpeza profunda |
| `系统保护名单.txt` | Regras personalizáveis de proteção do sistema |
| `常驻恢复清单.txt` | Lista de aplicativos residentes a restaurar; veja o exemplo de formato em [examples/常驻恢复清单.example.txt](../examples/常驻恢复清单.example.txt) |
| `cleaner-error.log` | Log de erros gravado em caso de falha na inicialização |

Na primeira execução, os arquivos de lista são gerados automaticamente a partir dos modelos padrão integrados.

> Atualização a partir da versão antiga "进程与软件清理管家": na primeira execução, o antigo `清理管家配置.ini` é copiado automaticamente para `cleaner.ini` (mantendo o arquivo antigo), e os arquivos de lista preservam seus nomes originais sem necessidade de migração; ao alternar "Iniciar com o Windows" ou "Menu de contexto da área de trabalho" na nova versão, as entradas de registro deixadas pela versão antiga também são limpas.

## Licença

Copyright (C) 2026 Elvis

Este projeto é distribuído em código aberto sob a licença [GNU General Public License v3.0 (GPL-3.0)](../LICENSE): você pode usar, modificar e redistribuir livremente, mas ao publicar versões modificadas deve igualmente disponibilizar todo o código-fonte sob a GPL-3.0.
