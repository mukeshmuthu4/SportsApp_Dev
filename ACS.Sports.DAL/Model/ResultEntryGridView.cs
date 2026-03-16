using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.DAL.Model
{
    public class ResultEntryGridView
    {
        public int ResultID { get; set; }
        public short CompetitionID { get; set; }
        public short GameID { get; set; }
        public short AgeGroupID { get; set; }
        public string Gender { get; set; }
        public string GameName { get; init; }
        public string CompetitionName { get; init; }
        public string AgeGroupName { get; init; }
        public int ParticipantID{ get; init; }
        public string ParticipantCode { get; init; }
        public string ParticipantName { get; init; }

        public string? FatherName { get; set; }
        public string? BipNo { get; init; }
        public string? Data { get; init; }
        //public DateTime? Time { get; init; }
        public decimal? MSecond { get; set; }
        public string? Wind { get; set; }

        public string? Perfomance { get; set; }
        public string? HeatsNo { get; set; }

        public string? Trials { get; set; }
        public string? CertificateNo { get; set; }
        public string? PreviousRecord { get; set; }

        //public DateTime? EventDate { get; set; }
        public TimeSpan? Time { get; set; }
        public string? Distance { get; set; }

        public int Hour
        {
            get => Time?.Hours ?? 0;
            set
            {
                Time = new TimeSpan(value, Minute, 0);
                OnPropertyChanged();
                OnPropertyChanged(nameof(Time));
            }
        }

        public int Minute
        {
            get => Time?.Minutes ?? 0;
            set
            {
                Time = new TimeSpan(Hour, value, 0);
                OnPropertyChanged();
                OnPropertyChanged(nameof(Time));
            }
        }
        private bool _isPositionEditable;
        public bool IsPositionEditable
        {
            get => _isPositionEditable;
            set
            {
                if (_isPositionEditable != value)
                {
                    _isPositionEditable = value;
                    OnPropertyChanged();
                }
            }
        }
        private byte? _position;
        public byte? Position
        {
            get => _position;
            set
            {
                if (_position != value)
                {
                    _position = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    }
}
