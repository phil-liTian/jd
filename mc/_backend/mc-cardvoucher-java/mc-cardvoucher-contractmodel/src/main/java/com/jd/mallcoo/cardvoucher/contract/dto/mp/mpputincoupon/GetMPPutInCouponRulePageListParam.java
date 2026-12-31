package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 后台发券模板分页查询接口参数
 */
@Data
@Schema(description = "后台发券模板分页查询接口参数")
public class GetMPPutInCouponRulePageListParam {

    private static final long serialVersionUID = 1L;

    @Schema(description = "数量")
    private Integer pageSize;

    @Schema(description = "页数")
    private Integer pageIndex;

    /**
     * 券名称
     */
    @JsonProperty("CouponName")
    @Schema(description = "券名称")
    private String couponName;

    /**
     * 券编号
     */
    @JsonProperty("CouponRuleNo")
    @Schema(description = "券编号")
    private String couponRuleNo;

    /**
     * 标题
     */
    @JsonProperty("Title")
    @Schema(description = "标题")
    private String title;

    /**
     * 投放状态
     *
     * <p>枚举类型: MPPutInState</p>
     */
    @JsonProperty("PutInState")
    @Schema(description = "投放状态")
    private Integer putInState;

    /**
     * 卡券推送类型（后台发券的渠道分类）
     *
     * <p>枚举类型: MpPutInCouponType</p>
     */
    @JsonProperty("ThirdType")
    @Schema(description = "卡券推送类型（后台发券的渠道分类）")
    private Integer thirdType = 0;

    /**
     * 投放结束时间[开始]
     */
    @JsonProperty("PutInTimeEnd_Begin")
    @Schema(description = "投放结束时间[开始]")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime putInTimeEndBegin;

    /**
     * 投放结束时间[结束]
     */
    @JsonProperty("PutInTimeEnd_End")
    @Schema(description = "投放结束时间[结束]")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime putInTimeEndEnd;

    public Integer getPutInState() {
        if (putInState == null) {
            return 0;
        }
        return putInState;
    }

    public void setPutInState(Integer putInState) {
        this.putInState = putInState;
    }

    public Integer getThirdType() {
        if (thirdType == null) {
            return 0;
        }
        return thirdType;
    }

    public void setThirdType(Integer thirdType) {
        this.thirdType = thirdType;
    }
}
