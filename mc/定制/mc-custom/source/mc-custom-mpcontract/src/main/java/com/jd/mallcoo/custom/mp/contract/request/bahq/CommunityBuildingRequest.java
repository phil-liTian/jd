package com.jd.mallcoo.custom.mp.contract.request.bahq;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @Description 小区楼栋信息配置表请求参数
 * @Author qianbingshun.1
 * @Date 2025/10/16 15:35
 **/
public class CommunityBuildingRequest extends BaseMallIDRequest {

    @NotNull(message = "ID不能为空")
    @Min(value = 0, message = "ID不能小于0")
    @ApiModelProperty("ID")
    private Long id;

    @NotBlank(message = "小区名称必填")
    @ApiModelProperty("小区名称")
    private String communityName;

    @NotBlank(message = "小区编码必填")
    @ApiModelProperty("小区编码")
    private String communityCode;

    @NotNull(message = "小区排序必填")
    @ApiModelProperty("小区排序")
    private Integer communitySort;

    @NotBlank(message = "楼栋名称必填")
    @ApiModelProperty("楼栋名称")
    private String buildingName;

    @NotBlank(message = "楼栋编码必填")
    @ApiModelProperty("楼栋编码")
    private String buildingCode;

    @NotNull(message = "楼栋排序必填")
    @ApiModelProperty("楼栋排序")
    private Integer buildingSort;

    @NotNull(message = "楼栋最低楼层必填")
    @ApiModelProperty("楼栋最低楼层")
    private Integer minFloor;

    @NotNull(message = "楼栋最高楼层必填")
    @ApiModelProperty("楼栋最高楼层")
    private Integer maxFloor;

    @NotNull(message = "房号后缀必填")
    @ApiModelProperty("楼栋可用房号后缀")
    private List<String> availableSuffixes;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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
