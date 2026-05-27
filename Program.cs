using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.models
{
    public abstract class Transport
    {
        public string Id { get; set; }
        public string Model { get; set; }
        public decimal TarifZaMinutu { get; set; }
        public bool Arendovan { get; set; }
        public Transport(string id, string model, decimal tarifZaMinutu)
        {
            Id = id;
            Model = model;
            TarifZaMinutu = tarifZaMinutu;
            Arendovan = false;
        }
        public class Avtomodil : Transport
        {
            public double UrovenTopliva { get; set; }
            public string NomerPrav { get; set; }
            public Avtomodil(string id, string model, decimal tarifZaMinutu, double urovenTopliva, string nomerPrav)
                : base(id, model, tarifZaMinutu)
            {
                UrovenTopliva = urovenTopliva;
                NomerPrav = nomerPrav;
            }
            public bool MoznoArendovat() { return !Arendovan && UrovenTopliva > 0; }
            public string GetInfo()
            {
                string status = Arendovan ? "Занят" : "Свободен";
                return $"[{Id}] {Model} - {TarifZaMinutu} rub/min - {status} - Toplivo: {UrovenTopliva}%";
            }

        }
        public class Electrosamokat : Transport
        {
            public double UrovenZaryada { get; set; }
            public string NomerPrav { get; set; }
            public Electrosamokat(string id, string model, decimal tarifZaMinutu, double urovenZaryada)
                : base(id, model, tarifZaMinutu)
            {
                UrovenZaryada = urovenZaryada;

            }
            public bool MoznoArendovat() { return !Arendovan && UrovenZaryada > 10; }
            public string GetInfo()
            {
                string status = Arendovan ? "Занят" : "Свободен";
                string warning = UrovenZaryada < 10 ? "нельзя арендовать!" : "";
                return $"[{Id}] {Model} - {TarifZaMinutu} rub/min - {status} - Заряд: {UrovenZaryada}%{warning}";
            }

        }
        public class Velosiped : Transport
        {
            public Velosiped(string id, string model, decimal tarifZaMinutu)
                : base(id, model, tarifZaMinutu)
            {
            }
            public bool MoznoArendovat() { return !Arendovan; }
            public string GetInfo()
            {
                string status = Arendovan ? "Занят" : "Свободен";

                return $"[{Id}] {Model} - {TarifZaMinutu} rub/min - {status} ";
            }

        }
        public class Pogoda
        {
            public bool IdetDojd { get; set; } = false;
        }
        public class KalkulyatorPrice
        {
            public Pogoda Pogoda { get; set; }
            public KalkulyatorPrice(Pogoda pogoda)
            {
                Pogoda = pogoda;
            }
            public decimal SchitatPrice(object transport, decimal tarif, int minut)
            {
                decimal basePrice = tarif * minut;
                decimal skidka = 0;
                if (transport is Velosiped && Pogoda.IdetDojd)
                {
                    skidka = basePrice * 0.1m;
                }
                decimal serviceSbor = 0;
                if (transport is Avtomodil) { serviceSbor = minut > 60 ? 0 : 150; }
                else if (transport is Electrosamokat) { serviceSbor = 50; }
                return basePrice - skidka + serviceSbor;

            }
        }
        public class RentalService
        {
            private Dictionary<string, Avtomodil> avtomobili = new Dictionary<string, Avtomodil>();
            private Dictionary<string, Electrosamokat> samokaty = new Dictionary<string, Electrosamokat>();
            private Dictionary<string, Velosiped> velosipedi = new Dictionary<string, Velosiped>();
            private Dictionary<string, DateTime> aktivArenda = new Dictionary<string, DateTime>();
            private KalkulyatorPrice kalkulyator;
            private Pogoda pogoda;
            public RentalService()
            {
                pogoda = new Pogoda();
                kalkulyator = new KalkulyatorPrice(pogoda);
            }

            public void DobavitAvtomobil(Avtomodil avto)
            {
                avtomobili[avto.Id] = avto;
            }
            public void DobavitSamokat(Electrosamokat samokat)
            {
                samokaty[samokat.Id] = samokat;
            }
            public void DobavitVelosiped(Velosiped velik)
            {
                velosipedi[velik.Id] = velik;
            }
            public void PokazatAllTransport()
            {
                Console.WriteLine("\n==Весь транспорт ");
                foreach (var avto in avtomobili.Values)
                {
                    Console.WriteLine(avto.GetInfo());
                }

                foreach (var samokat in samokaty.Values)
                {
                    Console.WriteLine(samokat.GetInfo());
                }

                foreach (var velik in velosipedi.Values)
                {
                    Console.WriteLine(velik.GetInfo());
                }
            }
            public void PostavitDojd(bool idet)
            {
                pogoda.IdetDojd = idet;
                Console.WriteLine(idet ? "Дождь включен" : "Дождь выключен");
            }
            public void start_rental(string id)
            {
                if (avtomobili.ContainsKey(id))
                {
                    Avtomodil avto = avtomobili[id];
                    if (!avto.MoznoArendovat())
                    {
                        if (avto.Arendovan)
                        {
                            throw new Exception($"{avto.Model} уже арендован");
                        }
                        else
                        {
                            throw new Exception($" {avto.Model} нельзя орендовать(нет топлива)");
                        }
                    }
                    avto.Arendovan = true;
                    aktivArenda[id] = DateTime.Now;
                    Console.WriteLine($"Аренда начата:{avto.Model}");
                    return;
                }

                if (samokaty.ContainsKey(id))
                {
                    Electrosamokat samokat = samokaty[id];
                    if (!samokat.MoznoArendovat())
                    {
                        if (samokat.Arendovan)
                        {
                            throw new Exception($"{samokat.Model} уже арендован");
                        }
                        else if (samokat.UrovenZaryada < 10)
                        {
                            throw new Exception($" {samokat.Model} разряжен! Заряд: {samokat.UrovenZaryada}%(нужно >= 10%)");
                        }
                        else
                        {
                            throw new Exception($" {samokat.Model} нельзя арендовать");
                        }
                    }
                    samokat.Arendovan = true;
                    aktivArenda[id] = DateTime.Now;
                    Console.WriteLine($"Аренда начата:{samokat.Model}");
                    return;
                }
                if (velosipedi.ContainsKey(id))
                {
                    Velosiped velik = velosipedi[id];
                    if (!velik.MoznoArendovat())
                    {
                        throw new Exception($"{velik.Model} уже арендован");
                    }
                    velik.Arendovan = true;
                    aktivArenda[id] = DateTime.Now;
                    Console.WriteLine($"Аренда начата:{velik.Model}");
                    return;
                }
                throw new Exception($"Транспорт с ID '{id}' не найден");
            }
            public decimal end_rental(string id)
            {
                if (!aktivArenda.ContainsKey(id))
                    throw new Exception($"Нет активной аренды для ID '{id}'");

                DateTime startVremya = aktivArenda[id];
                DateTime konecVremya = DateTime.Now;
                int minute = (int)Math.Ceiling((konecVremya - startVremya).TotalMinutes);
                if (minute == 0) minute = 1;
                decimal itogovayaCena = 0;
                if (avtomobili.ContainsKey(id))
                {
                    Avtomodil avto = avtomobili[id];
                    itogovayaCena = kalkulyator.SchitatPrice(avto, avto.TarifZaMinutu, minute);
                    avto.Arendovan = false;

                    Console.WriteLine($"\n Аренда завершена: {avto.Model}");
                    Console.WriteLine($"\n Длительность: {minute} мин");
                    Console.WriteLine($"\n Базовая цена: {avto.TarifZaMinutu * minute:F2} rub");
                    if (minute > 60)
                    {
                        Console.WriteLine($"Сервисный сбор : 0 руб(отменен , аренда > 60 мин)");
                    }
                    else
                    {
                        Console.WriteLine($" Сервисный сбор : 150 руб");
                    }
                    
                }
                else if (samokaty.ContainsKey(id))
                {
                    Electrosamokat samokat = samokaty[id];
                    itogovayaCena = kalkulyator.SchitatPrice(samokat, samokat.TarifZaMinutu, minute);
                    samokat.Arendovan = false;
                    Console.WriteLine($"\n Аренда завершена: {samokat.Model}");
                    Console.WriteLine($"\n Длительность: {minute} мин");
                    Console.WriteLine($"\n Базовая цена: {samokat.TarifZaMinutu * minute:F2} rub");
                    Console.WriteLine($" Сервисный сбор : 50 руб");
                }
                else if (velosipedi.ContainsKey(id))
                {
                    Velosiped velik = velosipedi[id];
                    itogovayaCena = kalkulyator.SchitatPrice(velik, velik.TarifZaMinutu, minute);
                    velik.Arendovan = false;
                    Console.WriteLine($"\n Аренда завершена: {velik.Model}");
                    Console.WriteLine($"\n Длительность: {minute} мин");
                    Console.WriteLine($"\n Базовая цена: {velik.TarifZaMinutu * minute:F2} rub");
                    if (pogoda.IdetDojd)
                    {
                        decimal skidka = velik.TarifZaMinutu * minute * 0.1m;
                        Console.WriteLine($"Скидка за долг (10%): - {skidka:F2} rub");
                    }
                    Console.WriteLine($" Сервисный сбор : 0 руб");
                }
                aktivArenda.Remove(id);
                Console.WriteLine($"Итоговая стоимость : {itogovayaCena:F2} руб");
                return itogovayaCena;
            }
        }
        class Program
        {
            static void Main(string[] args)
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.WriteLine("=== СИСТЕМА АРЕНДЫ ТРАНСПОРТА ===\n");

                RentalService rental = new RentalService();

                Avtomodil tesla = new Avtomodil("C001", "Tesla Model 3", 10m, 75, "AB12345");
                Electrosamokat plohoy = new Electrosamokat("S001", "SmartSamokat Pro 2", 5m, 5);
                Electrosamokat horoshiy = new Electrosamokat("S002", "Ninebot Max", 6m, 85);
                Velosiped trek = new Velosiped("B001", "Trek FX 3", 3m);

                rental.DobavitAvtomobil(tesla);
                rental.DobavitSamokat(plohoy);
                rental.DobavitSamokat(horoshiy);
                rental.DobavitVelosiped(trek);

                
                while (true)
                {
                    Console.Clear();
                    rental.PokazatAllTransport();

                    Console.WriteLine("\n=== МЕНЮ ===");
                    Console.WriteLine("1. Арендовать транспорт");
           
                    Console.WriteLine("2. Включить/выключить дождь");
                    Console.WriteLine("3. Выйти");
                    Console.Write("\nВыберите действие: ");

                    string choice = Console.ReadLine();

                    if (choice == "1")
                    {
                        Console.Write("\nВведите ID транспорта: ");
                        string id = Console.ReadLine();

                        Console.Write("Введите количество минут аренды: ");
                        if (int.TryParse(Console.ReadLine(), out int minuty))
                        {
                            try
                            {
                                rental.start_rental(id);

                         
                                var pole = typeof(RentalService).GetField("aktivArenda",
                                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                                var slovar = (Dictionary<string, DateTime>)pole.GetValue(rental);

                                
                                slovar[id] = DateTime.Now.AddMinutes(-minuty);

                   
                                rental.end_rental(id);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Ошибка: {ex.Message}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Некорректное время!");
                        }

                        Console.WriteLine("\nНажмите любую клавишу...");
                        Console.ReadKey();
                    }
               
                    else if (choice == "2")
                    {
                  
                        Console.Write("\nВключить дождь? (да/нет): ");
                        string answer = Console.ReadLine();
                        rental.PostavitDojd(answer.ToLower() == "да");

                        Console.WriteLine("\nНажмите любую клавишу...");
                        Console.ReadKey();
                    }
                    else if (choice == "3")
                    {
                    
                        Console.WriteLine("До свидания!");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Неверный выбор!");
                        Console.WriteLine("\nНажмите любую клавишу...");
                        Console.ReadKey();
                    }
                }
            }
        }
    }
}