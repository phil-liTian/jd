using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Basic
{
    //public class CouponOperatingService
    //{

    //    public async Task FillCouponOperating()
    //    {
    //        ////获取券操作记录集合
    //        //List<CouponOperating> coList = await coRepAsync.GetCouponOperatingList();
    //        ////获取券ID集合
    //        //List<long> coIdList = coList.Select(x => x.CardVoucherInfoID).ToList();
    //        ////根据券iD集合获取券详情
    //        //List<CardVoucherInfo> cviList = await cviRepAsync.GetByIDList(coIdList);
            
    //        //foreach(var item in coList)
    //        //{
    //        //    var findEn = cviList.Find(x => x.ID == item.CardVoucherInfoID);
    //        //    if (findEn != null)
    //        //    {
    //        //        item.CardVoucherRuleID = findEn.CardVoucherRuleID;
    //        //        item.RuleName = findEn.Name;
    //        //        item.Type = findEn.Type;
    //        //        await coRepAsync.UpdateCoupon(item);
    //        //    }
    //        //}
    //    }
    //}
}
