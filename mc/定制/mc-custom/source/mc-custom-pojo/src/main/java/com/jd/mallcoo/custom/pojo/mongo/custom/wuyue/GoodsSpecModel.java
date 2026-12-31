package com.jd.mallcoo.custom.pojo.mongo.custom.wuyue;

import java.util.List;
import java.util.UUID;

public class GoodsSpecModel {
    private String specId;
    private String specName;
    private Integer specNum;
    private Integer remainSpecNum;//剩余库存
    private Boolean hasSecondSpec;
    private List<GoodsSpec> secondSpec;

    public String getSpecId() {
        return specId;
    }

    public void setSpecId(String specId) {
        this.specId = UUID.randomUUID().toString();
    }

    public String getSpecName() {
        return specName;
    }

    public void setSpecName(String specName) {
        this.specName = specName;
    }

    public Integer getSpecNum() {
        return specNum;
    }

    public void setSpecNum(Integer specNum) {
        this.specNum = specNum;
    }

    public Integer getRemainSpecNum() {
        return remainSpecNum;
    }

    public void setRemainSpecNum(Integer remainSpecNum) {
        this.remainSpecNum = remainSpecNum;
    }

    public Boolean getHasSecondSpec() {
        return hasSecondSpec;
    }

    public void setHasSecondSpec(Boolean hasSecondSpec) {
        this.hasSecondSpec = hasSecondSpec;
    }

    public List<GoodsSpec> getSecondSpec() {
        return secondSpec;
    }

    public void setSecondSpec(List<GoodsSpec> secondSpec) {
        this.secondSpec = secondSpec;
    }

    public static class GoodsSpec{
        private String specId;
        private String specName;
        private Integer specNum;
        private Integer remainSpecNum;
        public String getSpecId() {
            return specId;
        }

        public void setSpecId(String specId) {
            this.specId = UUID.randomUUID().toString();
        }

        public String getSpecName() {
            return specName;
        }

        public void setSpecName(String specName) {
            this.specName = specName;
        }

        public Integer getSpecNum() {
            return specNum;
        }

        public void setSpecNum(Integer specNum) {
            this.specNum = specNum;
        }

        public Integer getRemainSpecNum() {
            return remainSpecNum;
        }

        public void setRemainSpecNum(Integer remainSpecNum) {
            this.remainSpecNum = remainSpecNum;
        }
    }

}
