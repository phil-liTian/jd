package com.jd.mallcoo.custom.contract.dto.wushang;

import java.util.List;

public class MemBranchListResponse {
    private Long totalcount;
    private List<BranchList> branchList;

    public Long getTotalcount() {
        return totalcount;
    }

    public void setTotalcount(Long totalcount) {
        this.totalcount = totalcount;
    }

    public List<BranchList> getBranchList() {
        return branchList;
    }

    public void setBranchList(List<BranchList> branchList) {
        this.branchList = branchList;
    }

    public static class BranchList {

        private String branchcode;
        private String branchname;
        private String totalamt;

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

        public String getTotalamt() {
            return totalamt;
        }

        public void setTotalamt(String totalamt) {
            this.totalamt = totalamt;
        }
    }
}
