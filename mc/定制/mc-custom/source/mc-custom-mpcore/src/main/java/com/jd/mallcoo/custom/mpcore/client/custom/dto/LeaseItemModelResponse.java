package com.jd.mallcoo.custom.mpcore.client.custom.dto;

import java.util.List;

public class LeaseItemModelResponse {

    public long TotalCount;

    public List<LeaseItemModel> LeaseItems;

    public static class LeaseItemModel{
        public long ID;

        /// <summary>
        /// 物品名称
        /// </summary>
        public String Name;

        /// <summary>
        /// 库存
        /// </summary>
        public int Inventory;

        /// <summary>
        /// 押金金额
        /// </summary>
        public double Amount;

        /// <summary>
        /// 图片
        /// </summary>
        public String Image;

        /// <summary>
        /// 单人重复租借数
        /// </summary>
        public int LeaseLimit;

        /// <summary>
        /// 租借期限-天
        /// </summary>
        public int LeaseDateLimit;
        /// <summary>
        /// 租借期限-时间
        /// </summary>
//    public TimeSpan LeaseTimeLimit;
        /// <summary>
        /// 该用户借了多少个
        /// </summary>
        public int count;
        public int Status;
        public String NearTime;

        /// <summary>
        /// 物品租借期限
        /// </summary>
        public int DateLimitType; //= LeaseDateLimitType.FixedTimeInterval;
        /// <summary>
        /// 物品租借期限
        /// </summary>
        public Double LeaseTimeLimitEF;
//    public LeaseItemModel()
//    {
//        Status = LeaseItemModelStatus.Normal;
//    }
        public boolean IsOpenMemberCardConfig;
        public boolean IsOpenBonusExchange;
//        public int ServiceCharge;
        /// <summary>
        /// 判断当前会员是否可以专享
        /// </summary>
        public boolean IsForVIP;
        public int BonusExchange;// = 100;
        public String ItemRemark;
        /// <summary>
        /// 元/小时， 不足半小时不收费
        /// </summary>
//    public  OverTimeMoney;
        /// <summary>
        /// 库存分配
        /// </summary>
//    public List<StockAddress> StockAddressList;
    }

}
