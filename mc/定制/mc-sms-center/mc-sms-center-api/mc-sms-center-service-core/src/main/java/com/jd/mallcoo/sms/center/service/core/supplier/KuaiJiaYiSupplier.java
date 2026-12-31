package com.jd.mallcoo.sms.center.service.core.supplier;

import cn.hutool.json.JSONUtil;
import com.jd.mallcoo.sms.center.common.enums.SMSInterfaceType;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.ExtendHelper;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.Md5Helper;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.UrlHelper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsNonstandardArg;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.contract.request.CreateMMSTemplateRequest;
import com.jd.mallcoo.sms.center.service.contract.request.FindMMSTemplateStatusRequest;
import com.jd.mallcoo.sms.center.service.contract.request.HttpReturn;
import com.jd.mallcoo.sms.center.service.contract.request.MMSV2Request;
import com.jd.mallcoo.sms.center.service.contract.request.VideoMMSAttachmentsRequest;
import com.jd.mallcoo.sms.center.service.contract.request.VideoMMSMobileAndParameterRequest;
import com.jd.mallcoo.sms.center.service.contract.response.CreateMMSTemplateResult;
import com.jd.mallcoo.sms.center.service.contract.response.FindMMSTemplateStatusResult;
import com.jd.mallcoo.sms.center.service.contract.response.MMSV2SendResult;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import com.jd.mallcoo.sms.center.service.core.Utils.SmsHelper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.stereotype.Component;

import java.security.NoSuchAlgorithmException;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.*;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2023-11-17
 */
@Component
@Qualifier("kuaiJiaYiSupplier")
public class KuaiJiaYiSupplier extends DefaultSupplier {

    /**
     * 初始化参数
     */
    @Override
    public void  connect(HttpHelper http, SmsSetting smsSetting, String content, String mobile){
        try {
            http.setParameter(getSendRequestParameter(smsSetting,mobile,content));
        }catch (Exception ex){
            throw new AllowException("解析返回值失败：" + ex.getMessage());
        }
    }

