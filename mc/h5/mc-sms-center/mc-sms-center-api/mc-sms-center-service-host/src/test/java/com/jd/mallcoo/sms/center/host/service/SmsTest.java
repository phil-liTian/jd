package com.jd.mallcoo.sms.center.host.service;

import cn.hutool.extra.spring.SpringUtil;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitScan;
import com.jd.mallcoo.sms.center.common.enums.SmsSendTypeEnum;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.contract.request.HttpReturn;
import com.jd.mallcoo.sms.center.service.contract.request.SendRequest;
import com.jd.mallcoo.sms.center.service.core.service.SmsService;
import com.jd.mallcoo.sms.center.service.core.supplier.SupplierAdapter;
import org.apache.commons.lang3.StringUtils;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.boot.web.servlet.ServletComponentScan;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.test.context.junit4.SpringRunner;
import org.springframework.util.CollectionUtils;
import reactor.util.function.Tuple2;
import reactor.util.function.Tuples;

import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStreamReader;
import java.net.HttpURLConnection;
import java.net.URL;
import java.nio.charset.Charset;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.concurrent.Callable;
import java.util.concurrent.Executors;
import java.util.concurrent.Future;
import java.util.concurrent.ThreadPoolExecutor;

/**
 * @author lxq
 * @date 2023-05-25
 */
@RunWith(SpringRunner.class)
@SpringBootTest
@ComponentScan(basePackages = {"com.jd.mallcoo.sms.center.*", "com.jd.mallcoo.*"})
@ServletComponentScan
@RetrofitScan({"com.jd.mallcoo.sms.center.*", "com.jd.mallcoo.*"})
public class SmsTest {

    @Autowired
    SmsService smsService;
    @Test
    public void smsSendV1(){
        SmsService smsService= SpringUtil.getBean(SmsService.class);
        SendRequest sendRequest=new SendRequest();
        sendRequest.setMallId(10010);
        sendRequest.setSource("");
        sendRequest.setSmsSendType(2);
        sendRequest.setMessage("【港汇恒隆】尊敬的会员，您好！感谢您光临上海港汇恒隆广场，为您送上<800元减200元指定零售券>一张（逾150家商户可用），已发送至您的卡包，点击查看 3.cn/1-0elpW7q \\n\\n您可于3日内在港汇恒隆指定店铺使用，2024/3/1-2024/3/31累计消费满2万元更可额外获赠2万积分(将于活动结束后7个工作日推送)！\\n恒隆会祝您购物愉快。拒收请回复R");
        sendRequest.setMobile("18656310853");
        try {
            smsService.send(sendRequest,2);
            System.out.println("成功");
        } catch (Exception ex) {
            System.out.println(ex.getMessage());
        }
    }

    @Test
    public void smsSend(){
        SmsService smsService= SpringUtil.getBean(SmsService.class);
        SendRequest sendRequest=new SendRequest();
        sendRequest.setMallId(10296);
        sendRequest.setSource("");
        sendRequest.setSmsSendType(0);
        sendRequest.setMessage("尊敬的用户，您的验证码10296，30分钟内有效。为保障账户安全，请勿泄露。");
        sendRequest.setMobile("18656310853");
        try {
            smsService.send(sendRequest,0);
            System.out.println("成功");
        } catch (Exception ex) {
            System.out.println(ex.getMessage());
        }
    }

    @Test
    public void smsSends(){
        SmsService smsService= SpringUtil.getBean(SmsService.class);
        SendRequest sendRequest=new SendRequest();
        sendRequest.setMallId(12676);
        sendRequest.setSource("");
        sendRequest.setSmsSendType(2);
        sendRequest.setMessage("尊敬的用户，您的验证码12767，30分钟内有效。为保障账户安全，请勿泄露。");
        sendRequest.setMobiles(Arrays.asList("18656310853","17317248663"));
        try {
            smsService.sends(sendRequest);
            System.out.println("成功");
        } catch (Exception ex) {
            System.out.println(ex.getMessage());
        }
    }

