using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Telerik.Maui.Controls;

namespace ACS.Sports.App.Controls
{
    public class ACSNumericEntry : RadEntry
    {
        public static readonly BindableProperty InputTypeProperty = BindableProperty.Create(nameof(InputType), typeof(ACSNumericInputType), typeof(ACSNumericEntry), null);
        public static readonly BindableProperty MaximumProperty = BindableProperty.Create(nameof(Maximum), typeof(decimal), typeof(ACSNumericEntry), null);
        public static readonly BindableProperty MinimumProperty = BindableProperty.Create(nameof(Minimum), typeof(decimal), typeof(ACSNumericEntry), null);

        public ACSNumericInputType InputType
        {
            get => (ACSNumericInputType)GetValue(InputTypeProperty);
            set => SetValue(InputTypeProperty, value);
        }

        public decimal Minimum
        {
            get => (decimal)GetValue(MinimumProperty);
            set => SetValue(MinimumProperty, value);
        }

        public decimal Maximum
        {
            get => (decimal) GetValue(MaximumProperty);
            set => SetValue(MaximumProperty, value);
        }

        public ACSNumericEntry()
        {
            Keyboard = Keyboard.Numeric;

            Minimum = decimal.MinValue;
            Maximum = decimal.MaxValue;
        }

    //    protected override void OnTextChanged(string oldValue, string newValue)
    //    {
    //        if (string.IsNullOrWhiteSpace(newValue) == false)
    //        {
    //            bool isValid = false;
    //            decimal dValue = 0;
    //            switch (InputType)
    //            {
    //                case ACSNumericInputType.Integer:
    //                    int iVal = 0;
    //                    isValid = int.TryParse(newValue, out iVal);
    //                    dValue = (int)iVal;
    //                    break;

    //                default:
    //                    decimal val = 0;
    //                    isValid = decimal.TryParse(newValue, out val);
    //                    dValue = (decimal)val;
    //                    break;
    //            }

    //            if (isValid)
    //            {
    //                //make sure value within Max & min range
    //                if (dValue > Maximum)
    //                {
    //                    this.Text = Maximum.ToString();

    //                    return;
    //                }
    //                if (dValue < Minimum)
    //                {
    //                    this.Text = Minimum.ToString();
    //                    return;
    //                }
    //            }
    //            else
    //            {
    //                this.Text = oldValue;
    //            }
    //        }

    //        base.OnTextChanged(oldValue, newValue);
    //    }
    }
}