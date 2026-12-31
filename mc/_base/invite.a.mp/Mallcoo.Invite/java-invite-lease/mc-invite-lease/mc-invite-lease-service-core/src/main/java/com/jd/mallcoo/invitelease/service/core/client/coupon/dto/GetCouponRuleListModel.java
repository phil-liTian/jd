package com.jd.mallcoo.invitelease.service.core.client.coupon.dto;

import java.util.List;


public class GetCouponRuleListModel {

    public List<GetCouponRuleList_Out> GetCouponRuleOutList;

    //
    // 摘要:
    //     实体
    public static class GetCouponRuleList_Out
    {
        //
        // 摘要:
        //     微信审核状态
        public int WXCheckState;
        //
        // 摘要:
        //     投放ID
        public long PutInID;
        //
        // 摘要:
        //     每人最多领取数量（输入数字正整数）
        public int EPMaxGet;
        //
        // 摘要:
        //     每日最多领取数量（输入数字正整数）
        public int EDMaxGet;
        //
        // 摘要:
        //     每日最多领取数量剩余（输入数字正整数）
        public int EDMaxGetOverplus;
        //
        // 摘要:
        //     是否开启每日无限领取
        public boolean IsEDMaxGetInfinite;
        //
        // 摘要:
        //     是否开启口令验证[如果启用了微信券体系，没有此选项]
        public boolean IsPwdForVerify;
        //
        // 摘要:
        //     是否开启每人无限领取
        public boolean IsEPMaxGetInfinite;
        //
        // 摘要:
        //     是否开启每人每日无限领取
        public Boolean IsEPEDMaxGetInfinite;
        //
        // 摘要:
        //     是否第三方券
        public boolean IsThirdVCode;
        //
        // 摘要:
        //     抵用金额(元)
        public double InsteadMoney;
        //
        // 摘要:
        //     抵消时常(分钟)
        public long InsteadTime;
        //
        // 摘要:
        //     单张补贴
        public double Subsidy;
        //
        // 摘要:
        //     是否支持优惠金额补差 true：支持，否则不支持
        public boolean IsCompensation;
        //
        // 摘要:
        //     每人每日最多领取数量（输入数字正整数）
        public int EPEDMaxGet;
        //
        // 摘要:
        //     券有效期描述
        public String ValidityDateDesc;
        //
        // 摘要:
        //     参与商家集合（核销商户）
//        public List<JoinShop> JoinShopList;
        //
        // 摘要:
        //     核销方（1:不用核销 2：商场 3：商家）
        public int Verification;
        //
        // 摘要:
        //     卡券模板ID
        public long ID;
        //
        // 摘要:
        //     卡券模板编号
        public String RuleNo;
        //
        // 摘要:
        //     券名称(标题)
        public String Name;
        //
        // 摘要:
        //     副标题
        public String Subtitle;
        //
        // 摘要:
        //     卡券类型
        public int Type;
        //
        // 摘要:
        //     单张成本[元]
        public double SingleCosts;
        //
        // 摘要:
        //     参与商场集合（核销商场）
//        public List<JoinMall> JoinMallList;
        //
        // 摘要:
        //     减免金额【代金券专用】
        public Double ReduceMoney;
        //
        // 摘要:
        //     折扣额度【折扣券专用】
        public Double DiscountAmount;
        //
        // 摘要:
        //     封面图片
        public String CoverImage;
        //
        // 摘要:
        //     库存总数(大于等于0)
        public int StoreCount;
        //
        // 摘要:
        //     剩余库存
        public int StoreOverGount;
        //
        // 摘要:
        //     投放库存总数(大于等于0)
        public int PutInStoreCount;
        //
        // 摘要:
        //     投放剩余库存
        public int PutInStoreOverGount;
        //
        // 摘要:
        //     抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
        public Double Deductible;
        //
        // 摘要:
        //     券 Logo 集合
        public List<String> LogoList;
    }

}
