//using ACS.Sports.App.Models;
using ACS.Sports.App.Models;
using ACS.Sports.App.Models.Mobile;
using Microsoft.Maui.Graphics.Text;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Telerik.Maui.Controls;
using Telerik.Maui.Controls.DataGrid;
//using Telerik.Maui.Controls.Compatibility.DataGrid;

namespace ACS.Sports.App.Helpers;

    public static class ControlHelper
    {
        public async static Task<bool> ValidateControlValueType(Entry textBox, string label, Type dataType)
        {
            string txt = textBox.Text.Trim();

            if (dataType == typeof(int))
            {
                try
                {
                    int f = int.Parse(txt);
                }
                catch (Exception)
                {
                    await UIHelper.ShowErrorMessage("Invalid " + label + " value");
                    textBox.Focus();
                    return false;
                }

                return true;
            }

            if (dataType == typeof(short))
            {
                try
                {
                    short f = short.Parse(txt);
                }
                catch (Exception)
                {
                    await UIHelper.ShowErrorMessage("Invalid " + label + " value");
                    textBox.Focus();
                    return false;
                }

                return true;
            }

            if (dataType == typeof(float))
            {
                try
                {
                    float f = float.Parse(txt);
                }
                catch (Exception)
                {
                    await UIHelper.ShowErrorMessage("Invalid " + label + " value");
                    textBox.Focus();
                    return false;
                }

                return true;
            }

            if (dataType == typeof(decimal))
            {
                try
                {
                    decimal f = decimal.Parse(txt);
                }
                catch (Exception)
                {
                    await UIHelper.ShowErrorMessage("Invalid " + label + " value");
                    textBox.Focus();
                    return false;
                }

                return true;
            }

            await UIHelper.ShowErrorMessage("Invalid Data Type Validation For " + label);
            return false;
        }

        public async static Task<bool> ValidateControlEmpty(Entry textBox, string label)
        {
            string txt = textBox.Text.Trim();
            if (string.IsNullOrEmpty(txt))
            {
                await UIHelper.ShowErrorMessage("Please enter " + label);
                textBox.Focus();

                return false;
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="textBox"></param>
        /// <param name="label"></param>
        /// <returns></returns>
        public async static Task<bool> ValidateControlEmpty(Editor textBox, string label)
        {
            string txt = textBox.Text.Trim();
            if (string.IsNullOrEmpty(txt))
            {
                await UIHelper.ShowErrorMessage("Please enter " + label);
                textBox.Focus();

                return false;
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comboBox"></param>
        /// <param name="label"></param>
        /// <returns></returns>
        public async static Task<bool> ValidateControlEmpty(Picker comboBox, string label)
        {
            if (comboBox.SelectedIndex == 0)
            {
                await UIHelper.ShowErrorMessage("Please select " + label);
                comboBox.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Split the datetime column of an table into Date and time column.
        /// </summary>
        /// <param name="tbl">Data Table object where split functionalaity required</param>
        /// <param name="dtColumn">Name of the date time column</param>
        /// <param name="dateColumn">Name of the date column where the splitted date has to store</param>
        /// <param name="timeColumn">Name of the time column where the splitted time has to store</param>
        public static void ChangeDateTimeColumn(DataTable tbl, string dtColumn, string dateColumn, string timeColumn)
        {
            foreach (DataRow row in tbl.Rows)
            {
                //iterate through out the table, dont bother about errors
                try
                {
                    DateTime dt = (DateTime)row[dtColumn];

                    row[dateColumn] = dt.ToString("dd/MM/yyyy");
                    row[timeColumn] = dt.ToString("HH:mm:ss");
                }
                catch (Exception)
                {
                }
            }
        }

        /// <summary>
        /// Add a new column into DataGrid.
        /// </summary>
        /// <param name="ts">DataGridTableStyle object for adding a new grid column</param>
        /// <param name="mappingName">Name of the datamember mapped to grid column</param>
        /// <param name="headerText">Header text of the grid column</param>
        /// <param name="width">Width of the grid column in pixels</param>
        /// <returns></returns>
        //public static DataGridTextBoxColumn AddColumn(DataGridTableStyle ts, string mappingName, string headerText, int width)
        //{
        //    DataGridTextBoxColumn col = new DataGridTextBoxColumn();
        //    col.MappingName = mappingName;
        //    col.Width = width;
        //    col.HeaderText = headerText;
        //    col.NullText = "";
        //    ts.GridColumnStyles.Add(col);

        //    return col;
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="combo"></param>
        /// <param name="dt"></param>
        /// <param name="valueMember"></param>
        /// <param name="displayMember"></param>
        /// <param name="selectOptionRequired"></param>
        public async static void BindComboBox(Picker combo, DataTable dt, string valueMember, string displayMember, bool selectOptionRequired)
        {
           // combo.DisplayMember = displayMember;
            //combo.ValueMember = valueMember;

            if (selectOptionRequired)
            {
                DataRow newRow = dt.NewRow();
                newRow[displayMember] = "<--Select-->";
                newRow[valueMember] = -1;
                dt.Rows.InsertAt(newRow, 0);
            }

            //combo.DataSource = dt;
        }

        public async static Task<bool> IsErrorFound(string message)
        {
            return await IsErrorFound(message, true);
        }

        public async static Task<bool> IsErrorFound(string message, bool showErrorMessage)
        {
            if (message.StartsWith("ERR:"))
            {
                if (showErrorMessage)
                {
                    message = message.Substring("ERR:".Length);

                    await UIHelper.ShowErrorMessage(message);
                }
                return true;
            }

            return false;
        }

    public async static Task<bool> IsErrorFound(BaseResponse se)
    {
        if (se.IsSuccess) return false;

        await ShowErrorMessage(se.Message);
        return true;
    }

    public async static Task<bool> IsErrorFound(BaseResult se)
    {
        if (se.IsSuccess) return false;

        await ShowErrorMessage(se.Message);
        return true;
    }

    public async static Task ShowErrorMessage(string message, string title = "Error")
    {
        await Application.Current.MainPage.DisplayAlert("Warning", message, "Ok");
    }

    public static async Task<bool> IsErrorFound(BaseResult result, bool showErrorMessage)
    {
        if (result.IsSuccess == false)
        {
            if (showErrorMessage)
            {
                await UIHelper.ShowErrorMessage(result.Message);
            }
            return true;
        }

        return false;
    }

    #region Grid Methods

    public static void ApplyGridStyles(RadDataGrid grid, bool allowEditing = false)
    {
        grid.GridLinesVisibility = GridLinesVisibility.Both;
        grid.GridLinesColor = Colors.Black;
        grid.GridLinesThickness = 1;
        grid.UserGroupMode = DataGridUserGroupMode.Disabled;
        grid.AutoGenerateColumns = false;
        if (allowEditing == false)
            grid.UserEditMode = DataGridUserEditMode.None;
        else
            grid.UserEditMode = DataGridUserEditMode.Cell;
        grid.BorderBrush = Colors.Black;
        grid.BorderThickness = 1;

        //foreach (var col in grid.Columns)
        //{
        //    col.HeaderStyle = new DataGridColumnHeaderStyle()
        //    {
        //        BackgroundColor = Color.FromArgb("BDE6FF"),
        //        // HoverBackgroundColor = Color.FromArgb("BDE6FF")
        //    };
        //}

        //grid.RowBackgroundStyle = new DataGridBorderStyle()
        //{
        //    BackgroundColor = Color.FromArgb("#F2F6F8"),
        //    BorderThickness = 1
        //};

        //grid.AlternateRowBackgroundStyle = new DataGridBorderStyle()
        //{
        //    BackgroundColor = Color.FromArgb("#FFFFFF"),
        //    BorderThickness = 1
        //};

        //grid.MouseHoverStyle = new DataGridBorderStyle()
        //{
        //    BackgroundColor = Color.FromArgb("9DBFD4"),
        //    BorderThickness = 1
        //};
    }
    public static void ApplyMobGridStyles(RadDataGrid grid, bool allowEditing = false)
    {

        grid.GridLinesVisibility = GridLinesVisibility.Both;
        grid.GridLinesColor = Colors.Black;
        grid.GridLinesThickness = 1;
        grid.UserGroupMode = DataGridUserGroupMode.Disabled;
        grid.AutoGenerateColumns = false;
        if (allowEditing == false)
            grid.UserEditMode = DataGridUserEditMode.None;
        else
            grid.UserEditMode = DataGridUserEditMode.Cell;
        grid.BorderBrush = Colors.Black;
        grid.BorderThickness = 1;

        //foreach (var col in grid.Columns)
        //{
        //    col.HeaderStyle = new DataGridColumnHeaderStyle()
        //    {
        //        BackgroundColor = Color.FromArgb("#2F3F6C"),
        //        TextColor = Colors.White,

        //        // HoverBackgroundColor = Color.FromArgb("BDE6FF")
        //    };
        //}


        //grid.RowBackgroundStyle = new DataGridBorderStyle()
        //{
        //    BackgroundColor = Color.FromArgb("#F2F6F8"),
        //    BorderThickness = 1
        //};

        //grid.AlternateRowBackgroundStyle = new DataGridBorderStyle()
        //{
        //    BackgroundColor = Color.FromArgb("#FFFFFF"),
        //    BorderThickness = 1
        //};

        //grid.MouseHoverStyle = new DataGridBorderStyle()
        //{
        //    BackgroundColor = Color.FromArgb("9DBFD4"),
        //    BorderThickness = 1
        //};
    }
    #endregion
}
