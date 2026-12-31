package com.jd.mallcoo.sms.center.service.core.supplier;

import cn.hutool.json.JSONUtil;
import com.jd.mallcoo.sms.center.common.enums.SmsType;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.ExtendHelper;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.contract.request.*;
import com.jd.mallcoo.sms.center.service.contract.response.CreateMMSTemplateResult;
import com.jd.mallcoo.sms.center.service.contract.response.FindMMSTemplateStatusResult;
import com.jd.mallcoo.sms.center.service.contract.response.MMSV2SendResult;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import com.jd.mallcoo.sms.center.service.core.Utils.SmsHelper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Component;
import org.springframework.util.DigestUtils;
import reactor.util.function.Tuple2;
import reactor.util.function.Tuples;

import java.time.LocalDateTime;
import java.util.*;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/**
 * @author liuxiaoqing45
 * @date 2023-12-21
 */
@Component("ChuangLanSupplier")
public class ChuangLanSupplier extends DefaultSupplier {
    /**
     * 创建链接
     *
     * @param smsSetting
     * @param mobile
     * @param content
     * @return
     */
    @Override
    public void connect(HttpHelper http, SmsSetting smsSetting, String content, String mobile) {
        try {
            super.connect(http, smsSetting, content, mobile);
            if(smsSetting.getSmsType()== SmsType.International){
                TreeMap<String, String> paramMap = new TreeMap<>();
                paramMap.put("nonce", DateTimeUtil.ToTimestampMs(LocalDateTime.now()));
                paramMap.put("account", http.parameter.get(0));
                paramMap.put("mobile", http.parameter.get(1));
                paramMap.put("msg", http.parameter.get(2));
                var sign=sendSign(smsSetting.getPassword(),paramMap);
                http.headers=new ArrayList<>(Arrays.asList("sign:"+sign,"nonce:"+paramMap.get("nonce")));
            }
        }catch (Exception ex){
            throw new AllowException("解析请求值失败：" + ex.getMessage());
        }
    }

    private  String sendSign(String password, TreeMap<String, String> paramMap) {
        StringBuilder sb = new StringBuilder();
        for (Map.Entry<String, String> entry : paramMap.entrySet()) {
            if (StringUtils.isNotBlank(entry.getValue())) {
                sb.append(entry.getKey());
                sb.append(entry.getValue());
            }
        }
        return DigestUtils.md5DigestAsHex((sb.toString() + password).getBytes()).toLowerCase();
    }

    //region 视频彩信
    /**
     * 创建短信连接
     * @param smsSetting
     * @param http
     * @param request
     */
    @Override
    public void createMMSTemplateConnect(SmsSetting smsSetting, HttpHelper http, CreateMMSTemplateRequest request) {
        super.createMMSTemplateConnect(smsSetting,http,request);
        try {
            TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
            objs.put("appId", smsSetting.getUserId());
            objs.put("templateName", request.getTemplateName());
            if (!StringUtils.isEmpty(request.getSubject()))
            {
                objs.put("templateTitle",request.getSubject());
            }
            objs.put("isDynamic", request.getHasParameterVariable() ? "1" : "0");
            objs.put("sign", "【"+smsSetting.getSign()+"】");
            objs.put("timestamp", ExtendHelper.ToTimestamp(LocalDateTime.now()));
            objs.put("body", getBody_CHUANGLAN(request.getAttachments(), request.getHasParameterVariable()).getT1());
            objs.put("signature", getCHUANGLANSign(objs, smsSetting.getPassword()));
            http.data= JsonUtil.obj2String(objs);
        }catch (Exception ex)
        {
            throw new AllowException("处理参数异常");
        }

    }

    /**
     * 获取创建短信返回值
     * @param ret
     * @return
     */
    @Override
    public CreateMMSTemplateResult getCreateMMSTemplateResult(HttpReturn ret)
    {
        try {
            var code = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|code");
            var message = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|message");
            CreateMMSTemplateResult result = new CreateMMSTemplateResult();
            result.setCode(code);
            result.setMessage(message);
            if(ret.isSuccess()){
                result.setTemplateId(SmsHelper.getJsonXmlStringPath(ret.getResponse(),"json|data.templateId"));
            }
            return  result;
        }catch (Exception ex){
            throw  new AllowException("获取结果异常");
        }
    }

