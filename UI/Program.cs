using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;
using UI.Views;
using Utilities;
using Utilities.HelperFunctions;

namespace UI
{
    public class Program
    {
        public static async Task Main()
        {
            AuthView authView = new AuthView();
            UserView userView = new UserView();
            AdminView adminView = new AdminView();
            while (true)
            {
                if (!SessionManager.IsLoggedIn())
                {
                    var options = new List<string> {"Login" , "Register", "Quit" };
                    var choise = AnsiConsole.Prompt(new SelectionPrompt<string>().Title("Choose Options").AddChoices(options));
                    switch(choise)
                    {
                        case "Login":
                            Console.Clear();
                            await authView.Login();
                            ConsoleCleared.ConsoleCleaner();
                            break;
                        case "Register":
                            Console.Clear();
                            await authView.Register();
                            ConsoleCleared.ConsoleCleaner();
                            break;
                        case "Quit":
                            return;
                    }
                }
                else
                {
                    if (!SessionManager.isAdmin())
                    {
                        var userOptions = new List<string> { "View Products", "Place Order", "View My Orders", "Cancel Order", "Logout" };
                        var userChoise = AnsiConsole.Prompt(new SelectionPrompt<string>().Title("Choose: ").AddChoices(userOptions));
                        switch (userChoise)
                        {
                            case "View Products":
                                Console.Clear();
                                await userView.ShowProducts();
                                ConsoleCleared.ConsoleCleaner();
                                break;
                            case "Place Order":
                                Console.Clear();
                                await userView.PlaceOrder();
                                ConsoleCleared.ConsoleCleaner();
                                break;
                            case "View My Orders":
                                Console.Clear();
                                await userView.ViewMyOrdersAsync();
                                ConsoleCleared.ConsoleCleaner();
                                break;
                            case "Cancel Order":
                                Console.Clear();
                                await userView.CancleOrder();
                                ConsoleCleared.ConsoleCleaner();
                                break;
                            case "Logout":
                                Console.Clear();
                                SessionManager.Logout();
                                break;
                        }
                    }
                    else
                    {
                        var adminOptions = new List<string> {"Add Products" , "Update Stocks", "View all orders", "Logout" };
                        var adminChoise = AnsiConsole.Prompt(new SelectionPrompt<string>().Title("Choose: ").AddChoices(adminOptions));
                        switch (adminChoise)
                        {
                            case "Add Products":
                                Console.Clear();
                                await adminView.AddProductAsync();
                                ConsoleCleared.ConsoleCleaner();
                                break;
                            case "Update Stocks":
                                Console.Clear();
                                await adminView.UpdateStocksAsync();
                                ConsoleCleared.ConsoleCleaner();
                                break;
                            case "View all orders":
                                Console.Clear();
                                await adminView.ShowAllOrdersAsync();
                                ConsoleCleared.ConsoleCleaner();
                                break;
                            case "Logout":
                                Console.Clear();
                                SessionManager.Logout();
                                break;
                        }

                    }
                }
            }
        }
    }
}
