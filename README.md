# Compilador C — Practica 

Analizador lexico y sintactico para codigo fuente en lenguaje **C**, desarrollado como aplicacion de escritorio en **C# / Windows Forms (.NET)**. El proyecto identifica tokens, valida la sintaxis, construye una tabla de simbolos y genera un **arbol binario de expresion** con sus recorridos (InOrden, PreOrden, PostOrden).

---

## Caracteristicas

- **Analisis lexico**: clasifica caracteres en identificadores, palabras reservadas, numeros, cadenas, operadores y directivas de preprocesador (`#include`).
- **Analisis sintactico**: valida estructuras como `if`, `for`, `while`, `do-while`, `switch`, declaraciones, asignaciones y funciones.
- **Arbol binario de expresion**: construye el arbol para cada asignacion y muestra su visualizacion ASCII junto con los tres recorridos.
- **Tabla de simbolos**: registra variables y funciones; detecta variables no declaradas.
- **Validacion de signos**: verifica el balance de `()`, `{}` y `[]` en todo el archivo.
- **Traduccion de palabras reservadas**: genera archivos `.back` y `.trad` con los tokens y sus equivalentes en español.
- **Consola de salida con color**: errores en rojo, informacion en azul, arbol en verde/magenta.

---

## Estructura del Proyecto

```
practica1/
├── Form1.cs              # Logica principal: lexico, sintactico, UI
├── Form1.Designer.cs     # Diseno auto-generado de la ventana
├── Form1.resx            # Recursos del formulario
├── Program.cs            # Punto de entrada de la aplicacion
├── practica1.csproj      # Configuracion del proyecto
├── practica1.sln         # Solucion de Visual Studio
└── ejemplo1.txt          # Archivo de ejemplo para pruebas
```

---

## Tecnologias

| Tecnologia | Uso |
|---|---|
| C# (.NET) | Lenguaje principal |
| Windows Forms | Interfaz grafica |
| `StreamReader` / `MemoryStream` | Lectura de archivos fuente |
| `Dictionary`, `Stack`, `HashSet` | Estructuras de datos internas |

---

## Uso

1. Abre la solucion `practica1.sln` en **Visual Studio**.
2. Compila y ejecuta el proyecto.
3. En el menu, selecciona **Abrir** para cargar un archivo `.c`.
4. Usa **Analizar** para ejecutar el analisis lexico y sintactico.
5. Usa **Solucion** para generar los archivos `.back` y `.trad`.

---

## Arbol Binario de Expresion

Al analizar una asignacion como `x = a + b * c`, el compilador construye el arbol y muestra:

```
== ARBOL BINARIO DE EXPRESION ====================
└── =
    ├── x
    └── +
        ├── a
        └── *
            ├── b
            └── c

InOrden   (infija):   ( x =  ( a +  ( b * c ) ) )
PreOrden  (prefija):  = x + a * b c
PostOrden (postfija): x a b c * + =
==================================================
```

---

## Palabras Reservadas C reconocidas

El analizador reconoce las 32 palabras reservadas del lenguaje C estandar (`int`, `float`, `while`, `for`, `if`, `return`, etc.) y las traduce a espanol en el archivo `.trad`.

---

## Autor

Desarrollado como practica academica 
