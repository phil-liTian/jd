package com.jd.mallcoo.custom.mp.contract.response.henglong;

import java.util.List;

public class GetBlockFloorListRes {

    /**
     * 街区
     */
    public List<Block> BlockList;


    /**
     * 楼层
     */
    public List<Floor> FloorList;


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

}
