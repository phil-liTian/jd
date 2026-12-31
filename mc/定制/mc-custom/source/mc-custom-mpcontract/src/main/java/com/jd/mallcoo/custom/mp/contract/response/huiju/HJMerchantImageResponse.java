package com.jd.mallcoo.custom.mp.contract.response.huiju;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * 商户图片记录响应 DTO
 */
public class HJMerchantImageResponse extends BaseDto {

    @ApiModelProperty(value = "商场ID")
    private Long mallID;

    @ApiModelProperty(value = "商户ID")
    private Long shopID;

    @ApiModelProperty(value = "商户名称")
    private String shopName;

    @ApiModelProperty(value = "图片地址")
    private String imageUrl;

    @ApiModelProperty(value = "状态：1=正常, 0=冻结, -1=删除")
    private Integer status;

    @ApiModelProperty(value = "状态描述")
    private String statusDesc;

    @ApiModelProperty(value = "备注")
    private String remark;

    @ApiModelProperty(value = "创建时间（格式化）")
    private String createTimeStr;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(String imageUrl) {
        this.imageUrl = imageUrl;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
        if (status != null) {
            switch (status) {
                case 1:
                    this.statusDesc = "正常";
                    break;
                case 0:
                    this.statusDesc = "冻结";
                    break;
                case -1:
                    this.statusDesc = "已删除";
                    break;
                default:
                    this.statusDesc = "未知";
            }
        }
    }

    public String getStatusDesc() {
        return statusDesc;
    }

    public void setStatusDesc(String statusDesc) {
        this.statusDesc = statusDesc;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }

    @Override
    public void setCreateTime(LocalDateTime createTime) {
        super.setCreateTime(createTime);
        if (createTime != null) {
            this.createTimeStr = DateTimeUtil.getLocalDateTimeToStr(createTime, DateTimeUtil.DATETIME_FORMAT);
        }
    }
}