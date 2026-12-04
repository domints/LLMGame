using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Terminal.Gui.Views;

namespace LLMTextGame.Windows
{
    public static class WindowsHelpers
    {
        public static void RegisterWindows(this ServiceCollection services)
        {
            var type = typeof(Window);
            var windowTypes = typeof(WindowsHelpers).Assembly.GetTypes().Where(p => type.IsAssignableFrom(p));
            foreach(var t in windowTypes)
            {
                services.AddTransient(t);
            }
        }
    }
}