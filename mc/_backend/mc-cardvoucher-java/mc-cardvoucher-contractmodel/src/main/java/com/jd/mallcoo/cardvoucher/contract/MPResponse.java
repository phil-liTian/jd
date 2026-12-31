package com.jd.mallcoo.cardvoucher.contract;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.model.CardVoucherPageModel;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 后台接口结果返回（带数据）
 *
 * @param <T> 数据类型
 */
@Data
@Schema(description = "后台接口结果返回（带数据）")
public class MPResponse<T> {

    private static final long serialVersionUID = 1L;

    /**
     * 返回代码
     */
    @JsonProperty("Code")
    @Schema(description = "返回代码")
    private int code;

    /**
     * 返回描述
     */
    @JsonProperty("Message")
    @Schema(description = "返回描述")
    private String message;

    /**
     * 返回数据
     */
    @JsonProperty("Data")
    @Schema(description = "返回数据")
    private T data;

    /**
     * 当前条件下数据的数量
     */
    @JsonProperty("Count")
    @Schema(description = "当前条件下数据的数量")
    private Long count;

    /**
     * 分页信息
     */
    @JsonProperty("Page")
    @Schema(description = "分页信息")
    private String page;

    public MPResponse() {
    }

    public MPResponse(int code, String message) {
        this.code = code;
        this.message = message;
    }

    public MPResponse(T data, int code, String message, Long count) {
        this.code = code;
        this.message = message;
        this.data = data;
        this.count = count;
    }

    public static <T> MPResponse success(T data, Long count) {
        return new MPResponse(data, 1, "成功", count);
    }

    public static <T> MPResponse fail(String message) {
        return new MPResponse(null, Code.Failure.getCode(), message, null);
    }
}