    private List<String> getSendRequestParameter(SmsSetting smsSetting, String mobile, String content) throws NoSuchAlgorithmException {
        List<String> param =new ArrayList<>();
        LocalDateTime time = LocalDateTime.now();
        var timestamp = DateTimeUtil.format(time,"MMddHHmmss");
        for (SmsNonstandardArg smsNonstandardArg : smsSetting.getSmsNonstandard().getSmsNonstandardArgs()) {
            if (smsNonstandardArg.getName().equals("密码")) {
                param.add(Md5Helper.StrToMd5AllToLower(smsSetting.getUserId() + smsSetting.getPassword() + "00000000" + timestamp));
            } else if (smsNonstandardArg.getName().equals("短信内容")) {
                content = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);
                if (!smsSetting.getSmsNonstandard().getContentEncoding().isBlank()) {
                    content = UrlHelper.urlEncode(content, smsSetting.getSmsNonstandard().getContentEncoding());
                } else if (smsSetting.getSmsNonstandard().getSmsInterfaceType() == SMSInterfaceType.HTTP_GET) {
                    content = UrlHelper.urlEncode(content);
                }
                param.add(content);
            } else if (smsNonstandardArg.getName().equals("账号")) {
                param.add(smsSetting.getUserId());
            } else if (smsNonstandardArg.getName().equals("时间戳")) {
                param.add(timestamp);
            } else if (smsNonstandardArg.getName().equals("手机号")) {
                param.add(mobile);
            } else {
                param.add(smsNonstandardArg.getValue());
            }
        }
        return param;
    }
    //region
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
            // 生成时间戳（精确到秒级）
            var ts = String.valueOf(System.currentTimeMillis() / 1000);
            TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
            objs.put("appKey", smsSetting.getUserId());
            objs.put("name", request.getTemplateName());
            objs.put("ts", ts);
            objs.put("notifyUrl", "");
            objs.put("modeId", "");
            
            // 构建content内容
            var body = getCreateBody(request.getAttachments(), request.getHasParameterVariable());
            body.put("subject", request.getTemplateName());
            objs.put("content", body);
            
            // 生成签名: name+ts+appKey+secret 进行urlencode,utf-8编码后，再生成MD5转小写字母
            var signStr = request.getTemplateName() + ts + smsSetting.getUserId() + smsSetting.getPassword();
            objs.put("sign", Md5Helper.StrToMd5AllToLower(UrlHelper.urlEncode(signStr, "UTF-8")));
            
            http.data = JsonUtil.obj2String(objs);
        } catch (Exception ex) {
            throw new AllowException("处理参数异常：" + ex.getMessage());
        }
    }

    /**
     * 获取创建短信返回值
     * @param ret
     * @return
     */
    @Override
    public CreateMMSTemplateResult getCreateMMSTemplateResult(HttpReturn ret) {
        try {
            // 解析JSON响应
            var jsonResponse = JsonUtil.string2Obj(ret.getResponse(), Map.class);
            
            CreateMMSTemplateResult result = new CreateMMSTemplateResult();
            result.setCode(String.valueOf(jsonResponse.get("code")));
            result.setMessage(String.valueOf(jsonResponse.get("msg")));
            
            if (ret.isSuccess() && "0".equals(String.valueOf(jsonResponse.get("code")))) {
                var rets = (Map<String, Object>) jsonResponse.get("rets");
                if (rets != null && rets.containsKey("modeId")) {
                    result.setTemplateId(String.valueOf(rets.get("modeId")));
                }
            }
            return result;
        } catch (Exception ex) {
            throw new AllowException("获取结果异常：" + ex.getMessage());
        }
    }

    /**
     * 查询短信模版审核状态连接
     * @param smsSetting
     * @param http
     * @param request
     */
    @Override
    public void findMMSTemplateConnect(SmsSetting smsSetting, HttpHelper http, FindMMSTemplateStatusRequest request) {
        super.findMMSTemplateConnect(smsSetting,http,request);
        try {
            // 生成时间戳（精确到秒级）
            var ts = String.valueOf(System.currentTimeMillis() / 1000);
            TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
            objs.put("appKey", smsSetting.getUserId());
            objs.put("modeId", request.getTemplateId());
            objs.put("ts", ts);
            
            // 生成签名: modeId + ts + appKey + secret 进行urlencode编码后，再生成MD5转小写字母
            var signStr = request.getTemplateId() + ts + smsSetting.getUserId() + smsSetting.getPassword();
            objs.put("sign", Md5Helper.StrToMd5AllToLower(UrlHelper.urlEncode(signStr, "UTF-8")));
            
            http.data = JsonUtil.obj2String(objs);
        } catch (Exception ex) {
            throw new AllowException("处理参数异常：" + ex.getMessage());
        }
    }

    /**
     * 获取查询短信模版审核状态返回值
     * @param ret
     * @return
     */
    @Override
    public FindMMSTemplateStatusResult getFindMMSTemplateResult(HttpReturn ret) {
        try {
            // 解析JSON响应
            var jsonResponse = JsonUtil.string2Obj(ret.getResponse(), Map.class);
            
            FindMMSTemplateStatusResult result = new FindMMSTemplateStatusResult();
            result.setCode(String.valueOf(jsonResponse.get("code")));
            result.setMessage(String.valueOf(jsonResponse.get("msg")));
            
            if (ret.isSuccess() && "0".equals(String.valueOf(jsonResponse.get("code")))) {
                var rets = (Map<String, Object>) jsonResponse.get("rets");
                if (rets != null) {
                    // 获取审核状态，优先级：移动 > 联通 > 电信
                    String ydStatus = String.valueOf(rets.get("ydStatus"));
                    String ltStatus = String.valueOf(rets.get("ltStatus"));
                    String dxStatus = String.valueOf(rets.get("dxStatus"));
                    
                    String ydReason = String.valueOf(rets.get("ydReason"));
                    String ltReason = String.valueOf(rets.get("ltReason"));
                    String dxReason = String.valueOf(rets.get("dxReason"));
                    
                    // 状态映射和优先级处理
                    var statusResult = getTemplateStatus(ydStatus, ltStatus, dxStatus, ydReason, ltReason, dxReason);
                    result.setStatus(Integer.parseInt(statusResult.get("status")));
                    result.setThirdStatus(statusResult.get("thirdStatus"));
                    result.setThirdStatusName(statusResult.get("statusName"));
                }
            }
            return result;
        } catch (Exception ex) {
            throw new AllowException("获取结果异常：" + ex.getMessage());
        }
    }

    /**
     * 获取模板状态（根据三个运营商状态确定最终状态）
     * @param ydStatus 移动状态
     * @param ltStatus 联通状态
     * @param dxStatus 电信状态
     * @param ydReason 移动原因
     * @param ltReason 联通原因
     * @param dxReason 电信原因
     * @return 包含状态信息的结果
     */
    private Map<String, String> getTemplateStatus(String ydStatus, String ltStatus, String dxStatus,
                                                  String ydReason, String ltReason, String dxReason) {
        Map<String, String> result = new HashMap<>();
        
        // 状态优先级：移动 > 联通 > 电信
        String finalStatus = "1";
        String finalThirdStatus = "";
        String finalStatusName = "审核中";
        
        // 移动审核状态（优先级最高）
        if ("1".equals(ydStatus)) {
            finalStatus = "2";
            finalThirdStatus = ydStatus;
            finalStatusName = "移动审核通过";
        } else if ("".equals(ydStatus)) {
            finalStatus = "1";
            finalThirdStatus = ydStatus;
            finalStatusName = "审核中";
        }else{
            finalStatus = "-1";
            finalThirdStatus = ydStatus;
            finalStatusName = "移动审核拒绝：" + ydReason;
        }
        
        // 如果移动状态不是最终状态，检查联通
        if ("2".equals(finalStatus)) {
            if ("1".equals(ltStatus)) {
                finalStatus = "2";
                finalThirdStatus = ltStatus;
                finalStatusName = "联通审核通过";
            } else if ("".equals(ltStatus)) {
                finalStatus = "1";
                finalThirdStatus = ltStatus;
                finalStatusName = "审核中";
            } else {
                finalStatus = "-1";
                finalThirdStatus = ltStatus;
                finalStatusName = "移动审核拒绝：" + ltReason;
            }
        }
        
        // 如果前两个都不是最终状态，检查电信
        if ("2".equals(finalStatus)) {
            if ("1".equals(dxStatus)) {
                finalStatus = "2";
                finalThirdStatus = dxStatus;
                finalStatusName = "电信审核通过";
            } else if ("".equals(dxStatus)) {
                finalStatus = "1";
                finalThirdStatus = dxStatus;
                finalStatusName = "审核中";
            } else {
                finalStatus = "-1";
                finalThirdStatus = dxStatus;
                finalStatusName = "移动审核拒绝：" + dxReason;
            }
        }
        
        result.put("status", finalStatus);
        result.put("thirdStatus", finalThirdStatus);
        result.put("statusName", finalStatusName);
        
        return result;
    }

    /**
     * 发送短信连接
     * @param smsSetting
     * @param http
     * @param request
     */
    @Override
    public void sendMMSConnect(SmsSetting smsSetting, HttpHelper http, MMSV2Request request) {
        try {
            // 生成时间戳（精确到秒级）
            var ts = String.valueOf(System.currentTimeMillis() / 1000);
            TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
            objs.put("appKey", smsSetting.getUserId());
            objs.put("modeId", request.getTemplateId());
            objs.put("ts", ts);
            objs.put("notifyUrl", ""); // 非必填，暂时设置为空
            objs.put("svrtype", "mallcoo"); // 业务类型
            objs.put("custid", request.getSubmitNo()); // 用户自定义流水号
            objs.put("exdata", ""); // 自定义扩展数据，暂时设置为空
            
            // 处理手机号列表
            if (request.isHasParameterVariable()) {
                objs.put("mobiles", getSendMobilesWithVariables(request));
            } else {
                objs.put("mobiles", request.getMobiles().stream().map(item->{
                    Map<String, Object> mobileItem = new HashMap<>();
                    mobileItem.put("mobile", item);
                    return mobileItem;
                }).collect(Collectors.toList()));
            }
            
            // 生成签名: modeId + ts + appKey + secret 进行urlencode编码后，再生成MD5转小写字母
            var signStr = request.getTemplateId() + ts + smsSetting.getUserId() + smsSetting.getPassword();
            objs.put("sign", Md5Helper.StrToMd5AllToLower(UrlHelper.urlEncode(signStr, "UTF-8")));
            
            http.data = JsonUtil.obj2String(objs);
        } catch (Exception ex) {
            throw new AllowException("处理参数异常：" + ex.getMessage());
        }
    }

    /**
     * 获取发送短信返回值
     * @param ret
     * @return
     */
    @Override
    public MMSV2SendResult getSendMMSResult(HttpReturn ret) {
        try {
            // 解析JSON响应
            var jsonResponse = JsonUtil.string2Obj(ret.getResponse(), Map.class);
            
            MMSV2SendResult result = new MMSV2SendResult();
            result.setCode(String.valueOf(jsonResponse.get("code")));
            result.setMessage(String.valueOf(jsonResponse.get("msg")));
            
            if (ret.isSuccess() && "0".equals(String.valueOf(jsonResponse.get("code")))) {
                var rets = (Map<String, Object>) jsonResponse.get("rets");
                if (rets != null && rets.containsKey("taskId")) {
                    result.setBatchId(String.valueOf(rets.get("taskId")));
                }
            }
            return result;
        } catch (Exception ex) {
            throw new AllowException("获取结果异常：" + ex.getMessage());
        }
    }

    /**
     * 处理带变量的手机号列表
     * @param request
     * @return
     */
    private Object getSendMobilesWithVariables(MMSV2Request request) {
        List<Object> mobileList = new ArrayList<>();
        
        for (var mobileParam : request.getMobileAndParameters()) {
            Map<String, Object> mobileItem = new HashMap<>();
            mobileItem.put("mobile", mobileParam.getMobile());
            
            // 处理变量
            if (mobileParam.getParameter() != null && !mobileParam.getParameter().isEmpty()) {
                List<String> vars = new ArrayList<>();
                
                // 按照参数顺序排序
                var parameterSort = request.getParameterSort();
                if (parameterSort != null && !parameterSort.isEmpty()) {
                    // 按照参数顺序构建变量列表
                    parameterSort.entrySet().stream()
                        .sorted(Map.Entry.comparingByValue())
                        .forEach(entry -> {
                            String paramName = entry.getKey();
                            Object paramValue = mobileParam.getParameter().get(paramName);
                            if (paramValue != null) {
                                vars.add(String.valueOf(paramValue));
                            } else {
                                vars.add(""); // 如果参数不存在，添加空字符串
                            }
                        });
                } else {
                    // 如果没有参数顺序，直接按参数名顺序添加
                    for (var entry : mobileParam.getParameter().entrySet()) {
                        vars.add(String.valueOf(entry.getValue()));
                    }
                }
                
                mobileItem.put("vars", String.join(",", vars));
            }
            
            mobileList.add(mobileItem);
        }
        
        return mobileList;
    }

    /**
     * 构建content内容
     * @param attachments
     * @param hasParameterVariable
     * @return
     */
    private Map<String, Object> getCreateBody(List<List<VideoMMSAttachmentsRequest>> attachments, Boolean hasParameterVariable) {
        List<Object> mmsbody = new ArrayList<>();
        
        for (var item : attachments) {
            for (var subItem : item) {
                Map<String, Object> frame = new HashMap<>();
                
                // 根据类型设置参数
                switch (subItem.getType()) {
                    case 0: // 文本
                        frame.put("type", "text");
                        frame.put("extType", "txt");
                        // 处理变量占位符
                        String content = subItem.getContent();
                        if (hasParameterVariable != null && hasParameterVariable) {
                            content = convertToKuaiJiaYiVariables(content);
                        }
                        frame.put("body", content);
                        break;
                    case 1: // 视频
                        frame.put("type", "video");
                        frame.put("extType", getFileExtension(subItem.getContent()));
                        frame.put("bodyType", "1"); // 使用URL地址
                        frame.put("body", subItem.getContent());
                        frame.put("desc", "");
                        break;
                    case 2: // 音频
                        frame.put("type", "audio");
                        frame.put("extType", getFileExtension(subItem.getContent()));
                        frame.put("bodyType", "1"); // 使用URL地址
                        frame.put("body", subItem.getContent());
                        frame.put("desc", "");
                        break;
                    case 3: // 图片
                        frame.put("type", "image");
                        frame.put("extType", getFileExtension(subItem.getContent()));
                        frame.put("bodyType", "1"); // 使用URL地址
                        frame.put("body", subItem.getContent());
                        frame.put("desc", "");
                        break;
                }
                
                mmsbody.add(frame);
            }
        }
        
        return new HashMap<String, Object>() {{
            put("mmsbody", mmsbody);
        }};
    }

    /**
     * 将 {{变量名}} 格式转换为 {p1} {p2} ... {p10} 格式
     * @param content
     * @return
     */
    private String convertToKuaiJiaYiVariables(String content) {
        if (content == null || content.isEmpty()) {
            return content;
        }
        
        // 匹配 {{变量名}} 格式的正则表达式
        Pattern pattern = Pattern.compile("\\{\\{([^}]+)\\}\\}");
        Matcher matcher = pattern.matcher(content);
        
        StringBuffer result = new StringBuffer();
        int variableIndex = 1;
        
        while (matcher.find() && variableIndex <= 10) { // 最多支持10个变量
            String variableName = matcher.group(1);
            String replacement = "{Text" + variableIndex + "}";
            matcher.appendReplacement(result, replacement);
            variableIndex++;
        }
        matcher.appendTail(result);
        
        return result.toString();
    }

    /**
     * 获取文件扩展名
     * @param url
     * @return
     */
    private String getFileExtension(String url) {
        if (StringUtils.isEmpty(url)) {
            return "";
        }
        
        int startIndex = url.lastIndexOf(".") + 1;
        int endIndex = url.indexOf("?");
        if (endIndex > -1) {
            return url.substring(startIndex, endIndex);
        }
        return url.substring(startIndex);
    }
    //endregion
}
