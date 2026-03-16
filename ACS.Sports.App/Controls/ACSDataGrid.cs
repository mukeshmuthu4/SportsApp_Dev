using System.Collections;
using System.Data;
using Telerik.Maui.Controls;
using Telerik.Maui.Controls.DataGrid;

namespace ACS.Sports.App.Controls;

public class ACSDataGrid : RadDataGrid
{
    public bool InitializeColumn { get; set; }
    private int columnCount = 1;

    public event ACSDataGridValidateEventHandler ValidateEdit;
    public event EventHandler<ACSDataGridEditEventArgs> AfterEdit;
    public event EventHandler<ACSDataGridEditEventArgs> AfterSort;
   // public event ACSDataGridValidateEventHandler BeforeEdit;
    public event EventHandler<ACSDataGridEditEventArgs> BeforeEdit;

    public ACSDataGrid()
    {
        base.AutoGenerateColumns = false;
        base.UserEditMode = DataGridUserEditMode.None;
        base.UserFilterMode = DataGridUserFilterMode.Disabled;

        //base.Commands.Add(new ValidateCellCommand());
        base.Commands.Add(new CommitEditCommand());
    }

    public void SetColumn(int columnIndex, string columnMember, string columnHeader, int columnWidth)
    {
        SetColumn(columnIndex, columnMember, columnHeader, columnWidth, false, string.Empty, TextAlignEnum.LeftCenter);
    }

    public void SetColumn(int columnIndex, string columnMember, string columnHeader, int columnWidth, bool allowEditing,
           string format, TextAlignEnum textAlign)
    {
        SetColumn(columnIndex, columnMember, columnHeader, columnWidth, allowEditing, format, textAlign, null as List<ACSDataGridComboBoxItem>);
    }

    public void SetColumn(int columnIndex, string columnMember, string columnHeader, int columnWidth, bool allowEditing,
           string format, TextAlignEnum textAlign, List<ACSDataGridComboBoxItem> comboList)
    {
        if(base.Columns.Count == 0)
        {
            //add a dummy column for handling column indexes properly
            base.Columns.Add(new DataGridTextColumn()
            {
                PropertyName = columnMember,
                HeaderText = columnHeader,
                CanUserEdit = allowEditing,

                IsVisible = false
            });
        }

        if (allowEditing)
            base.UserEditMode = DataGridUserEditMode.Cell;

        if ((comboList != null) && (comboList.Any()))
        {
            base.Columns.Add(new DataGridComboBoxColumn()
            {
                PropertyName = columnMember,
                HeaderText = columnHeader,
                CanUserEdit = allowEditing,
                ItemsSource = comboList
            });
        }
        else
        {
            if (allowEditing)
            {
                base.Columns.Add(new DataGridNumericalColumn()
                {
                    PropertyName = columnMember,
                    HeaderText = columnHeader,
                    CanUserEdit = allowEditing,
                });
            }
            else
            {
                base.Columns.Add(new DataGridTextColumn()
                {
                    PropertyName = columnMember,
                    HeaderText = columnHeader,
                    CanUserEdit = allowEditing,
                });
            }
        }
    }

    public int CurrentRowIndex
    {
        get
        {
            return -1;
            // return Selection.TopRow - 1;
        }
    }

    public int RowCount
    {
        get
        {
            var dt = base.ItemsSource as DataTable;

            if (dt != null)
                return dt.Rows.Count;

            var enm = base.ItemsSource as IList;
            if (enm != null)
                return enm.Count;

            return 0;
        }
    }

    public object this[int rowIndex, int colIndex]
    {
        get
        {
            return null;
        }
    }

    public object this[int rowIndex, string colIndex]
    {
        get
        {
            return null;
        }
    }

    public void Select(int rowCount, int columnIndex)
    {
        
    }

    public void ClearCellStyle(int row, int col)
    {

    }

    public void SetCellBackColor(string styleName, int rowIndex, int colIndex, string colorArgb)
    {
        SetCellBackColor(styleName, rowIndex, colIndex, Color.FromArgb(colorArgb));
    }

    public void SetCellBackColor(string styleName, int rowIndex, int colIndex, Color color)
    {
        
    }

    public void ClearRowStyle(int row)
    {
    }

    public void SetRowBackColor(string styleName, int row, Color color)
    {
        
    }

    public class ValidateCellCommand : DataGridCommand
    {
        public ValidateCellCommand()
        {
            this.Id = DataGridCommandId.ValidateCell;
        }

        public override void Execute(object parameter)
        {
            var context = (ValidateCellContext)parameter;

            //this.Owner.CommandService.ExecuteDefaultCommand(this.Id, parameter);
        }
    }

    public class CommitEditCommand : DataGridCommand
    {
        public CommitEditCommand()
        {
            this.Id = DataGridCommandId.CommitEdit;
        }

        public override void Execute(object parameter)
        {
            var context = (EditContext)parameter;
            var grd = base.Owner as ACSDataGrid;
            if(grd != null)
            {
                var colIndex = grd.Columns.IndexOf(context.CellInfo.Column);
                var e = new ACSDataGridValidateEventArgs()
                {
                    Col = colIndex,
                    RowView = context.CellInfo.Item as DataRowView
                };

                grd.ValidateEdit?.Invoke(grd, e);
                if(e.Cancel)
                {
                    return;
                }
            }

            this.Owner.CommandService.ExecuteDefaultCommand(this.Id, parameter);
        }
    }
}