
package com.jd.mallcoo.custom.contract.response.xingheCZK;

import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

public class GetShopListV2Response {


    @ApiModelProperty(value = "总商户数")
    private Integer totalCount;

    @ApiModelProperty(value = "分组商户信息")
    private List<GroupShopModel> shopModelList;

    public Integer getTotalCount() {
        return totalCount;
    }

    public void setTotalCount(Integer totalCount) {
        this.totalCount = totalCount;
    }

    public List<GroupShopModel> getShopModelList() {
        return shopModelList;
    }

    public void setShopModelList(List<GroupShopModel> shopModelList) {
        this.shopModelList = shopModelList;
    }

    public static class GroupShopModel{
        //
        // 摘要:
        //     楼层系统id
        @ApiModelProperty(value = "楼层系统id")
        private Integer floorID;
        //
        // 摘要:
        //     所在楼层
        @ApiModelProperty(value = "所在楼层")
        private String floorName;

        @ApiModelProperty(value = "业态ID")
        private long typeID;

        @ApiModelProperty(value = "业态名称")
        private String typeName;

        @ApiModelProperty(value = "商户信息")
        private List<GetShopListResponse> shopList;

        public Integer getFloorID() {
            return floorID;
        }

        public void setFloorID(Integer floorID) {
            this.floorID = floorID;
        }

        public String getFloorName() {
            return floorName;
        }

        public void setFloorName(String floorName) {
            this.floorName = floorName;
        }

        public long getTypeID() {
            return typeID;
        }

        public void setTypeID(long typeID) {
            this.typeID = typeID;
        }

        public String getTypeName() {
            return typeName;
        }

        public void setTypeName(String typeName) {
            this.typeName = typeName;
        }

        public List<GetShopListResponse> getShopList() {
            return shopList;
        }

        public void setShopList(List<GetShopListResponse> shopList) {
            this.shopList = shopList;
        }
    }

}
