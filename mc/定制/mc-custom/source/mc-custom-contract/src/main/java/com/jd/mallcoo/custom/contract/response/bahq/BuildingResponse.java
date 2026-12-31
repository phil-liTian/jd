package com.jd.mallcoo.custom.contract.response.bahq;

import io.swagger.annotations.ApiModelProperty;

import java.util.ArrayList;
import java.util.List;


/**
 * @Description 楼栋信息
 * @Author qianbingshun.1
 * @Date 2025/10/17 14:32
 **/
public class BuildingResponse {

    @ApiModelProperty("楼栋名称")
    private String buildingName;

    @ApiModelProperty("楼栋编码")
    private String buildingCode;

    @ApiModelProperty("楼栋排序")
    private Integer buildingSort;

    @ApiModelProperty("楼层列表")
    private List<Integer> floorList;

    @ApiModelProperty("房间号后缀")
    private List<String> roomSuffixes;

    public String getBuildingName() {
        return buildingName;
    }

    public void setBuildingName(String buildingName) {
        this.buildingName = buildingName;
    }

    public String getBuildingCode() {
        return buildingCode;
    }

    public void setBuildingCode(String buildingCode) {
        this.buildingCode = buildingCode;
    }

    public Integer getBuildingSort() {
        return buildingSort;
    }

    public void setBuildingSort(Integer buildingSort) {
        this.buildingSort = buildingSort;
    }

    public List<Integer> getFloorList() {
        return floorList;
    }

    public void setFloorList(List<Integer> floorList) {
        this.floorList = floorList;
    }

    public List<String> getRoomSuffixes() {
        return roomSuffixes;
    }

    public void setRoomSuffixes(List<String> roomSuffixes) {
        this.roomSuffixes = roomSuffixes;
    }
}
