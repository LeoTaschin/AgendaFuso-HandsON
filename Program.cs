using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace AgendaFuso
{
    class Program
    {
        static void Main(string[] args)
        {
            var agenda = new Agenda();
            bool executando = true;

            Console.OutputEncoding = System.Text.Encoding.UTF8;

            ExibirBanner();

            while (executando)
            {
                ExibirMenu();
                string? opcao = Console.ReadLine()?.Trim();

                switch (opcao)
                {
                    case "1":
                        agenda.AdicionarCompromisso();
                        break;
                    case "2":
                        agenda.ExibirCompromissosHoje();
                        break;
                    case "3":
                        agenda.ExibirCompromissosPorData();
                        break;
                    case "4":
                        agenda.ListarTimezones();
                        break;
                    case "0":
                        executando = false;
                        Console.WriteLine("\nAté logo!");
                        break;
                    default:
                        Console.WriteLine("\n[!] Opção inválida. Tente novamente.");
                        break;
                }
            }
        }

        static void ExibirBanner()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════╗");
            Console.WriteLine("║         AGENDA COM FUSO HORÁRIO          ║");
            Console.WriteLine("║              FIAP - C# Aula 09           ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");
            Console.ResetColor();
        }

        static void ExibirMenu()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("══════════════ MENU ══════════════");
            Console.ResetColor();
            Console.WriteLine("  1 - Adicionar compromisso");
            Console.WriteLine("  2 - Ver compromissos de hoje");
            Console.WriteLine("  3 - Ver compromissos por data");
            Console.WriteLine("  4 - Listar timezones disponíveis");
            Console.WriteLine("  0 - Sair");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("══════════════════════════════════");
            Console.ResetColor();
            Console.Write("Escolha uma opção: ");
        }
    }

    // ─────────────────────────────────────────────────────────────
    //  Modelo de Compromisso
    // ─────────────────────────────────────────────────────────────
    class Compromisso
    {
        public string Descricao { get; set; } = string.Empty;

        /// <summary>
        /// Data/hora sempre armazenada em UTC (boas práticas da aula).
        /// </summary>
        public DateTimeOffset DataHoraUtc { get; set; }

        /// <summary>
        /// ID do timezone original informado pelo usuário.
        /// </summary>
        public string TimezoneOrigemId { get; set; } = string.Empty;

        /// <summary>
        /// Retorna a data/hora convertida para o timezone informado.
        /// </summary>
        public DateTimeOffset ConverterPara(TimeZoneInfo tz) =>
            TimeZoneInfo.ConvertTime(DataHoraUtc, tz);

        public override string ToString() => Descricao;
    }

    // ─────────────────────────────────────────────────────────────
    //  Lógica da Agenda
    // ─────────────────────────────────────────────────────────────
    class Agenda
    {
        private readonly List<Compromisso> _compromissos = new();

        // ── Adicionar ──────────────────────────────────────────────
        public void AdicionarCompromisso()
        {
            Console.WriteLine("\n─── Novo Compromisso ───────────────────────");

            Console.Write("Descrição: ");
            string descricao = Console.ReadLine()?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(descricao))
            {
                Console.WriteLine("[!] Descrição não pode ser vazia.");
                return;
            }

            Console.Write("Data e hora (dd/MM/yyyy HH:mm): ");
            string? entradaData = Console.ReadLine()?.Trim();

            if (!DateTime.TryParseExact(
                    entradaData,
                    "dd/MM/yyyy HH:mm",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime dataHoraLocal))
            {
                Console.WriteLine("[!] Formato de data inválido. Use dd/MM/yyyy HH:mm");
                return;
            }

            Console.Write("Timezone (ex: E. South America Standard Time | America/Sao_Paulo): ");
            string? tzId = Console.ReadLine()?.Trim();

            TimeZoneInfo? tz = BuscarTimezone(tzId);
            if (tz == null)
            {
                Console.WriteLine("[!] Timezone não encontrado. Use a opção 4 para listar os disponíveis.");
                return;
            }

            // Converte para UTC na hora de salvar
            var offset = new DateTimeOffset(dataHoraLocal, tz.GetUtcOffset(dataHoraLocal));
            var utc    = offset.ToUniversalTime();

            var compromisso = new Compromisso
            {
                Descricao        = descricao,
                DataHoraUtc      = utc,
                TimezoneOrigemId = tz.Id
            };

            _compromissos.Add(compromisso);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✔ Compromisso adicionado!");
            Console.ResetColor();
            Console.WriteLine($"  Descrição : {compromisso.Descricao}");
            Console.WriteLine($"  Local     : {dataHoraLocal:dd/MM/yyyy HH:mm} ({tz.DisplayName})");
            Console.WriteLine($"  UTC       : {utc:dd/MM/yyyy HH:mm} UTC");
        }

        // ── Exibir hoje ────────────────────────────────────────────
        public void ExibirCompromissosHoje()
        {
            TimeZoneInfo tz = SolicitarTimezone("Informe o timezone para exibição (Enter = local do sistema): ");

            DateTimeOffset agora  = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, tz);
            DateOnly       hoje   = DateOnly.FromDateTime(agora.DateTime);

            Console.WriteLine($"\n─── Compromissos de hoje ({hoje:dd/MM/yyyy}) ── {tz.DisplayName} ───");

            var filtrados = _compromissos
                .Where(c => DateOnly.FromDateTime(c.ConverterPara(tz).DateTime) == hoje)
                .OrderBy(c => c.DataHoraUtc)
                .ToList();

            ExibirLista(filtrados, tz);
        }

        // ── Exibir por data ────────────────────────────────────────
        public void ExibirCompromissosPorData()
        {
            Console.Write("\nData para consulta (dd/MM/yyyy): ");
            string? entradaData = Console.ReadLine()?.Trim();

            if (!DateOnly.TryParseExact(
                    entradaData,
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateOnly dataConsulta))
            {
                Console.WriteLine("[!] Formato de data inválido. Use dd/MM/yyyy");
                return;
            }

            TimeZoneInfo tz = SolicitarTimezone("Timezone para exibição (Enter = local do sistema): ");

            Console.WriteLine($"\n─── Compromissos em {dataConsulta:dd/MM/yyyy} ── {tz.DisplayName} ───");

            var filtrados = _compromissos
                .Where(c => DateOnly.FromDateTime(c.ConverterPara(tz).DateTime) == dataConsulta)
                .OrderBy(c => c.DataHoraUtc)
                .ToList();

            ExibirLista(filtrados, tz);
        }

        // ── Listar timezones ───────────────────────────────────────
        public void ListarTimezones()
        {
            Console.Write("\nFiltrar por nome (Enter para listar todos): ");
            string? filtro = Console.ReadLine()?.Trim().ToLower();

            var tzs = TimeZoneInfo.GetSystemTimeZones()
                .Where(t => string.IsNullOrEmpty(filtro) ||
                            t.Id.ToLower().Contains(filtro) ||
                            t.DisplayName.ToLower().Contains(filtro))
                .ToList();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n{"ID",-45} {"Display Name"}");
            Console.WriteLine(new string('─', 90));
            Console.ResetColor();

            foreach (var tz in tzs)
                Console.WriteLine($"{tz.Id,-45} {tz.DisplayName}");

            Console.WriteLine($"\nTotal: {tzs.Count} timezone(s) encontrado(s).");
        }

        // ── Helpers ────────────────────────────────────────────────
        private static void ExibirLista(List<Compromisso> lista, TimeZoneInfo tz)
        {
            if (lista.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("  Nenhum compromisso encontrado para esse dia.");
                Console.ResetColor();
                return;
            }

            for (int i = 0; i < lista.Count; i++)
            {
                var c      = lista[i];
                var local  = c.ConverterPara(tz);
                var utc    = c.DataHoraUtc;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"\n  [{i + 1}] ");
                Console.ResetColor();
                Console.WriteLine(c.Descricao);
                Console.WriteLine($"      Horário local : {local:dd/MM/yyyy HH:mm} ({tz.Id})");
                Console.WriteLine($"      UTC           : {utc:dd/MM/yyyy HH:mm} UTC");
                Console.WriteLine($"      Origem        : {c.TimezoneOrigemId}");

                // Aviso de DST caso ambíguo
                if (tz.IsAmbiguousTime(local.DateTime))
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("      ⚠ Horário ambíguo (mudança de horário de verão).");
                    Console.ResetColor();
                }
            }
        }

        private static TimeZoneInfo SolicitarTimezone(string prompt)
        {
            Console.Write(prompt);
            string? tzId = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(tzId))
                return TimeZoneInfo.Local;

            TimeZoneInfo? tz = BuscarTimezone(tzId);
            if (tz == null)
            {
                Console.WriteLine("[!] Timezone não encontrado — usando timezone local.");
                return TimeZoneInfo.Local;
            }

            return tz;
        }

        private static TimeZoneInfo? BuscarTimezone(string? id)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;

            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch
            {
                // Busca parcial (case-insensitive)
                return TimeZoneInfo.GetSystemTimeZones()
                    .FirstOrDefault(t =>
                        t.Id.Equals(id, StringComparison.OrdinalIgnoreCase) ||
                        t.DisplayName.Contains(id, StringComparison.OrdinalIgnoreCase));
            }
        }
    }
}
