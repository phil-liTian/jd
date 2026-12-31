package com.jd.mallcoo.sms.center.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.Map;

/**
 * @author lxq
 * @date 2023-06-05
 */
public class VideoMMSMobileAndParameterRequest {
    /// <summary>
    /// 手机号
    /// </summary>
    @JsonProperty("Mobile")
    @ApiModelProperty(value = "手机号",name = "Mobile")
    private String mobile ;
    ///// <summary>
    ///// 参数
    ///// 个性化参数，数组形式，类型参见创建模板接口中Attachments描述。模板中的个性化参数$p0，$p1 ...... $p9按数组顺序一一对应。
    ///// </summary>
    //public List<VideoMMSAttachmentsModel> Parameter { get; set; }
    /**
     * 参数
     * 个性化参数，数组形式，类型参见创建模板接口中Attachments描述。模板中的个性化参数$p0，$p1 ...... $p9按数组顺序一一对应。
     */
    @JsonProperty("Parameter")
    @ApiModelProperty(value = "参数:个性化参数，数组形式，类型参见创建模板接口中Attachments描述。模板中的个性化参数$p0，$p1 ...... $p9按数组顺序一一对应。",name = "Parameter")
    private Map<String, Object> parameter ;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Map<String, Object> getParameter() {
        return parameter;
    }

    public void setParameter(Map<String, Object> parameter) {
        this.parameter = parameter;
    }
}
