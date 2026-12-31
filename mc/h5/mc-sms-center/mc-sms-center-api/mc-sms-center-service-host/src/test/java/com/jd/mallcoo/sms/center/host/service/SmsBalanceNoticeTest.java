package com.jd.mallcoo.sms.center.host.service;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitScan;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsBalanceNotice;
import com.jd.mallcoo.sms.center.service.core.Utils.SmsHelper;
import org.apache.commons.lang3.StringUtils;
import org.apache.http.HttpEntity;
import org.apache.http.HttpResponse;
import org.apache.http.client.HttpClient;
import org.apache.http.client.methods.HttpGet;
import org.apache.http.client.methods.HttpPost;
import org.apache.http.entity.StringEntity;
import org.apache.http.impl.client.HttpClientBuilder;
import org.apache.http.util.EntityUtils;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.boot.web.servlet.ServletComponentScan;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.test.context.junit4.SpringRunner;

import java.io.IOException;
import java.nio.charset.Charset;
import java.time.Instant;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.util.*;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2024-01-23
 * 通知Test
 */
@RunWith(SpringRunner.class)
@SpringBootTest
@ComponentScan(basePackages = {"com.jd.mallcoo.sms.center.*", "com.jd.mallcoo.*"})
@ServletComponentScan
@RetrofitScan({"com.jd.mallcoo.sms.center.*", "com.jd.mallcoo.*"})
public class SmsBalanceNoticeTest {
    @Test
    public void BatchDataBrushing() throws IOException {
        HttpClient client = HttpClientBuilder.create().build();
        var pageIndex = 1;
        var index=1;
        var pageSize=100;
        List<SmsBalanceNoticeModel> dataList = new ArrayList();
        do {
            // 创建HttpGet请求对象
            HttpGet request = new HttpGet("http://3rdapi.mp-p.mallcoo.cn/BalanceNotice/getNoticeList?pageIndex=" + pageIndex+"&pageSize="+pageSize);
            request.setHeader("Cookie", "mp_session=0E9F3B8416DD4B3BF484C38D12CF37F99DF81CB23B557A7090BB53B9AFF824402CF4214E540A47AC7E1F11B58FC7CB20F61FB23FE411CB0B;");
            // 发送请求并获取响应
            HttpResponse response = client.execute(request);
            // 读取响应数据
            HttpEntity entity = response.getEntity();
            String responseBody = EntityUtils.toString(entity);
                ObjectMapper objectMapper = new ObjectMapper();
                SmsBalanceNoticeModel[] modelArray = objectMapper.readValue(responseBody, SmsBalanceNoticeModel[].class);
                dataList = Arrays.asList(modelArray);
            for (var item: dataList) {
                Map<String, Object> query = new LinkedHashMap<>() {
                    {
                        put("Status", item.Status);
                        put("NoticeUserName",item.NoticeUserName);
                        put("NoticeUserEmail", item.NoticeUserEmail);
                    }
                };
                var createTime=checkDate(item.CreateTime);
                var updateTime=checkDate(item.UpdateTime);
                Map<String, Object> update = new LinkedHashMap<>() {
                    {
                        put("OriginalId",item.ID);
                        put("Status", item.Status);
                        put("NoticeUserName",item.NoticeUserName);
                        put("NoticeUserEmail", item.NoticeUserEmail);
                        put("NoticeMalls", item.NoticeMalls.stream().map(item->{
                            SmsBalanceNoticeModel.NoticeMallModelV2 mallItem=new SmsBalanceNoticeModel.NoticeMallModelV2();
                            mallItem.MallId=item.MallID;
                            mallItem.MallName=item.MallName;
                            return mallItem;
                        }).collect(Collectors.toList()));
                        put("Creator", item.Creator);
                        put("CreateTime", createTime == null ? updateTime : createTime);
                        put("Updater", item.Updator);
                        put("UpdateTime", updateTime == null ? createTime : updateTime);
                    }
                };
                var smsSetting=addSmsBalanceNotice(query, update);
                if(smsSetting==null){
                    System.out.println("处理失败："+ index++);
                    System.out.println("查询条件："+ JsonUtil.obj2String(query));
                    System.out.println("内容："+ JsonUtil.obj2String(update));
                }
            }
            pageIndex++;
        }while (dataList.size()==pageSize);
    }

    public SmsBalanceNotice addSmsBalanceNotice(Map<String,Object> query, Map<String,Object> update){
        HttpClient httpClient = HttpClientBuilder.create().build();
        HttpPost httpPost = new HttpPost("http://localhost:8080/SmsBalanceNotice/BrushingData");

        try {
            // 设置请求头部信息
            httpPost.setHeader("Content-Type", "application/json");
            httpPost.setHeader("Cookie", "mp_session=57E070E2CA3F97D3DFD28C2B5D50276537B813D8879CB9859B9A0B6086B7ED9EF73B21FD5731F033CDFE86902943355111B6973DFED5065D;");

            Map<String,Object> data=new LinkedHashMap<>(){
                {
                    put("Query",query);
                    put("Update",update);
                    put("IsUpsert",true);
                }
            };

            // 构建请求体数据
            String requestBody = JsonUtil.obj2String(update);

            // 设置请求体
            StringEntity stringEntity = new StringEntity(requestBody, Charset.defaultCharset());
            httpPost.setEntity(stringEntity);

            // 发送请求并获取响应
            HttpResponse response = httpClient.execute(httpPost);

            // 获取响应状态码
            int statusCode = response.getStatusLine().getStatusCode();

            // 读取响应内容
            HttpEntity entity = response.getEntity();
            String responseBody = EntityUtils.toString(entity);
            var d= SmsHelper.getJsonXmlStringPath(responseBody,"json|d");
            return JsonUtil.string2Obj(d, SmsBalanceNotice.class);
        } catch (IOException e) {
           System.out.println(e.getMessage());
        } catch (Exception e) {
            System.out.println(e.getMessage());
        }
        return null;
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
}
