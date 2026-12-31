package com.jd.mallcoo.open.api.web.model.facial.param.v2;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 绑定人脸与用户关系参数 V2
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class BindUserFaceParamV2 {

    /**
     * 类型（1:绑定|2:解绑）
     */
    @JsonProperty("Type")
    private Integer type;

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

    /**
     * 用户手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 用户信息
     */
    @JsonProperty("UserInfo")
    private String userInfo;
}
