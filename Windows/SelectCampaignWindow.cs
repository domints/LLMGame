using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using LLMTextGame;
using LLMTextGame.Models;
using LLMTextGame.Models.CampaignDatabase;
using LLMTextGame.Services;
using Microsoft.Data.Sqlite;
using Terminal.Gui.App;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace LLMTextGame.Windows
{
    public class SelectCampaignWindow : Window
    {
        private readonly AppState state;
        private readonly ListView<CampaignPickerListItem> _campaignList = new ListView<CampaignPickerListItem>();

        public SelectCampaignWindow(AppState state)
        {
            this.state = state;
            Title = "Select campaign";
            InitializeComponents();
            
        }

        private void InitializeComponents()
        {
            var chooseFrame = new FrameView
            {
                Title = "Choose existing campaign",
                Width = Dim.Percent(50),
                Height = Dim.Fill(),
                X = 0,
                Y = 0
            };
            Add(chooseFrame);
            var loadStatusLabel = new Label { Text = "", X = 0, Y = Pos.AnchorEnd() };
            chooseFrame.Add(_campaignList, loadStatusLabel);
            _campaignList.Width = Dim.Fill();
            _campaignList.Height = Dim.Fill(1);
            _campaignList.CanFocus = true;
            _campaignList.TabStop = TabBehavior.TabStop;
            var createFrame = new FrameView
            {
                Title = "Create new campaign",
                X = Pos.Right(chooseFrame),
                Width = Dim.Fill(),
                Height = Dim.Fill()
            };
            Add(createFrame);
            CreateCampaignForm(createFrame);
            FindCampaigns(loadStatusLabel);
        }

        private void CreateCampaignForm(FrameView frame)
        {
            var nameLabel = new Label { Text = "Campaign name", X = 0, Y = 0 };
            var nameInput = new TextField { Width = Dim.Fill(), Y = Pos.Bottom(nameLabel) };
            var playerNameLabel = new Label { Text = "Player name", Y = Pos.Bottom(nameInput) + 1 };
            var playerNameInput = new TextField { Width = Dim.Fill(), Y = Pos.Bottom(playerNameLabel), CanFocus = true, TabStop = TabBehavior.TabStop};
            var saveBtn = new Button
            {
                Text = "Start",
                Y = Pos.AnchorEnd(),
                CanFocus = true,
                TabStop = TabBehavior.TabStop
            };
            frame.Add(nameLabel, nameInput, playerNameLabel, playerNameInput, saveBtn);

            saveBtn.Accepted += (_, args) =>
            {
                if (string.IsNullOrWhiteSpace(nameInput.Value) || string.IsNullOrWhiteSpace(playerNameInput.Value))
                {
                    args.Handled = true;
                    return;
                }

                CampaignWorker.NewCampaign(nameInput.Value, playerNameInput.Value);
            };
        }

        private void FindCampaigns(Label statusLabel)
        {
            if (!Directory.Exists(Consts.SaveDir))
                Directory.CreateDirectory(Consts.SaveDir);

            var savesList = Directory.GetFiles(Consts.SaveDir, "*.db");

            var result = new ObservableCollection<CampaignPickerListItem>();
            int skipped = 0;

            foreach (var save in savesList)
            {
                try
                {
                    using var conn = new SqliteConnection($"Data Source={save}");
                    conn.Open();
                    var campaignMeta = conn.QueryFirstOrDefault<Campaign>("SELECT * FROM Campaign;");
                    if (campaignMeta == null)
                    {
                        skipped++;
                        continue;
                    }

                    result.Add(new CampaignPickerListItem(campaignMeta.Name, campaignMeta.StartDate, campaignMeta.MinutesPlayed, save));
                }
                catch (SqliteException)
                {
                    skipped++;
                }
            }

            _campaignList.SetSource(result);
            statusLabel.Text = skipped > 0 ? $"{skipped} unreadable saves skipped" : "";
        }
    }
}