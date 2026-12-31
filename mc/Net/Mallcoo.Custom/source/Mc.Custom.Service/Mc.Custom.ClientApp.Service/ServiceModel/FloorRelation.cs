using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ServiceModel
{
    public class CommonRelationDict
    {

        public static Dictionary<long, List<FloorRelation>> FloorRelationsDict = new Dictionary<long, List<FloorRelation>> {
            {11225,new List<FloorRelation> {
            new FloorRelation {Crm_Floor_ID = "001677",Crm_Floor_Name = "1#1F",Mc_Floor_Name = "1F",Mc_Floor_ID = "0"},
            new FloorRelation {Crm_Floor_ID = "001681",Crm_Floor_Name = "3#1F",Mc_Floor_Name = "1F",Mc_Floor_ID = "0"},
            new FloorRelation {Crm_Floor_ID = "001678",Crm_Floor_Name = "1#2F",Mc_Floor_Name = "2F",Mc_Floor_ID = "1"},
            new FloorRelation {Crm_Floor_ID = "001682",Crm_Floor_Name = "3#2F",Mc_Floor_Name = "2F",Mc_Floor_ID = "1"},
            new FloorRelation {Crm_Floor_ID = "001679",Crm_Floor_Name = "1#3F",Mc_Floor_Name = "3F",Mc_Floor_ID = "2"},
            new FloorRelation {Crm_Floor_ID = "001683",Crm_Floor_Name = "3#3F",Mc_Floor_Name = "3F",Mc_Floor_ID = "2"},
            new FloorRelation {Crm_Floor_ID = "001680",Crm_Floor_Name = "1#4F",Mc_Floor_Name = "4F",Mc_Floor_ID = "3"},
            new FloorRelation {Crm_Floor_ID = "001684",Crm_Floor_Name = "3#4F",Mc_Floor_Name = "4F",Mc_Floor_ID = "3"},
            new FloorRelation {Crm_Floor_ID = "001685",Crm_Floor_Name = "3#5F",Mc_Floor_Name = "5F",Mc_Floor_ID = "4"},
            new FloorRelation {Crm_Floor_ID = "001686",Crm_Floor_Name = "3#6F",Mc_Floor_Name = "6F",Mc_Floor_ID = "5"},
        } },
            {11226,new List<FloorRelation> {
            new FloorRelation {Crm_Floor_ID = "000011",Crm_Floor_Name = "1F",Mc_Floor_Name = "1F",Mc_Floor_ID = "0"},
            new FloorRelation {Crm_Floor_ID = "000012",Crm_Floor_Name = "2F",Mc_Floor_Name = "2F",Mc_Floor_ID = "1"},
            new FloorRelation {Crm_Floor_ID = "000013",Crm_Floor_Name = "3F",Mc_Floor_Name = "3F",Mc_Floor_ID = "2"},
            new FloorRelation {Crm_Floor_ID = "000014",Crm_Floor_Name = "4F",Mc_Floor_Name = "4F",Mc_Floor_ID = "3"},
            new FloorRelation {Crm_Floor_ID = "000015",Crm_Floor_Name = "5F",Mc_Floor_Name = "5F",Mc_Floor_ID = "4"},
            new FloorRelation {Crm_Floor_ID = "000016",Crm_Floor_Name = "6F",Mc_Floor_Name = "6F",Mc_Floor_ID = "5"},
            new FloorRelation {Crm_Floor_ID = "000017",Crm_Floor_Name = "7F",Mc_Floor_Name = "7F",Mc_Floor_ID = "6"},
            new FloorRelation {Crm_Floor_ID = "000018",Crm_Floor_Name = "8F",Mc_Floor_Name = "8F",Mc_Floor_ID = "7"},
            new FloorRelation {Crm_Floor_ID = "000019",Crm_Floor_Name = "BM1F",Mc_Floor_Name = "BM1F",Mc_Floor_ID = "-1"},
        } },
            {10781,new List<FloorRelation> {
            new FloorRelation {Crm_Floor_ID = "000011",Crm_Floor_Name = "1F",Mc_Floor_Name = "1F",Mc_Floor_ID = "0"},
            new FloorRelation {Crm_Floor_ID = "000012",Crm_Floor_Name = "2F",Mc_Floor_Name = "2F",Mc_Floor_ID = "1"},
            new FloorRelation {Crm_Floor_ID = "000013",Crm_Floor_Name = "3F",Mc_Floor_Name = "3F",Mc_Floor_ID = "2"},
            new FloorRelation {Crm_Floor_ID = "000014",Crm_Floor_Name = "4F",Mc_Floor_Name = "4F",Mc_Floor_ID = "3"},
            new FloorRelation {Crm_Floor_ID = "000015",Crm_Floor_Name = "5F",Mc_Floor_Name = "5F",Mc_Floor_ID = "4"},
            new FloorRelation {Crm_Floor_ID = "000016",Crm_Floor_Name = "6F",Mc_Floor_Name = "6F",Mc_Floor_ID = "5"},
            new FloorRelation {Crm_Floor_ID = "000017",Crm_Floor_Name = "7F",Mc_Floor_Name = "7F",Mc_Floor_ID = "6"},
            new FloorRelation {Crm_Floor_ID = "000018",Crm_Floor_Name = "8F",Mc_Floor_Name = "8F",Mc_Floor_ID = "7"},
            new FloorRelation {Crm_Floor_ID = "000019",Crm_Floor_Name = "BM1F",Mc_Floor_Name = "BM1F",Mc_Floor_ID = "-1"},
        } }
        };

        public  List<FloorRelation> FloorRelations_11225 = new List<FloorRelation> {
            new FloorRelation {Crm_Floor_ID = "001677",Crm_Floor_Name = "1#1F",Mc_Floor_Name = "1F",Mc_Floor_ID = "0"},
            new FloorRelation {Crm_Floor_ID = "001681",Crm_Floor_Name = "3#1F",Mc_Floor_Name = "1F",Mc_Floor_ID = "0"},
            new FloorRelation {Crm_Floor_ID = "001678",Crm_Floor_Name = "1#2F",Mc_Floor_Name = "2F",Mc_Floor_ID = "1"},
            new FloorRelation {Crm_Floor_ID = "001682",Crm_Floor_Name = "3#2F",Mc_Floor_Name = "2F",Mc_Floor_ID = "1"},
            new FloorRelation {Crm_Floor_ID = "001679",Crm_Floor_Name = "1#3F",Mc_Floor_Name = "3F",Mc_Floor_ID = "2"},
            new FloorRelation {Crm_Floor_ID = "001683",Crm_Floor_Name = "3#3F",Mc_Floor_Name = "3F",Mc_Floor_ID = "2"},
            new FloorRelation {Crm_Floor_ID = "001680",Crm_Floor_Name = "1#4F",Mc_Floor_Name = "4F",Mc_Floor_ID = "3"},
            new FloorRelation {Crm_Floor_ID = "001684",Crm_Floor_Name = "3#4F",Mc_Floor_Name = "4F",Mc_Floor_ID = "3"},
            new FloorRelation {Crm_Floor_ID = "001685",Crm_Floor_Name = "3#5F",Mc_Floor_Name = "5F",Mc_Floor_ID = "4"},
            new FloorRelation {Crm_Floor_ID = "001686",Crm_Floor_Name = "3#6F",Mc_Floor_Name = "6F",Mc_Floor_ID = "5"},
        };

        public   List<FloorRelation> FloorRelations_11226 = new List<FloorRelation> {
            new FloorRelation {Crm_Floor_ID = "000011",Crm_Floor_Name = "1F",Mc_Floor_Name = "1F",Mc_Floor_ID = "0"},
            new FloorRelation {Crm_Floor_ID = "000012",Crm_Floor_Name = "2F",Mc_Floor_Name = "2F",Mc_Floor_ID = "1"},
            new FloorRelation {Crm_Floor_ID = "000013",Crm_Floor_Name = "3F",Mc_Floor_Name = "3F",Mc_Floor_ID = "2"},
            new FloorRelation {Crm_Floor_ID = "000014",Crm_Floor_Name = "4F",Mc_Floor_Name = "4F",Mc_Floor_ID = "3"},
            new FloorRelation {Crm_Floor_ID = "000015",Crm_Floor_Name = "5F",Mc_Floor_Name = "5F",Mc_Floor_ID = "4"},
            new FloorRelation {Crm_Floor_ID = "000016",Crm_Floor_Name = "6F",Mc_Floor_Name = "6F",Mc_Floor_ID = "5"},
            new FloorRelation {Crm_Floor_ID = "000017",Crm_Floor_Name = "7F",Mc_Floor_Name = "7F",Mc_Floor_ID = "6"},
            new FloorRelation {Crm_Floor_ID = "000018",Crm_Floor_Name = "8F",Mc_Floor_Name = "8F",Mc_Floor_ID = "7"},
            new FloorRelation {Crm_Floor_ID = "000019",Crm_Floor_Name = "BM1F",Mc_Floor_Name = "BM1F",Mc_Floor_ID = "-1"},
        };
    }

    public class FloorRelation
    {
        public string Crm_Floor_ID { get; set; }

        public string Crm_Floor_Name { get; set; }

        public string Mc_Floor_ID { get; set; }

        public string Mc_Floor_Name { get; set; }

    }

    public class ShopFloor
    {
        public string FloorID { get; set; }

        public string FloorName { get; set; }

        public string DoorNo { get; set; }
    }
}
