using System;
using System.Threading;

namespace SafeBankAccount
{
    class Program
    {
        private static Account _account;
        private static bool _isRunning = true;

        static void Main(string[] args)
        {
           
            Console.WriteLine("   Интерактивный банковский счет");
            

            // Создаем счет с начальным балансом
            Console.Write("Введите начальный баланс счета: ");
            decimal initialBalance;
            while (!decimal.TryParse(Console.ReadLine(), out initialBalance) || initialBalance < 0)
            {
                Console.Write("введите положительное число: ");
            }

            _account = new Account(initialBalance);

            Console.WriteLine($"\nСчет создан! Текущий баланс: {_account.Balance:C}");
            Console.WriteLine("\nДоступные команды:");
            Console.WriteLine("  credit <сумма>  - пополнить счет");
            Console.WriteLine("  debit <сумма>   - снять деньги");
            Console.WriteLine("  balance          - показать баланс");
            Console.WriteLine("  history          - показать историю операций");
            Console.WriteLine("  thread <on/off>  - включить/выключить фоновые потоки");
            Console.WriteLine("  exit             - выход");
            Console.WriteLine("=========================================\n");

            
            bool useBackgroundThreads = false;
            Thread backgroundThread1 = null;
            Thread backgroundThread2 = null;

            while (_isRunning)
            {
                Console.Write("> ");
                string input = Console.ReadLine()?.Trim().ToLower();

                if (string.IsNullOrEmpty(input))
                    continue;

                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string command = parts[0];

                switch (command)
                {
                    case "credit":
                    case "+":
                        HandleCredit(parts);
                        break;

                    case "debit":
                    case "-":
                        HandleDebit(parts);
                        break;

                    case "balance":
                    case "b":
                        Console.WriteLine($"Текущий баланс: {_account.Balance:C}");
                        break;

                    case "history":
                    case "h":
                        _account.PrintHistory();
                        break;

                    case "thread":
                        if (parts.Length > 1)
                        {
                            if (parts[1] == "on")
                            {
                                if (!useBackgroundThreads)
                                {
                                    useBackgroundThreads = true;
                                    backgroundThread1 = StartBackgroundThread("Фон 1");
                                    backgroundThread2 = StartBackgroundThread("Фон 2");
                                    Console.WriteLine("Фоновые потоки запущены");
                                }
                                else
                                {
                                    Console.WriteLine("Фоновые потоки уже запущены");
                                }
                            }
                            else if (parts[1] == "off")
                            {
                                if (useBackgroundThreads)
                                {
                                    useBackgroundThreads = false;
                                    backgroundThread1?.Join(1000);
                                    backgroundThread2?.Join(1000);
                                    Console.WriteLine("Фоновые потоки остановлены");
                                }
                                else
                                {
                                    Console.WriteLine("Фоновые потоки не запущены");
                                }
                            }
                        }
                        break;

                    case "exit":
                    case "quit":
                    case "q":
                        _isRunning = false;
                        useBackgroundThreads = false;
                        Console.WriteLine("До свидания!");
                        break;

                    case "help":
                  
                        ShowHelp();
                        break;

                    default:
                        Console.WriteLine("Неизвестная команда. Введите 'help' для списка команд.");
                        break;
                }
            }
        }

        static void HandleCredit(string[] parts)
        {
            if (parts.Length < 2)
            {
                Console.WriteLine("Использование: credit <сумма>");
                return;
            }

            if (decimal.TryParse(parts[1], out decimal amount))
            {
                try
                {
                    _account.Credit(amount);
                    Console.WriteLine($" Счет пополнен на {amount:C}. Новый баланс: {_account.Balance:C}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Пожалуйста, введите корректную сумму.");
            }
        }

        static void HandleDebit(string[] parts)
        {
            if (parts.Length < 2)
            {
                Console.WriteLine("Использование: debit <сумма>");
                return;
            }

            if (decimal.TryParse(parts[1], out decimal amount))
            {
                try
                {
                    bool success = _account.Debit(amount);
                    if (success)
                    {
                        Console.WriteLine($" Списание {amount:C} выполнено. Новый баланс: {_account.Balance:C}");
                    }
                    else
                    {
                        Console.WriteLine($" Недостаточно средств. Текущий баланс: {_account.Balance:C}");
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Пожалуйста, введите корректную сумму.");
            }
        }

        static Thread StartBackgroundThread(string name)
        {
            var thread = new Thread(() =>
            {
                Random random = new Random();
                while (_isRunning)
                {
                    Thread.Sleep(3000); 

                    if (!_isRunning) break;

                    
                    if (random.Next(2) == 0)
                    {
                        
                        decimal amount = random.Next(10, 100);
                        _account.Credit(amount);
                        Console.WriteLine($"[{name}] пополнение: +{amount:C}");
                    }
                    else
                    {
                      
                        decimal amount = random.Next(20, 150);
                        bool success = _account.Debit(amount);
                        if (success)
                        {
                            Console.WriteLine($"[{name}]  списание: -{amount:C}");
                        }
                    }
                }
            })
            {
                IsBackground = true,
                Name = name
            };

            thread.Start();
            return thread;
        }

        static void ShowHelp()
        {
            Console.WriteLine("\nДоступные команды:");
            Console.WriteLine("  credit <сумма>  или + <сумма>  - пополнить счет");
            Console.WriteLine("  debit <сумма>   или - <сумма>  - снять деньги");
            Console.WriteLine("  balance          или b         - показать баланс");
            Console.WriteLine("  history          или h         - показать историю операций");
            Console.WriteLine("  thread on                      - включить фоновые операции");
            Console.WriteLine("  thread off                     - выключить фоновые операции");
            Console.WriteLine("  exit             или q         - выход");
            Console.WriteLine();
        }
    }

    
    public class Account
    {
        private decimal _balance;
        private readonly object _lockObject = new object();
        private readonly System.Collections.Generic.List<string> _history =
            new System.Collections.Generic.List<string>();

        public Account(decimal initialBalance)
        {
            if (initialBalance < 0)
                throw new ArgumentException("Начальный баланс не может быть отрицательным");

            _balance = initialBalance;
            AddToHistory($"Счет создан с балансом {initialBalance:C}");
        }

        public decimal Balance
        {
            get
            {
                lock (_lockObject)
                {
                    return _balance;
                }
            }
        }

        public void Credit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма пополнения должна быть положительной");

            lock (_lockObject)
            {
                _balance += amount;
                AddToHistory($"[{DateTime.Now:HH:mm:ss}] Пополнение: +{amount:C} -> {_balance:C}");
            }
        }

        public bool Debit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма списания должна быть положительной");

            lock (_lockObject)
            {
                if (_balance >= amount)
                {
                    _balance -= amount;
                    AddToHistory($"[{DateTime.Now:HH:mm:ss}] Списание: -{amount:C} -> {_balance:C}");
                    return true;
                }

                AddToHistory($"[{DateTime.Now:HH:mm:ss}] Ошибка списания {amount:C} (баланс: {_balance:C})");
                return false;
            }
        }

        public void PrintHistory()
        {
            Console.WriteLine("\n=== ИСТОРИЯ ОПЕРАЦИЙ ===");
            lock (_lockObject)
            {
                if (_history.Count == 0)
                {
                    Console.WriteLine("История пуста");
                }
                else
                {
                    foreach (var record in _history)
                    {
                        Console.WriteLine(record);
                    }
                }
            }
            Console.WriteLine("=========================\n");
        }

        private void AddToHistory(string record)
        {
            _history.Add(record);
            
            if (_history.Count > 50)
            {
                _history.RemoveAt(0);
            }
        }
    }
}