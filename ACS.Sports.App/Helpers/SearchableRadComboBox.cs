using Microsoft.UI.Xaml.Controls.Primitives;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Maui.Controls;

namespace ACS.Sports.App.Helpers
{
    public class SearchableRadComboBox : RadComboBox
    {
        public SearchableRadComboBox()
        {
            this.IsEditable = true;

            // watch when Text changes
            this.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(Text))
                    ApplySearch();
            };

            this.Completed += OnCompleted; // Enter key
        }

        private void ApplySearch()
        {
            if (ItemsSource == null || string.IsNullOrWhiteSpace(Text))
                return;

            var search = Text.ToLower();
            var items = (ItemsSource as IEnumerable)?.Cast<object>().ToList();
            if (items == null) return;

            // reorder: matches first
            var reordered = items
                .OrderByDescending(x =>
                {
                    var prop = x.GetType().GetProperty(DisplayMemberPath ?? "ToString");
                    var val = prop?.GetValue(x)?.ToString() ?? x.ToString();
                    return val.StartsWith(search, StringComparison.OrdinalIgnoreCase);
                })
                .ThenBy(x =>
                {
                    var prop = x.GetType().GetProperty(DisplayMemberPath ?? "ToString");
                    return prop?.GetValue(x)?.ToString() ?? x.ToString();
                })
                .ToList();

            // reset ItemsSource
            ItemsSource = reordered;

            // auto-select first match
            SelectedItem = reordered.FirstOrDefault(x =>
            {
                var prop = x.GetType().GetProperty(DisplayMemberPath ?? "ToString");
                var val = prop?.GetValue(x)?.ToString() ?? x.ToString();
                return val.StartsWith(search, StringComparison.OrdinalIgnoreCase);
            });
        }

        private void OnCompleted(object sender, EventArgs e)
        {
            if (SelectedItem == null && !string.IsNullOrWhiteSpace(Text))
            {
                var search = Text.ToLower();
                var items = (ItemsSource as IEnumerable)?.Cast<object>().ToList();
                SelectedItem = items?.FirstOrDefault(x =>
                {
                    var prop = x.GetType().GetProperty(DisplayMemberPath ?? "ToString");
                    var val = prop?.GetValue(x)?.ToString() ?? x.ToString();
                    return val.StartsWith(search, StringComparison.OrdinalIgnoreCase);
                });
            }
        }
    }
}