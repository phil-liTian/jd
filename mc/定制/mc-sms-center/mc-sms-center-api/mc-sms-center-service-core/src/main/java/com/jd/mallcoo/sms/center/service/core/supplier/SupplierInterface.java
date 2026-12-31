package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.contract.request.CreateMMSTemplateRequest;
import com.jd.mallcoo.sms.center.service.contract.request.FindMMSTemplateStatusRequest;
import com.jd.mallcoo.sms.center.service.contract.request.HttpReturn;
import com.jd.mallcoo.sms.center.service.contract.request.MMSV2Request;
import com.jd.mallcoo.sms.center.service.contract.response.CreateMMSTemplateResult;
import com.jd.mallcoo.sms.center.service.contract.response.FindMMSTemplateStatusResult;
import com.jd.mallcoo.sms.center.service.contract.response.MMSV2SendResult;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;

/**
 * @author liuxiaoqing45
 * @date 2023-07-27
 */
public interface SupplierInterface {

    //region 普通短信
    /**
     * 获取放松
     * @param smsSetting
     * @return
     */
    void connect(HttpHelper http,SmsSetting smsSetting,String content,String mobile);
    //endregion
    /**
     * 获取返回值
     */
    HttpReturn receiveResponse(HttpReturn ret,SmsSetting smsSetting);

    /**
     *执行request
     */
    HttpReturn sendRequest(HttpHelper http,HttpReturn ret);

    //region 视频彩信
    /**
     * 创建视频彩信模板
     * @param smsSetting
     * @param request
     * @return
     */
    void createMMSTemplateConnect(SmsSetting smsSetting,HttpHelper http, CreateMMSTemplateRequest request);

    /**
     * 更新创建模板的返回值
     */
    CreateMMSTemplateResult getCreateMMSTemplateResult(HttpReturn ret);

    /**
     * 创建获取模板状态连接
     * @param smsSetting
     * @param http
     * @param request
     */
    void findMMSTemplateConnect(SmsSetting smsSetting,HttpHelper http, FindMMSTemplateStatusRequest request);

    /**
     * 更新创建模板的返回值
     */
    FindMMSTemplateStatusResult getFindMMSTemplateResult(HttpReturn ret);

    /**
     *
     * @param smsSetting
     * @param request
     */
    void sendMMSConnect(SmsSetting smsSetting,HttpHelper http, MMSV2Request request);

    /**
     *
     * @param ret
     */
    MMSV2SendResult getSendMMSResult(HttpReturn ret);
    //endregion
    //region 手机号处理
    /**
     * 获取放松
     * @param mobile
     * @return
     */
    String getMobile(String mobile);
    //endregion
}
