using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity
{

    public class TuanResult
    {
        public int m { get; set; }
        public TuanInfo d { get; set; }
        public string e { get; set; }
    }

    public class TuanInfo
    {
        public Tuan[] Tuans { get; set; }
        public Category[] Categories { get; set; }
        public string CurrentCategoryImage { get; set; }
        public int TuanListType { get; set; }
        public int ServerTime { get; set; }
        public bool ShowSoldout { get; set; }
    }

    public class Tuan
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Type { get; set; }
        public long BeginTime { get; set; }
        public int Stock { get; set; }
        public long EndTime { get; set; }
        public string BigImage { get; set; }
        public string SmallImage { get; set; }
        public int BuyLimit { get; set; }
        public float MarketPrice { get; set; }
        public float Price { get; set; }
        public bool CanRefund { get; set; }
        public int TotalSaled { get; set; }
        public object[] Remarks { get; set; }
    }

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Weight { get; set; }
    }

}
