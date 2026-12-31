package com.jd.mallcoo.custom.mp.contract.request.yidigang;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;

import com.jd.mallcoo.custom.common.enums.CarUserEnum;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Max;
import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;


public class SaveConfigRequest extends IdRequest {

    /**
     * 单次最大续租时长
     */
    @ApiModelProperty(value = "单次最大续租时长")
    @NotNull(message = "单次最大续租时长不能为空")
    @Min(0)
    private Integer durationMonth;

    /**
     * 每月解绑车牌次数
     */
    private Integer unbindTime;

//    /**
//     * 可以续租开始日
//     */
////    @ApiModelProperty(value = "可以续租开始日")
////    @NotNull(message = "可以续租开始日不能为空")
////    @Min(1)
////    @Max(31)
//    private Integer beginReletDay;
//
//    /**
//     * 可以续租结束日
//     */
////    @ApiModelProperty(value = "可以续租结束日")
////    @NotNull(message = "可以续租结束日不能为空")
////    @Min(1)
////    @Max(31)
//    private Integer endReletDay;

    /**
     * 月租车业务头图
     */
    @ApiModelProperty(value = "月租车业务头图")
    private String topPhoto;

//    @ApiModelProperty(value = "普通用户每月金额")
//    @NotNull(message = "普通用户每月金额不能为空")
//    private BigDecimal ordinaryUserMonthMoney;
//
//    @ApiModelProperty(value = "普通用户协议名称")
//    @NotBlank(message = "普通用户协议名称不能为空")
//    private String ordinaryUserAgreementName;
//
//    @ApiModelProperty(value = "普通用户协议管理")
//    @NotBlank(message = "普通用户协议管理不能为空")
//    private String ordinaryUserAgreementManager;
//
//    @NotBlank(message = "用户组不能为空")
//    private String ordinaryUserusergroupId;
//    private String ordinaryUserpmParkId;
//    private String ordinaryUsergroupName;





//
//
//
//
//
//    @ApiModelProperty(value = "内部员工每月金额")
//    @NotNull(message = "内部员工每月金额不能为空")
//    private BigDecimal internalUserMonthMoney;
//
//    @ApiModelProperty(value = "内部员工协议名称")
//    @NotBlank(message = "内部员工协议名称不能为空")
//    private String internalUserAgreementName;
//
//    @ApiModelProperty(value = "内部员工协议管理")
//    @NotBlank(message = "内部员工协议管理不能为空")
//    private String internalUserAgreementManager;
//
//    @NotBlank(message = "内部用户组不能为空")
//    private String internalUserusergroupId;
//    private String internalUserpmParkId;
//    private String internalUsergroupName;
//
//    @ApiModelProperty(value = "租户员工每月金额")
//    @NotNull(message = "租户员工每月金额不能为空")
//    private BigDecimal tenantUserMonthMoney;
//
//    @ApiModelProperty(value = "租户员工协议名称")
//    @NotBlank(message = "租户员工协议名称不能为空")
//    private String tenantUserAgreementName;
//
//    @ApiModelProperty(value = "租户员工协议管理")
//    @NotBlank(message = "租户员工协议管理不能为空")
//    private String tenantUserAgreementManager;
//
//    @NotBlank(message = "内部用户组不能为空")
//    private String tenantUserusergroupId;
//    private String tenantUserpmParkId;
//    private String tenantUsergroupName;

    /**
     * 公司id集合
     */
//    @ApiModelProperty(value = "公司id集合")
//    private List<String> internalUserCompanyIds;

    /**
     * 租车用户分类管理
     */
//    @ApiModelProperty(value = "租车用户分类管理")
//    private List<UserTypeManager> userTypeManagerList;

    @Override
    public String validate() {
        if (getMallID() == null) {
            return "请携带商场ID";
        }
//        if (endReletDay < beginReletDay) {
//            return "续租结束日不能大于续租开始日";
//        }
//        if (ordinaryUserMonthMoney.compareTo(BigDecimal.ZERO) <= 0){
//            return "普通用户每月金额必须大于0";
//        }
//        if (internalUserMonthMoney.compareTo(BigDecimal.ZERO) <= 0){
//            return "内部员工每月金额必须大于0";
//        }
//        if (tenantUserMonthMoney.compareTo(BigDecimal.ZERO) <= 0){
//            return "租户员工每月金额必须大于0";
//        }
//        List<String> groupids=new ArrayList<>(){{
//            add(internalUserusergroupId);
//            add(ordinaryUserusergroupId);
//            add(tenantUserusergroupId);
//        }};
//        if(groupids.stream().distinct().count()<3){
//            return "用户组不能重复";
//        }
        return null;
    }

