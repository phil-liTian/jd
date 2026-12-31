package com.jd.paas.custom.service.core.client.promotion.dto;

import java.util.List;

public class GetBatchByIDListRequest {
    private List<Long> promotionIDList;
    private Integer usedForType;

    public List<Long> getPromotionIDList() {
        return promotionIDList;
    }

    public void setPromotionIDList(List<Long> promotionIDList) {
        this.promotionIDList = promotionIDList;
    }

    public Integer getUsedForType() {
        return usedForType;
    }

    public void setUsedForType(Integer usedForType) {
        this.usedForType = usedForType;
    }
    public  static  class  GetBatchByIDListResponse{
        private Long iD;
        private String name;
        private Integer status;
        private Integer stage;

        public Integer getStage() {
            return stage;
        }

        public void setStage(Integer stage) {
            this.stage = stage;
        }

        public Long getiD() {
            return iD;
        }

        public void setiD(Long iD) {
            this.iD = iD;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public Integer getStatus() {
            return status;
        }

        public void setStatus(Integer status) {
            this.status = status;
        }

        /**
         * -1：删除
         * 0：冻结
         * 1：正常
         * 2：即将开始
         * -2：已结束
         * @return
         */
        public Integer realStatus(){
            if(status==1){
                if(stage==1){
                    return 2;
                }
                if(stage==3){
                    return -2;
                }
                return status;
            }
            return status;
        }
    }
}
