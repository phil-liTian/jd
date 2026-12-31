package com.jd.mallcoo.custom.contract.request.brand;

import com.jd.mallcoo.custom.common.utils.otm.ObjToMapAnnotation;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;
import com.jdd.mallcoo.user.login.BaseRequest;

import java.util.List;

public class BrandBaseRequest extends BaseRequest implements ICustomValidate
{
    // 时间戳(毫秒)
    @ObjToMapAnnotation(key = "utc_timestamp")
    private String utc_timestamp;

    // 版本号
    @ObjToMapAnnotation(key = "version")
    private String version;

    // 字符串编码
    @ObjToMapAnnotation(key = "charset")
    private String charset;

    // 接口全限定名
    @ObjToMapAnnotation(key = "method")
    private String method;

    // 签名
    @ObjToMapAnnotation(key = "sign")
    private String sign;

    // 签名类型
    @ObjToMapAnnotation(key = "sign_type")
    private String sign_type;

    // 应用id
    @ObjToMapAnnotation(key = "app_id")
    private String app_id;

    // 请求业务体
    @ObjToMapAnnotation(key = "biz_content")
    private String biz_content;

    @Override
    public String validate() {
        return null;
    }

    public String getUtc_timestamp() {
        return utc_timestamp;
    }

    public void setUtc_timestamp(String utc_timestamp) {
        this.utc_timestamp = utc_timestamp;
    }

    public String getVersion() {
        return version;
    }

    public void setVersion(String version) {
        this.version = version;
    }

    public String getCharset() {
        return charset;
    }

    public void setCharset(String charset) {
        this.charset = charset;
    }

    public String getMethod() {
        return method;
    }

    public void setMethod(String method) {
        this.method = method;
    }

    public String getSign() {
        return sign;
    }

    public void setSign(String sign) {
        this.sign = sign;
    }

    public String getSign_type() {
        return sign_type;
    }

    public void setSign_type(String sign_type) {
        this.sign_type = sign_type;
    }

    public String getApp_id() {
        return app_id;
    }

    public void setApp_id(String app_id) {
        this.app_id = app_id;
    }

    public String getBiz_content() {
        return biz_content;
    }

    public void setBiz_content(String biz_content) {
        this.biz_content = biz_content;
    }
}



