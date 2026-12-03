using Gymcim.Business.Concrete;
using Gymcim.Entities.Concrete;
using Gymcim.FormUI.Utilities;
using Pendo.Desktop;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Gymcim.FormUI.Views.Logs
{
    public partial class frmLogs : MetroFramework.Forms.MetroForm
    {
        List<Log> logs;
        // Waits for typing to pause so the text search tracks event_log_filtered once per search.
        private readonly Timer searchTrackTimer = new Timer { Interval = 1000 };
        private int pendingSearchQueryLength;
        private int pendingSearchResultsCount;

        public frmLogs()
        {
            InitializeComponent();
            searchTrackTimer.Tick += searchTrackTimer_Tick;
            FormClosed += (s, e) => searchTrackTimer.Dispose();
        }
        private void LoadLogEvents()
        {
            cbxEvents.Items.Clear();
            cbxEvents.Items.Add("Tümü");
            LogManager.GetEvents().ForEach(e => cbxEvents.Items.Add(e));
        }

        private void LoadLogs(List<Log> newLogs)
        {
            logs = newLogs;
            tbxCounter.Text = "Satır: " + logs.Count;
            lvLogs.Items.Clear();

            foreach (Log log in logs) {

                ListViewItem item = new ListViewItem(Convert.ToString(log.LogID));
                item.SubItems.Add(log.LogMessage);
                item.SubItems.Add(log.LogDate.ToString());
                item.SubItems.Add(log.LogEvent);
                lvLogs.Items.Add(item);
            }
            lvLogs.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            
        }

        private void frmLogs_Load(object sender, EventArgs e)
        {
            LoadLogs(LogManager.GetAll(Session.currentUser));
            LoadLogEvents();
        }

        private void tbxSearch_TextChanged(object sender, EventArgs e)
        {
            string query = tbxSearch.Text.Trim();
            LoadLogs(LogManager.SearchByMessage(query, Session.currentUser));

            searchTrackTimer.Stop();
            if (query != "")
            {
                pendingSearchQueryLength = query.Length;
                pendingSearchResultsCount = logs.Count;
                searchTrackTimer.Start();
            }
        }

        private void searchTrackTimer_Tick(object sender, EventArgs e)
        {
            searchTrackTimer.Stop();

            // Track an event log text search once typing pauses.
            PendoSdk.Track("event_log_filtered", new Dictionary<string, object>
            {
                { "filter_type", "search" },
                { "query_length", pendingSearchQueryLength },
                { "results_count", pendingSearchResultsCount }
            });
        }

        private void tbxHome_Click(object sender, EventArgs e)
        {
            NavigationTool.Open(this, new frmHome());
        }

        private void cbxEvents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbxEvents.Text != "Tümü")
            {
                LoadLogs(LogManager.GetByEvent(cbxEvents.Text, Session.currentUser));

                // Track the event log filtered by event type.
                PendoSdk.Track("event_log_filtered", new Dictionary<string, object>
                {
                    { "filter_type", "event" },
                    { "log_event", cbxEvents.Text },
                    { "results_count", logs.Count }
                });
            }
            else
            {
                LoadLogs(LogManager.GetAll(Session.currentUser));
            }

        }
    }
}
