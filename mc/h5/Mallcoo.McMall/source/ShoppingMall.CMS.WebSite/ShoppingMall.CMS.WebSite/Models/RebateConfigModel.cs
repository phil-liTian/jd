using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.Ajax.Utilities;
using ShoppingMall.Entity;

namespace ShoppingMall.CMS.WebSite.Models
{
    public class RebateConfigModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 分账比例配置集合-Json
        /// </summary>
        public string RebateRateListJson { get; set; }

        public RebateConfig ToEntity()
        {
            RebateConfig model = new RebateConfig();
            model.ID = this.ID;
            model.MallID = this.MallID;
            model.ShopID = this.ShopID;
            if (!string.IsNullOrWhiteSpace(this.RebateRateListJson))
            {
                try
                {
                    model.RebateRateList = JsonConvert.DeserializeObject<List<RebateRate>>(this.RebateRateListJson);
                }
                catch (Exception)
                {

                    throw new Exception("分佣账号ID或者名称无法解析，请校验后重新保存");
                }
            }
            else
            {
                model.RebateRateList = new List<RebateRate>();
            }
            #region 基础数据校验
            var totalRate = model.RebateRateList.Where(x=>x.IsMainAccount==false).ToList().Sum(x => x.Rate);
            if (totalRate > 30)
            {
                throw new Exception("分佣比例总和不得超过30");
            }

            var mainAccount = model.RebateRateList.Where(x => x.IsMainAccount).ToList();

            if(mainAccount.Count!=1)
            {
                throw new Exception("请设置一个商户主账号");
            }

            if (mainAccount.FirstOrDefault().Rate + totalRate != 100)
            {
                throw new Exception("分账比例计算异常，请刷新页面重试");
            }

            foreach (var item in model.RebateRateList)
            {
                if (item.AccountID <= 0 || string.IsNullOrEmpty(item.AccountName))
                {
                    throw new Exception("分佣账号ID或者名称无法解析，请校验后重新保存");
                }

            }
            
            #endregion

            return model;
        }
    }
}