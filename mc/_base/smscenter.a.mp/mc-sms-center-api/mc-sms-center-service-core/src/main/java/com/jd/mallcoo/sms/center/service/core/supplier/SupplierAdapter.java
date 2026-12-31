package com.jd.mallcoo.sms.center.service.core.supplier;

import cn.hutool.extra.spring.SpringUtil;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.StringUtil;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.contract.request.*;
import com.jd.mallcoo.sms.center.service.contract.response.CreateMMSTemplateResult;
import com.jd.mallcoo.sms.center.service.contract.response.FindMMSTemplateStatusResult;
import com.jd.mallcoo.sms.center.service.contract.response.MMSV2Response;
import com.jd.mallcoo.sms.center.service.contract.response.MMSV2SendResult;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import com.jd.mallcoo.sms.center.service.core.Utils.McHttpHelper;
import org.apache.commons.lang3.StringUtils;

import java.text.MessageFormat;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2023-07-27
 */
public class SupplierAdapter {
    private  Map<String, String> supplierBean= new ConcurrentHashMap<>(){
        {
            put("阿里","aLiSupplier");
            put("纳客宝","nKBSupplier");
            put("奥克斯AUX","auxSupplier");
            put("ZSSMS","zssmsSupplier");
            put("助通","zhuTongSupplier");
            put("软通动力","rtSupplier");
            put("百度","baiduSupplier");
            put("联麓","lianLuSupplier");
            put("梦网平台","mengWangSupplier");
            put("9527","nineFiveTwoSevenSupplier");
            put("快加易","kuaiJiaYiSupplier");
            put("优讯通_国际","YouXunTongSupplier");
            put("火山引擎","volcengineSupplier");
            put("北京国贸商城","BeiJingGuoMaoSupplier");
            put("创蓝","ChuangLanSupplier");
            put("壹通道","YiTDSupplier");
            put("京东短信云","MallCooSupplier");
            put("通信云","MallCooOpenSupplier");
            //put("招商局_告警","ZhaoShangSupplier");
        }
    };

    private Map<String,String> MMSSupplierBean=new ConcurrentHashMap<>(){
        {
            put("优讯通", "YouXunTongSupplier");
            put("创蓝", "ChuangLanSupplier");
            put("上海地阳实业","DiYangSupplier");
            put("商信通","ShangXinTongSupplier");
            put("京东短信云","MallCooSupplier");
            put("通信云","MallCooOpenSupplier");
        }
    };
    private SupplierInterface supplier;
    /**
     * 手机号
     */
    private String mobile;
    /**
     * 原始手机号
     */
    private String originalMobile;
    /**
     * 内容
     */
    private String content;
    /**
     * 配置
     */
    private SmsSetting smsSetting;
    /**
     *
     * http
     */
    public HttpHelper http;

    /**
     * 返回值
     */
    public HttpReturn ret;

