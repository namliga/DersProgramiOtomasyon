using ODPNEU.Models;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace ODPNEU.Models
{
    public class OgretmenPanelViewModel
    {
        public Kullanici Ogretmen { get; set; } = null!;
        public List<Kullanici> Ogrenciler { get; set; } = new List<Kullanici>();
        public List<DersAtama> Dersler { get; set; } = new List<DersAtama>();
    }
}