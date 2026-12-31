package com.jd.mallcoo.sms.center.service.core.supplier;

import cn.hutool.json.JSONUtil;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.ExtendHelper;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.Md5Helper;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.UrlHelper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.contract.request.*;
import com.jd.mallcoo.sms.center.service.contract.response.CreateMMSTemplateResult;
import com.jd.mallcoo.sms.center.service.contract.response.FindMMSTemplateStatusResult;
import com.jd.mallcoo.sms.center.service.contract.response.MMSV2SendResult;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import com.jd.mallcoo.sms.center.service.core.Utils.SmsHelper;
import org.apache.commons.lang3.StringUtils;
import org.apache.http.client.methods.CloseableHttpResponse;
import org.apache.http.client.methods.HttpGet;
import org.apache.http.impl.client.CloseableHttpClient;
import org.apache.http.impl.client.HttpClients;
import org.springframework.stereotype.Component;
import reactor.util.function.Tuple2;
import reactor.util.function.Tuples;

import java.io.ByteArrayOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.time.LocalDateTime;
import java.util.*;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/**
 * @author liuxiaoqing45
 * @date 2024-05-24
 */
@Component("ShangXinTongSupplier")
public class ShangXinTongSupplier extends DefaultSupplier {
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
            var ts=ExtendHelper.ToTimestampByLong(LocalDateTime.now());
            TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
            objs.put("appKey", smsSetting.getUserId());
            objs.put("name", request.getTemplateName());
            objs.put("ts",ts);
            objs.put("notifyUrl","");
            objs.put("pushOther","");
            objs.put("modeId","");
           var  body= getCreateBody(request.getAttachments(), request.getHasParameterVariable(),false).getT1();
            body.put("subject",smsSetting.getSign());
            objs.put("content",body);
            objs.put("sign", Md5Helper.StrToMd5AllToLower(UrlHelper.urlEncode(request.getTemplateName()+ts+smsSetting.getUserId()+smsSetting.getPassword())));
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
            var message = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|msg");
            CreateMMSTemplateResult result = new CreateMMSTemplateResult();
            result.setCode(code);
            result.setMessage(message);
            if(ret.isSuccess()){
                result.setTemplateId(SmsHelper.getJsonXmlStringPath(ret.getResponse(),"json|rets.modeId"));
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
            var ts=ExtendHelper.ToTimestamp(LocalDateTime.now());
            TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
            objs.put("appKey", smsSetting.getUserId());
            objs.put("modeId", request.getTemplateId());
            objs.put("ts",ts);
            objs.put("sign",  Md5Helper.StrToMd5AllToLower(UrlHelper.urlEncode(request.getTemplateId()+ts+smsSetting.getUserId()+smsSetting.getPassword())));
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
            var message = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|msg");
            FindMMSTemplateStatusResult result = new FindMMSTemplateStatusResult();
            result.setCode(code);
            result.setMessage(message);
            if(ret.isSuccess()) {
                var status = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|rets.ydStatus");
                var statusName = "移动审核："+SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|rets.ydreason");
                var statusObj = getTemplateStatus(status);
                if(statusObj.getT1().equals(2)){
                    status = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|rets.ltStatus");
                    statusName = "联通审核："+SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|rets.ltreason");
                    statusObj = getTemplateStatus(status);
                    if(statusObj.getT1().equals(2)){
                        status = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|rets.dxStatus");
                        statusName = "电信审核："+SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|rets.dxStatus");
                        statusObj = getTemplateStatus(status);
                    }
                }
                result.setStatus(statusObj.getT1());
                result.setThirdStatus(status);
                result.setThirdStatusName(statusName);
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
            var ts=ExtendHelper.ToTimestamp(LocalDateTime.now());
            TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
            objs.put("appKey", smsSetting.getUserId());
            objs.put("custid", request.getSubmitNo());
            objs.put("modeId", request.getTemplateId());
            if (request.isHasParameterVariable()) {
                objs.put("mobiles", getSendBody(smsSetting, request));
            } else {
                objs.put("mobiles", request.getMobiles());
            }
            objs.put("ts", ts);
            objs.put("svrtype", "mallcoo");
            objs.put("sign", Md5Helper.StrToMd5AllToLower(UrlHelper.urlEncode(request.getTemplateId()+ts+smsSetting.getUserId()+smsSetting.getPassword())));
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
    public MMSV2SendResult getSendMMSResult(HttpReturn ret){
        try {
            var code = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|code");
            var message = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|msg");
            MMSV2SendResult result = new MMSV2SendResult();
            result.setCode(code);
            result.setMessage(message);
            if(ret.isSuccess()){
                result.setBatchId(SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|rets.taskId"));
            }
            return  result;
        }catch (Exception ex){
            throw  new AllowException("获取结果异常");
        }
    }
    /// <summary>
    /// 处理手机号和参数
    /// </summary>
    /// <param name="smsSetting"></param>
    /// <param name="model"></param>
    /// <returns></returns>
    private  Object getSendBody(SmsSetting smsSetting, MMSV2Request model)
    {
        List<String> parameters =new ArrayList<>();
        if (model.isHasParameterVariable())
        {
            parameters = getCreateBody(model.getAttachments(), model.isHasParameterVariable(),true).getT2();
        }
        //region  处理参数
        List<Object> objlist = new ArrayList<>();
        for (var item : model.getMobileAndParameters())
        {

            Map<String, Object> dynamicVar = new HashMap();
            dynamicVar.put("mobile", item.getMobile());
            List<String> vars=new ArrayList<>();
            for (int i = 0; i < parameters.size(); i++)
            {
                var element = parameters.get(i);
                String infor = "";
                try {
                    infor=item.getParameter().get(element).toString();
                }catch (Exception ex){

                }
                vars.add(infor);
            }
            dynamicVar.put("vars",String.join(",",vars));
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
    private Tuple2<HashMap<String, Object>, List<String>> getCreateBody(List<List<VideoMMSAttachmentsRequest>> attachments, boolean isParameterVariable,boolean isSend)
    {
        List<Object> body =new ArrayList<>();
        List<String> allVariables = new ArrayList<>();
        int sort = 1;
        for (var item: attachments) {
            for (var subItem : item)
            {
                var type=getType(subItem.getType());
                var exType=getExType(subItem.getType(),subItem.getContent());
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
                                content=content.replaceFirst("\\{\\{"+value+"\\}\\}",Matcher.quoteReplacement("{Text"+(index + 1)+"}"));
                            }
                            else
                            {
                                allVariables.add(value);
                                content=content.replaceFirst("\\{\\{"+value+"\\}\\}",Matcher.quoteReplacement("{Text"+allVariables.size()+"}"));
                            }
                        }
                        subItem.setContent(content);
                    }
                    body.add(new HashMap<String, Object>(){{
                        put("type",type);
                        put("extType",exType);
                        put("body",subItem.getContent());
                    }});
                }
                else
                {
                    body.add(new HashMap<String, Object>(){{
                        put("type",type);
                        put("extType",exType);
                        if(isSend){
                            put("body",subItem.getContent());
                        }else{
                            put("body",GetFileUrlAsBase64(subItem.getContent()));
                        }
                        put("bodyType",0);
                        put("desc","");
                    }});
                }
                sort++;
            }
        }
        return Tuples.of(new HashMap<String, Object>(){{put("mmsbody",body);}}, allVariables);
    }
    /**
     * 网络地址转base64
     * @param fileUrl
     * @return
     */
    private String GetFileUrlAsBase64(String fileUrl){
        try (CloseableHttpClient httpClient = HttpClients.createDefault()){
            HttpGet httpGet = new HttpGet(fileUrl);
            CloseableHttpResponse response = httpClient.execute(httpGet);
            InputStream inputStream = response.getEntity().getContent();
            ByteArrayOutputStream outputStream = new ByteArrayOutputStream();
            byte[] buffer = new byte[1024];
            int bytesRead;
            while ((bytesRead = inputStream.read(buffer)) != -1) {
                outputStream.write(buffer, 0, bytesRead);
            }
            byte[] fileContent = outputStream.toByteArray();
            return Base64.getEncoder().encodeToString(fileContent);
        } catch (IOException ex){
            throw new AllowException("获取资源内容失败");
        }
    }
    /**
     * 获取type
     * @param type
     * @return
     */
    private String getType(Integer type)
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
    private  String getExType(Integer type, String url)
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
    private static Tuple2<Integer, String> getTemplateStatus(String status)
    {
        switch (status)
        {
            case "1":
                //return Tuples.of(1, "平台审核中");
            case "3":
                return Tuples.of(1, "营商审核审核中");
            case "2":
                return Tuples.of(2, "审核成功");
            case "4":
            case "5":
                return Tuples.of(-1, "审核失败");
            default:
                return Tuples.of(0, "未知的状态");
        }
    }
    //endregion
}
