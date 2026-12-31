package com.jd.mallcoo.custom.mp.contract.response.yubei;

import java.util.List;
import java.util.UUID;

public class DrawLotsGoodsSpecModel {
    private String specId;
    private String specName;
    private Integer specNum;
    private Boolean hasSecondSpec;
    private List<GoodsSpec> secondSpec;

    public DrawLotsGoodsSpecModel(String specName, Integer specNum) {
//        this.setSpecId(UUID.randomUUID().toString());
        this.setSpecName(specName);
        this.setSpecNum(specNum);
    }
    public DrawLotsGoodsSpecModel() {
//        this.setSpecId(UUID.randomUUID().toString());
    }


    public String getSpecId() {
        return specId;
    }

    public void setSpecId(String specId) {
        this.specId = specId;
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

        public GoodsSpec(String specName, Integer specNum) {
            this.setSpecId(UUID.randomUUID().toString());
            this.setSpecName(specName);
            this.setSpecNum(specNum);
        }
        public GoodsSpec() {
            this.setSpecId(UUID.randomUUID().toString());
        }

        public String getSpecId() {
            return specId;
        }

        public void setSpecId(String specId) {
            this.specId = specId;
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
    }

}
