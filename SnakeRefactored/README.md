# Snake Refactored

Tento projekt je refaktorizovaná verze jednoduché konzolové hry Snake v jazyce C#.

## Cíl refaktorizace

Původní kód byl celý umístěn v metodě `Main`, používal málo popisné názvy, řetězce pro směr pohybu, číselné hodnoty pro stav hry a míchal herní logiku s vykreslováním do konzole.

Cílem refaktorizace bylo upravit kód podle zásad čistého kódu, hlavně:

- používat smysluplné názvy,
- rozdělit dlouhý kód na menší metody a třídy,
- nahradit magické hodnoty konstantami,
- použít `enum` pro směr pohybu,
- použít `bool` pro stav hry,
- oddělit herní logiku od konzolového vstupu a výstupu,
- zachovat jednoduchost a nepřehánět návrh zbytečnou abstrakcí.

## Struktura projektu

```text
SnakeRefactored/
├── Program.cs
├── GameLogic/
│   ├── Direction.cs
│   ├── GameState.cs
│   ├── Position.cs
│   ├── Snake.cs
│   └── SnakeGame.cs
├── Input/
│   ├── IInputReader.cs
│   └── ConsoleInputReader.cs
├── Rendering/
│   ├── IRenderer.cs
│   └── ConsoleRenderer.cs
├── SnakeRefactored.csproj
├── README.md
└── .gitignore
```

## Oddělení logiky od GUI

Nejdůležitější změnou je oddělení herní logiky od konzole.

Třídy ve složce `GameLogic` neobsahují žádné volání `Console`. Neřeší tedy, jak se hra vykresluje ani odkud přichází vstup. Starají se pouze o pravidla hry: pohyb hada, jídlo, kolize a skóre.

Vykreslování řeší samostatná třída `ConsoleRenderer` a vstup z klávesnice řeší třída `ConsoleInputReader`.

Díky tomu by bylo možné v budoucnu nahradit konzolové rozhraní jiným rozhraním, například grafickým oknem, bez nutnosti výrazně měnit herní logiku.

## Spuštění

Projekt lze spustit pomocí .NET CLI:

```bash
dotnet run
```

## Ovládání

Had se ovládá šipkami na klávesnici.
