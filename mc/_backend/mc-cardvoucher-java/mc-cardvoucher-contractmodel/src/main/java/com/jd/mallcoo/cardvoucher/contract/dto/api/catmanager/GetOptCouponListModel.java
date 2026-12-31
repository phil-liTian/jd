package com.jd.mallcoo.cardvoucher.contract.dto.api.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

/**
 * 选择的券列表
 */
@Data
@Schema(description = "选择的券列表")
public class GetOptCouponListModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 冻结表ID
     */
    @JsonProperty("FreezeID")
    @Schema(description = "冻结表ID")
    private Long freezeID;

    /**
     * 选择的券记录
     */
    @JsonProperty("CouponRecordList")
    @Schema(description = "选择的券记录")
    private List<SelCouponRecord> couponRecordList;

    /**
     * 构造函数
     */
    public GetOptCouponListModel() {
        this.couponRecordList = new ArrayList<>();
    }

    /**
     * 选择的券记录
     */
    @Data
    @Schema(description = "选择的券记录")
    public static class SelCouponRecord implements Serializable {

        private static final long serialVersionUID = 1L;

        /**
         * 投放ID
         */
        @JsonProperty("PICMID")
        @Schema(description = "投放ID")
        private Long picmid;

        /**
         * 券模板ID
         */
        @JsonProperty("CVRID")
        @Schema(description = "券模板ID")
        private Long cvrid;

        /**
         * 券模板名称
         */
        @JsonProperty("CVRName")
        @Schema(description = "券模板名称")
        private String cvrName;

        /**
         * 卡券类型
         */
        @JsonProperty("Type")
        @Schema(description = "卡券类型")
        private CardVoucherType type;

        /**
         * 券选择张数量
         */
        @JsonProperty("PutCount")
        @Schema(description = "券选择张数量")
        private Integer putCount;

        /**
         * 券有效期
         */
        @JsonProperty("CouponDesc")
        @Schema(description = "券有效期")
        private String couponDesc;
    }
}
