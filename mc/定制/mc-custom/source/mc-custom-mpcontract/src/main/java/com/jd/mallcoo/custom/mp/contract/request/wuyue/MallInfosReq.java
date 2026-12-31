package com.jd.mallcoo.custom.mp.contract.request.wuyue;

import java.io.Serializable;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/1/26
 * @description：
 */
public class MallInfosReq implements Serializable {
    private Long id;

    private String name;

    private String pin;

    private List<ParkInfos> parkInfos;

    public static class ParkInfos{

        private Long parkId;

        private String parkName;

        private String parkCode;

        private String longitude;

        private String latitude;

        private String supplierName;

        public Long getParkId() {
            return parkId;
        }

        public void setParkId(Long parkId) {
            this.parkId = parkId;
        }

        public String getParkName() {
            return parkName;
        }

        public void setParkName(String parkName) {
            this.parkName = parkName;
        }

        public String getParkCode() {
            return parkCode;
        }

        public void setParkCode(String parkCode) {
            this.parkCode = parkCode;
        }

        public String getLongitude() {
            return longitude;
        }

        public void setLongitude(String longitude) {
            this.longitude = longitude;
        }

        public String getLatitude() {
            return latitude;
        }

        public void setLatitude(String latitude) {
            this.latitude = latitude;
        }

        public String getSupplierName() {
            return supplierName;
        }

        public void setSupplierName(String supplierName) {
            this.supplierName = supplierName;
        }
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getPin() {
        return pin;
    }

    public void setPin(String pin) {
        this.pin = pin;
    }

    public List<ParkInfos> getParkInfos() {
        return parkInfos;
    }

    public void setParkInfos(List<ParkInfos> parkInfos) {
        this.parkInfos = parkInfos;
    }
}
