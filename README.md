# SomPC

Dois botões de som independentes para usar junto com o RustDesk no Windows.

No computador que acessa (notebook):
- **Silenciar Notebook**: cala os programas dele; o som do PC continua.
- **Silenciar PC**: cala só o som que vem do PC pelo RustDesk.

No computador acessado (PC):
- **Silenciar PC**: cala só as caixas de som; o som continua indo para o notebook.

**Baixar:** https://github.com/kauanlmd-png/som-pc/releases/latest/download/SomPC.exe

O mesmo arquivo serve nos dois. Ele se reconhece pelo nome do computador (`NomeDoPC` em `SomPC.cs`): se o PC mudar de nome, troque ali e compile de novo. Fechar a janela devolve o som. `calados.txt` e `calados-rustdesk.txt` são criados ao lado do programa para ele lembrar o que calou.

## Compilar

Não precisa instalar nada, o compilador já vem no Windows:

```
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /codepage:65001 /target:winexe /out:SomPC.exe SomPC.cs
```

Para testar o modo notebook no próprio PC: `SomPC.exe --notebook`
