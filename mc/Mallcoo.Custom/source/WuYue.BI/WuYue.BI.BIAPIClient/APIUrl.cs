using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.BIAPIClient
{
    public static class APIUrl
    {
        public static Dictionary<string, string> BIUrl;

        public static void Init(string environmentType)
        {
            switch (environmentType)
            {
                case "0":
                    APIUrl.BIUrl = new Dictionary<string, string>()
                    {
                        { "RevenueStatistics","5d1337540b7379a2d8e077c7" },
                        { "RevenueStatisticsStable","5d36daea0b738ae72cb7083c"},
                        { "RevenueStructure","5d1337960b7379a2d8e077ca" },
                        { "RevenueOnline","5d13380fbfa15443087bcb03" },
                        { "RevenueOffline","5d1338470b7379a2d8e077cd" },
                        { "IndicatorStatistics","5d13390d0b7379a2d8e077d2" },
                        { "IndicatorStatisticsStable","5d36dc97bfa16b43c49e3779" },
                        { "RevenueTemporaryParkingDetail","5d133d340b7379a2d8e077e5" },
                        { "RevenueTemporaryParkingDiscountDetail","5d690373f90e531b94c31437" },
                        { "RevenueStableParkingDetail","5d38154d0b7379bf08bd353d" },
                        { "RevenueStableParkingDetailCount","5f17b8abf90e542b3c3068e3" },
                        { "EntryLeave","5d1340f3bfa15443087bcb1b" },
                        { "EntryLeaveByMall","5d1340f3bfa15443087bcb1b" },
                        { "YesterdayOrder","5d1341230b7379a2d8e077f6" },
                        { "YesterdayOrderByMall","5d1341230b7379a2d8e077f6" },
                        { "ParkingTime","5d133640bfa15443087bcb00" },
                        { "ParkingTimeByMall","5d133640bfa15443087bcb00" },
                        { "ReportTemporary","5d133f9fbfa15443087bcb17" },
                        { "ReportTemporary2","5d1340310b7379a2d8e077ef" },
                        { "ReportTemporary3","5d1340ad0b7379a2d8e077f3" },
                        { "ReportTemporary4","5ee73395f90e5403acb95a3b" },
                        { "ReportTemporaryDiscount","5d8095c2f90e5322e000cc5d"},
                        { "ReportStable","5d37c25d0b7379bf08bd347b" },
                    };
                    break;
                case "1":
                    APIUrl.BIUrl = new Dictionary<string, string>()
                    {
                        //{ "","5d099d0d6cf214d6e0b01b6c" },
                        //{ "","5d099f676cf214d6e0b01b6f" },
                        //{ "","5d09a5176cf214d6e0b01b72" },
                        //{ "","5d09a54e6cf214d6e0b01b75" },
                        //{ "","5d09a6e76cf214d6e0b01b7b" },
                        //{ "","5d09ac9e6cf214d6e0b01b81" },
                        //{ "","5d09af616cf214d6e0b01b87" },
                        //{ "","5d09afa56cf214d6e0b01b8a" },
                        //{ "","5d09b0bb6cf214d6e0b01b93" },
                        //{ "","5d09b5196cf214d6e0b01b9b" },
                        //{ "","5d09b5916cf214d6e0b01b9e" },
                        //{ "","5d09b5eb6cf214d6e0b01ba1" },
                    };
                    break;
                case "2":
                    APIUrl.BIUrl = new Dictionary<string, string>()
                    {
                        { "RevenueStatistics","5d1337540b7379a2d8e077c7" },
                        { "RevenueStatisticsStable","5d36daea0b738ae72cb7083c"},
                        { "RevenueStructure","5d1337960b7379a2d8e077ca" },
                        { "RevenueOnline","5d13380fbfa15443087bcb03" },
                        { "RevenueOffline","5d1338470b7379a2d8e077cd" },
                        { "IndicatorStatistics","5d13390d0b7379a2d8e077d2" },
                        { "IndicatorStatisticsStable","5d36dc97bfa16b43c49e3779" },
                        { "RevenueTemporaryParkingDetail","5d133d340b7379a2d8e077e5" },
                        { "RevenueTemporaryParkingDiscountDetail","5d690373f90e531b94c31437" },
                        { "RevenueStableParkingDetail","5d38154d0b7379bf08bd353d" },
                        { "RevenueStableParkingDetailCount","5f17b8abf90e542b3c3068e3" },
                        { "EntryLeave","5d1340f3bfa15443087bcb1b" },
                        { "EntryLeaveByMall","5d1340f3bfa15443087bcb1b" },
                        { "YesterdayOrder","5d1341230b7379a2d8e077f6" },
                        { "YesterdayOrderByMall","5d1341230b7379a2d8e077f6" },
                        { "ParkingTime","5d133640bfa15443087bcb00" },
                        { "ParkingTimeByMall","5d133640bfa15443087bcb00" },
                        { "ReportTemporary","5d133f9fbfa15443087bcb17" },
                        { "ReportTemporary2","5d1340310b7379a2d8e077ef" },
                        { "ReportTemporary3","5d1340ad0b7379a2d8e077f3" },
                        { "ReportTemporary4","5ee73395f90e5403acb95a3b" },
                        { "ReportTemporaryDiscount","5d8095c2f90e5322e000cc5d"},
                        { "ReportStable","5d37c25d0b7379bf08bd347b" },
                    };
                    break;
            }
        }

    }
}
