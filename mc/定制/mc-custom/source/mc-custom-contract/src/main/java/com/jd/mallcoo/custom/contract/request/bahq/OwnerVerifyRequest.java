package com.jd.mallcoo.custom.contract.request.bahq;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @Description 业主认证请求参数
 * @Author qianbingshun.1
 * @Date 2025/10/17 16:40
 **/
public class OwnerVerifyRequest extends BaseUserIdRequest {

    @NotBlank(message = "姓名必填")
    @ApiModelProperty(value = "业主姓名")
    private String ownerName;

    @NotBlank(message = "身份证号必填")
    @ApiModelProperty(value = "身份证号")
    private String ownerIDNumber;

    @NotBlank(message = "小区名称必填")
    @ApiModelProperty(value = "小区名称")
    private String communityName;

    @NotBlank(message = "小区编码必填")
    @ApiModelProperty(value = "小区编码")
    private String communityCode;

    @NotBlank(message = "楼栋名称必填")
    @ApiModelProperty(value = "楼栋名称")
    private String buildingName;

    @NotBlank(message = "楼栋编码必填")
    @ApiModelProperty(value = "楼栋编码")
    private String buildingCode;

    @NotBlank(message = "楼层必填")
    @ApiModelProperty(value = "楼层")
    private String floor;

    @NotBlank(message = "室号必填")
    @ApiModelProperty(value = "室号")
    private String roomNo;

    @NotNull(message = "附件地址必填")
    @ApiModelProperty(value = "附件地址")
    private List<String> affixes;


    public String getOwnerName() {
        return ownerName;
    }

    public void setOwnerName(String ownerName) {
        this.ownerName = ownerName;
    }

    public String getOwnerIDNumber() {
        return ownerIDNumber;
    }

    public void setOwnerIDNumber(String ownerIDNumber) {
        this.ownerIDNumber = ownerIDNumber;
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

    public String getFloor() {
        return floor;
    }

    public void setFloor(String floor) {
        this.floor = floor;
    }

    public String getRoomNo() {
        return roomNo;
    }

    public void setRoomNo(String roomNo) {
        this.roomNo = roomNo;
    }

    public List<String> getAffixes() {
        return affixes;
    }

    public void setAffixes(List<String> affixes) {
        this.affixes = affixes;
    }

    /**
     * 获取拼接的房屋地址
     * @return 房屋地址 = 小区编码 + 楼栋编码 + 楼层 + 室号
     */
    public String getAddress() {
        return this.communityCode + this.buildingCode + this.floor + this.roomNo;
    }

}
