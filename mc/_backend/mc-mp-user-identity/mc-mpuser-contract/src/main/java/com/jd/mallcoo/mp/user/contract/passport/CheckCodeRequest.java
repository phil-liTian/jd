package com.jd.mallcoo.mp.user.contract.passport;

import com.jd.mallcoo.framework.validators.annotation.InList;
import com.jd.mallcoo.framework.validators.annotation.IsMobile;
import lombok.Data;
import org.hibernate.validator.constraints.Range;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;

/**
 * VerSMSCode
 *
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/18 16:14
 */
@Data
public class CheckCodeRequest extends CheckRequest {

    /**
     * 商场id
     */
    @Min(value = 1, message = "商场id必须大于0")
    private Long mallID;

    /**
     * 手机号
     */
    @NotBlank
    @IsMobile
    private String mobile;

    @NotBlank
    private String vCode;

    /**
     * 短信类别 SmsEnum
     */
    @Range(min = 1, max = 8, message = "短信类别错误")
    private int smsType;

    /**
     * OauthID(OpenID)
     */
    private String oauthId;

    /**
     * 平台类型
     */
    @Range(min = 1, max = 9, message = "平台类型错误")
    private int snsType;

    /**
     * 图形验 Keyword
     */
    private String keyword;

    /**
     * 登录、注册、完善手机等 MobileEnum
     */
    @Range(min = 1, max = 6, message = "手机类别错误")
    private int scene;

    /**
     * 类型，短信：1,图形：2
     */
    @InList(value = {1, 2}, message = "类型错误")
    private int graphicType;

    /**
     * 图形验证码
     */
    private String graphicVCode;


}