    @Override
    public void findMMSTemplateConnect(SmsSetting smsSetting,HttpHelper http, FindMMSTemplateStatusRequest request)
    {
        super.findMMSTemplateConnect(smsSetting,http,request);
        try {
            TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
            objs.put("appId", smsSetting.getUserId());
            objs.put("templateId", request.getTemplateId());
            objs.put("timestamp", ExtendHelper.ToTimestamp(LocalDateTime.now()));
            objs.put("signature", getCHUANGLANSign(objs, smsSetting.getPassword()));
            http.data = JsonUtil.obj2String(objs);
        }catch (Exception ex)
        {
            throw new AllowException("处理参数异常");
        }
    }

    @Override
    public FindMMSTemplateStatusResult getFindMMSTemplateResult(HttpReturn ret){
        try {
            var code = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|code");
                        var message = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|message");
            FindMMSTemplateStatusResult result = new FindMMSTemplateStatusResult();
            result.setCode(code);
            result.setMessage(message);
            if(ret.isSuccess()) {
                var status = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|data.status");
                var statusObj = getTemplateStatus_CHUANGLAN(status);
                result.setStatus(statusObj.getT1());
                result.setThirdStatus(status);
                result.setThirdStatusName(statusObj.getT2());
            }
            return  result;
        }catch (Exception ex){
            throw  new AllowException("获取结果异常");
        }

    }


    /**
     *
     * @param smsSetting
     * @param request
     */
    @Override
    public void sendMMSConnect(SmsSetting smsSetting,HttpHelper http, MMSV2Request request) {
        try {
            TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
            objs.put("appId", smsSetting.getUserId());
            objs.put("submitNo", request.getSubmitNo());
            objs.put("templateId", request.getTemplateId());
            if (request.isHasParameterVariable()) {
                objs.put("dynamicVars", GetDynamicVarForCHUANGLAN(smsSetting, request));
            } else {
                objs.put("phones", request.getMobiles());
            }
            objs.put("timestamp", ExtendHelper.ToTimestamp(LocalDateTime.now()));
            objs.put("signature", getCHUANGLANSign(objs, smsSetting.getPassword()));
            http.data = JsonUtil.obj2String(objs);
        } catch (Exception ex) {
            throw new AllowException("处理参数异常");
        }
    }

