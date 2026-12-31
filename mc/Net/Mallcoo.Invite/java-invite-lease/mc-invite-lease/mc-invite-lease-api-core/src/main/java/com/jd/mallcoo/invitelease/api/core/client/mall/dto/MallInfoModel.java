package com.jd.mallcoo.invitelease.api.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.invitelease.common.utils.DateTimeUtil;

import java.time.LocalDateTime;
import java.util.List;

public class MallInfoModel {
    /**
     * 商场ID
     */
    public Long MallID;


    /**
     * 商场名称
     */
    public String MallName;


    /**
     * 主数据系统项目id
     */
    public String MainID;


    /**
     * 商场Logo
     */
    public String MallLogo;


    /**
     * 街区
     */
    public List<Block> BlockList;


    /**
     * 楼层
     */
    public List<Floor> FloorList;


    /**
     * 地址
     */
    public String Address;


    /**
     * 所在省份
     */
    public String Province;


    /**
     * 所在省份ID
     */
    public Long ProvinceID;


    /**
     * 所在城市
     */
    public String City;


    /**
     * 所在城市ID
     */
    public Long CityID;


    /**
     * 所在区县
     */
    public String District;


    /**
     * 所在区县ID
     */
    public Long DistrictID;


    /**
     * 联系电话
     */
    public String Telphone;


    /**
     * 排序权重
     */
    public Integer Rank;


    /**
     * 是否有路径规划
     */
    public Boolean IsHaveMapRoute;


    /**
     * 是否支持室内定位（web）
     */
    public Boolean IsSupWebNavi;


    /**
     * 地图坐标
     */
    public Loc Location;


    /**
     * 是否支持地图模块
     */
    public Boolean IsSupMap;


    /**
     * 地图版本名称
     */
    public String MapVersion;


    /**
     * 是否支持导航模块
     */
    public Boolean IsSupNavi;


    /**
     * 导航版本名称
     */
    public String NaviVersion;


    /**
     * 是否支持定位模块
     */
    public Boolean IsSupLocation;


    /**
     * 定位版本名称
     */
    public String LocationVersion;


    /**
     * 是否集团商场
     */
    public Boolean IsGroup;


    /**
     * 删除|-1,冻结|0,正常|1
     */
    public Integer Status;


    /**
     * 集团ID
     */
    public Long GroupID;


    /**
     * 记录创建时间
     */
    public String CreateTime;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime TimeCreateTime() {
        return DateTimeUtil.getLocalDateTimeFromStr(CreateTime.replace("T"," ").replace("+08:00","").replaceAll("\\.\\d+", ""), "yyyy-MM-dd HH:mm:ss");
    }


    /**
     * 记录创建人ID
     */
    public Long CreatorID;


    /**
     * 创建人
     */
    public String Creator;


    /**
     * 街区
     */
    public static class Block {

        /**
         * 街区编号
         */
        public Integer ID;


        /**
         * 街区名称
         */
        public String Name;


        /**
         * 街区名称
         */
        public String Description;


        /**
         * 街区中心点
         */
        public InnerLoc CenterLoc;


        /**
         * 楼层列表
         */
        public List<Floor> FloorList;
    }

    /**
     * 楼层
     */
    public static class Floor {

        /**
         * 楼层编号
         */
        public Integer ID;


        /**
         * 楼层
         */
        public String Name;


        /**
         * 楼层业态，多个以/分隔
         */
        public String Tag;


        /**
         * 是否有停车场
         */
        public Boolean IsHavePark;


        /**
         * 是否有商户
         */
        public Boolean IsHaveShop;


        /**
         * 是否是入口楼层
         */
        public Boolean IsEntrance;


        /**
         * 构造函数
         */
        public Floor() {
            IsHavePark = false;
            IsHaveShop = true;
            IsEntrance = false;
        }
    }

    /**
     * 室内定位坐标
     */
    public static class InnerLoc {

        /**
         * x轴
         */
        public double X;


        /**
         * y轴
         */
        public double Y;


        public InnerLoc() {
        }


        public InnerLoc(double x, double y) {
            X = x;
            Y = y;
        }
    }

    /**
     * 地理位置类
     */
    public class Loc {

        /**
         * 经度
         */
        public double longitude;


        /**
         * 纬度
         */
        public double latitude;
    }
}
