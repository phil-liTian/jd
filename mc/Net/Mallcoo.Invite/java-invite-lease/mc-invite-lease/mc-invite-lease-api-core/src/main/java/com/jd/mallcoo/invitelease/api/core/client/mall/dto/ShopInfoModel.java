package com.jd.mallcoo.invitelease.api.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;
import java.util.List;

public class ShopInfoModel {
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
    //     是否有团购
    public boolean HasGroupon ;
    //
    // 摘要:
    //     优惠名称
    public String PromotionName ;
    //
    // 摘要:
    //     营业状态：营业中|1，停止营业|2，装修中|3,即将开业|4
    public Integer OpStatus ;
    //
    // 摘要:
    //     营业时间
    public String BusinessHours ;
    //
    // 摘要:
    //     营业面积
    public double Area ;
    //
    // 摘要:
    //     商户状态
    public Integer Status ;
    //
    // 摘要:
    //     铺位号
    public String DoorNo ;
    //
    // 摘要:
    //     人均
    public double PerCost ;
    //
    // 摘要:
    //     商户电话列表
    public List<TelPhone> TelphoneList ;
    //
    // 摘要:
    //     是否有活动
    public boolean HasActivity ;
    //
    // 摘要:
    //     简介
    public String Desc ;
    //
    // 摘要:
    //     修改时间
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime UpdateTime ;
    //
    // 摘要:
    //     卡优惠结束时间
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime PromotionEndTime ;
    //
    // 摘要:
    //     卡优惠内容
    public String PromotionInfo ;
    //
    // 摘要:
    //     商户模式
    public Integer ShopMode ;
    //
    // 摘要:
    //     地址
    public String Address ;
    //
    // 摘要:
    //     是否积分商户
    public boolean IsBonusShop ;
    //
    // 摘要:
    //     电话
    public String Phone ;
    //
    // 摘要:
    //     是否有优惠
    public boolean HasPromotion ;
    //
    // 摘要:
    //     商铺和楼层多对多关系列表
    public List<ShopFloor> ShopFloorList ;
    //
    // 摘要:
    //     街区名称
    public String BlockName ;
    //
    // 摘要:
    //     商场ID
    public long MallID ;
    //
    // 摘要:
    //     商场名称
    public String MallName ;
    //
    // 摘要:
    //     商户ID
    public long ShopID ;
    //
    // 摘要:
    //     商户名称
    public String ShopName ;
    //
    // 摘要:
    //     ShopCode(Crm)
    public String ShopCode ;
    //
    // 摘要:
    //     补充名称(门店名称)(别名)
    public String SecondaryName ;
    //
    // 摘要:
    //     拼音
    public String PinYin ;
    //
    // 摘要:
    //     商户类型：1普通,2餐饮,3影院,4KTV,5冰场
    public int ShopType ;
    //
    // 摘要:
    //     Logo
    public String Logo ;
    //
    // 摘要:
    //     商户、品牌宣传图片(头图)
    public String Photo ;
    //
    // 摘要:
    //     标签
    public List<String> TagList ;
    //
    // 摘要:
    //     业态ID 一级
    public int CommercialTypeID ;
    //
    // 摘要:
    //     业态名称 一级
    public String CommercialTypeName ;
    //
    // 摘要:
    //     业态ID 二级
    public int SubCommercialTypeID ;
    //
    // 摘要:
    //     业态名称 二级
    public String SubCommercialTypeName ;
    //
    // 摘要:
    //     业态颜色值
    public String CategoryColor ;
    //
    // 摘要:
    //     街区ID
    public int BlockID ;
    //
    // 摘要:
    //     主数据系统商家id
    public String MainID ;
    //
    // 摘要:
    //     角标
    public String Corner ;

    //
    // 上、下架；
    // "ShelfOff": true 下架
    // "ShelfOff": false 上架
    //
    public Boolean ShelfOff;

    public  static  class TelPhone{
        //
        // 摘要:
        //     号码说明
        public String PhoneRemark;
        //
        // 摘要:
        //     固定电话号码
        public String Phone;
    }

    public static  class  ShopFloor{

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
        //     铺位号
        public String DoorNo;
        //
        // 摘要:
        //     室内定位坐标X
        public double InnerLocationX;
        //
        // 摘要:
        //     室内定位坐标Y
        public double InnerLocationY;
        //
        // 摘要:
        //     平面图中区域ID
        public String MapAreaID;
        //
        // 摘要:
        //     是否删除
        public boolean DelLoc;
    }
}
