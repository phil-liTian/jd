package com.jd.paas.custom.service.core.client.mall.dto;

import java.util.List;

public class GetShopListByIDsResponse {
    //
    // 摘要:
    //     项目ID
    public long MallID;

    //
    // 摘要:
    //     商户集合
    public List<GetShopListByIDs> ShopList;

    public static class GetShopListByIDs
    {
        //
        // 摘要:
        //     商户ID
        public long ShopID;

        //
        // 摘要:
        //     商户名
        public String Name;

        //
        // 摘要:
        //     楼层系统id
        public int FloorID;

        //
        // 摘要:
        //     所在楼层
        public String FloorName;

        //
        // 摘要:
        //     商户Logo
        public String Logo;

        //
        // 摘要:
        //     一级业态ID
        public int CommercialTypeID;

        //
        // 摘要:
        //     一级业态名称
        public String CommercialTypeName;

        //
        // 摘要:
        //     铺位号
        public String DoorNo;

        //
        // 摘要:
        //     二级业态ID
        public int SubCommercialTypeID;

        //
        // 摘要:
        //     二级业态名称
        public String SubCommercialTypeName;
    }
}