    public Integer getUnbindTime() {
        return unbindTime;
    }

    public void setUnbindTime(Integer unbindTime) {
        this.unbindTime = unbindTime;
    }
    //    public void doList(){
//        UserTypeManager ordinaryUserTypeManager = new UserTypeManager();
//        ordinaryUserTypeManager.setUserType(CarUserEnum.ORDINARY_USER.getCode());
//        ordinaryUserTypeManager.setMonthMoney(this.ordinaryUserMonthMoney);
//        ordinaryUserTypeManager.setAgreementName(this.ordinaryUserAgreementName);
//        ordinaryUserTypeManager.setAgreementManager(this.ordinaryUserAgreementManager);
//        ordinaryUserTypeManager.setUsergroupId(this.ordinaryUserusergroupId);
//        ordinaryUserTypeManager.setPmParkId(this.ordinaryUserpmParkId);
//        ordinaryUserTypeManager.setGroupName(this.ordinaryUsergroupName);
//
//        UserTypeManager internalUserTypeManager = new UserTypeManager();
//        internalUserTypeManager.setUserType(CarUserEnum.INTERNAL_USER.getCode());
//        internalUserTypeManager.setMonthMoney(this.internalUserMonthMoney);
//        internalUserTypeManager.setAgreementName(this.internalUserAgreementName);
//        internalUserTypeManager.setAgreementManager(this.internalUserAgreementManager);
//        internalUserTypeManager.setCompanyIds(this.internalUserCompanyIds);
//        internalUserTypeManager.setUsergroupId(this.internalUserusergroupId);
//        internalUserTypeManager.setPmParkId(this.internalUserpmParkId);
//        internalUserTypeManager.setGroupName(this.internalUsergroupName);
//
//        UserTypeManager tenantUserTypeManager = new UserTypeManager();
//        tenantUserTypeManager.setUserType(CarUserEnum.TENANT_USER.getCode());
//        tenantUserTypeManager.setMonthMoney(this.tenantUserMonthMoney);
//        tenantUserTypeManager.setAgreementName(this.tenantUserAgreementName);
//        tenantUserTypeManager.setAgreementManager(this.tenantUserAgreementManager);
//        tenantUserTypeManager.setUsergroupId(this.tenantUserusergroupId);
//        tenantUserTypeManager.setPmParkId(this.tenantUserpmParkId);
//        tenantUserTypeManager.setGroupName(this.tenantUsergroupName);
//        ArrayList<UserTypeManager> list = new ArrayList<>();
//        list.add(ordinaryUserTypeManager);
//        list.add(internalUserTypeManager);
//        list.add(tenantUserTypeManager);
//        this.userTypeManagerList = list;
//    }

//    public List<String> getInternalUserCompanyIds() {
//        return internalUserCompanyIds;
//    }
//
//    public void setInternalUserCompanyIds(List<String> internalUserCompanyIds) {
//        this.internalUserCompanyIds = internalUserCompanyIds;
//    }

//    public BigDecimal getTenantUserMonthMoney() {
//        return tenantUserMonthMoney;
//    }
//
//    public BigDecimal getInternalUserMonthMoney() {
//        return internalUserMonthMoney;
//    }
//
//    public void setInternalUserMonthMoney(BigDecimal internalUserMonthMoney) {
//        this.internalUserMonthMoney = internalUserMonthMoney;
//    }
//
//    public void setTenantUserMonthMoney(BigDecimal tenantUserMonthMoney) {
//        this.tenantUserMonthMoney = tenantUserMonthMoney;
//    }
//
//    public BigDecimal getOrdinaryUserMonthMoney() {
//        return ordinaryUserMonthMoney;
//    }
//
//    public void setOrdinaryUserMonthMoney(BigDecimal ordinaryUserMonthMoney) {
//        this.ordinaryUserMonthMoney = ordinaryUserMonthMoney;
//    }
//
//    public String getOrdinaryUserAgreementName() {
//        return ordinaryUserAgreementName;
//    }
//
//    public void setOrdinaryUserAgreementName(String ordinaryUserAgreementName) {
//        this.ordinaryUserAgreementName = ordinaryUserAgreementName;
//    }
//
//    public String getOrdinaryUserAgreementManager() {
//        return ordinaryUserAgreementManager;
//    }
//
//    public void setOrdinaryUserAgreementManager(String ordinaryUserAgreementManager) {
//        this.ordinaryUserAgreementManager = ordinaryUserAgreementManager;
//    }
//
//    public String getInternalUserAgreementName() {
//        return internalUserAgreementName;
//    }
//
//    public void setInternalUserAgreementName(String internalUserAgreementName) {
//        this.internalUserAgreementName = internalUserAgreementName;
//    }
//
//    public String getInternalUserAgreementManager() {
//        return internalUserAgreementManager;
//    }
//
//    public void setInternalUserAgreementManager(String internalUserAgreementManager) {
//        this.internalUserAgreementManager = internalUserAgreementManager;
//    }
//
//    public String getTenantUserAgreementName() {
//        return tenantUserAgreementName;
//    }
//
//    public void setTenantUserAgreementName(String tenantUserAgreementName) {
//        this.tenantUserAgreementName = tenantUserAgreementName;
//    }
//
//    public String getTenantUserAgreementManager() {
//        return tenantUserAgreementManager;
//    }
//
//    public void setTenantUserAgreementManager(String tenantUserAgreementManager) {
//        this.tenantUserAgreementManager = tenantUserAgreementManager;
//    }
//
//    public Integer getDurationMonth() {
//        return durationMonth;
//    }
//
//    public void setDurationMonth(Integer durationMonth) {
//        this.durationMonth = durationMonth;
//    }
//
//    public Integer getBeginReletDay() {
//        return beginReletDay;
//    }
//
//    public void setBeginReletDay(Integer beginReletDay) {
//        this.beginReletDay = beginReletDay;
//    }
//
//    public Integer getEndReletDay() {
//        return endReletDay;
//    }
//
//    public void setEndReletDay(Integer endReletDay) {
//        this.endReletDay = endReletDay;
//    }
//
//    public String getTopPhoto() {
//        return topPhoto;
//    }
//
//    public void setTopPhoto(String topPhoto) {
//        this.topPhoto = topPhoto;
//    }

//    public List<UserTypeManager> getUserTypeManagerList() {
//        return userTypeManagerList;
//    }

//    public void setUserTypeManagerList(List<UserTypeManager> userTypeManagerList) {
//        this.userTypeManagerList = userTypeManagerList;
//    }

//    public String getOrdinaryUserusergroupId() {
//        return ordinaryUserusergroupId;
//    }
//
//    public void setOrdinaryUserusergroupId(String ordinaryUserusergroupId) {
//        this.ordinaryUserusergroupId = ordinaryUserusergroupId;
//    }
//
//    public String getOrdinaryUserpmParkId() {
//        return ordinaryUserpmParkId;
//    }
//
//    public void setOrdinaryUserpmParkId(String ordinaryUserpmParkId) {
//        this.ordinaryUserpmParkId = ordinaryUserpmParkId;
//    }
//
//    public String getOrdinaryUsergroupName() {
//        return ordinaryUsergroupName;
//    }
//
//    public void setOrdinaryUsergroupName(String ordinaryUsergroupName) {
//        this.ordinaryUsergroupName = ordinaryUsergroupName;
//    }
//
//    public String getInternalUserusergroupId() {
//        return internalUserusergroupId;
//    }
//
//    public void setInternalUserusergroupId(String internalUserusergroupId) {
//        this.internalUserusergroupId = internalUserusergroupId;
//    }
//
//    public String getInternalUserpmParkId() {
//        return internalUserpmParkId;
//    }
//
//    public void setInternalUserpmParkId(String internalUserpmParkId) {
//        this.internalUserpmParkId = internalUserpmParkId;
//    }
//
//    public String getInternalUsergroupName() {
//        return internalUsergroupName;
//    }
//
//    public void setInternalUsergroupName(String internalUsergroupName) {
//        this.internalUsergroupName = internalUsergroupName;
//    }
//
//    public String getTenantUserusergroupId() {
//        return tenantUserusergroupId;
//    }
//
//    public void setTenantUserusergroupId(String tenantUserusergroupId) {
//        this.tenantUserusergroupId = tenantUserusergroupId;
//    }
//
//    public String getTenantUserpmParkId() {
//        return tenantUserpmParkId;
//    }
//
//    public void setTenantUserpmParkId(String tenantUserpmParkId) {
//        this.tenantUserpmParkId = tenantUserpmParkId;
//    }
//
//    public String getTenantUsergroupName() {
//        return tenantUsergroupName;
//    }
//
//    public void setTenantUsergroupName(String tenantUsergroupName) {
//        this.tenantUsergroupName = tenantUsergroupName;
//    }

    public Integer getDurationMonth() {
        return durationMonth;
    }

    public void setDurationMonth(Integer durationMonth) {
        this.durationMonth = durationMonth;
    }

    public String getTopPhoto() {
        return topPhoto;
    }

    public void setTopPhoto(String topPhoto) {
        this.topPhoto = topPhoto;
    }
}
