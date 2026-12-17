using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace responsi
{
    public class FullTimeDeveloper:Developer
    {
        private const double GAJI = 5000000;
        private const double BONUS = 20000;

        public FullTimeDeveloper(string idDev, string namaDev, string statusKontrak, int fiturSelesai, int jumlahBug) : base(idDev, namaDev, statusKontrak, fiturSelesai, jumlahBug) { }
        public override double CalculateSkor()
        {
            return 10 * FiturSelesai - 5 * JumlahBug;
        }
        public override double CalculateGaji()
        {
            return GAJI + CalculateSkor() * BONUS;
        }
    }
}
