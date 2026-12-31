package com.jd.mallcoo.cardvoucher.contract.dto.openapi.coupon.param;

import com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam;
import com.jd.mallcoo.cardvoucher.contract.dto.openapi.coupon.entity.GetCouponUserInfo;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

/**
 * [多券领取接口]参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "多券领取接口参数")
public class GetMultiCouponParam extends BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 用户信息集合
     */
    @Schema(description = "用户信息集合")
    @JsonProperty("UserList")
    private List<GetCouponUserInfo> userList;

    /**
     * 领取平台
     *
     * <p>枚举类型: CouponChangePlatform</p>
     * <p>枚举值: 0-无意义的, 1-C端, 2-后台, 3-系统, 4-其它</p>
     */
    @Schema(description = "领取平台")
    @JsonProperty("ChangePlatform")
    private Integer changePlatform;

    /**
     * 默认构造函数
     */
    public GetMultiCouponParam() {
        this.userList = new ArrayList<>();
    }
}
