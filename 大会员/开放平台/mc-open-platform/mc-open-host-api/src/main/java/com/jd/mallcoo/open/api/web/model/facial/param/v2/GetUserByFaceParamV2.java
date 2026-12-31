package com.jd.mallcoo.open.api.web.model.facial.param.v2;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 通过人脸获取用户信息参数 V2
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetUserByFaceParamV2 {

    /**
     * FaceID(厂商对该人脸的唯一编号)
     */
    @JsonProperty("FaceID")
    private String faceID;

    /**
     * 人脸图片
     */
    @JsonProperty("FaceImg")
    private String faceImg;

    /**
     * 供应商编号
     */
    @JsonProperty("VendorID")
    private Integer vendorID;
}
