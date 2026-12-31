package com.jd.mallcoo.custom.contract.dto.yidigang;

import java.util.List;

public class QueryCarInfoResponse extends  TJDResponse {
    private Long totalCount;
    private List<CarList> carList;

    public Long getTotalCount() {
        return totalCount;
    }

    public void setTotalCount(Long totalCount) {
        this.totalCount = totalCount;
    }

    public List<CarList> getCarList() {
        return carList;
    }

    public void setCarList(List<CarList> carList) {
        this.carList = carList;
    }

    public static  class CarList{
        private String carNum;
        private String carNumColor;
        private String syncStatus;
        private String carinfoId;
        private String userinfoId;

        public String getCarNum() {
            return carNum;
        }

        public void setCarNum(String carNum) {
            this.carNum = carNum;
        }

        public String getCarNumColor() {
            return carNumColor;
        }

        public void setCarNumColor(String carNumColor) {
            this.carNumColor = carNumColor;
        }

        public String getSyncStatus() {
            return syncStatus;
        }

        public void setSyncStatus(String syncStatus) {
            this.syncStatus = syncStatus;
        }

        public String getCarinfoId() {
            return carinfoId;
        }

        public void setCarinfoId(String carinfoId) {
            this.carinfoId = carinfoId;
        }

        public String getUserinfoId() {
            return userinfoId;
        }

        public void setUserinfoId(String userinfoId) {
            this.userinfoId = userinfoId;
        }
    }
}
