package com.jd.mallcoo.custom.contract.dto.yidigang;

public class QueryCarInfoRequest {
    private String carNum;
    private Integer start;
    private Integer limit;

    public String getCarNum() {
        return carNum;
    }

    public void setCarNum(String carNum) {
        this.carNum = carNum;
    }

    public Integer getStart() {
        return start;
    }

    public void setStart(Integer start) {
        this.start = start;
    }

    public Integer getLimit() {
        return limit;
    }

    public void setLimit(Integer limit) {
        this.limit = limit;
    }
    public static class QueryCarInfoRequestV2 {
        private String userinfoId;
        private Integer start;
        private Integer limit;

        public String getUserinfoId() {
            return userinfoId;
        }

        public void setUserinfoId(String userinfoId) {
            this.userinfoId = userinfoId;
        }

        public Integer getStart() {
            return start;
        }

        public void setStart(Integer start) {
            this.start = start;
        }

        public Integer getLimit() {
            return limit;
        }

        public void setLimit(Integer limit) {
            this.limit = limit;
        }
    }
}
