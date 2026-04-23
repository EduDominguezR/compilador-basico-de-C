using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace practica1
{
    public partial class Form1 : Form
    {
        string? archivo;
        private StreamReader? Leer;
        private int i_caracter, N_error, Numero_linea;
        private bool enComentario = false;
        private RichTextBox Rtbxsalida;
        private string ArchivoLibrerias = "";
        private const int ASCII_MAX = 255;
        private List<string> listaTokens = new();
        private List<string> listaLexemas = new();
        private Dictionary<string, string> tablaSimbolos = new();
        private string ultimoIdentificador = "";

        // Operadores binarios reconocidos en expresiones
        private static readonly HashSet<string> OpsBinarios = new()
            { "+", "-", "*", "/", "%", "<", ">", "<=", ">=", "==", "!=", "&&", "||" };

        // Operadores unarios PREFIJO segun diagrama del pizarron:
        // OPU Pre: --a, ++a, !a, *a (deref), &a (direccion)
        private static readonly HashSet<string> OpsUnariosPrefix = new()
            { "++", "--", "!", "-", "*", "&" };

        private readonly Dictionary<string, string> palabrasReservadas = new()
        {
            {"auto","automatico"},{"break","romper"},{"case","caso"},
            {"char","caracter"},{"const","constante"},{"continue","continuar"},
            {"default","predeterminado"},{"do","hacer"},{"double","doble"},
            {"else","sino"},{"enum","enumeracion"},{"extern","externo"},
            {"float","flotante"},{"for","para"},{"goto","ir_a"},
            {"if","si"},{"int","entero"},{"long","largo"},
            {"main","principal"},{"register","registro"},{"return","retornar"},
            {"short","corto"},{"signed","con_signo"},{"sizeof","tamano_de"},
            {"static","estatico"},{"struct","estructura"},{"switch","cambiar"},
            {"typedef","definirtipo"},{"union","union"},{"unsigned","sin_signo"},
            {"void","vacio"},{"volatile","volatil"},{"while","mientras"}
        };

        public Form1()
        {
            InitializeComponent();
            Rtbxsalida = richTextBox2;
            Rtbxsalida.ReadOnly = true;
            Rtbxsalida.Font = new Font("Consolas", 10f);
            Rtbxsalida.BackColor = Color.Black;
            Rtbxsalida.ForeColor = Color.Gainsboro;
            Rtbxsalida.WordWrap = false;
            Rtbxsalida.ScrollBars = RichTextBoxScrollBars.Vertical;
            Rtbxsalida.DetectUrls = false;
            compilarToolStripMenuItem.Enabled = false;
        }

        // ── Consola ────────────────────────────────────────────────────────────
        public void LogLinea(string texto, Color? color = null)
        {
            if (color.HasValue) Rtbxsalida.SelectionColor = color.Value;
            Rtbxsalida.AppendText(texto + Environment.NewLine);
            Rtbxsalida.SelectionColor = Rtbxsalida.ForeColor;
            Rtbxsalida.SelectionStart = Rtbxsalida.TextLength;
            Rtbxsalida.ScrollToCaret();
        }

        // ── Lexico ─────────────────────────────────────────────────────────────
        private static char Tipo_caracter(int c)
        {
            if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == '_') return 'l';
            if (c >= '0' && c <= '9') return 'd';
            switch (c)
            {
                case '"': return '"';
                case '\'': return 'c';
                case '+':
                case '-':
                case '*':
                case '/':
                case '%':
                case '=':
                case '<':
                case '>':
                case '(':
                case ')':
                case '{':
                case '}':
                case '[':
                case ']':
                case ';':
                case ',':
                case '.':
                case '!':
                case '&':
                case '|':
                case '#':
                case ':': return 's';
                default: return 'e';
            }
        }

        private void Error(int c)
        {
            LogLinea(c > ASCII_MAX
                ? $"Error lexico: Caracter no-ASCII detectado (codigo {c}) en linea {Numero_linea}"
                : $"Error lexico en el caracter '{(char)c}' (codigo {c}), linea {Numero_linea}",
                Color.OrangeRed);
            N_error++;
        }

        private StreamReader LeerGuardado => Leer ?? throw new InvalidOperationException("StreamReader no inicializado.");

        private string LeerMientras(char tipo1, char tipo2 = '\0')
        {
            var sb = new StringBuilder();
            sb.Append((char)i_caracter);
            while (LeerGuardado.Peek() != -1)
            {
                char t = Tipo_caracter(LeerGuardado.Peek());
                if (t != tipo1 && (tipo2 == '\0' || t != tipo2)) break;
                i_caracter = LeerGuardado.Read();
                sb.Append((char)i_caracter);
            }
            return sb.ToString();
        }

        private (string tipo, string lex) Identificador()
        {
            string lex = LeerMientras('l', 'd');
            if (lex == "main") return ("identificador", lex);
            return palabrasReservadas.ContainsKey(lex)
                ? ("palabra_reservada", lex) : ("identificador", lex);
        }

        private string LeerNumero()
        {
            string n = LeerMientras('d');
            if (LeerGuardado.Peek() == '.')
            {
                var sb = new StringBuilder(n);
                sb.Append((char)LeerGuardado.Read());
                if (LeerGuardado.Peek() != -1 && char.IsDigit((char)LeerGuardado.Peek()))
                { i_caracter = LeerGuardado.Read(); sb.Append(LeerMientras('d')); }
                n = sb.ToString();
            }
            return n;
        }

        private string Cadena()
        {
            var sb = new StringBuilder();
            sb.Append((char)i_caracter);
            while (LeerGuardado.Peek() != -1)
            {
                i_caracter = LeerGuardado.Read();
                sb.Append((char)i_caracter);
                if (i_caracter == '"') break;
                if (i_caracter > ASCII_MAX) Error(i_caracter);
                if (i_caracter == '\n') { Numero_linea++; Error('n'); break; }
            }
            string s = sb.ToString();
            if (!s.EndsWith("\"") || s.Length < 2) Error('"');
            return s;
        }

        private string Caracter()
        {
            var sb = new StringBuilder();
            sb.Append((char)i_caracter);
            if (LeerGuardado.Peek() != -1)
            {
                i_caracter = LeerGuardado.Read();
                if (i_caracter > ASCII_MAX) Error(i_caracter);
                sb.Append((char)i_caracter);
                if (LeerGuardado.Peek() == '\'') { i_caracter = LeerGuardado.Read(); sb.Append((char)i_caracter); }
                else Error('\'');
            }
            return sb.ToString();
        }

        private void Archivo_Libreria(string nombre)
        {
            if (string.IsNullOrEmpty(nombre)) return;
            LogLinea($"Libreria detectada: {nombre}", Color.LightSkyBlue);
            ArchivoLibrerias += (ArchivoLibrerias.Length > 0 ? ";" : "") + nombre;
        }

        private (string, string) DirectivaProcesador()
        {
            string lexema = "#";

            void SaltarEspacios()
            {
                while (LeerGuardado.Peek() != -1 && char.IsWhiteSpace((char)LeerGuardado.Peek()))
                {
                    i_caracter = LeerGuardado.Read();
                    if (i_caracter > ASCII_MAX) Error(i_caracter);
                    lexema += (char)i_caracter;
                    if (i_caracter == '\n') Numero_linea++;
                }
            }

            SaltarEspacios();
            var idSb = new StringBuilder();
            while (LeerGuardado.Peek() != -1 && Tipo_caracter(LeerGuardado.Peek()) == 'l')
            { i_caracter = LeerGuardado.Read(); if (i_caracter > ASCII_MAX) Error(i_caracter); idSb.Append((char)i_caracter); }
            string ident = idSb.ToString();
            lexema += ident;
            if (ident != "include") { Error('#'); return ("directiva_error", lexema); }
            SaltarEspacios();

            string? LeerDelimitado(char abre, char cierre)
            {
                if (LeerGuardado.Peek() != abre) return null;
                lexema += (char)LeerGuardado.Read();
                var sb = new StringBuilder();
                while (LeerGuardado.Peek() != -1 && LeerGuardado.Peek() != cierre)
                { i_caracter = LeerGuardado.Read(); if (i_caracter > ASCII_MAX) Error(i_caracter); sb.Append((char)i_caracter); }
                if (LeerGuardado.Peek() != cierre) return null;
                string lib = sb.ToString().Trim();
                lexema += lib + (char)LeerGuardado.Read();
                return lib;
            }

            string? libAngle = LeerDelimitado('<', '>');
            if (libAngle != null) { Archivo_Libreria(libAngle); return ("directiva_include", $"<{libAngle}>"); }

            string? libQuote = LeerDelimitado('"', '"');
            if (libQuote != null) { Archivo_Libreria(libQuote); return ("directiva_include", $"\"{libQuote}\""); }

            Error('i');
            return ("directiva_include_error", "include");
        }

        // ── Helper: salta comentarios/cadenas/caracteres ───────────────────────
        private static bool SaltarComentariosCadenasCaracteres(string texto, ref int i, ref int linea)
        {
            char c = texto[i];
            if (c == '/' && i + 1 < texto.Length)
            {
                if (texto[i + 1] == '/')
                { i += 2; while (i < texto.Length && texto[i] != '\n') i++; if (i < texto.Length) linea++; return true; }
                if (texto[i + 1] == '*')
                { i += 2; while (i + 1 < texto.Length && !(texto[i] == '*' && texto[i + 1] == '/')) { if (texto[i] == '\n') linea++; i++; } i++; return true; }
            }
            if (c == '"')
            { i++; while (i < texto.Length) { if (texto[i] == '\\' && i + 1 < texto.Length) { i += 2; continue; } if (texto[i] == '"') break; if (texto[i] == '\n') linea++; i++; } return true; }
            if (c == '\'')
            { if (i + 1 < texto.Length && texto[i + 1] == '\\') i += 2; i += 2; return true; }
            return false;
        }

        // ── Validacion de signos ───────────────────────────────────────────────
        private void ValidarSignos(string texto)
        {
            var pila = new Stack<(char cerrar, int linea)>();
            int linea = 1;
            void Err(string m) { LogLinea($"Linea: {linea}. {m}", Color.OrangeRed); N_error++; }

            for (int i = 0; i < texto.Length; i++)
            {
                char c = texto[i];
                if (c == '\n') { linea++; continue; }
                if (SaltarComentariosCadenasCaracteres(texto, ref i, ref linea)) continue;

                if (c == '(') pila.Push((')', linea));
                else if (c == '{') pila.Push(('}', linea));
                else if (c == '[') pila.Push((']', linea));
                else if (c == ')' || c == '}' || c == ']')
                { if (pila.Count == 0 || pila.Peek().cerrar != c) Err($"Signo inesperado '{c}'"); else pila.Pop(); }

                if (c == '#')
                {
                    int j = i + 1;
                    while (j < texto.Length && char.IsWhiteSpace(texto[j]) && texto[j] != '\n') j++;
                    if (j + 7 <= texto.Length && texto.Substring(j, 7) == "include")
                    {
                        j += 7;
                        while (j < texto.Length && char.IsWhiteSpace(texto[j]) && texto[j] != '\n') j++;
                        if (j >= texto.Length || texto[j] == '\n') Err("Error en #include, se esperaba <libreria> o \"archivo\"");
                        else if (texto[j] == '<')
                        { j++; bool ok = false; while (j < texto.Length && texto[j] != '\n') { if (texto[j++] == '>') { ok = true; break; } } if (!ok) Err("Falta '>' en #include"); }
                        else if (texto[j] == '"')
                        { j++; bool ok = false; while (j < texto.Length && texto[j] != '\n') { if (texto[j++] == '"') { ok = true; break; } } if (!ok) Err("Falta '\"' de cierre en #include"); }
                        else Err("Error en #include, se esperaba <libreria> o \"archivo\"");
                        i = j - 1;
                    }
                }

                if ((i == 0 || texto[i - 1] == '\n') && i + 7 <= texto.Length && texto.Substring(i, 7) == "include")
                {
                    int k = i + 7;
                    if (k >= texto.Length || char.IsWhiteSpace(texto[k]) || texto[k] == '<' || texto[k] == '"')
                        Err("Falta '#' antes de include");
                }

                if (c == 'c' && i + 3 < texto.Length && texto.Substring(i, 4) == "case")
                {
                    int j = i + 4;
                    while (j < texto.Length && texto[j] != '\n' && texto[j] != '{') { if (texto[j] == ':') { j = -1; break; } j++; }
                    if (j != -1) Err("Falta ':' despues de case");
                }
            }
            while (pila.Count > 0) { var x = pila.Pop(); LogLinea($"Linea: {x.linea}. Falta '{x.cerrar}'", Color.OrangeRed); N_error++; }
        }

        // ── UI ────────────────────────────────────────────────────────────────
        private void SALirtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog { Filter = "Texto C (*.c)|*.c|Todos los archivos (*.*)|*.*" };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                archivo = dlg.FileName;
                richTextBox1.Text = File.ReadAllText(archivo, Encoding.UTF8);
                this.Text = $"mi compilador - {archivo}";
                compilarToolStripMenuItem.Enabled = true;
                LogLinea("Archivo abierto.", Color.LimeGreen);
            }
        }

        private void NuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear(); Rtbxsalida.Clear();
            archivo = null; this.Text = "mi compilador";
            compilarToolStripMenuItem.Enabled = false;
            LogLinea("Nuevo documento.", Color.DeepSkyBlue);
        }

        private void GuardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(archivo)) { GuardarComoToolStripMenuItem_Click(sender, e); return; }
            File.WriteAllText(archivo!, richTextBox1.Text, Encoding.UTF8);
            LogLinea("Archivo guardado.", Color.LimeGreen);
        }

        private void GuardarComoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog { Filter = "C (*.c)|*.c|Todos (*.*)|*.*", Title = "Guardar archivo" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                archivo = sfd.FileName;
                File.WriteAllText(archivo!, richTextBox1.Text, Encoding.UTF8);
                this.Text = $"mi compilador - {Path.GetFileName(archivo)}";
                compilarToolStripMenuItem.Enabled = true;
                LogLinea("Archivo guardado como...", Color.LimeGreen);
            }
        }

        private void SalirToolStripMenuItem_Click(object sender, EventArgs e) => Application.Exit();

        private void ResetEstado()
        {
            Rtbxsalida.Clear();
            N_error = 0; Numero_linea = 1;
            listaTokens.Clear(); listaLexemas.Clear();
            tablaSimbolos.Clear();
            ultimoIdentificador = "";
            ArchivoLibrerias = "";
        }

        // ── Analizar (preview) ────────────────────────────────────────────────
        private void AnalizarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(richTextBox1.Text))
            { MessageBox.Show("No hay texto para analizar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            ResetEstado();
            try
            {
                string texto = richTextBox1.Text;
                int pos = 0;
                while (pos < texto.Length)
                {
                    i_caracter = texto[pos];
                    char ch = (char)i_caracter;

                    if (ch == '/' && pos + 1 < texto.Length && texto[pos + 1] == '/')
                    { enComentario = true; pos += 2; while (pos < texto.Length && texto[pos] != '\n') pos++; enComentario = false; continue; }
                    if (ch == '/' && pos + 1 < texto.Length && texto[pos + 1] == '*')
                    { enComentario = true; pos += 2; while (pos + 1 < texto.Length && !(texto[pos] == '*' && texto[pos + 1] == '/')) { if (texto[pos] == '\n') Numero_linea++; pos++; } if (pos + 1 < texto.Length) pos += 2; enComentario = false; continue; }

                    if (i_caracter > 255) { if (!enComentario) Error(i_caracter); pos++; continue; }
                    if (char.IsWhiteSpace(ch)) { if (ch == '\n') Numero_linea++; pos++; continue; }

                    Leer = new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes(texto[pos..])), Encoding.UTF8);
                    Leer.Read();

                    string lexTok = "", tipoToken = "";
                    switch (Tipo_caracter(i_caracter))
                    {
                        case 'l':
                            (tipoToken, lexTok) = Identificador();
                            listaTokens.Add(tipoToken == "palabra_reservada" ? lexTok : "identificador");
                            listaLexemas.Add(lexTok);
                            break;
                        case 'd':
                            lexTok = LeerNumero();
                            listaTokens.Add("numero"); listaLexemas.Add(lexTok);
                            break;
                        case '"':
                            lexTok = Cadena();
                            listaTokens.Add("cadena"); listaLexemas.Add(lexTok);
                            break;
                        case 'c':
                            lexTok = Caracter();
                            listaTokens.Add("caracter"); listaLexemas.Add(lexTok);
                            break;
                        case 's':
                            if (ch == '#')
                            {
                                var (tDir, lDir) = DirectivaProcesador();
                                listaTokens.Add(tDir); listaLexemas.Add(lDir ?? "#");
                                while (pos < texto.Length && texto[pos] != '\n') pos++;
                                Leer.Dispose(); Leer = null; continue;
                            }
                            // Tokens dobles: ++, --, <=, >=, ==, !=, &&, ||
                            if (pos + 1 < texto.Length)
                            {
                                string doble = "" + ch + texto[pos + 1];
                                if (doble == "++" || doble == "--" || doble == "<=" || doble == ">=" ||
                                    doble == "==" || doble == "!=" || doble == "&&" || doble == "||")
                                { lexTok = doble; }
                                else lexTok = ch.ToString();
                            }
                            else lexTok = ch.ToString();
                            listaTokens.Add(lexTok); listaLexemas.Add(lexTok);
                            break;
                        default:
                            if (i_caracter != -1) Error(i_caracter);
                            pos++; Leer.Dispose(); Leer = null; continue;
                    }
                    pos += lexTok.Length > 0 ? lexTok.Length : 1;
                    Leer.Dispose(); Leer = null;
                }
            }
            catch (Exception ex) { LogLinea("Error durante el analisis: " + ex.Message, Color.OrangeRed); }

            ValidarDeclaracionesArreglos(richTextBox1.Text);
            ValidarSignos(richTextBox1.Text);
            LogLinea("Analizando...", Color.DodgerBlue);
            LogLinea($"Errores Lexicos: {N_error}");
            LogLinea("Analizando sintaxis...", Color.DodgerBlue);
            AnalizarSintaxis();
            LogLinea($"Errores sintacticos: {N_error}");
        }

        // ── Parser ────────────────────────────────────────────────────────────
        private void AnalizarSintaxis()
        {
            if (listaTokens.Count == 0) { LogLinea("No hay tokens para analizar.", Color.OrangeRed); return; }
            while (listaTokens.Count > 0)
            { if (TokenActual() == "directiva_include") { Avanzar(); continue; } AnalizarSentencia(TokenActual()); }
        }

        private void AnalizarSentencia(string token)
        {
            if (EsTipo(token)) { Avanzar(); AnalizarDeclaracionOTipoFuncion(token); return; }
            switch (token)
            {
                case "if": Avanzar(); AnalizarCondicional(); break;
                case "for": Avanzar(); AnalizarFor(); break;
                case "while": Avanzar(); AnalizarWhile(); break;
                case "do": Avanzar(); AnalizarDo(); break;
                case "return": Avanzar(); AnalizarReturn(); break;
                case "switch": Avanzar(); AnalizarSwitch(); break;
                case "identificador": Avanzar(); AnalizarAsignacionOPostfijo(); break;

                // OPU Pre como sentencia: ++a; --a; *a; &a; !a;
                case "++":
                case "--":
                    Avanzar();
                    if (!EsperarToken("identificador"))
                        ErrorSintactico($"Se esperaba identificador despues de '{token}'");
                    else
                    {
                        ValidarIdentificadorEnTabla(ultimoIdentificador);
                        LogLinea($"[Linea {Numero_linea}] OPU Prefijo: {token}{ultimoIdentificador}", Color.LightYellow);
                    }
                    if (!EsperarToken(";")) ErrorSintactico("Falta ';' despues del operador prefijo");
                    break;

                // *a y &a como sentencia (desreferencia / direccion)
                case "*":
                case "&":
                    Avanzar();
                    if (!EsperarToken("identificador"))
                        ErrorSintactico($"Se esperaba identificador despues de '{token}'");
                    else
                    {
                        ValidarIdentificadorEnTabla(ultimoIdentificador);
                        string nombreOp = token == "*" ? "deref(*)" : "direccion(&)";
                        LogLinea($"[Linea {Numero_linea}] OPU Prefijo {nombreOp}: {token}{ultimoIdentificador}", Color.LightYellow);
                    }
                    if (!EsperarToken(";")) ErrorSintactico($"Falta ';' despues de '{token}'");
                    break;

                case "break":
                case "continue":
                    Avanzar(); EsperarToken(";"); break;
                case "directiva_include":
                case ";":
                    Avanzar(); break;
                default:
                    ErrorSintactico("Sentencia no valida: " + token); Avanzar(); break;
            }
        }

        private void AnalizarReturn()
        {
            LogLinea($"[Linea {Numero_linea}] Analizando RETURN...", Color.LightGreen);
            if (EsperarToken(";")) return;
            AnalizarExpresion();
            if (!EsperarToken(";")) ErrorSintactico("Falta ';' despues del return");
        }

        private void AnalizarDeclaracionOTipoFuncion(string tipo)
        {
            // Soporte para punteros: int *p;
            bool esPuntero = EsperarToken("*");
            if (!EsperarToken("identificador")) { ErrorSintactico("Se esperaba identificador despues del tipo"); return; }
            string nombre = ultimoIdentificador;

            if (listaTokens.Count > 0 && listaTokens[0] == "(")
            { RegistrarSimbolo(nombre, $"funcion {tipo}"); AnalizarFuncion(); return; }

            string tipoReal = esPuntero ? $"puntero a {tipo}" : tipo;
            RegistrarSimbolo(nombre, tipoReal);
            ConsumirCorchetes();

            if (EsperarToken("="))
            {
                // AnalizarExpresion ya maneja *, &, ++, --, !, - como prefijos
                if (TokenActual() == "{") ConsumirBloqueInicializador();
                else AnalizarExpresion();
            }

            while (EsperarToken(","))
            {
                EsperarToken("*"); // puntero opcional en lista: int *a, *b
                if (!EsperarToken("identificador")) { ErrorSintactico("Se esperaba identificador despues de ','"); return; }
                RegistrarSimbolo(ultimoIdentificador, tipoReal);
                ConsumirCorchetes();
                if (EsperarToken("=")) { if (TokenActual() == "{") ConsumirBloqueInicializador(); else AnalizarExpresion(); }
            }
            if (!EsperarToken(";")) ErrorSintactico("Falta ';' al final de la declaracion");
        }

        private void ConsumirCorchetes()
        {
            while (EsperarToken("["))
            { EsperarToken("numero"); if (!EsperarToken("]")) ErrorSintactico("Falta ']' en declaracion de arreglo"); }
        }

        private void ConsumirBloqueInicializador()
        {
            if (!EsperarToken("{")) { ErrorSintactico("Se esperaba '{' en inicializador"); return; }
            int prof = 1;
            while (listaTokens.Count > 0 && prof > 0)
            { string t = TokenActual(); if (t == "{") prof++; else if (t == "}") prof--; Avanzar(); }
        }

        private void AnalizarFuncion()
        {
            if (!EsperarToken("(")) { ErrorSintactico("Se esperaba '(' despues del nombre de la funcion"); return; }
            AnalizarListaParametros();
            if (!EsperarToken(")")) { ErrorSintactico("Se esperaba ')' al final de parametros"); return; }
            if (EsperarToken(";")) return;
            if (EsperarToken("{"))
            { while (listaTokens.Count > 0 && TokenActual() != "}") AnalizarSentencia(TokenActual()); if (!EsperarToken("}")) ErrorSintactico("Falta '}' en la funcion"); return; }
            ErrorSintactico("Se esperaba ';' o '{' despues de la funcion");
        }

        private void AnalizarListaParametros()
        {
            if (TokenActual() == ")") return;
            while (true)
            {
                if (!EsTipo(TokenActual())) { ErrorSintactico("Se esperaba tipo en parametro"); return; }
                Avanzar();
                EsperarToken("*"); // puntero en parametro: int *p
                if (!EsperarToken("identificador")) { ErrorSintactico("Se esperaba identificador en parametro"); return; }
                if (!EsperarToken(",")) break;
            }
        }

        private void AnalizarCondicional()
        {
            if (!EsperarToken("(")) { ErrorSintactico("Se esperaba '(' despues de if"); return; }
            AnalizarExpresion();
            if (!EsperarToken(")")) { ErrorSintactico("Se esperaba ')' despues de la condicion"); return; }
            AnalizarBloqueSentencias();
            if (EsperarToken("else")) AnalizarBloqueSentencias();
        }

        private void AnalizarFor()
        {
            LogLinea($"[Linea {Numero_linea}] Analizando ciclo FOR...", Color.LightGreen);
            if (!EsperarToken("(")) { ErrorSintactico("Se esperaba '(' despues de for"); return; }

            if (EsTipo(TokenActual())) { string t = TokenActual(); Avanzar(); AnalizarDeclaracionOTipoFuncion(t); }
            else if (TokenActual() == "identificador") { Avanzar(); if (EsperarToken("=")) AnalizarExpresion(); EsperarToken(";"); }
            else EsperarToken(";");

            if (TokenActual() != ")") AnalizarExpresion();
            EsperarToken(";");

            if (TokenActual() == "++" || TokenActual() == "--") { Avanzar(); EsperarToken("identificador"); }
            else if (TokenActual() == "identificador") { Avanzar(); if (EsperarToken("=")) AnalizarExpresion(); else if (TokenActual() == "++" || TokenActual() == "--") Avanzar(); }

            if (!EsperarToken(")")) { ErrorSintactico("Falta ')' en el for"); return; }
            AnalizarBloqueSentencias();
        }

        private void AnalizarCondicionYBloque(string keyword)
        {
            if (!EsperarToken("(")) { ErrorSintactico($"Se esperaba '(' despues de {keyword}"); return; }
            AnalizarExpresion();
            if (!EsperarToken(")")) { ErrorSintactico($"Falta ')' despues de la condicion"); return; }
            AnalizarBloqueSentencias();
        }

        private void AnalizarWhile()
        {
            LogLinea($"[Linea {Numero_linea}] Analizando ciclo WHILE...", Color.LightGreen);
            AnalizarCondicionYBloque("while");
        }

        private void AnalizarDo()
        {
            LogLinea($"[Linea {Numero_linea}] Analizando ciclo DO-WHILE...", Color.LightGreen);
            AnalizarBloqueSentencias();
            if (!EsperarToken("while")) { ErrorSintactico("Se esperaba 'while' despues del bloque do"); return; }
            if (!EsperarToken("(")) { ErrorSintactico("Falta '(' en while"); return; }
            AnalizarExpresion();
            if (!EsperarToken(")")) { ErrorSintactico("Falta ')' en while"); return; }
            if (!EsperarToken(";")) ErrorSintactico("Falta ';' al final de do-while");
        }

        private void AnalizarSwitch()
        {
            LogLinea($"[Linea {Numero_linea}] Analizando SWITCH...", Color.LightGreen);
            if (!EsperarToken("(")) { ErrorSintactico("Se esperaba '(' despues de switch"); return; }
            AnalizarExpresion();
            if (!EsperarToken(")")) { ErrorSintactico("Se esperaba ')'"); return; }
            if (!EsperarToken("{")) { ErrorSintactico("Se esperaba '{' en switch"); return; }

            while (listaTokens.Count > 0 && TokenActual() != "}")
            {
                if (TokenActual() == "case")
                { Avanzar(); AnalizarExpresion(); if (!EsperarToken(":")) ErrorSintactico("Falta ':' despues de case"); }
                else if (TokenActual() == "default")
                { Avanzar(); if (!EsperarToken(":")) ErrorSintactico("Falta ':' despues de default"); }
                else if (TokenActual() == "break")
                { Avanzar(); EsperarToken(";"); }
                else AnalizarSentencia(TokenActual());
            }
            if (!EsperarToken("}")) ErrorSintactico("Falta '}' de cierre en switch");
        }

        private void AnalizarBloqueSentencias()
        {
            if (EsperarToken("{"))
            { while (listaTokens.Count > 0 && listaTokens[0] != "}") AnalizarSentencia(listaTokens[0]); if (!EsperarToken("}")) ErrorSintactico("Se esperaba '}' para cerrar el bloque"); }
            else
            { if (listaTokens.Count == 0) { ErrorSintactico("Bloque vacio o inesperado"); return; } AnalizarSentencia(listaTokens[0]); }
        }

        private string TokenActual() => listaTokens.Count > 0 ? listaTokens[0] : "";

        private void Avanzar()
        {
            if (listaTokens.Count == 0) return;
            if (listaTokens[0] == "identificador" && listaLexemas.Count > 0)
                ultimoIdentificador = listaLexemas[0];
            listaTokens.RemoveAt(0);
            if (listaLexemas.Count > 0) listaLexemas.RemoveAt(0);
        }

        private bool EsperarToken(string esperado) { if (TokenActual() == esperado) { Avanzar(); return true; } return false; }

        private void AnalizarAsignacionOPostfijo()
        {
            ValidarIdentificadorEnTabla(ultimoIdentificador);

            // OPU Post: a++  a--
            if (TokenActual() == "++" || TokenActual() == "--")
            {
                string opPost = TokenActual(); Avanzar();
                LogLinea($"[Linea {Numero_linea}] OPU Postfijo: {ultimoIdentificador}{opPost}", Color.LightYellow);
                if (!EsperarToken(";")) ErrorSintactico("Falta ';' despues del operador postfijo");
                return;
            }

            LogLinea($"[Linea {Numero_linea}] Analizando Asignacion...", Color.LightBlue);
            ConsumirCorchetes();
            if (!EsperarToken("=")) { ErrorSintactico("Se esperaba '=' en asignacion"); return; }
            AnalizarExpresion();
            if (!EsperarToken(";")) ErrorSintactico("Falta ';' en la asignacion");
        }

        // ─────────────────────────────────────────────────────────────────────
        // EXPRESION: implementa la gramatica del pizarron (*b)
        //
        //  EXP      → Termino { OP Termino }
        //  OP       → operadores binarios: +  -  *  /  %  <  >  <=  >=  ==  !=  &&  ||
        //  Termino  → ( EXP )
        //           | OPU_PRE Termino          ← prefijo:  --a  ++a  !a  *a  &a  -a
        //           | Operando [ OPU_POST ]     ← postfijo: a++  a--
        //  Operando → identificador [ corchetes ] [ llamada() ]
        //           | numero | cadena | caracter
        // ─────────────────────────────────────────────────────────────────────
        private void AnalizarExpresion()
        {
            if (listaTokens.Count == 0) { ErrorSintactico("Expresion incompleta"); return; }
            AnalizarTermino();
            while (listaTokens.Count > 0 && OpsBinarios.Contains(TokenActual()))
            {
                string op = TokenActual(); Avanzar();
                LogLinea($"[Linea {Numero_linea}] OP Binario: '{op}'", Color.Silver);
                if (listaTokens.Count == 0) { ErrorSintactico("Se esperaba termino despues del operador"); return; }
                AnalizarTermino();
            }
        }

        private void AnalizarTermino()
        {
            if (listaTokens.Count == 0) { ErrorSintactico("Termino faltante en expresion"); return; }
            string tok = TokenActual();

            // ( EXP )  — subexpresion parentizada
            if (tok == "(")
            {
                Avanzar();
                AnalizarExpresion();
                if (!EsperarToken(")")) ErrorSintactico("Se esperaba ')'");
                return;
            }

            // OPU Prefijo: ++, --, !, -, *(deref), &(direccion)
            if (OpsUnariosPrefix.Contains(tok))
            {
                Avanzar();
                if (listaTokens.Count == 0) { ErrorSintactico($"Se esperaba operando despues de '{tok}'"); return; }
                string desc = tok switch
                {
                    "*" => "deref(*)",
                    "&" => "direccion(&)",
                    "!" => "negacion(!)",
                    "-" => "menos unario(-)",
                    "++" => "pre-incremento(++)",
                    "--" => "pre-decremento(--)",
                    _ => tok
                };
                LogLinea($"[Linea {Numero_linea}] OPU Prefijo en expresion: {desc}", Color.LightYellow);
                AnalizarTermino();
                return;
            }

            // Operando: identificador con posibles OPU Post (a++, a--)
            if (tok == "identificador")
            {
                Avanzar();
                ValidarIdentificadorEnTabla(ultimoIdentificador);
                ConsumirCorchetes();

                // Llamada a funcion: ident(args)
                if (TokenActual() == "(")
                {
                    Avanzar();
                    while (listaTokens.Count > 0 && TokenActual() != ")")
                    { AnalizarExpresion(); EsperarToken(","); }
                    EsperarToken(")");
                    return;
                }

                // OPU Post: a++  a--
                if (TokenActual() == "++" || TokenActual() == "--")
                {
                    string opPost = TokenActual(); Avanzar();
                    LogLinea($"[Linea {Numero_linea}] OPU Postfijo en expresion: {ultimoIdentificador}{opPost}", Color.LightYellow);
                }
                return;
            }

            // Literales
            if (tok == "numero" || tok == "cadena" || tok == "caracter") { Avanzar(); return; }

            ErrorSintactico($"Token inesperado en expresion: '{tok}'");
            Avanzar();
        }

        // ── Tabla de Simbolos ─────────────────────────────────────────────────
        private void RegistrarSimbolo(string nombre, string tipo)
        {
            if (string.IsNullOrEmpty(nombre) || tablaSimbolos.ContainsKey(nombre)) return;
            tablaSimbolos[nombre] = tipo;
            LogLinea($"[Tabla] Registrado: {nombre} -> {tipo}", Color.Cyan);
        }

        private void ValidarIdentificadorEnTabla(string nombre)
        {
            if (string.IsNullOrEmpty(nombre)) return;
            if (!tablaSimbolos.ContainsKey(nombre))
            { LogLinea($"[Linea {Numero_linea}] Variable no declarada: {nombre}", Color.OrangeRed); N_error++; }
        }

        private void ErrorSintactico(string msg = "Error sintactico")
        { LogLinea($"[Linea {Numero_linea}] {msg}", Color.OrangeRed); N_error++; }

        private bool EsTipo(string tok) =>
            tok == "int" || tok == "float" || tok == "double" ||
            tok == "char" || tok == "void" || tok == "long" || tok == "short";

        // ── Solucion: genera .back y .trad ────────────────────────────────────
        private void SolucionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(archivo))
            { MessageBox.Show("Error: Debe abrir o guardar un archivo primero para generar las salidas.", "Archivo no especificado", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            string archivotrad = Path.ChangeExtension(archivo, ".trad");
            string archivobackLocal = Path.ChangeExtension(archivo, ".back");
            Rtbxsalida.Clear(); N_error = 0; Numero_linea = 1;

            try
            {
                using var stream = new MemoryStream(Encoding.UTF8.GetBytes(richTextBox1.Text));
                using var escBack = new StreamWriter(archivobackLocal, false, Encoding.UTF8);
                using var escTrad = new StreamWriter(archivotrad, false, Encoding.UTF8);
                void EscribirAmbos(string back, string trad) { escBack.WriteLine(back); escTrad.WriteLine(trad); }
                Leer = new StreamReader(stream, Encoding.UTF8);

                while (Leer.Peek() != -1)
                {
                    i_caracter = Leer.Read();
                    if (i_caracter == -1) break;
                    if (i_caracter > ASCII_MAX) { Error(i_caracter); continue; }
                    if (char.IsWhiteSpace((char)i_caracter)) { if (i_caracter == '\n') Numero_linea++; continue; }

                    switch (Tipo_caracter(i_caracter))
                    {
                        case 'l':
                            {
                                var (_, lexL) = Identificador();
                                string tradL = palabrasReservadas.TryGetValue(lexL, out string? tv) ? $"{lexL} -> {tv}" : lexL;
                                EscribirAmbos(lexL, tradL);
                                while (Leer.Peek() != -1 && char.IsWhiteSpace((char)Leer.Peek()))
                                { int ws = Leer.Read(); if (ws == '\n') Numero_linea++; }
                                if (Leer.Peek() == '[')
                                {
                                    do
                                    {
                                        Leer.Read();
                                        while (Leer.Peek() != -1 && char.IsWhiteSpace((char)Leer.Peek())) Leer.Read();
                                        var sizeSb = new StringBuilder();
                                        while (Leer.Peek() != -1 && char.IsDigit((char)Leer.Peek())) sizeSb.Append((char)Leer.Read());
                                        while (Leer.Peek() != -1 && char.IsWhiteSpace((char)Leer.Peek())) Leer.Read();
                                        if (Leer.Peek() == ']')
                                        { Leer.Read(); string tam = sizeSb.Length > 0 ? sizeSb.ToString() : ""; EscribirAmbos($"{lexL}[{tam}]", $"{lexL}[{tam}]"); }
                                        else
                                        { Error(']'); while (Leer.Peek() != -1 && Leer.Peek() != ']' && Leer.Peek() != ';') Leer.Read(); if (Leer.Peek() == ']') Leer.Read(); break; }
                                        while (Leer.Peek() != -1 && char.IsWhiteSpace((char)Leer.Peek())) Leer.Read();
                                    } while (Leer.Peek() == '[');
                                }
                                break;
                            }
                        case 'd': { string s = LeerNumero(); EscribirAmbos(s, s); break; }
                        case '"': { string s = Cadena(); EscribirAmbos(s, s); break; }
                        case 'c': { string s = Caracter(); EscribirAmbos(s, s); break; }
                        case 's':
                            if ((char)i_caracter == '#')
                            { var (t, l) = DirectivaProcesador(); EscribirAmbos(t, l ?? ""); }
                            else
                            { string chS = ((char)i_caracter).ToString(); EscribirAmbos(chS, chS); }
                            break;
                        default:
                            if (i_caracter != -1) Error(i_caracter);
                            break;
                    }
                }
                Leer?.Dispose(); Leer = null;

                ValidarListasParentesis(richTextBox1.Text);
                LogLinea($"\nAnalisis completado. Total de errores: {N_error}", N_error == 0 ? Color.LimeGreen : Color.OrangeRed);
                MessageBox.Show($"Exito! Archivos '{Path.GetFileName(archivobackLocal)}' y '{Path.GetFileName(archivotrad)}' generados.",
                    "Analisis Finalizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ha ocurrido un error al crear los archivos:\n\n{ex.Message}", "Error Critico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogLinea("Excepcion: " + ex.Message, Color.OrangeRed);
            }
        }

        // ── Validaciones ──────────────────────────────────────────────────────
        private void ValidarDeclaracionesArreglos(string texto)
        {
            int linea = 1;
            bool dentroBrackets = false, tieneNumero = false;
            for (int i = 0; i < texto.Length; i++)
            {
                char c = texto[i];
                if (c == '\n') { linea++; continue; }
                if (char.IsWhiteSpace(c)) continue;
                if (SaltarComentariosCadenasCaracteres(texto, ref i, ref linea)) { dentroBrackets = false; continue; }
                if (c == '[') { dentroBrackets = true; tieneNumero = false; continue; }
                if (c == ']' && dentroBrackets)
                { if (!tieneNumero) { LogLinea($"Error (linea {linea}): los corchetes [] deben contener un numero.", Color.OrangeRed); N_error++; } dentroBrackets = false; continue; }
                if (dentroBrackets && char.IsDigit(c))
                { tieneNumero = true; while (i + 1 < texto.Length && char.IsDigit(texto[i + 1])) i++; }
            }
        }

        private void ValidarListasParentesis(string texto)
        {
            int linea = 1;
            var pila = new Stack<char>();
            for (int i = 0; i < texto.Length; i++)
            {
                char c = texto[i];
                if (c == '\n') { linea++; continue; }
                if (SaltarComentariosCadenasCaracteres(texto, ref i, ref linea)) continue;
                if (c == '{' || c == '[' || c == '(') pila.Push(c);
                else if (c == '}' || c == ']' || c == ')')
                {
                    if (pila.Count == 0) { LogLinea($"Error (linea {linea}): Signo inesperado '{c}'", Color.OrangeRed); N_error++; continue; }
                    char abre = pila.Pop();
                    if (!((abre == '{' && c == '}') || (abre == '[' && c == ']') || (abre == '(' && c == ')')))
                    { LogLinea($"Error (linea {linea}): '{c}' no corresponde a '{abre}'", Color.OrangeRed); N_error++; }
                }
            }
            if (pila.Count > 0) { LogLinea("Error: Signos sin cerrar.", Color.OrangeRed); N_error++; }
        }
    }
}