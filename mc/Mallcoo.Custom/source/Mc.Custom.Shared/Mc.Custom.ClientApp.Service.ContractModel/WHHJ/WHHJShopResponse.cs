using Mc.Custom.Entity.WHHJ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WHHJ
{
    public class WHHJShopResponse : ResponseModel<WHHJShopModel>
    {

    }
    public class WHHJShopsResponse : ResponseModel<List<WHHJShopModel>>
    {

    }
    public class WHHJShopRequest : BaseRequest
    {
        public long ShopID { get; set; }
        public long MallID { get; set; }
        public  bool? IsPopular { get; set; }
    }
    public class WHHJShopModel
    {
        public int FloorID;
        public string FloorName;
        public long ShopID { get; set; }
        public string ShopName { get; set; }
        public string ShopIcon { get; set; }
        public string CategoryID { get; set; }
        public string CategoryTitle { get; set; }
        public string ImagePath { get; set; }
        public int Rank { get; set; }

        public List<Goods> Goods { get; set; }
    }
    public class Goods
    {
        public string Title { get; set; }
        public string SubTitle { set; get; }
        public int Rank { get; set; }
        public string ImageUrl { get; set; }

    }

}

