package com.jd.mallcoo.sms.center.service.core.supplier;

import cn.hutool.json.JSONUtil;
import com.google.common.base.Stopwatch;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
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
import java.util.concurrent.TimeUnit;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import java.util.stream.Collectors;
import java.util.stream.IntStream;

/**
 * @author liuxiaoqing45
 * @date 2025/12/16
 */
@Component("DMACloudSupplier")
public class DMACloudSupplier extends DefaultSupplier {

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
            var ts= ExtendHelper.ToTimestampByLong(LocalDateTime.now());
            TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
            objs.put("subject", request.getTemplateName());
            objs.put("campaignID", smsSetting.getSmsNonstandard().getSmsNonstandardArgs().stream()
                    .filter(s -> s.getName().equals("CampaignID")).findFirst().orElse(null).getValue());
            var  body= getCreateBody(request.getAttachments(), request.getHasParameterVariable(),false).getT1();
            objs.put("items",body);
            http.data= JsonUtil.obj2String(objs);
        }catch (Exception ex)
        {
            throw new AllowException("处理参数异常");
        }

    }

    @Override
    public HttpReturn sendRequest(HttpHelper http,HttpReturn ret) {
        Stopwatch stopwatch = Stopwatch.createStarted();
        try {
            ret.setUrl(http.url);
            ret.setRequest(http.data);
            if(!StringUtils.isEmpty(http.url)){
                var response = http.send();
                ret.setResponse(response);
            }else{
                ret.setResponse("{\"status\":\"OK\"}");
            }
        }catch (Exception ex) {
            ret.setSuccess(false);
            ret.setResponse(ex.getMessage());
            ret.setException(ex);
            ret.setHasException(true);
        } finally {
            stopwatch.stop();
            ret.setMills(stopwatch.elapsed(TimeUnit.MILLISECONDS));
        }
        return ret;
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
            var code = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|status");
            if(!code.toUpperCase().equals("OK")){
                ret.setSuccess(false);
                ret.setException(new AllowException("失败"));
                ret.setHasException(true);
            }
            CreateMMSTemplateResult result = new CreateMMSTemplateResult();
            result.setCode(code);
            if(ret.isSuccess()){
                result.setTemplateId(SmsHelper.getJsonXmlStringPath(ret.getResponse(),"json|templateId"));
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
        http.url="";
        http.data= request.getTemplateId();
    }

    @Override
    public FindMMSTemplateStatusResult getFindMMSTemplateResult(HttpReturn ret){
        try {
            var code = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|status");
            if(!code.toUpperCase().equals("OK")){
                ret.setSuccess(false);
                ret.setException(new AllowException("失败"));
                ret.setHasException(true);
            }
           // var message = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|e");
            FindMMSTemplateStatusResult result = new FindMMSTemplateStatusResult();
            result.setCode(code);
            //result.setMessage(message);
            if(ret.isSuccess()) {
                var status = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|status");
                //var statusMsg=SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|d.auditMsg");
                var statusObj = getTemplateStatus(status);
                result.setStatus(statusObj.getT1());
                result.setThirdStatus(status);
                //result.setThirdStatusName(statusMsg);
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
            var campaignID=smsSetting.getSmsNonstandard().getSmsNonstandardArgs().stream()
                    .filter(s -> s.getName().equals("CampaignID")).findFirst().orElse(null).getValue();
            if(request.isHasParameterVariable()){
                http.url=http.url+"batch_mms_variable";
                TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
                objs.put("campaignID", campaignID);
                objs.put("templateId", request.getTemplateId());
                var body=getSendBody(request);
                objs.put("parameterCount", body.getT2());
                objs.put("items",body.getT1());
                http.data = JsonUtil.obj2String(objs);
            }else{
                http.url=http.url+"batch_mms_common";
                TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
                objs.put("campaignID", campaignID);
                objs.put("templateId", request.getTemplateId());
                objs.put("mobiles", String.join(",",request.getMobiles()));
                http.data = JsonUtil.obj2String(objs);
            }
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
            var code = SmsHelper.getJsonString(ret.getResponse(), "status[0]");
            if(!code.toUpperCase().equals("OK")){
                ret.setSuccess(false);
                ret.setException(new AllowException("失败"));
                ret.setHasException(true);
            }
            MMSV2SendResult result = new MMSV2SendResult();
            result.setCode(code);
            if(ret.isSuccess()){
                result.setBatchId(SmsHelper.getJsonString(ret.getResponse(), "messageID[0]"));
                ret.setThirdMsgId(result.getBatchId());
            }
            return  result;
        }catch (Exception ex){
            throw  new AllowException("获取结果异常");
        }
    }

    /**
     * 处理手机号和参数
     * @param model
     * @return
     */
    private  Tuple2<Object,Integer> getSendBody(MMSV2Request model)
    {

        List<Object> objlist = new ArrayList<>();
        List<String> parameters =new ArrayList<>();
        parameters = getCreateBody(model.getAttachments(), model.isHasParameterVariable(),true).getT2();
        if (model.isHasParameterVariable())
        {
            int index=1;
            //region  处理参数
            for (var item : model.getMobileAndParameters())
            {

                Map<String, Object> dynamicVar = new HashMap();
                dynamicVar.put("tid", index);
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
                    dynamicVar.put("param0"+(i+1),infor);
                }
                objlist.add(dynamicVar);
            }
            //endregion
        }else{
            for (var item :model.getMobiles()){
                Map<String, Object> dynamicVar = new HashMap();
                dynamicVar.put("phone", item);
                dynamicVar.put("sequence", model.getSubmitNo());
                objlist.add(dynamicVar);
            }
        }
        return Tuples.of(objlist, parameters.size());
    }
    /**
     * 获取body
     * @param attachments
     * @param isParameterVariable
     * @return
     */
    private Tuple2<List<Object>, List<String>> getCreateBody(List<List<VideoMMSAttachmentsRequest>> attachments, boolean isParameterVariable,boolean isSend)
    {
        List<Object> body =new ArrayList<>();
        List<String> allVariables = new ArrayList<>();
        int sort = 1;
        for (var item: attachments) {
            int finalSort = sort;
            Map<String, Object> bodyItem=new HashMap<>();
            bodyItem.put("tid",finalSort);
            for (var subItem : item)
            {
                var exType=getExType(subItem.getType(),subItem.getContent());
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
                                content=content.replaceFirst("\\{\\{"+value+"\\}\\}",Matcher.quoteReplacement("[[param0"+(index + 1)+"]]"));
                            }
                            else
                            {
                                allVariables.add(value);
                                content=content.replaceFirst("\\{\\{"+value+"\\}\\}",Matcher.quoteReplacement("[[param0"+allVariables.size()+"]]"));
                            }
                        }
                        subItem.setContent(content);
                    }
                    bodyItem.put("content",subItem.getContent());
                }
                else
                {
                    bodyItem.put("imageType",exType);
                    if(isSend){
                        bodyItem.put("image",subItem.getContent());
                    }else{
                        bodyItem.put("image",GetFileUrlAsBase64(subItem.getContent()));
                    }
                }
            }
            body.add(bodyItem);
            sort++;
        }
        return Tuples.of(body, allVariables);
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
     * 获取模板状态
     * @param status
     * @return
     */
    private static Tuple2<Integer, String> getTemplateStatus(String status)
    {
        switch (status)
        {
//            case "0":
//                return Tuples.of(1, "平台审核中");
            case "OK":
                return Tuples.of(2, "审核成功");
//            case "2":
//                return Tuples.of(-1, "审核失败");
            default:
                return Tuples.of(0, "未知的状态");
        }
    }
    //endregion
}