    /**
     * 批量测试
     */
    @Test
    public void  batchSend(){
        List<String> supplier=new ArrayList<>();
        List<Long> mallIds=new ArrayList<>();
        //获取正常的验证短信
        var smsSettings=smsService.getSmsSetting(SmsSendTypeEnum.VERIFY_SMS);
        List<Callable<Tuple2<SmsSetting,HttpReturn>>> tasks = new ArrayList<>();
        for (int i = 0; i < smsSettings.size(); i++) {
            var smsSetting=smsSettings.get(i);
            if(!StringUtils.isEmpty(smsSetting.getSupplier())){
                if(supplier.stream().anyMatch(item->item.equals(smsSetting.getSupplier()))){
                    continue;
                }
                supplier.add(smsSetting.getSupplier());
            }
            tasks.add(new Callable() {
                @Override
                public Tuple2<SmsSetting, HttpReturn> call() {
                    try {
                        SupplierAdapter adapter = new SupplierAdapter(smsSetting,"18656310853","尊敬的用户，您的验证码"+smsSetting.getMallId()+"，30分钟内有效。为保障账户安全，请勿泄露。",new ArrayList<>());
                        var ret = adapter.makeRequest();
                        return Tuples.of(smsSetting, ret);
                    } catch (Exception ex) {
                        HttpReturn http=new HttpReturn();
                        http.setError(ex.getMessage());
                        return Tuples.of(smsSetting, http);
                    }
                }
            });
        }
        if (!CollectionUtils.isEmpty(tasks)) {
            try {
                // 创建一个线程池
                ThreadPoolExecutor executor = (ThreadPoolExecutor) Executors.newFixedThreadPool(10);
                try {
                    // 并发执行任务
                    List<Future<Tuple2<SmsSetting,HttpReturn>>> futureResults = executor.invokeAll(tasks);
                    // 处理任务结果
                    for (Future<Tuple2<SmsSetting,HttpReturn>> futureResult : futureResults) {
                        try {
                            Tuple2<SmsSetting,HttpReturn> data = futureResult.get();
                            if(!data.getT2().isSuccess()){
                                mallIds.add(data.getT1().getMallId());
                            }
                            System.out.println(JsonUtil.obj2String(data.getT1())+"=>"+JsonUtil.obj2String(data.getT2()));
                        } catch (Exception e) {
                            System.out.println("异常");
                        }
                    }
                } catch (Exception ex) {
                    System.out.println("异常");
                } finally {
                    // 关闭线程池
                    executor.shutdown();
                }
            } catch (Exception ex) {
                System.out.println("异常");
            }
        }
        System.out.println(JsonUtil.obj2String(mallIds));
    }
    /**
     * 批量测试
     */
    @Test
    public void  batchSendV2(){
        List<String> supplier=new ArrayList<>();
        List<Long> mallIds=new ArrayList<>();
        //获取正常的验证短信
        var smsSettings=smsService.getSmsSetting(SmsSendTypeEnum.VERIFY_SMS);
        for (int i = 0; i < smsSettings.size(); i++) {
            var smsSetting=smsSettings.get(i);
            if(!StringUtils.isEmpty(smsSetting.getSupplier())){
                if(supplier.stream().anyMatch(item->item.equals(smsSetting.getSupplier()))){
                    continue;
                }
                supplier.add(smsSetting.getSupplier());
            }
            SmsService smsService= SpringUtil.getBean(SmsService.class);
            SendRequest sendRequest=new SendRequest();
            sendRequest.setMallId(smsSetting.getMallId());
            sendRequest.setSource("");
            sendRequest.setSmsSendType(0);
            sendRequest.setMessage("尊敬的用户，您的验证码"+smsSetting.getMallId()+"，30分钟内有效。为保障账户安全，请勿泄露。");
            sendRequest.setMobile("18656310853");
            try {
                smsService.send(sendRequest,0);
                System.out.println("成功");
            } catch (Exception ex) {
                System.out.println(ex.getMessage());
            }
        }
    }
    @Test
    public void XmlTest(){
        try {
            // 创建URL对象
            URL url = new URL("http://userinterface.vcomcn.com/Opration.aspx");

            // 打开连接
            HttpURLConnection connection = (HttpURLConnection) url.openConnection();
            connection.setRequestMethod("POST");
            connection.setDoOutput(true);

            // 设置请求头
            connection.setRequestProperty("Content-Type", "text/plain");

            // 构建请求数据
            String xmlData = "<Group Login_Name=\"shyfgwgy_wx\" Login_Pwd=\"68CF63C62BC68D71FC41C028375E2F6E\" OpKind=\"0\" InterFaceID=\"\" SerType=\"00\">\n" +
                    "    <E_Time>\n" +
                    "    </E_Time>\n" +
                    "    <Item>\n" +
                    "        <Task>\n" +
                    "            <Search_ID>de69bc2e01bd420ebbca6e1b94239371</Search_ID>\n" +
                    "            <Recive_Phone_Number>18656310853</Recive_Phone_Number>\n" +
                    "            <Content>测试测试</Content>\n" +
                    "        </Task>\n" +
                    "    </Item>\n" +
                    "</Group>";

            // 发送请求数据

            byte[] requestData = xmlData.getBytes(Charset.forName("gb2312"));
            connection.getOutputStream().write(requestData);

            // 获取响应代码
            int responseCode = connection.getResponseCode();
            System.out.println("Response Code: " + responseCode);

            // 读取响应内容
            BufferedReader reader = new BufferedReader(new InputStreamReader(connection.getInputStream()));
            String line;
            StringBuilder response = new StringBuilder();
            while ((line = reader.readLine()) != null) {
                response.append(line);
            }
            reader.close();

            // 打印响应内容
            System.out.println("Response: " + response.toString());

            // 关闭连接
            connection.disconnect();
        } catch (IOException e) {
            e.printStackTrace();
        }
    }
}
