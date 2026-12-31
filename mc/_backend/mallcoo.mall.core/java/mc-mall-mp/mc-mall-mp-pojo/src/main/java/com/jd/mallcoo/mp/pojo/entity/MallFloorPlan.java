package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 商场楼层平面图实体
 */
@Data
@Document(collection = "MallFloorPlan")
public class MallFloorPlan {

    /**
     * ID
     */
    @Id
    @AutoIncKey
    private String id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 楼层索引(-2、-1、0、1、2、3等)
     */
    @Field("FloorID")
    private Integer floorID;

    /**
     * SVG XML文本
     */
    @Field("SVG")
    private String svg;

    /**
     * 地图区域铺位号列表
     */
    @Field("MapAreaList")
    private List<FloorMapArea> mapAreaList;

    /**
     * 入驻商户列表
     */
    @Field("ShopList")
    private List<FloorShop> shopList;

    /**
     * 停车场列表
     */
    @Field("ParkingList")
    private List<FloorParking> parkingList;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    /**
     * 同步状态【-1:失败 0:同步中 1:同步成功】
     */
    @Field("SyncStatus")
    private Integer syncStatus;

    /**
     * 同步操作时间
     */
    @Field("LastSyncTime")
    private LocalDateTime lastSyncTime;

    /**
     * 正北偏移角度
     */
    @Field("OffsetAngle")
    private Double offsetAngle;

    public MallFloorPlan() {
        this.parkingList = new ArrayList<>();
        this.shopList = new ArrayList<>();
        this.mapAreaList = new ArrayList<>();
        this.updateTime = LocalDateTime.now();
        this.syncStatus = 1;
        this.offsetAngle = 0.0;
    }

    /**
     * 楼层平面图入驻商家实体
     */
    @Data
    public static class FloorShop {
        /**
         * 商户ID
         */
        @Field("ID")
        private Long id;

        /**
         * 商户名称
         */
        @Field("Name")
        private String name;

        /**
         * 平面图中区域ID
         */
        @Field("MapAreaID")
        private String mapAreaID;

        /**
         * svg显示优先级 数字越大，优先级越高
         */
        @Field("Priority")
        private Long priority;

        public FloorShop() {
            this.priority = 0L;
        }
    }

    /**
     * 楼层平面图停车场车位实体
     */
    @Data
    public static class FloorParking {
        /**
         * 车位ID
         */
        @Field("ID")
        private Long id;

        /**
         * 平面图中区域ID
         */
        @Field("MapAreaID")
        private String mapAreaID;

        /**
         * 区域名称
         */
        @Field("Area")
        private String area;

        /**
         * 车位号
         */
        @Field("ParkingNo")
        private String parkingNo;
    }

    /**
     * 楼层平面图地图区域
     */
    @Data
    public static class FloorMapArea {
        /**
         * 地图区域ID
         */
        @Field("ID")
        private String id;

        /**
         * 铺位号
         */
        @Field("DoorNo")
        private String doorNo;

        /**
         * 铺位主入口
         */
        @Field("DoorLoc")
        private InnerLoc doorLoc;

        public FloorMapArea() {
            this.doorLoc = new InnerLoc();
        }
    }

    /**
     * 室内定位坐标
     */
    @Data
    public static class InnerLoc {
        /**
         * x轴
         */
        @Field("X")
        private Double x;

        /**
         * y轴
         */
        @Field("Y")
        private Double y;

        public InnerLoc() {
        }

        public InnerLoc(Double x, Double y) {
            this.x = x;
            this.y = y;
        }
    }
}
