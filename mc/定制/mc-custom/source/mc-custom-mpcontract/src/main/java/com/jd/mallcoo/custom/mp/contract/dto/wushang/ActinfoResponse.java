package com.jd.mallcoo.custom.mp.contract.dto.wushang;

import java.security.PublicKey;
import java.util.List;

public class ActinfoResponse {
    private Long totalcount;
    private List<Act> actList;

    public Long getTotalcount() {
        return totalcount;
    }

    public void setTotalcount(Long totalcount) {
        this.totalcount = totalcount;
    }

    public List<Act> getActList() {
        return actList;
    }

    public void setActList(List<Act> actList) {
        this.actList = actList;
    }

    public static  class  Act{
        public String branchcode;
        public String branchname;
        public String actcode;
        public String actname;
        public String startdate;
        public String enddate;
        public String starttime;
        public String endtime;
        public String status;
        public String pointStart;
        public String pointLevel;
        public String rate;
        public String exchangeUpPoint;
        public String actarea;
        public String acttype;

        public String getBranchcode() {
            return branchcode;
        }

        public void setBranchcode(String branchcode) {
            this.branchcode = branchcode;
        }

        public String getBranchname() {
            return branchname;
        }

        public void setBranchname(String branchname) {
            this.branchname = branchname;
        }

        public String getActcode() {
            return actcode;
        }

        public void setActcode(String actcode) {
            this.actcode = actcode;
        }

        public String getActname() {
            return actname;
        }

        public void setActname(String actname) {
            this.actname = actname;
        }

        public String getStartdate() {
            return startdate;
        }

        public void setStartdate(String startdate) {
            this.startdate = startdate;
        }

        public String getEnddate() {
            return enddate;
        }

        public void setEnddate(String enddate) {
            this.enddate = enddate;
        }

        public String getStarttime() {
            return starttime;
        }

        public void setStarttime(String starttime) {
            this.starttime = starttime;
        }

        public String getEndtime() {
            return endtime;
        }

        public void setEndtime(String endtime) {
            this.endtime = endtime;
        }

        public String getStatus() {
            return status;
        }

        public void setStatus(String status) {
            this.status = status;
        }

        public String getPointStart() {
            return pointStart;
        }

        public void setPointStart(String pointStart) {
            this.pointStart = pointStart;
        }

        public String getPointLevel() {
            return pointLevel;
        }

        public void setPointLevel(String pointLevel) {
            this.pointLevel = pointLevel;
        }

        public String getRate() {
            return rate;
        }

        public void setRate(String rate) {
            this.rate = rate;
        }

        public String getExchangeUpPoint() {
            return exchangeUpPoint;
        }

        public void setExchangeUpPoint(String exchangeUpPoint) {
            this.exchangeUpPoint = exchangeUpPoint;
        }

        public String getActarea() {
            return actarea;
        }

        public void setActarea(String actarea) {
            this.actarea = actarea;
        }

        public String getActtype() {
            return acttype;
        }

        public void setActtype(String acttype) {
            this.acttype = acttype;
        }
    }
}
