using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace responsi
{
    public abstract class Developer
    {
        public string IdDev { get; set }
        public string NamaDev { get; set }
        public string StatusKontrak { get; set }
        public int FiturSelesai { get; set }
        public int JumlahBug { get; set }
        protected Developer(string idDev, string namaDev, string statusKontrak, int fiturSelesai, int jumlahBug) {  
            IdDev = idDev;
            NamaDev = namaDev;
            StatusKontrak = statusKontrak;
            FiturSelesai = fiturSelesai;
            JumlahBug = jumlahBug;
        }

        public abstract double CalculateSkor();
        public abstract double CalculateGaji();
    }
}
