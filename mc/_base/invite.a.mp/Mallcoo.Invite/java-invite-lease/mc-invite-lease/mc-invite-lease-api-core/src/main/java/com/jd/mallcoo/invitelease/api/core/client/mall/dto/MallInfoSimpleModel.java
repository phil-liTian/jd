package com.jd.mallcoo.invitelease.api.core.client.mall.dto;

/**
 * @author liuxiaoqing45
 * @date 2023-03-31
 */
public class MallInfoSimpleModel {
    //
    // 摘要:
    //     集团ID
    public long GroupID ;

    //
    // 摘要:
    //     集团Name
    public String GroupName;

    //
    // 摘要:
    //     子集团ID
    public long SubGroupID;

    //
    // 摘要:
    //     子集团Name
    public String SubGroupName ;

    //
    // 摘要:
    //     商场ID
    public long MallID ;

    //
    // 摘要:
    //     商场名称
    public String MallName;

    //
    // 摘要:
    //     所在城市
    public String City ;

    //
    // 摘要:
    //     所在城市ID
    public long CityID ;

    //
    // 摘要:
    //     地图坐标
    public Loc Location ;

    //
    // 摘要:
    //     详细地址
    public String Address ;

    public  static class Loc
    {
        //
        // 摘要:
        //     经度
        public double longitude;

        //
        // 摘要:
        //     纬度
        public double latitude;
    }
}
