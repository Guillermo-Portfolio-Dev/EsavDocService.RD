using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsavBe
{
    public class beFilterConditionTable
    {
        public string Columna { get; set; }
        public string OComparation { get; set; }
        public dynamic Value { get; set; }
        public string Operator { get; set; }
    }
}
