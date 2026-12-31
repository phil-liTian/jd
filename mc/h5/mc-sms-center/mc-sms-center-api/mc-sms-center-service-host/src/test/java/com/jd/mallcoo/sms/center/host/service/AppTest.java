package com.jd.mallcoo.sms.center.host.service;

import cn.hutool.core.collection.CollectionUtil;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitScan;
import com.jd.mallcoo.sms.center.common.enums.CommonEnum;
import com.jd.mallcoo.sms.center.common.enums.SMSInterfaceType;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.common.utils.StringUtil;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsNonstandard;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsNonstandardArg;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.pojo.mongo.base.DBConst;
import com.jd.mallcoo.sms.center.service.core.Utils.SmsHelper;
import com.jd.mallcoo.sms.center.service.core.service.SmsService;
import org.apache.commons.lang3.StringUtils;
import org.apache.http.HttpEntity;
import org.apache.http.HttpResponse;
import org.apache.http.client.HttpClient;
import org.apache.http.client.methods.CloseableHttpResponse;
import org.apache.http.client.methods.HttpGet;
import org.apache.http.client.methods.HttpPost;
import org.apache.http.entity.StringEntity;
import org.apache.http.impl.client.CloseableHttpClient;
import org.apache.http.impl.client.HttpClientBuilder;
import org.apache.http.impl.client.HttpClients;
import org.apache.http.util.EntityUtils;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.boot.web.servlet.ServletComponentScan;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.test.context.junit4.SpringRunner;

import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.nio.charset.Charset;
import java.time.Instant;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.util.*;
import java.util.concurrent.ConcurrentHashMap;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

import static org.junit.Assert.assertTrue;

/**
 * Unit test for simple App.
 */
@RunWith(SpringRunner.class)
@SpringBootTest
@ComponentScan(basePackages = {"com.jd.mallcoo.sms.center.*", "com.jd.mallcoo.*"})
@ServletComponentScan
@RetrofitScan({"com.jd.mallcoo.sms.center.*", "com.jd.mallcoo.*"})
public class AppTest 
{
    @Autowired
    SmsService smsService;
    /**
     * Rigorous Test :-)
     */
    @Test
    public void shouldAnswerWithTrue()
    {
        assertTrue( true );
    }

    /**
     * post请求
     */
    @Test
    public void sendPostMethod1(){
        // 1、创建一个httpClient客户端对象
        CloseableHttpClient httpClient= HttpClients.createDefault();
        // 2、创建一个HttpPost请求
        HttpPost httpPost = new HttpPost("http://smssh1.253.com/msg/send/json");
        //2.1设置请求头 发送的是json数据格式
        httpPost.setHeader("Content-type", "application/json;charset=utf-8");
        // httpPost.setHeader("Connection", "Close");

        //3.设置参数---设置消息实体 也就是携带的数据
        /*
        * 比如传递：
        * {
                "username": "aries",
                "password": "666666"
            }
         */
        String jsonStr="{\"account\":\"N314021_N6670215\",\"password\":\"ftNHpvQxzMa649\",\"phone\":\"18656310853\",\"msg\":\"尊敬的用户，您的验证码666666，30分钟内有效。为保障账户安全，请勿泄露。\",\"sendtime\":\"\",\"report\":\"\",\"extend\":\"\",\"uid\":\"\"}";
        StringEntity entity = new StringEntity(jsonStr.toString(), Charset.forName("UTF-8"));
        entity.setContentEncoding("UTF-8");  //设置编码格式
        // 发送Json格式的数据请求
        entity.setContentType("application/json");
        //把请求消息实体塞进去
        httpPost.setEntity(entity);

        //4.执行http的post请求
        CloseableHttpResponse httpResponse=null;
        InputStream inputStream=null;
        try {
            httpResponse=httpClient.execute(httpPost);
            //5.对返回的数据进行处理
            //5.1判断是否成功
            System.out.println(httpResponse.getStatusLine().getStatusCode());

            //5.2对数据进行处理
            HttpEntity httpEntity=httpResponse.getEntity();
            inputStream=httpEntity.getContent(); //获取content实体内容
            //封装成字符流来输出
            BufferedReader bufferedReader=new BufferedReader(new InputStreamReader(inputStream));
            String line="";
            while ((line=bufferedReader.readLine())!=null){
                System.out.println(line);
            }

        } catch (IOException e) {
            e.printStackTrace();
        }finally {
            //6.关闭inputStream和httpResponse
            if (inputStream!=null){
                try {
                    inputStream.close();
                } catch (IOException e) {
                    e.printStackTrace();
                }
            }
            if (httpResponse!=null){
                try {
                    httpResponse.close();
                } catch (IOException e) {
                    e.printStackTrace();
                }
            }
        }


    }

