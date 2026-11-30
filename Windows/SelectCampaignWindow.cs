using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Terminal.Gui.Views;

namespace LLMTextGame.Windows
{
    public class SelectCampaignWindow : Window
    {
        private readonly AppState state;

        public SelectCampaignWindow(AppState state)
        {
            this.state = state;
            Title = "Select campaign or start new";
            
        }
    }
}