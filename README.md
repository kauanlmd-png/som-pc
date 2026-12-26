# SomPC

Dois botões de som para usar junto com o RustDesk no Windows.

- **Silenciar Notebook** (no computador que acessa): cala o som inteiro dele, inclusive o que vem pelo RustDesk.
- **Silenciar PC** (no computador acessado): cala todos os programas, menos o RustDesk. O som deles também deixa de ir para o outro computador.

**Baixar:** https://github.com/kauanlmd-png/som-pc/releases/latest/download/SomPC.exe

O mesmo arquivo serve nos dois. Ele se reconhece pelo nome do computador (`NomeDoPC` em `SomPC.cs`): se o PC mudar de nome, troque ali e compile de novo. Fechar a janela devolve o som. `calados.txt` é criado ao lado do programa para ele lembrar o que calou.

## Compilar

Não precisa instalar nada, o compilador já vem no Windows:

```
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /codepage:65001 /target:winexe /out:SomPC.exe SomPC.cs
```

Para testar o modo notebook no próprio PC: `SomPC.exe --notebook`
