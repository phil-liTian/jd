package com.jd.mallcoo.mp.mp.contract.response.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 电话信息DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "电话信息")
public class TelPhoneDto {

    @JsonProperty("Phone")
    @Schema(description = "电话号码")
    private String phone;

    @JsonProperty("PhoneRemark")
    @Schema(description = "电话备注")
    private String phoneRemark;

    public TelPhoneDto() {
    }

    public TelPhoneDto(String phone) {
        this.phone = phone;
    }

    public TelPhoneDto(String phone, String phoneRemark) {
        this.phone = phone;
        this.phoneRemark = phoneRemark;
    }
}