    /**
     * get请求
     * @throws IOException
     */
    @Test
    public void sendGet() throws IOException {
        HttpClient client = HttpClientBuilder.create().build();
        List<SmsSettingModel> modelList = new ArrayList();
        var pageIndex = 1;
        var index=1;
        //var names=new ArrayList<>(Arrays.asList("帐号","密码","密码(组合)","密码(MD5加密)","密码(MD5加密大写)","企业ID","手机号","短信内容","短信内容（code）","短信内容(GBK编码)","短信内容(UTF8编码)","短信内容(UTF8-Base64)","短信内容(Base64)","短信内容Base64","GuidToStringN","Guid","请求时间10132","签名10132","时间戳","时间戳(MMddHHmmss)","MD5(UserId+Password+时间戳毫秒)","签名MD5","密码MD5（密码+时间）","密码MD5（密码MD5+时间）","签名MD5-2","流水号","时间戳1","时间戳（毫秒）","sign10911","短信内容10911","token10460","Common","短信内容hex","短信内容(HEX)","签名MD5L","MLC_ScheduleDate","MLC_deadLineTime","HSSJ_Sign","HSSJ_Sign_Common","HSSJ_Sign_235","HSSJ_SignNB1872","HSSJ_Nonce","HSSJ_Content","RHZD_Msg","AoZhong","AoZhong_Time","DFYXSign","mobileList","mobile&content","YMTLAccessKey","RandomInt","SmsSign","MsToken","JHHDContent"));
        Map<String, String> supplierBean= new ConcurrentHashMap<>(){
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
                put("优讯通_国际","youXunTongSupplier");
                put("火山引擎","volcengineSupplier");
            }
        };
        Map<String,List<Long>> mallIdList=new LinkedHashMap<>();
        do {
            System.out.println("pageIndex：" + pageIndex);
            // 创建HttpGet请求对象
            HttpGet request = new HttpGet("http://3rdapi1.mp-t.mallcoo.cn/SmsSetting/getSettingNormalList?pageIndex=" + pageIndex);
            request.setHeader("Cookie", "mp_session=57E070E2CA3F97D3DFD28C2B5D50276537B813D8879CB9859B9A0B6086B7ED9EF73B21FD5731F033CDFE86902943355111B6973DFED5065D;");
            // 发送请求并获取响应
            HttpResponse response = client.execute(request);
            // 读取响应数据
            HttpEntity entity = response.getEntity();
            String responseBody = EntityUtils.toString(entity);
            try {
                ObjectMapper objectMapper = new ObjectMapper();
                SmsSettingModel[] modelArray = objectMapper.readValue(responseBody, SmsSettingModel[].class);
                modelList = Arrays.asList(modelArray);
                for (SmsSettingModel item : modelList) {
                    try {
                        Map<String, Object> query = new LinkedHashMap<>() {
                            {
                                put(DBConst.IS_DEL, false);
                                put(DBConst.MAll_ID, item.MallID);
                                put("SmsSendType", item.SmsSendType);
                                put("SmsType",item.SmsType);
                                put("OriginalId", item.ID);
                                //put("Status", item.Status);
                            }
                        };
                        var createTime=checkDate(item.CreateTime);
                        var updateTime=checkDate(item.LastUpdateTime);
                        Map<String, Object> update = new LinkedHashMap<>() {
                            {
                                put(DBConst.IS_DEL, false);
                                put(DBConst.MAll_ID, item.MallID);
                                put("SmsSendType", item.SmsSendType);
                                put("SmsType",item.SmsType);
                                put("Creator", item.CreateUser);
                                put("CreateTime", createTime==null?updateTime:createTime);
                                put("UpdaterID", item.UpdatorID);
                                put("Updater", item.LastUpdateUser);
                                put("UpdateTime", updateTime==null?createTime:updateTime);
                                put("MallName", item.MallName);
                                put("UserId", item.UserId);
                                put("Password", item.Password);
                                put("Owner", item.Owner);
                                put("Supplier", item.Supplier);
                                put("CompanyID", item.CompanyID);
                                put("BaseUrl", item.BaseUrl);
                                put("Status", item.Status);
                                put("Sign", item.Sign);
                                put("MMSType", item.MMSType);
                                put("MMSFileType", item.MMSFileType);
                                put("OriginalId", item.ID);
                                var smsNonstandardSource = item.SmsNonstandard;
                                if (smsNonstandardSource != null) {
                                    SmsNonstandard smsNonstandard = new SmsNonstandard();
                                    smsNonstandard.setMaxFrame(smsNonstandardSource.MaxFrame);
                                    smsNonstandard.setMaxDur(smsNonstandardSource.MaxDur);
                                    smsNonstandard.setMobileSpit(smsNonstandardSource.MobileSpit);
                                    smsNonstandard.setMaxMobiles(smsNonstandardSource.MaxMobiles);
                                    smsNonstandard.setSmsContentTemplate(smsNonstandardSource.SMSContentTemplate);
                                    smsNonstandard.setMmsContentTemplate(smsNonstandardSource.MMSContentTemplate);
                                    smsNonstandard.setMmsFrameTemplate(smsNonstandardSource.MMSFrameTemplate);
                                    smsNonstandard.setSmsInterfaceType(CommonEnum.getEnum(smsNonstandardSource.SMSInterfaceType, SMSInterfaceType.class));
                                    smsNonstandard.setResponsePath(smsNonstandardSource.ResposePath);
                                    smsNonstandard.setResultPath(smsNonstandardSource.ResultPath);
                                    smsNonstandard.setTrueResult(smsNonstandardSource.TrueResult);
                                    smsNonstandard.setTrueResultContain(smsNonstandardSource.TrueResultContain);
                                    smsNonstandard.setExceptionPath(smsNonstandardSource.ExceptionPath);
                                    smsNonstandard.setWebServiceTemplate(smsNonstandardSource.WebServiceTemplate);
                                    smsNonstandard.setContentType(smsNonstandardSource.ContentType);
                                    smsNonstandard.setContentEncoding(smsNonstandardSource.ContentEncoding);
                                    smsNonstandard.setContentEncodingOther(smsNonstandardSource.ContentEncodingOther);
                                    smsNonstandard.setUserAgent(smsNonstandardSource.UserAgent);
                                    smsNonstandard.setHeaders(smsNonstandardSource.Headers);
                                    smsNonstandard.setHttpEncoding(smsNonstandardSource.HttpEncoding);
                                    if (!CollectionUtil.isEmpty(smsNonstandardSource.SmsNonstandardArgs)) {
                                        smsNonstandard.setSmsNonstandardArgs(smsNonstandardSource.SmsNonstandardArgs.stream().map(subItem -> {
                                            SmsNonstandardArg smsNonstandardArg = new SmsNonstandardArg();
                                            smsNonstandardArg.setName(subItem.Name);
                                            smsNonstandardArg.setValue(subItem.Value);
                                            return smsNonstandardArg;
                                        }).collect(Collectors.toList()));
                                    }
                                    if (!CollectionUtil.isEmpty(smsNonstandardSource.MMSNonstandardArgs)) {
                                        smsNonstandard.setMmsNonstandardArgs(smsNonstandardSource.MMSNonstandardArgs.stream().map(item -> {
                                            SmsNonstandardArg smsNonstandardArg = new SmsNonstandardArg();
                                            smsNonstandardArg.setName(item.Name);
                                            smsNonstandardArg.setValue(item.Value);
                                            return smsNonstandardArg;
                                        }).collect(Collectors.toList()));
                                    }
                                    smsNonstandard.setWsExceptionType(smsNonstandardSource.WSExceptionType);
                                    if (!CollectionUtil.isEmpty(smsNonstandardSource.WsExcepitons)) {
                                        smsNonstandard.setWsExceptions(smsNonstandardSource.WsExcepitons.stream().map(item -> {
                                            SmsNonstandardArg smsNonstandardArg = new SmsNonstandardArg();
                                            smsNonstandardArg.setName(item.Name);
                                            smsNonstandardArg.setValue(item.Value);
                                            return smsNonstandardArg;
                                        }).collect(Collectors.toList()));
                                    }
                                    put("SmsNonstandard", smsNonstandard);
                                }
                            }
                        };
                        var smsSetting=smsService.addSmsSetting(query, update);
                        if(smsSetting==null){
                            System.out.println("处理失败："+ index++);
                            System.out.println("查询条件："+ JsonUtil.obj2String(query));
                            System.out.println("内容："+ JsonUtil.obj2String(update));
                        }
                    } catch (Exception ex) {
                        System.out.println("单次处理数据有问题");
                        System.out.println(ex.getMessage());
                    }
                }
            } catch (Exception ex) {
                System.out.println(ex.getMessage());
                // 处理响应数据
                System.out.println(responseBody);
                modelList = new ArrayList();
            } finally {
                System.out.println(JsonUtil.obj2String(mallIdList));
                pageIndex++;
            }

        } while (modelList.size() == 10&&pageIndex<6);

    }

    public SmsSetting addSmsSetting(Map<String,Object> query,Map<String,Object> update){
        HttpClient httpClient = HttpClientBuilder.create().build();
        HttpPost httpPost = new HttpPost("https://mp.mallcoo.cn/api/smscenter/SmsSetting/BrushingData");

        try {
            // 设置请求头部信息
            httpPost.setHeader("Content-Type", "application/json");
            httpPost.setHeader("Cookie","mp_session=0E9F3B8416DD4B3BF484C38D12CF37F99DF81CB23B557A7090BB53B9AFF824402CF4214E540A47AC7E1F11B58FC7CB20F61FB23FE411CB0B;");

            Map<String,Object> data=new LinkedHashMap<>(){
                {
                    put("Query",query);
                    put("Update",update);
                    put("IsUpsert",true);
                }
            };

            // 构建请求体数据
            String requestBody = JsonUtil.obj2String(data);

            // 设置请求体
            StringEntity stringEntity = new StringEntity(requestBody,Charset.defaultCharset());
            httpPost.setEntity(stringEntity);

            // 发送请求并获取响应
            HttpResponse response = httpClient.execute(httpPost);

            // 获取响应状态码
            int statusCode = response.getStatusLine().getStatusCode();

            // 读取响应内容
            HttpEntity entity = response.getEntity();
            String responseBody = EntityUtils.toString(entity);
            var d=SmsHelper.getJsonXmlStringPath(responseBody,"json|d");
            return JsonUtil.string2Obj(d,SmsSetting.class);
        } catch (IOException e) {
            e.printStackTrace();
        } catch (Exception e) {
            throw new RuntimeException(e);
        }
        return null;
    }
    ///**
    // * 发送短信消息
    // */
    //@Test
    //public void  sendMessage()
    //{
    //    List<String>  suppliers=new ArrayList<>();
    //   var List =smsService.getSmsSetting(SmsSendTypeEnum.VERIFY_SMS);
    //   for (var item:List){
    //
    //   }
    //   System.out.println(size);
    //}

    private  void getMap(Map<String, Object> sourceData){

    }

    @Test
    public void getFieldName(){
         Map<String,String> fieldNames=new LinkedHashMap<>(){
             {
                 //region 主表
                 put("CreateUser","Creator");
                 put("CreateTime","CreateTime");
                 put("UpdatorID","UpdaterID");
                 put("Updator","Updater");
                 put("UpdateTime","UpdateTime");
                 put("MallID","MallID");
                 put("MallName","MallName");
                 put("UserId","UserId");
                 put("Password","Password");
                 put("Owner","Owner");
                 put("Supplier","Supplier");
                 put("CompanyID","CompanyID");
                 put("BaseUrl","BaseUrl");
                 put("SmsSendType","SmsSendType");
                 put("SmsType","SmsType");
                 //put("SmsNonstandard","SmsNonstandard");
                 put("Status","Status");
                 put("Sign","Sign");
                 put("MMSType","MMSType");
                 put("MMSFileType","MMSFileType");
                 put("ID","OriginalId");
                 //endregion
             }
         };
         Map<String,String> subFieldNames=new LinkedHashMap<>(){
             {
                 //region SmsNonstandard
                 put("MaxFrame","MaxFrame");
                 put("MaxDur","MaxDur");
                 put("MobileSpit","MobileSpit");
                 put("MaxMobiles","MaxMobiles");
                 put("SMSContentTemplate","SMSContentTemplate");
                 put("MMSContentTemplate","MMSContentTemplate");
                 put("MMSFrameTemplate","MMSFrameTemplate");
                 put("SMSInterfaceType","SMSInterfaceType");
                 put("ResposePath","ResponsePath");
                 put("ResultPath","ResultPath");
                 put("TrueResult","TrueResult");
                 put("TrueResultContain","TrueResultContain");
                 put("ExceptionPath","ExceptionPath");
                 put("WebServiceTemplate","WebServiceTemplate");
                 put("ContentType","ContentType");
                 put("ContentEncoding","ContentEncoding");
                 put("ContentEncodingOther","ContentEncodingOther");
                 put("UserAgent","UserAgent");
                 put("Headers","Headers");
                 put("HttpEncoding","HttpEncoding");
                 put("SmsNonstandardArgs","SmsNonstandardArgs");
                 put("MMSNonstandardArgs","MMSNonstandardArgs");
                 put("WSExceptionType","WsExceptionType");
                 put("WsExcepitons","WsExceptions");
                 //endregion
             }
         };
        for (Map.Entry<String, String> entry : fieldNames.entrySet()) {
                    String key=entry.getKey();
                    Object value=entry.getValue();
                    System.out.println("put(\""+value+"\",item."+key+")");
        }
        System.out.println("SmsNonstandard smsNonstandard=new SmsNonstandard()");
        for (Map.Entry<String, String> entry : subFieldNames.entrySet()) {
            String key=entry.getKey();
            Object value=entry.getValue();
            System.out.println("smsNonstandard.set"+value+"(smsNonstandardSource."+key+");");
        }

        //System.out.println(JsonUtil.obj2String(fieldNames));
        // if(!fieldNames.containsKey(key)){
        //     System.out.println(key);
        // }
        // return  fieldNames.get(key);
    }

    public LocalDateTime checkDate(String value){
        if(StringUtils.isEmpty(value)||value.indexOf("/Date(")<0){
            return null;
        }
        String timestamp = value.replaceAll("\\D+", "");
        long timestampLong = Long.parseLong(timestamp);
        Instant instant = Instant.ofEpochMilli(timestampLong);
        LocalDateTime localDateTime = LocalDateTime.ofInstant(instant, ZoneId.systemDefault());
        return  localDateTime;
    }

    /**
     * 获取通用功能的名称
     */
    @Test
    public void  getNames(){
       var code="   #region 获取参数\n" +
               "            foreach (var smsNonstandardArg in smsSetting.SmsNonstandard.SmsNonstandardArgs)\n" +
               "            {\n" +
               "                if (smsNonstandardArg.Name == \"帐号\")\n" +
               "                {\n" +
               "                    objs.Add(smsSetting.UserId);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"密码\")\n" +
               "                {\n" +
               "                    objs.Add(smsSetting.Password);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"密码(组合)\")\n" +
               "                {\n" +
               "                    string pwd = string.Format(\"{0}00000000{1}{2}\", smsSetting.UserId, smsSetting.Password, time.ToString(\"MMddHHmmss\"));\n" +
               "                    objs.Add(pwd.StrToMd5All().ToLower());\n" +
               "                }\n" +
               "\n" +
               "\n" +
               "                else if (smsNonstandardArg.Name == \"密码(MD5加密)\")\n" +
               "                {\n" +
               "                    objs.Add(smsSetting.Password.StrToMd5All().ToLower());\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"密码(MD5加密大写)\")\n" +
               "                {\n" +
               "                    objs.Add(smsSetting.Password.StrToMd5All());\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"企业ID\")\n" +
               "                {\n" +
               "                    objs.Add(smsSetting.CompanyID);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"手机号\")\n" +
               "                {\n" +
               "                    objs.Add(mobile);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"短信内容\")\n" +
               "                {\n" +
               "                    content = string.Format(smsSetting.SmsNonstandard.SMSContentTemplate, content);\n" +
               "                    if (!string.IsNullOrWhiteSpace(smsSetting.SmsNonstandard.ContentEncoding))\n" +
               "                    {\n" +
               "                        content = System.Web.HttpUtility.UrlEncode(content, Encoding.GetEncoding(smsSetting.SmsNonstandard.ContentEncoding));\n" +
               "                    }\n" +
               "                    else if (smsSetting.SmsNonstandard.SMSInterfaceType == SMSInterfaceType.HttpGet)\n" +
               "                    {\n" +
               "                        content = System.Web.HttpUtility.UrlEncode(content);\n" +
               "                    }\n" +
               "                    objs.Add(content);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"短信内容（code）\")\n" +
               "                {\n" +
               "                    objs.Add(content.Substring(12, 4));\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"短信内容(GBK编码)\")\n" +
               "                {\n" +
               "                    content = string.Format(smsSetting.SmsNonstandard.SMSContentTemplate, content);\n" +
               "                    content = System.Web.HttpUtility.UrlEncode(content, Encoding.GetEncoding(\"GBK\"));\n" +
               "\n" +
               "                    objs.Add(content);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"短信内容(UTF8编码)\")\n" +
               "                {\n" +
               "                    content = string.Format(smsSetting.SmsNonstandard.SMSContentTemplate, content);\n" +
               "                    content = HttpUtility.UrlEncode(content, Encoding.GetEncoding(\"utf-8\"));\n" +
               "\n" +
               "                    objs.Add(content);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"短信内容(UTF8-Base64)\")\n" +
               "                {\n" +
               "                    content = string.Format(smsSetting.SmsNonstandard.SMSContentTemplate, content);\n" +
               "                    content = content.ContentBase64Encode();\n" +
               "\n" +
               "                    objs.Add(content);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"短信内容(Base64)\")\n" +
               "                {\n" +
               "                    content = string.Format(smsSetting.SmsNonstandard.SMSContentTemplate, content);\n" +
               "                    content = content.Base64Encode();\n" +
               "\n" +
               "                    objs.Add(content);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"短信内容Base64\")\n" +
               "                {\n" +
               "                    content = string.Format(smsSetting.SmsNonstandard.SMSContentTemplate, content);\n" +
               "                    if (!string.IsNullOrWhiteSpace(smsSetting.SmsNonstandard.ContentEncoding))\n" +
               "                    {\n" +
               "                        content = content.Base64Encode(Encoding.GetEncoding(smsSetting.SmsNonstandard.ContentEncoding));\n" +
               "                    }\n" +
               "                    else if (smsSetting.SmsNonstandard.SMSInterfaceType == SMSInterfaceType.HttpGet)\n" +
               "                    {\n" +
               "                        content = content.Base64Encode();\n" +
               "                    }\n" +
               "                    objs.Add(content);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"GuidToStringN\")\n" +
               "                {\n" +
               "                    objs.Add(Guid.NewGuid().ToString(\"N\"));\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"Guid\")\n" +
               "                {\n" +
               "                    objs.Add(Guid.NewGuid().ToString());\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"请求时间10132\")\n" +
               "                {\n" +
               "                    objs.Add(paramRequestTime10132);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"签名10132\")\n" +
               "                {\n" +
               "                    Dictionary<string, string> dic = new Dictionary<string, string>();\n" +
               "                    dic.Add(\"AppId\", \"Mallcoo\");\n" +
               "                    dic.Add(\"RequestTime\", paramRequestTime10132);\n" +
               "                    dic.Add(\"Secret\", \"XdeKjU6pG/I=3Xa2Hc6dwMc=YVFkmq7D1jo=arUlgHvSw6k=\");\n" +
               "                    var para = new ContentHelper().JoinToString(dic);\n" +
               "                    var sign = para.SHA2Encrypt();\n" +
               "                    objs.Add(sign);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"时间戳\")   //非真正时间戳，10449商场所用\n" +
               "                {\n" +
               "                    objs.Add(time.ToString(\"yyyyMMddHHmmss\"));\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"时间戳(MMddHHmmss)\")\n" +
               "                {\n" +
               "                    objs.Add(time.ToString(\"MMddHHmmss\"));\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"MD5(UserId+Password+时间戳毫秒)\")\n" +
               "                {\n" +
               "                    String sign = smsSetting.UserId + smsSetting.Password + time.ToTimestampMs();\n" +
               "                    objs.Add(sign.StrToMd5All().ToLower());\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"签名MD5\")\n" +
               "                {\n" +
               "                    string sign = smsSetting.UserId + smsSetting.Password + time.ToString(\"yyyyMMddHHmmss\");\n" +
               "                    objs.Add(sign.StrToMd5All());\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"签名MD5L\"))\n" +
               "                {\n" +
               "                    string sign = smsSetting.UserId + smsSetting.Password + time.ToString(\"yyyyMMddHHmmss\");\n" +
               "                    objs.Add(sign.StrToMd5All().ToLower());\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"密码MD5（密码+时间）\")\n" +
               "                {\n" +
               "                    string pwdAndTime = smsSetting.Password + time.ToString(\"yyyyMMddHHmmss\");\n" +
               "                    objs.Add(pwdAndTime.StrToMd5All().ToLower());\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"密码MD5（密码MD5+时间）\")\n" +
               "                {\n" +
               "                    string pwdMd5AndTime = smsSetting.Password.StrToMd5All().ToLower() + time.ToString(\"yyyyMMddHHmmss\");\n" +
               "                    objs.Add(pwdMd5AndTime.StrToMd5All().ToLower());\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"签名MD5-2\")   //md5(username+md5(password)+timestamp)\n" +
               "                {\n" +
               "                    var md5Pwd = smsSetting.Password.StrToMd5All().ToLower();\n" +
               "                    var md5Sign = (smsSetting.UserId + md5Pwd + time.ToTimestamp()).StrToMd5All().ToLower();\n" +
               "                    objs.Add(md5Sign);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"流水号\")   //信息编号，流水号（时间戳加随机数）\n" +
               "                {\n" +
               "                    var serialNo = time.ToTimestamp() + new Random().Next(10000, 100000);\n" +
               "                    objs.Add(serialNo);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"时间戳1\")   //真正时间戳，精确到秒\n" +
               "                {\n" +
               "                    objs.Add(time.ToTimestamp());\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"时间戳（毫秒）\")   //真正时间戳，精确到毫秒\n" +
               "                {\n" +
               "                    objs.Add(time.ToTimestampMs());\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"sign10911\")   //10911的签名\n" +
               "                {\n" +
               "                    string pwdAndTime = smsSetting.UserId + smsSetting.Password + time.ToTimestampMs();\n" +
               "                    objs.Add(pwdAndTime.StrToMd5All().ToLower());\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"短信内容10911\")   //10911营销短信的发送请求内容\n" +
               "                {\n" +
               "                    var list = new List<string>();\n" +
               "                    string[] mobileList;\n" +
               "                    mobileList = mobile.Split(',');\n" +
               "\n" +
               "                    foreach (var phone in mobileList)\n" +
               "                    {\n" +
               "                        list.Add(new\n" +
               "                        {\n" +
               "                            mobile = phone,\n" +
               "                            msgid = time.ToTimestamp() + new Random().Next(10000, 100000),\n" +
               "                            exno = \"\"\n" +
               "                        }.ToJson());\n" +
               "\n" +
               "                    }\n" +
               "                    objs.Add(string.Join(\",\", list.ToArray()));\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"token10460\")\n" +
               "                {//10460专属token\n" +
               "                    var hp = new HttpHelper();\n" +
               "                    string data = \"{\\\"appid\\\":\\\"n135c2rmzjtlezhzte\\\",\\\"secret\\\":\\\"ouhn8ktd7czqoea1pidlc723cr3rh2rr\\\"}\";\n" +
               "                    hp.ContentType = \"application/json\";\n" +
               "                    hp.datas = data;\n" +
               "\n" +
               "                    var result = hp.PostRequest(\"http://spc.exands.com/api/access_token\");\n" +
               "                    JObject json = JObject.Parse(result);\n" +
               "                    string token = (string)json[\"data\"];\n" +
               "                    objs.Add(token);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"Common\")   //10689上海张江绿地缤纷广场的公共参数加密\n" +
               "                {\n" +
               "                    string apiKey = smsSetting.UserId;//ApiKey\n" +
               "                    string timestamp = time.ToTimestampMs();\n" +
               "                    string secretKey = smsSetting.Password;//EncryptedSecretKey\n" +
               "                    string signature = (apiKey + timestamp).HMACSHA1Encrypt(secretKey, Encoding.UTF8).ToLower();\n" +
               "\n" +
               "                    var commonJson = new\n" +
               "                    {\n" +
               "                        client = new { },\n" +
               "                        auth = new\n" +
               "                        {\n" +
               "                            apiKey = apiKey,\n" +
               "                            timestamp = timestamp,\n" +
               "                            signature = signature\n" +
               "                        }\n" +
               "                    }.ToJson();\n" +
               "                    string common = commonJson.StrToHex();\n" +
               "                    objs.Add(common);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"短信内容hex\")   //10689\n" +
               "                {\n" +
               "                    content = string.Format(smsSetting.SmsNonstandard.SMSContentTemplate, content);\n" +
               "                    content = content.StrToHex();\n" +
               "                    objs.Add(content);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name == \"短信内容(HEX)\")\n" +
               "                {\n" +
               "                    content = content.StrToHex(\"GB2312\");\n" +
               "                    objs.Add(content);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"MLC_ScheduleDate\"))//上海美罗城\n" +
               "                {\n" +
               "                    objs.Add(DateTime.Now.AddDays(-1).ToString(\"yyyy-MM-dd HH:mm:ss\"));\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"MLC_deadLineTime\"))//上海美罗城\n" +
               "                {\n" +
               "                    objs.Add(DateTime.Now.AddHours(2).ToString(\"yyyy-MM-dd HH:mm:ss\"));\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"HSSJ_Sign\"))\n" +
               "                {\n" +
               "                    var signList = new List<string>() { time.ToTimestamp(), time.ToTimestamp(), \"1515490893\", \"141\", \"f6a82cf0926d4ded915f2f3f5d76210e\" };\n" +
               "                    signList.Sort();\n" +
               "                    var result = string.Join(\"\", signList).SHAEncrypt();\n" +
               "                    objs.Add(result);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"HSSJ_Sign_Common\") && !string.IsNullOrEmpty(smsNonstandardArg.Value))\n" +
               "                {\n" +
               "                    var configs = smsNonstandardArg.Value.Split('_');\n" +
               "                    if (configs.Length != 3)\n" +
               "                        objs.Add(\"\");\n" +
               "                    else\n" +
               "                    {\n" +
               "                        var signList = new List<string>() {\n" +
               "                            time.ToTimestamp(),\n" +
               "                            time.ToTimestamp(),\n" +
               "                            configs[0],\n" +
               "                            configs[1],\n" +
               "                            configs[2]};\n" +
               "                        signList.Sort();\n" +
               "                        var result = string.Join(\"\", signList).SHAEncrypt();\n" +
               "                        objs.Add(result);\n" +
               "                    }\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"HSSJ_Sign_235\"))\n" +
               "                {\n" +
               "                    var signList = new List<string>() { time.ToTimestamp(), time.ToTimestamp(), \"1515490991\", \"235\", \"0e3856b556f54cd3877881af56485625\" };\n" +
               "                    signList.Sort();\n" +
               "                    var result = string.Join(\"\", signList).SHAEncrypt();\n" +
               "                    objs.Add(result);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"HSSJ_SignNB1872\"))\n" +
               "                {\n" +
               "                    var signList = new List<string>() { time.ToTimestamp(), time.ToTimestamp(), \"1515490901\", \"149\", \"99714a6bb61b4aada4c6b6132b229384\" };\n" +
               "                    signList.Sort();\n" +
               "                    var result = string.Join(\"\", signList).SHAEncrypt();\n" +
               "                    objs.Add(result);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"HSSJ_Nonce\"))\n" +
               "                {\n" +
               "                    objs.Add(time.ToTimestamp());\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"HSSJ_Content\"))\n" +
               "                {\n" +
               "                    content = Regex.Replace(content.Replace(\"30分钟\", \"\"), @\"[^0-9]+\", \"\");\n" +
               "                    objs.Add(content);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"RHZD_Msg\"))\n" +
               "                {\n" +
               "                    var msglist = new List<object>();\n" +
               "                    content = string.Format(smsSetting.SmsNonstandard.SMSContentTemplate, content);\n" +
               "                    content = HttpUtility.UrlEncode(content, Encoding.GetEncoding(\"utf-8\"));\n" +
               "                    if (mobile.Contains(\",\"))\n" +
               "                    {\n" +
               "                        for (int i = 0; i < mobile.Split(',').Length; i++)\n" +
               "                        {\n" +
               "                            var msg = new { phone = mobile.Split(',')[i], context = content };\n" +
               "                            msglist.Add(msg);\n" +
               "                        }\n" +
               "                    }\n" +
               "                    else\n" +
               "                    {\n" +
               "                        var msg = new { phone = mobile, context = content };\n" +
               "                        msglist.Add(msg);\n" +
               "                    }\n" +
               "                    objs.Add(msglist.ToJson());\n" +
               "                }\n" +
               "                /* MD516位+Time */\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"AoZhong\"))\n" +
               "                {\n" +
               "                    string pwdMd5AndTime = (smsSetting.Password.MD5Encrypt(16).ToLower() + time.ToString(\"HHmmssfff\")).MD5Encrypt();\n" +
               "                    objs.Add(pwdMd5AndTime.ToLower());\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"AoZhong_Time\"))\n" +
               "                {\n" +
               "                    objs.Add(time.ToString(\"HHmmssfff\"));\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"DFYXSign\"))\n" +
               "                {\n" +
               "                    string signStr = string.Format(\"{0}{1}{2}{3}\", smsSetting.UserId, smsSetting.Password.MD5Encrypt(), content, time.ToTimestamp()).UrlEncode().Replace(\"%20\", \"+\");\n" +
               "                    objs.Add(signStr.MD5Encrypt());\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"mobileList\"))\n" +
               "                {\n" +
               "                    if (mobile != null)\n" +
               "                    {\n" +
               "                        objs.Add(mobile.Split(',').ToJson());\n" +
               "                    }\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"mobile&content\"))\n" +
               "                {\n" +
               "                    if (mobile != null)\n" +
               "                    {\n" +
               "                        objs.Add(string.Join(\"&\", mobile.Split(',').Select(s => string.Format(smsSetting.SmsNonstandard.SMSContentTemplate, s + \"=\" + content))));\n" +
               "                    }\n" +
               "                }\n" +
               "                // 微网通联AccessKey\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"YMTLAccessKey\"))\n" +
               "                {\n" +
               "                    string pwd = (smsSetting.Password + \"SMmsEncryptKey\").MD5Encrypt().ToUpper();\n" +
               "                    string Phone = \"\";\n" +
               "                    if (!string.IsNullOrEmpty(mobile))\n" +
               "                    {\n" +
               "                        Phone = mobile.Split(smsSetting.SmsNonstandard.MobileSpit.ToCharArray())[0];\n" +
               "                    }\n" +
               "                    Dictionary<string, string> dic = new Dictionary<string, string>()\n" +
               "                    {\n" +
               "                        { \"AccountId\",smsSetting.UserId},\n" +
               "                        { \"PhoneNos\",Phone},\n" +
               "                        { \"Password\",pwd},\n" +
               "                        { \"Random\",random},\n" +
               "                        { \"Timestamp\",time.ToTimestamp()}\n" +
               "                    };\n" +
               "                    string strEncrypt = string.Join(\"&\", dic.Select(d => d.Key + \"=\" + d.Value));\n" +
               "                    string sign = strEncrypt.SHA256().ToLower();\n" +
               "                    objs.Add(sign);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"RandomInt\"))\n" +
               "                {\n" +
               "                    objs.Add(random);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"SmsSign\"))\n" +
               "                {\n" +
               "                    objs.Add(smsSetting.Sign);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"MsToken\"))\n" +
               "                {\n" +
               "                    var secret = smsSetting.Password;\n" +
               "                    var token = (\"account=\" + smsSetting.UserId + \"&ts=\" + time.ToString(\"yyyyMMddHHmmss\") + \"&secret=\" + secret).SHA1Encrypt(Encoding.UTF8);\n" +
               "                    objs.Add(token);\n" +
               "                }\n" +
               "                else if (smsNonstandardArg.Name.Equals(\"JHHDContent\"))\n" +
               "                {\n" +
               "                    List<string> con = new List<string>();\n" +
               "                    if (!string.IsNullOrWhiteSpace(mobile))\n" +
               "                    {\n" +
               "                        var arr = mobile.Split(smsSetting.SmsNonstandard.MobileSpit.ToCharArray());\n" +
               "                        if (arr != null && arr.Length > 0)\n" +
               "                        {\n" +
               "                            foreach (var item in arr)\n" +
               "                            {\n" +
               "                                con.Add(smsNonstandardArg.Value.Replace(\"{0}\", item).Replace(\"{1}\", content));\n" +
               "                            }\n" +
               "                        }\n" +
               "                    }\n" +
               "                    if (con.Any())\n" +
               "                    {\n" +
               "                        objs.Add(string.Join(\",\", con));\n" +
               "                    }\n" +
               "                }\n" +
               "                else\n" +
               "                {\n" +
               "                    objs.Add(smsNonstandardArg.Value);\n" +
               "                }\n" +
               "            }\n" +
               "            #endregion";
        String pattern = "smsNonstandardArg.Name == \"(.*?)\"";
        Pattern regex = Pattern.compile(pattern);
        Matcher matcher = regex.matcher(code);
        var arraysList="";
        var index=1;
        while (matcher.find()) {
            String match = matcher.group(1);
            arraysList+="\""+match+"\""+",";
            System.out.println((index++)+":"+match);
        }

         pattern = "smsNonstandardArg.Name.Equals\\(\"(.*?)\"\\)";
         regex = Pattern.compile(pattern);
         matcher = regex.matcher(code);

        while (matcher.find()) {
            String match = matcher.group(1);
            arraysList+="\""+match+"\""+",";
            System.out.println((index++)+":"+match);
        }
        System.out.println(StringUtil.TrimEnd(arraysList,",") );
        System.out.println("new ArrayList<>(Arrays.asList("+StringUtil.TrimEnd(arraysList,",")+"))");
    }
}