    /**
     *
     * @param ret
     */
    @Override
    public MMSV2SendResult getSendMMSResult(HttpReturn ret) {
        try {
            var code = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|code");
            var message = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|message");
            MMSV2SendResult result = new MMSV2SendResult();
            result.setCode(code);
            result.setMessage(message);
            if (ret.isSuccess()) {
                result.setBatchId(SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|data.batchId"));
            }
            return result;
        } catch (Exception ex) {
            throw new AllowException("获取结果异常");
        }
    }
    /// <summary>
    /// 处理手机号和参数
    /// </summary>
    /// <param name="smsSetting"></param>
    /// <param name="model"></param>
    /// <returns></returns>
    private  Object GetDynamicVarForCHUANGLAN(SmsSetting smsSetting, MMSV2Request model)
    {
        List<String> parameters =new ArrayList<>();
        if (model.isHasParameterVariable())
        {
            parameters = getBody_CHUANGLAN(model.getAttachments(), model.isHasParameterVariable()).getT2();
        }
        //region  处理参数
        List<Object> objlist = new ArrayList<>();
        for (var item : model.getMobileAndParameters())
        {

            Map<String, Object> dynamicVar = new HashMap();
            dynamicVar.put("phone", item.getMobile());
            for (int i = 0; i < parameters.size(); i++)
            {
                var element = parameters.get(i);
                Object infor = null;
                try {
                    infor=item.getParameter().get(element);
                }catch (Exception ex){

                }
                dynamicVar.put("v"+(i + 1), infor);
            }
            objlist.add(dynamicVar);
        }
        //endregion
        return objlist;
    }
    /**
     * 获取body
     * @param attachments
     * @param isParameterVariable
     * @return
     */
    private Tuple2<List<Object>, List<String>> getBody_CHUANGLAN(List<List<VideoMMSAttachmentsRequest>> attachments, boolean isParameterVariable)
    {
        List<Object> body =new ArrayList<>();
        List<String> allVariables = new ArrayList<>();
        int sort = 1;
        for (var item: attachments) {
            for (var subItem : item)
            {
                var type=getCHUANGLANType(subItem.getType());
                var exType=getCHUANGLANExType(subItem.getType(),subItem.getContent());
                int finalSort = sort;
                if (subItem.getType().equals(0))
                {
                    if (isParameterVariable)
                    {
                        Pattern pattern = Pattern.compile("\\{\\{(.*?)\\}\\}");
                        var content=subItem.getContent();
                        Matcher matcher = pattern.matcher(content);
                        while (matcher.find())
                        {
                            var r=matcher.group();
                            var value = matcher.group().replace("{{","").replace("}}","");
                            var index = allVariables.indexOf(value);
                            if (index > -1)
                            {
                                content=content.replaceFirst("\\{\\{"+value+"\\}\\}",Matcher.quoteReplacement("${v"+(index + 1)+"}"));
                            }
                            else
                            {
                                allVariables.add(value);
                                content=content.replaceFirst("\\{\\{"+value+"\\}\\}",Matcher.quoteReplacement("${v"+allVariables.size()+"}"));
                            }
                        }
                        subItem.setContent(content);
                    }
                    body.add(new HashMap<String, Object>(){{
                        put("type",type);
                        put("exType",exType);
                        put("content",subItem.getContent());
                        put("sort", finalSort);
                    }});
                }
                else
                {
                    body.add(new HashMap<String, Object>(){{
                        put("type",type);
                        put("exType",exType);
                        put("content",subItem.getContent());
                        put("contentType",!subItem.getType().equals(0) ? "2" : "");
                        put("sort",finalSort);
                    }});
                }
                sort++;
            }
        }
        return Tuples.of(body, allVariables);
    }

    /**
     * 获取type
     * @param type
     * @return
     */
    private String getCHUANGLANType(Integer type)
    {
        switch (type)
        {
            case 0:
                return "text";
            case 1:
                return "video";
            case 2:
                return "audio";
            case 3:
                return "image";
            default:
                return "";
        }
    }

    /**
     *获取ExType
     * @param type
     * @param url
     * @return
     */
    private  String getCHUANGLANExType(Integer type, String url)
    {
        switch (type)
        {
            case 0:
                return "txt";
            default:
                if (StringUtils.isEmpty(url))
                {
                    return "";
                }
                else
                {
                    int startIndex = url.lastIndexOf(".")+1;
                    int endIndex=url.indexOf("?");
                    if(endIndex>-1){
                        return url.substring(startIndex, endIndex);
                    }
                    return url.substring(startIndex);
                }
        }
    }
    /**
     * map转待加密的明文
     * @param parameters
     * @param secret
     * @return
     */
    public String getCHUANGLANSign(Map<String, Object> parameters, String secret)
    {
        // 第一步：把字典按Key的字母顺序排序
        TreeMap<String, Object> dem = new TreeMap<>(parameters);
        StringBuilder builder = new StringBuilder();
        dem.forEach((k, v) -> {
            if (!"body".equals(k)) {
                if (v instanceof List) {
                    if (JSONUtil.toJsonStr(v).contains("{")) {
                        List<TreeMap> list = JSONUtil.toList(JSONUtil.toJsonStr(v), TreeMap.class);
                        builder.append(k).append("=").append(listTreeMapToString(list));
                    } else {
                        List<Object> list = JSONUtil.toList(JSONUtil.toJsonStr(v), Object.class);
                        builder.append(k).append("=").append(listObjectToString(list));
                    }
                } else {
                    builder.append(k).append("=").append(v);
                }
            }
        });
        return ExtendHelper.sha256(builder.toString(),secret);
    }
    /**
     * 对象list转化为list
     * @param list
     * @return
     */
    private String listTreeMapToString(List<TreeMap> list)
    {
        StringBuilder s = new StringBuilder("[");
        for (int i = 0; i < list.size(); i++) {
            s.append("{");
            list.get(i).forEach((k, v) -> {
                s.append(k.toString());
                s.append("=");
                s.append(v.toString());
            });
            s.append("}");
            if (i < list.size() - 1) {
                s.append(",");
            }
        }
        s.append("]");
        return s.toString();
    }
    /**
     * list转化为string
     * @param list
     * @return
     */
    private  String listObjectToString(List<Object> list)
    {
        StringBuilder s = new StringBuilder("[");
        for (int i = 0; i < list.size(); i++) {
            s.append(list.get(i).toString());
            if (i < list.size() - 1) {
                s.append(",");
            }
        }
        s.append("]");
        return s.toString();
    }
    /**
     * 获取模板状态
     * @param status
     * @return
     */
    private static Tuple2<Integer, String> getTemplateStatus_CHUANGLAN(String status)
    {
        switch (status)
        {
            case "1":
                return Tuples.of(1, "平台审核中");
            case "2":
                return Tuples.of(1, "营商审核审核中");
            case "3":
                return Tuples.of(2, "审核成功");
            case "4":
                return Tuples.of(-1, "审核失败");
            default:
                return Tuples.of(0, "未知的状态");
        }
    }
    //endregion
}
