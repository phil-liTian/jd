package com.jd.mallcoo.mp.mp.contract.response.service;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取汉字拼音响应DTO
 * 对应 .NET ServiceController.GetPinYin
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取汉字拼音响应")
public class GetPinYinResponse {

    @JsonProperty("Pinyin")
    @Schema(description = "拼音结果")
    private String pinyin;

    public GetPinYinResponse() {
    }

    public GetPinYinResponse(String pinyin) {
        this.pinyin = pinyin;
    }

    public static GetPinYinResponse of(String pinyin) {
        return new GetPinYinResponse(pinyin);
    }
}
