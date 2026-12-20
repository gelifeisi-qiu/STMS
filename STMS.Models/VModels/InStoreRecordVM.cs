using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STMS.Models.VModels
{
    public class InStoreRecordVM
    {
        public int RecordId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string StoreName { get; set; }
        public string SRegionName { get; set; }
        public int ProductCount { get; set; }
        public DateTime InStoreTime { get; set; }
    }
}
