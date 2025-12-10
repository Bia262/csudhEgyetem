using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csudh
{
    public class Domain
    {
        public string DomainName { get; set; }

        public string IpAddress { get; set; }

        public string Domelyn(int szint)
        {
            string[] szintek = DomainName.Split('.');
            if (szint>szintek.Length)
            {
                return "nincs";
            }
            else
            {
                return szintek[szintek.Length-szint];
            }
        }
        public override string ToString()
        {
            return $"{DomainName};{IpAddress}";
        }
    }
}
