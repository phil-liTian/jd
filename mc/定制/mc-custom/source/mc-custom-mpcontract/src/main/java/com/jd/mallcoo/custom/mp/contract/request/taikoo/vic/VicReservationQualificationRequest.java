package com.jd.mallcoo.custom.mp.contract.request.taikoo.vic;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 太古汇VIC查询预约资格请求
 * <p>
 * 用于检查指定用户在指定商场是否具备VIC预约资格，
 * 系统会根据用户等级、积分、历史预约记录等信息进行综合判断
 * </p>
 * 
 * @author penghaiqing3
 * @date 2025/10/10
 * @version 1.0
 */
public class VicReservationQualificationRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "用户ID", required = true, example = "12345")
    private Long userId;

    @ApiModelProperty(value = "用户手机号或卡号", required = true, example = "13800138000")
    private String searchKey;

    // Getter and Setter methods
    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getSearchKey() {
        return searchKey;
    }

    public void setSearchKey(String mobile) {
        this.searchKey = mobile;
    }
}