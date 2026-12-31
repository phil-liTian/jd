package com.jd.mallcoo.custom.contract.response.park;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * keytop 根据通道获取当前车辆信息响应
 * 外层: data(JSON串)、resCode、resMsg
 * 内层 data: carPlateNum、capTime、serial、imgName、carNoColor
 */
public class KeytopNodeCarInfoRes {

    /**
     * keytop 接口外层响应
     */
    public static class KeytopBaseRes {
        @JsonProperty("data")
        private String data;

        @JsonProperty("resCode")
        private String resCode;

        @JsonProperty("resMsg")
        private String resMsg;

        public String getData() {
            return data;
        }

        public void setData(String data) {
            this.data = data;
        }

        public String getResCode() {
            return resCode;
        }

        public void setResCode(String resCode) {
            this.resCode = resCode;
        }

        public String getResMsg() {
            return resMsg;
        }

        public void setResMsg(String resMsg) {
            this.resMsg = resMsg;
        }
    }

    /**
     * keytop 接口 data 字段解析后的车辆信息
     */
    public static class KeytopNodeCarInfoData {
        @JsonProperty("carPlateNum")
        private String carPlateNum;

        @JsonProperty("capTime")
        private String capTime;

        @JsonProperty("serial")
        private String serial;

        @JsonProperty("imgName")
        private String imgName;

        @JsonProperty("carNoColor")
        private String carNoColor;

        public String getCarPlateNum() {
            return carPlateNum;
        }

        public void setCarPlateNum(String carPlateNum) {
            this.carPlateNum = carPlateNum;
        }

        public String getCapTime() {
            return capTime;
        }

        public void setCapTime(String capTime) {
            this.capTime = capTime;
        }

        public String getSerial() {
            return serial;
        }

        public void setSerial(String serial) {
            this.serial = serial;
        }

        public String getImgName() {
            return imgName;
        }

        public void setImgName(String imgName) {
            this.imgName = imgName;
        }

        public String getCarNoColor() {
            return carNoColor;
        }

        public void setCarNoColor(String carNoColor) {
            this.carNoColor = carNoColor;
        }
    }
}