    //region 普通短信
    public SupplierAdapter(SmsSetting smsSetting, String mobile, String content, List<String> mobiles) {
        try {
            if(StringUtils.isEmpty(smsSetting.getSupplier())){
                this.supplier = SpringUtil.getBean("defaultSupplier");
            }else {
                if (supplierBean.containsKey(smsSetting.getSupplier())) {
                    this.supplier = SpringUtil.getBean(supplierBean.get(smsSetting.getSupplier()));
                } else {
                    this.supplier = SpringUtil.getBean("defaultSupplier");
                }
            }
        } catch (Exception ex) {
            throw new AllowException(ex.getMessage());
        }
        this.smsSetting = smsSetting;
        this.mobile = this.supplier.getMobile(mobile);
        this.content = content;
        //region 初始化HttpHelper
        HttpHelper http ;
        http=new McHttpHelper();
        if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getHttpEncoding())) {
            http.encoding = smsSetting.getSmsNonstandard().getHttpEncoding();
        }
        if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentType())) {
            http.contentType = smsSetting.getSmsNonstandard().getContentType();
        }
        if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getUserAgent())) {
            if (smsSetting.getSmsNonstandard().getUserAgent().equals("空")) {
                http.userAgent = null;
            } else {
                http.userAgent = smsSetting.getSmsNonstandard().getUserAgent();
            }
        }
        http.url = StringUtil.TrimEnd(smsSetting.getBaseUrl()," ") ;
        http.smsInterfaceType = smsSetting.getSmsNonstandard().getSmsInterfaceType();
        http.data = StringUtils.isEmpty(smsSetting.getSmsNonstandard().getWebServiceTemplate()) ? "" : smsSetting.getSmsNonstandard().getWebServiceTemplate();
        if(!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getHeaders())){
            http.headers=new ArrayList<>(Arrays.asList(smsSetting.getSmsNonstandard().getHeaders().split(",")));
        }
        this.http=http;
        //endregion
        //region 初始化ret
        this.ret = new HttpReturn(smsSetting.getSmsNonstandard().getSmsInterfaceType().getDesc(), smsSetting.getBaseUrl(), content, smsSetting.getMallId(), mobile);
        //endregion
    }

    public HttpReturn makeRequest() {
        supplier.connect(this.http,this.smsSetting, this.content,this.mobile); // 首先连接接口供应商
        var result=supplier.sendRequest(this.http,this.ret);
        if(!result.isHasException()){
            result= supplier.receiveResponse(this.ret,this.smsSetting);
        }
        return result;
    }
    //endregion

    //region 视频彩信

    //region 创建模板
    /**
     * 创建模板
     * @param smsSetting
     * @param request
     * @return
     */
    public SupplierAdapter(SmsSetting smsSetting, CreateMMSTemplateRequest request) {
        try {
            if(StringUtils.isEmpty(smsSetting.getSupplier())){
                throw new AllowException(0,"该项目不支持视频彩信");
            }else{
                this.smsSetting = smsSetting;
                this.supplier = SpringUtil.getBean(MMSSupplierBean.get(smsSetting.getSupplier()));
                //region 初始化HttpHelper
                var http = new McHttpHelper();
                if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getHttpEncoding())) {
                    http.encoding = smsSetting.getSmsNonstandard().getHttpEncoding();
                }
                if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentType())) {
                    http.contentType = smsSetting.getSmsNonstandard().getContentType();
                }
                if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getUserAgent())) {
                    if (smsSetting.getSmsNonstandard().getUserAgent().equals("空")) {
                        http.userAgent = null;
                    } else {
                        http.userAgent = smsSetting.getSmsNonstandard().getUserAgent();
                    }
                }
                http.url = StringUtil.TrimEnd(smsSetting.getBaseUrl()," ") ;
                http.smsInterfaceType = smsSetting.getSmsNonstandard().getSmsInterfaceType();
                http.data = StringUtils.isEmpty(smsSetting.getSmsNonstandard().getWebServiceTemplate()) ? "" : smsSetting.getSmsNonstandard().getWebServiceTemplate();
                if(!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getHeaders())){
                    http.headers=new ArrayList<>(Arrays.asList(smsSetting.getSmsNonstandard().getHeaders().split(",")));
                }
                this.http=http;
                //endregion
                //region 初始化ret
                this.ret = new HttpReturn(smsSetting.getSmsNonstandard().getSmsInterfaceType().getDesc(),
                        smsSetting.getBaseUrl(), "", smsSetting.getMallId(), "创建模板");
                //endregion
                supplier.createMMSTemplateConnect(smsSetting,this.http,request);// 连接接口供应商
            }
        } catch (Exception ex) {
            throw new AllowException(ex.getMessage());
        }
    }

    /**
     *创建模板
     * @return
     */
    public HttpReturn createMMSTemplate() {
        var result=supplier.sendRequest(this.http,this.ret);
        if(!result.isHasException()){
            result= supplier.receiveResponse(this.ret,this.smsSetting);
        }
        return result;
    }

    /**
     * 获取创建模板返回值
     * @return
     */
    public MMSV2Response<CreateMMSTemplateResult> getCreateMMSTemplateResult(){
       if(ret.isHasException()){
           if(!ret.isHasThirdException()){
               throw new AllowException(MessageFormat.format("处理结果异常：{0}",ret.getException().getMessage()));
           }
       }
       if(!StringUtils.isEmpty(ret.getResponse())){
           var result= supplier.getCreateMMSTemplateResult(this.ret);
           if (ret.isSuccess()) {
               return new MMSV2Response<CreateMMSTemplateResult>(1, result, "");
           } else {
               return new MMSV2Response<CreateMMSTemplateResult>(1001, result, result.getMessage());
           }
       }
       throw new AllowException(MessageFormat.format("获取结果异常：{0}","返回值为空"));
    }
    //endregion
    //region  获取模板状态
    /**
     * 初始化获取模板状态
     * @param smsSetting
     * @param request
     * @return
     */
    public SupplierAdapter(SmsSetting smsSetting, FindMMSTemplateStatusRequest request) {
        try {
            if(StringUtils.isEmpty(smsSetting.getSupplier())){
                throw new AllowException(0,"该项目不支持视频彩信");
            }else{
                this.smsSetting = smsSetting;
                this.supplier = SpringUtil.getBean(MMSSupplierBean.get(smsSetting.getSupplier()));
                //region 初始化HttpHelper
                var http = new McHttpHelper();
                if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getHttpEncoding())) {
                    http.encoding = smsSetting.getSmsNonstandard().getHttpEncoding();
                }
                if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentType())) {
                    http.contentType = smsSetting.getSmsNonstandard().getContentType();
                }
                if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getUserAgent())) {
                    if (smsSetting.getSmsNonstandard().getUserAgent().equals("空")) {
                        http.userAgent = null;
                    } else {
                        http.userAgent = smsSetting.getSmsNonstandard().getUserAgent();
                    }
                }
                http.url = StringUtil.TrimEnd(smsSetting.getBaseUrl()," ") ;
                http.smsInterfaceType = smsSetting.getSmsNonstandard().getSmsInterfaceType();
                http.data = StringUtils.isEmpty(smsSetting.getSmsNonstandard().getWebServiceTemplate()) ? "" : smsSetting.getSmsNonstandard().getWebServiceTemplate();
                if(!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getHeaders())){
                    http.headers=new ArrayList<>(Arrays.asList(smsSetting.getSmsNonstandard().getHeaders().split(",")));
                }
                this.http=http;
                //endregion
                //region 初始化ret
                this.ret = new HttpReturn(smsSetting.getSmsNonstandard().getSmsInterfaceType().getDesc(),
                        smsSetting.getBaseUrl(), "", smsSetting.getMallId(), "获取模板状态");
                //endregion
                supplier.findMMSTemplateConnect(smsSetting,this.http,request);// 连接接口供应商
            }
        } catch (Exception ex) {
            throw new AllowException(ex.getMessage());
        }
    }

    /**
     *初始化获取模板状态
     * @return
     */
    public HttpReturn findMMSTemplateStatus() {
        var result=supplier.sendRequest(this.http,this.ret);
        if(!result.isHasException()){
            result= supplier.receiveResponse(this.ret,this.smsSetting);
        }
        return result;
    }

    /**
     * 初始化获取模板状态返回值
     * @return
     */
    public MMSV2Response<FindMMSTemplateStatusResult> getFindMMSTemplateStatusResult(){
        if(ret.isHasException()){
            if(!ret.isHasThirdException()){
                throw new AllowException(MessageFormat.format("处理结果异常：{0}",ret.getException().getMessage()));
            }
        }
        if(!StringUtils.isEmpty(ret.getResponse())){
            var result= supplier.getFindMMSTemplateResult(this.ret);
            if (ret.isSuccess()) {
                return new MMSV2Response<FindMMSTemplateStatusResult>(1, result, "");
            } else {
                return new MMSV2Response<FindMMSTemplateStatusResult>(1001, result, result.getMessage());
            }
        }
        throw new AllowException(MessageFormat.format("获取结果异常：{0}","返回值为空"));
    }

    //endregion

    //region 发送彩信
    /**
     * 初始化获取模板状态
     * @param smsSetting
     * @param request
     * @return
     */
    public SupplierAdapter(SmsSetting smsSetting, MMSV2Request request) {
        try {
            if(StringUtils.isEmpty(smsSetting.getSupplier())){
                throw new AllowException(0,"该项目不支持视频彩信");
            }else{
                this.smsSetting = smsSetting;
                this.supplier = SpringUtil.getBean(MMSSupplierBean.get(smsSetting.getSupplier()));
                //region 初始化HttpHelper
                var http = new McHttpHelper();
                if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getHttpEncoding())) {
                    http.encoding = smsSetting.getSmsNonstandard().getHttpEncoding();
                }
                if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentType())) {
                    http.contentType = smsSetting.getSmsNonstandard().getContentType();
                }
                if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getUserAgent())) {
                    if (smsSetting.getSmsNonstandard().getUserAgent().equals("空")) {
                        http.userAgent = null;
                    } else {
                        http.userAgent = smsSetting.getSmsNonstandard().getUserAgent();
                    }
                }
                http.url = StringUtil.TrimEnd(smsSetting.getBaseUrl()," ") ;
                http.smsInterfaceType = smsSetting.getSmsNonstandard().getSmsInterfaceType();
                http.data = StringUtils.isEmpty(smsSetting.getSmsNonstandard().getWebServiceTemplate()) ? "" : smsSetting.getSmsNonstandard().getWebServiceTemplate();
                if(!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getHeaders())){
                    http.headers=new ArrayList<>(Arrays.asList(smsSetting.getSmsNonstandard().getHeaders().split(",")));
                }
                this.http=http;
                //endregion
                //region 初始化ret
                this.ret = new HttpReturn(smsSetting.getSmsNonstandard().getSmsInterfaceType().getDesc(),
                        smsSetting.getBaseUrl(), "", smsSetting.getMallId(), "");
                if(request.isHasParameterVariable()){
                    this.ret.setMobile(String.join(",", request.getMobileAndParameters().stream().map(x->x.getMobile()).collect(Collectors.toList())));
                }else{
                    this.ret.setMobile(String.join(",", request.getMobiles()));
                }
                //endregion
                supplier.sendMMSConnect(smsSetting,http,request);// 连接接口供应商
            }
        } catch (Exception ex) {
            throw new AllowException(ex.getMessage());
        }
    }

    /**
     *初始化获取模板状态
     * @return
     */
    public HttpReturn sendMMS() {
        var result=supplier.sendRequest(this.http,this.ret);
        if(!result.isHasException()){
            result= supplier.receiveResponse(this.ret,this.smsSetting);
        }
        return result;
    }

    /**
     * 初始化获取模板状态返回值
     * @return
     */
    public MMSV2Response<MMSV2SendResult> getSendMMSResult(){
        if(ret.isHasException()){
            if(!ret.isHasThirdException()){
                throw new AllowException(MessageFormat.format("处理结果异常：{0}",ret.getException().getMessage()));
            }
        }
        if(!StringUtils.isEmpty(ret.getResponse())){
            var result= supplier.getSendMMSResult(this.ret);
            if (ret.isSuccess()) {
                return new MMSV2Response<MMSV2SendResult>(1, result, "");
            } else {
                return new MMSV2Response<MMSV2SendResult>(1001, result, result.getMessage());
            }
        }
        throw new AllowException(MessageFormat.format("获取结果异常：{0}","返回值为空"));
    }
    //endregion
    //endregion

    //region 告警短信
    public SupplierAdapter(SmsSetting smsSetting, SendAlarmRequest request) {
        try {
            if(StringUtils.isEmpty(smsSetting.getSupplier())){
                this.supplier = SpringUtil.getBean("defaultSupplier");
            }else {
                if (supplierBean.containsKey(smsSetting.getSupplier())) {
                    this.supplier = SpringUtil.getBean(supplierBean.get(smsSetting.getSupplier()));
                } else {
                    this.supplier = SpringUtil.getBean("defaultSupplier");
                }
            }
        } catch (Exception ex) {
            throw new AllowException(ex.getMessage());
        }
        this.smsSetting = smsSetting;
        this.mobile = this.supplier.getMobile(request.getMobile());
        this.content = content;
        //region 初始化HttpHelper
        HttpHelper http ;
        http=new McHttpHelper();
        if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getHttpEncoding())) {
            http.encoding = smsSetting.getSmsNonstandard().getHttpEncoding();
        }
        if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentType())) {
            http.contentType = smsSetting.getSmsNonstandard().getContentType();
        }
        if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getUserAgent())) {
            if (smsSetting.getSmsNonstandard().getUserAgent().equals("空")) {
                http.userAgent = null;
            } else {
                http.userAgent = smsSetting.getSmsNonstandard().getUserAgent();
            }
        }
        http.url = StringUtil.TrimEnd(smsSetting.getBaseUrl()," ") ;
        http.smsInterfaceType = smsSetting.getSmsNonstandard().getSmsInterfaceType();
        http.data = StringUtils.isEmpty(smsSetting.getSmsNonstandard().getWebServiceTemplate()) ? "" : smsSetting.getSmsNonstandard().getWebServiceTemplate();
        if(!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getHeaders())){
            http.headers=new ArrayList<>(Arrays.asList(smsSetting.getSmsNonstandard().getHeaders().split(",")));
        }
        this.http=http;
        //endregion
        //region 初始化ret
        this.ret = new HttpReturn(smsSetting.getSmsNonstandard().getSmsInterfaceType().getDesc(), smsSetting.getBaseUrl(), content, smsSetting.getMallId(), mobile);
        //endregion
        supplier.sendAlarmConnect(this.smsSetting,this.http, request); // 首先连接接口供应商
    }


    public HttpReturn sendAlarm(){
        var result=supplier.sendRequest(this.http,this.ret);
        if(!result.isHasException()){
            result= supplier.receiveResponse(this.ret,this.smsSetting);
        }
        return result;
    }
    //endregion
}
