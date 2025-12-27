using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;

namespace rpm.models
{


    [Table("ad")]
    public partial class Ad : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        public int Id { get; set; }

        [Column("id_us")]
        public int IdUs { get; set; }

        private string _title = "";
        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public string? Opis { get; set; }

        private decimal? _price;
        public decimal? Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(); }
        }

        public string Photo { get; set; } = "";

        [Column("p_numb")]
        public string? PNumb { get; set; }

        public string? Email { get; set; }

        [Column("cr_date")]
        public DateTime CrDate { get; set; }

        [Column("up_date")]
        public DateTime? UpDate { get; set; }

        public string? Stat { get; set; }

        [Column("c_vives")]
        public int CVives { get; set; }


        [InverseProperty("IdAdNavigation")]
        public virtual ICollection<Del> Dels { get; set; } = new List<Del>();

        [InverseProperty("IdAdNavigation")]
        public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

        [ForeignKey("IdUs")]
        [InverseProperty("Ads")]
        public virtual U IdUsNavigation { get; set; } = null!;

        [InverseProperty("IdAdNavigation")]
        public virtual ICollection<Jalob> Jalobs { get; set; } = new List<Jalob>();
    }
}