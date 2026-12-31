package com.jd.mallcoo.mp.mp.contract.response.page;

import com.fasterxml.jackson.annotation.JsonInclude;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 旧版页面接口统一响应信封
 * 对齐 .NET 旧版 Json(new {success, err, data}) 结构，字段名小写（前端 JS 直接读 res.success/res.err/res.data）。
 *
 * @param <T> data 类型
 */
@Data
@Schema(description = "旧版页面接口响应")
@JsonInclude(JsonInclude.Include.ALWAYS)
public class LegacyResponse<T> {

    @Schema(description = "是否成功")
    @JsonProperty("success")
    private Boolean success;

    @Schema(description = "错误信息")
    @JsonProperty("err")
    private String err;

    @Schema(description = "返回数据")
    @JsonProperty("data")
    private T data;

    public LegacyResponse() {
    }

    public LegacyResponse(Boolean success, String err, T data) {
        this.success = success;
        this.err = err;
        this.data = data;
    }

    public static <T> LegacyResponse<T> success(T data) {
        return new LegacyResponse<>(true, "", data);
    }

    public static <T> LegacyResponse<T> success() {
        return new LegacyResponse<>(true, "", null);
    }

    public static <T> LegacyResponse<T> fail(String err) {
        return new LegacyResponse<>(false, err, null);
    }
}
