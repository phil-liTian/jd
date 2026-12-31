package com.jd.mallcoo.custom.pojo.mongo.custom.bahq;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.index.Indexed;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 宝安华强广场】【业主卡定制
 * 小区楼栋信息配置表
 * 存储华强城市花园、塘尾城市花园等小区的楼栋信息
 */
@Document(value = "BAHQCommunityBuilding")
public class CommunityBuilding extends BaseMallIdEntity {

    /**
     * 小区名称
     */
    @Field(value = "CommunityName")
    private String communityName;

    /**
     * 小区编码
     */
    @Field(value = "CommunityCode")
    private String communityCode;

    /**
     * 小区排序
     */
    @Field(value = "CommunitySort")
    private Integer communitySort;

    /**
     * 楼栋名称
     */
    @Field(value = "BuildingName")
    private String buildingName;

    /**
     * 楼栋编码
     */
    @Indexed(unique = true)  // 唯一索引：确保楼栋编码不重复
    @Field(value = "BuildingCode")
    private String buildingCode;

    @Field(value = "BuildingSort")
    private Integer buildingSort;

    /**
     * 该楼栋最低楼层
     */
    @Field(value = "MinFloor")
    private Integer minFloor;

    /**
     * 该楼栋最高楼层
     */
    @Field(value = "MaxFloor")
    private Integer maxFloor;

    /**
     * 该楼栋可用房号后缀
     */
    @Field(value = "AvailableSuffixes")
    private List<String> availableSuffixes;

    public String getCommunityName() {
        return communityName;
    }

    public void setCommunityName(String communityName) {
        this.communityName = communityName;
    }

    public String getCommunityCode() {
        return communityCode;
    }

    public void setCommunityCode(String communityCode) {
        this.communityCode = communityCode;
    }

    public Integer getCommunitySort() {
        return communitySort;
    }

    public void setCommunitySort(Integer communitySort) {
        this.communitySort = communitySort;
    }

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

    public Integer getMinFloor() {
        return minFloor;
    }

    public void setMinFloor(Integer minFloor) {
        this.minFloor = minFloor;
    }

    public Integer getMaxFloor() {
        return maxFloor;
    }

    public void setMaxFloor(Integer maxFloor) {
        this.maxFloor = maxFloor;
    }

    public List<String> getAvailableSuffixes() {
        return availableSuffixes;
    }

    public void setAvailableSuffixes(List<String> availableSuffixes) {
        this.availableSuffixes = availableSuffixes;
    }
}
