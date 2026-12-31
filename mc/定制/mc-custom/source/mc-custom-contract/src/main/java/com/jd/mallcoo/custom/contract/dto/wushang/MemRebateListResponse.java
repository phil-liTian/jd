package com.jd.mallcoo.custom.contract.dto.wushang;

import java.util.List;

public class MemRebateListResponse {
    private  Long totalcount;
    private List<MemRebateList> memRebateList;

    public Long getTotalcount() {
        return totalcount;
    }

    public void setTotalcount(Long totalcount) {
        this.totalcount = totalcount;
    }

    public List<MemRebateList> getMemRebateList() {
        return memRebateList;
    }

    public void setMemRebateList(List<MemRebateList> memRebateList) {
        this.memRebateList = memRebateList;
    }

    public  static  class  MemRebateList{
         private Integer  rid;
         private String  branchcode;
         private String  branchname;
         private String  rebateType;
         private String  rebateTypeName;
         private String  rebateCode;
         private String  rebateName;
         private String  rebateContent;

        public Integer getRid() {
            return rid;
        }

        public void setRid(Integer rid) {
            this.rid = rid;
        }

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

        public String getRebateType() {
            return rebateType;
        }

        public void setRebateType(String rebateType) {
            this.rebateType = rebateType;
        }

        public String getRebateTypeName() {
            return rebateTypeName;
        }

        public void setRebateTypeName(String rebateTypeName) {
            this.rebateTypeName = rebateTypeName;
        }

        public String getRebateCode() {
            return rebateCode;
        }

        public void setRebateCode(String rebateCode) {
            this.rebateCode = rebateCode;
        }

        public String getRebateName() {
            return rebateName;
        }

        public void setRebateName(String rebateName) {
            this.rebateName = rebateName;
        }

        public String getRebateContent() {
            return rebateContent;
        }

        public void setRebateContent(String rebateContent) {
            this.rebateContent = rebateContent;
        }
    }
}
