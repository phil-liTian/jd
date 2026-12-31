package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

/**
 * 查询后台发券模板接口返回结果
 */
@Data
@Schema(description = "查询后台发券模板接口返回结果")
public class GetMPPutInCouponRuleModel {

    /**
     * 标题
     */
    @Schema(description = "标题")
    private String title;

    /**
     * 备注
     */
    @Schema(description = "备注")
    private String desc;

    /**
     * 券模板投放信息集合
     */
    @Schema(description = "券模板投放信息集合")
    private List<GetMPPutInCouponRuleModel_PutInCouponInfo> putInCouponInfoList;

    /**
     * 是否允许修改
     */
    @Schema(description = "是否允许修改")
    private Boolean isUpdate;

    /**
     * 默认构造函数
     */
    public GetMPPutInCouponRuleModel() {
        this.putInCouponInfoList = new ArrayList<>();
    }

}
