package com.jd.mallcoo.custom.mp.contract.request.wuyue;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：吾悦月租车车辆列表分页查询
 */
public class QryWYCarOwnerInfoPageReq extends BasePageRequest implements Serializable {

    @ApiModelProperty(value = "ID")
    private Long id;

    /**
     * 用户id
     */
    @ApiModelProperty("用户id")
    private Long userId;

    /**
     * 车主姓名
     */
    @ApiModelProperty("车主姓名")
    private String carOwnerName;

    /**
     * 车主手机号
     */
    @ApiModelProperty(value = "车主手机号")
    private String carOwnerPhone;

    /**
     * 车主类型
     */
    @ApiModelProperty("车主类型")
    private Integer carOwnerType;

    /**
     * 车牌号
     */
    @ApiModelProperty(value = "车牌号")
    private String carNum;

    /**
     * 绑定状态
     */
    @ApiModelProperty(value = "绑定状态")
    private Integer bindStatus;

    /**
     * 绑定开始时间
     */
    @ApiModelProperty(value = "绑定开始时间")
    private String bindTimeStart;

    /**
     * 绑定结束时间
     */
    @ApiModelProperty(value = "绑定结束时间")
    private String bindTimeEnd;

    /**
     * 解绑开始时间
     */
    @ApiModelProperty(value = "解绑开始时间")
    private String unBindTimeStart;

    /**
     * 解绑结束时间
     */
    @ApiModelProperty(value = "解绑结束时间")
    private String unBindTimeEnd;

    /**
     * 解绑人员
     */
    @ApiModelProperty(value = "解绑人员")
    private String unBindName;

    private List<Long> mallIds;

    @Override
    public String validate() {
        if (StringUtils.isNotBlank(this.bindTimeStart) && StringUtils.isBlank(this.bindTimeEnd)) {
            throw new BizException(-1, "绑定结束时间不能为空");
        }
        if (StringUtils.isBlank(this.bindTimeStart) && StringUtils.isNotBlank(this.bindTimeEnd)) {
            throw new BizException(-1, "绑定开始时间不能为空");
        }
        if (StringUtils.isNotBlank(this.unBindTimeStart) && StringUtils.isBlank(this.unBindTimeEnd)) {
            throw new BizException(-1, "解绑结束时间不能为空");
        }
        if (StringUtils.isBlank(this.unBindTimeStart) && StringUtils.isNotBlank(this.unBindTimeEnd)) {
            throw new BizException(-1, "解绑开始时间不能为空");
        }
        return null;
    }

    public List<Long> getMallIds() {
        return mallIds;
    }

    public void setMallIds(List<Long> mallIds) {
        this.mallIds = mallIds;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getCarOwnerName() {
        return carOwnerName;
    }

    public void setCarOwnerName(String carOwnerName) {
        this.carOwnerName = carOwnerName;
    }

    public Integer getCarOwnerType() {
        return carOwnerType;
    }

    public void setCarOwnerType(Integer carOwnerType) {
        this.carOwnerType = carOwnerType;
    }

    public Integer getBindStatus() {
        return bindStatus;
    }

    public void setBindStatus(Integer bindStatus) {
        this.bindStatus = bindStatus;
    }

    public String getUnBindTimeStart() {
        return unBindTimeStart;
    }

    public void setUnBindTimeStart(String unBindTimeStart) {
        this.unBindTimeStart = unBindTimeStart;
    }

    public String getUnBindTimeEnd() {
        return unBindTimeEnd;
    }

    public void setUnBindTimeEnd(String unBindTimeEnd) {
        this.unBindTimeEnd = unBindTimeEnd;
    }

    public String getUnBindName() {
        return unBindName;
    }

    public void setUnBindName(String unBindName) {
        this.unBindName = unBindName;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getBindTimeStart() {
        return bindTimeStart;
    }

    public void setBindTimeStart(String bindTimeStart) {
        this.bindTimeStart = bindTimeStart;
    }

    public String getBindTimeEnd() {
        return bindTimeEnd;
    }

    public void setBindTimeEnd(String bindTimeEnd) {
        this.bindTimeEnd = bindTimeEnd;
    }

    public String getCarOwnerPhone() {
        return carOwnerPhone;
    }

    public void setCarOwnerPhone(String carOwnerPhone) {
        this.carOwnerPhone = carOwnerPhone;
    }

    public String getCarNum() {
        return carNum;
    }

    public void setCarNum(String carNum) {
        this.carNum = carNum;
    }

}
