using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    internal class BankSystem
    {
        private List<Citizen> citizens = new List<Citizen>();
        private List<BankCard> bankCards = new List<BankCard>();

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n=== MAIN MENU ===");
                Console.WriteLine("1. Bank");
                Console.WriteLine("2. Dövlet");
                Console.WriteLine("0. Exit");
                Console.Write("Seçim: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        BankMenu();
                        break;
                    case "2":
                        StateMenu();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Yanlış seçim!");
                        break;
                }
            }
        }

        private void BankMenu()
        {
            while (true)
            {
                Console.WriteLine("\n=== BANK MENU ===");
                Console.WriteLine("1. FinKod ile Bank karti elave et");
                Console.WriteLine("2. Bank kartinda düzeliş et");
                Console.WriteLine("3. Bütün vetendaşlarin Bank kartlarini göster");
                Console.WriteLine("4. Vetendaş FinKoduna esasen kartlari göster");
                Console.WriteLine("0. Geri");
                Console.Write("Seçim: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddBankCard();
                        break;
                    case "2":
                        EditBankCard();
                        break;
                    case "3":
                        ShowAllBankCards();
                        break;
                    case "4":
                        ShowCardsByFinKod();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Yanliş seçim!");
                        break;
                }
            }
        }

        private void StateMenu()
        {
            while (true)
            {
                Console.WriteLine("\n=== DÖVLƏT MENU ===");
                Console.WriteLine("1. Vetendaş elave et");
                Console.WriteLine("2. Vetendaşa düzeliş et");
                Console.WriteLine("3. Vetendaşlari göster");
                Console.WriteLine("4. FinKoduna göre vetendaşi göster");
                Console.WriteLine("5. Vetendaşi sil");
                Console.WriteLine("0. Geri");
                Console.Write("Seçim: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddCitizen();
                        break;
                    case "2":
                        EditCitizen();
                        break;
                    case "3":
                        ShowAllCitizens();
                        break;
                    case "4":
                        ShowCitizenByFinKod();
                        break;
                    case "5":
                        DeleteCitizen();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Yanliş seçim!");
                        break;
                }
            }
        }

        private void AddBankCard()
        {
            Console.Write("FinKod: ");
            string finKod = Console.ReadLine().ToUpper();

            if (!citizens.Any(c => c.FinKod == finKod))
            {
                Console.WriteLine("Bele bir vetendaş mövcud deyil!");
                return;
            }

            BankCard card = new BankCard();
            card.UserFinKod = finKod;

            Console.Write("Card Number (16 reqem): ");
            card.CardNumber = Console.ReadLine();

            Console.Write("Expiration Date (yyyy-MM-dd): ");
            DateTime expDate;
            if (DateTime.TryParse(Console.ReadLine(), out expDate))
                card.ExpirationDate = expDate;

            Console.Write("CVV (3 rəqəm): ");
            card.CVV = Console.ReadLine();

            bankCards.Add(card);
            Console.WriteLine("Kart uğurla elave edildi!");
        }

        private void EditBankCard()
        {
            Console.Write("Card Number: ");
            string cardNumber = Console.ReadLine();

            BankCard card = bankCards.FirstOrDefault(c => c.CardNumber == cardNumber);
            if (card == null)
            {
                Console.WriteLine("Kart tapilmadi!");
                return;
            }

            Console.Write("Yeni Expiration Date (yyyy-MM-dd): ");
            DateTime expDate;
            if (DateTime.TryParse(Console.ReadLine(), out expDate))
                card.ExpirationDate = expDate;

            Console.Write("Yeni CVV (3 reqem): ");
            card.CVV = Console.ReadLine();

            Console.WriteLine("Kart yenilendi!");
        }

        private void ShowAllBankCards()
        {
            if (bankCards.Count == 0)
            {
                Console.WriteLine("Heç bir kart yoxdur!");
                return;
            }

            foreach (var card in bankCards)
            {
                card.PrintCardInfo();
            }
        }

        private void ShowCardsByFinKod()
        {
            Console.Write("FinKod: ");
            string finKod = Console.ReadLine().ToUpper();

            var cards = bankCards.Where(c => c.UserFinKod == finKod).ToList();

            if (cards.Count == 0)
            {
                Console.WriteLine("Bu vetendaşin karti yoxdur!");
                return;
            }

            foreach (var card in cards)
            {
                card.PrintCardInfo();
            }
        }

        private void AddCitizen()
        {
            Citizen citizen = new Citizen();

            Console.Write("FinKod (8 simvol): ");
            citizen.FinKod = Console.ReadLine();

            Console.Write("Ad: ");
            citizen.Name = Console.ReadLine();

            Console.Write("Soyad: ");
            citizen.Surname = Console.ReadLine();

            Console.Write("Doğum tarixi (yyyy-MM-dd): ");
            DateTime birthDate;
            if (DateTime.TryParse(Console.ReadLine(), out birthDate))
                citizen.BirthDate = birthDate;

            citizens.Add(citizen);
            Console.WriteLine("Vetendaş elave edildi!");
        }

        private void EditCitizen()
        {
            Console.Write("FinKod: ");
            string finKod = Console.ReadLine().ToUpper();

            Citizen citizen = citizens.FirstOrDefault(c => c.FinKod == finKod);
            if (citizen == null)
            {
                Console.WriteLine("Vetendaş tapilmadi!");
                return;
            }

            Console.Write("Yeni Ad: ");
            citizen.Name = Console.ReadLine();

            Console.Write("Yeni Soyad: ");
            citizen.Surname = Console.ReadLine();

            Console.WriteLine("Vetendaş yenilendi!");
        }

        private void ShowAllCitizens()
        {
            if (citizens.Count == 0)
            {
                Console.WriteLine("Heç bir vetendaş yoxdur!");
                return;
            }

            foreach (var citizen in citizens)
            {
                citizen.PrintCitizenInfo();
            }
        }

        private void ShowCitizenByFinKod()
        {
            Console.Write("FinKod: ");
            string finKod = Console.ReadLine().ToUpper();

            Citizen citizen = citizens.FirstOrDefault(c => c.FinKod == finKod);
            if (citizen == null)
            {
                Console.WriteLine("Vetendaş tapilmadi!");
                return;
            }

            citizen.PrintCitizenInfo();
        }

        private void DeleteCitizen()
        {
            Console.Write("FinKod: ");
            string finKod = Console.ReadLine().ToUpper();

            Citizen citizen = citizens.FirstOrDefault(c => c.FinKod == finKod);
            if (citizen == null)
            {
                Console.WriteLine("Vetendaş tapilmadi!");
                return;
            }

            citizens.Remove(citizen);
            Console.WriteLine("Vetendaş silindi!");
        }
    }
}
