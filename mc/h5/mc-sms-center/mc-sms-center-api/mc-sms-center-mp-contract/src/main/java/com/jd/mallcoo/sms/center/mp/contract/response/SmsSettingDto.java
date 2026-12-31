package com.jd.mallcoo.sms.center.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonSerialize;
import com.jd.mallcoo.sms.center.common.annotation.JsonEnum;
import com.jd.mallcoo.sms.center.common.enums.setting.ThirdPushMethodEnum;
import com.jd.mallcoo.sms.center.common.serialize.MyObjectSerialize;

/**
 * @author lxq
 * @date 2023-05-18
 */
@JsonSerialize(using = MyObjectSerialize.class)
public class SmsSettingDto extends  BaseSmsSettingDto {
    /**
     * 配置类型
     */
    @JsonProperty("SettingType")
    private  int  settingType;

    /**
     * 密码
     */
    @JsonProperty("Password")
    private String password;
    /**
     * 企业ID
     */
    @JsonProperty("CompanyID")
    private String companyId;
    /**
     * 接口基地址
     */
    @JsonProperty("BaseUrl")
    private String baseUrl;
    /**
     * 第三方接口数据
     */
    @JsonProperty("SmsNonstandard")
    private SmsNonstandardDto smsNonstandard;
    /**
     * 彩信支持类型
     */

    @JsonProperty("MMSFileType")
    private String mmsFileType;

    /**
     * 第三方推送结果方式
     */
    @JsonProperty("ThirdPushMethod")
    @JsonEnum
    private ThirdPushMethodEnum thirdPushMethod;
    /**
     * 推送方式为空，则不填写
     * 推送:我们提送的地址配置在第三方
     * 拉取:拉取结果 的第三方接口
     */
    @JsonProperty("ReportUrl")
    private  String reportUrl;

    public int getSettingType() {
        return settingType;
    }

    public void setSettingType(int settingType) {
        this.settingType = settingType;
    }

    public ThirdPushMethodEnum getThirdPushMethod() {
        return thirdPushMethod;
    }

    public void setThirdPushMethod(ThirdPushMethodEnum thirdPushMethod) {
        this.thirdPushMethod = thirdPushMethod;
    }

    public String getReportUrl() {
        return reportUrl;
    }

    public void setReportUrl(String reportUrl) {
        this.reportUrl = reportUrl;
    }

    public String getCompanyId() {
        return companyId;
    }

    public void setCompanyId(String companyId) {
        this.companyId = companyId;
    }

    public String getPassword() {
        return password;
    }

    public void setPassword(String password) {
        this.password = password;
    }

    public String getBaseUrl() {
        return baseUrl;
    }

    public void setBaseUrl(String baseUrl) {
        this.baseUrl = baseUrl;
    }

    public SmsNonstandardDto getSmsNonstandard() {
        return smsNonstandard;
    }

    public void setSmsNonstandard(SmsNonstandardDto smsNonstandard) {
        this.smsNonstandard = smsNonstandard;
    }

    public String getMmsFileType() {
        return mmsFileType;
    }

    public void setMmsFileType(String mmsFileType) {
        this.mmsFileType = mmsFileType;
    }
}
