package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.employee;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2025-04-07
 */
@Document(collection = "XTDEmployeeReceiveCouponRecord")
public class EmployeeReceiveCouponRecord extends BaseIDEntity {
    /**
     *用户id
     */
    @Field("UserId")
    private long userId;
    /**
     * 领取人的手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 员工工号
     */
    @Field("WorkNumber")
    private  String workNumber;

    /**
     * 身份证后六位
     */
    @Field("IDCardLastSixDigits")
    private String  idCardLastSixDigits;
    /**
     * 是否成功
     */
    @Field("IsSuccess")
    private  boolean hasSuccess;
    /**
     * 备注
     */
    @Field("Remarks")
    private String remarks;

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getWorkNumber() {
        return workNumber;
    }

    public void setWorkNumber(String workNumber) {
        this.workNumber = workNumber;
    }

    public String getIdCardLastSixDigits() {
        return idCardLastSixDigits;
    }

    public void setIdCardLastSixDigits(String idCardLastSixDigits) {
        this.idCardLastSixDigits = idCardLastSixDigits;
    }

    public boolean isHasSuccess() {
        return hasSuccess;
    }

    public void setHasSuccess(boolean hasSuccess) {
        this.hasSuccess = hasSuccess;
    }
}
