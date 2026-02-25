using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtoServisSatis.Entities
{
    public class Servis:IEntity
    {
        public int Id { get; set; }
        [Display(Name = "Servise Geliş Tarihi")]
        public  DateTime  ServiseGelişTariihi { get; set; }
        [Display(Name = "Araç Sorunu"), Required(ErrorMessage = "{0} Boş Bırakılmaz!")]
        public string AracSorunu  { get; set; }
        [Display(Name = "Servis Ücreti")]
        public  decimal  SevisUcreti { get; set; }
        [Display(Name = "Servisten Çıkış Tarihi")]
        public  DateTime ServisCikisTarihi { get; set; }
        [Display(Name = "Yapılan İşlemler")]
        public  string? YapılanIslemler { get; set; }
        [Display(Name = "Garanti Kapsamında Mı?")]
        public  bool Garantikapsamindami { get; set; }
        [Display(Name = "Araç Plaka"), Required(ErrorMessage = "{0} Boş Bırakılmaz!")]
        [StringLength(15)]
        public  string AracPlaka { get; set; }
        [StringLength(50), Required(ErrorMessage = "{0} Boş Bırakılmaz!")]
        public  string  Marka { get; set; }
        [StringLength(50)]
        public  string? Model{ get; set; }
        [StringLength(50)]
        [Display(Name = "Kasa Tipi")]
        public  string? KasaTipi { get; set; }
        [StringLength(50)]
        [Display(Name = "Şase No")]
        public  string? SaseNo { get; set; }
       [ Required(ErrorMessage = "{0} Boş Bırakılmaz!")]
        public  string Notlar { get; set; }

    }

}
