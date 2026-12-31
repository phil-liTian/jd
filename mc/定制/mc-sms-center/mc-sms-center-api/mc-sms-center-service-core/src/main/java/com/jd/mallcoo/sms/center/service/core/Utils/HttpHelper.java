package com.jd.mallcoo.sms.center.service.core.Utils;

import com.jd.mallcoo.sms.center.common.enums.SMSInterfaceType;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.UrlHelper;
import org.apache.commons.lang3.StringUtils;
import org.apache.http.HttpEntity;
import org.apache.http.HttpResponse;
import org.apache.http.client.HttpClient;
import org.apache.http.client.config.RequestConfig;
import org.apache.http.client.methods.CloseableHttpResponse;
import org.apache.http.client.methods.HttpGet;
import org.apache.http.client.methods.HttpPost;
import org.apache.http.entity.StringEntity;
import org.apache.http.impl.client.CloseableHttpClient;
import org.apache.http.impl.client.HttpClientBuilder;
import org.apache.http.impl.client.HttpClients;
import org.apache.http.util.EntityUtils;
import org.springframework.util.CollectionUtils;

import java.io.IOException;
import java.net.SocketTimeoutException;
import java.net.URLEncoder;
import java.util.ArrayList;
import java.util.List;

/**
 * @author lxq
 * @date 2023-05-23
 */
public class HttpHelper {
    public String data ;
    public String userAgent ;
    public String contentType ;
    public List<String> headers ;

    public String encoding ;

    public String url;

    public List<String> parameter;

    public SMSInterfaceType smsInterfaceType;
    public HttpHelper(){
        this.userAgent = "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/534.30 (KHTML, like Gecko) Chrome/12.0.742.100 Safari/534.30";
        this.data="";
        this.contentType = "application/x-www-form-urlencoded";
        this.headers =new ArrayList<>();
    }

    public void setParameter(List<String> parameter) {
        this.parameter = parameter;
        if (!CollectionUtils.isEmpty(this.parameter)) {
            for (int i = 0; i < this.parameter.size(); i++) {
                data = data.replace("{" + i + "}", this.parameter.get(i));
                url = url.replace("{" + i + "}", this.parameter.get(i));
            }
        }
    }
    /**
     * post请求
     * @param url
     * @return
     */
    public String postRequest(String url) throws IOException {
        CloseableHttpClient httpclient = HttpClients.createDefault();
        HttpPost httpPost = new HttpPost(url);
        //设置http请求的连接超时时间
        //设置http请求的读取数据超时时间
        RequestConfig requestConfig =  RequestConfig.custom().setConnectionRequestTimeout(5000).setConnectTimeout(5000).setSocketTimeout(5000).build();
        httpPost.setConfig(requestConfig);
        //region 处理请求头
        for (var header: this.headers) {
            if(!StringUtils.isEmpty(header))
            {
                if (header.contains(":"))
                {
                    var hds = header.split(":");
                    httpPost.setHeader(hds[0], URLEncoder.encode(hds[1],"UTF-8"));
                }
                else
                {
                    throw new AllowException(0, "header错误");
                }
            }
        }
        if(!StringUtils.isEmpty(contentType)){
            httpPost.setHeader("Content-type", contentType);
        }
        //endregion
        //region 处理请求体
        StringEntity s = new StringEntity(this.data.toString(),"UTF-8");
        httpPost.setEntity(s);
        //endregion
        // 执行请求
        CloseableHttpResponse response = null;
        var content="";
        try {
             response = httpclient.execute(httpPost);
            // 判断返回状态是否为200
            if (response.getStatusLine().getStatusCode() == 200) {
                // 解析响应体
                content = EntityUtils.toString(response.getEntity(), "UTF-8");
            }
        }finally {
            if (response != null) {
                response.close();
            }
            // 关闭浏览器
            httpclient.close();
            return content;
        }
    }

    /**
     * post请求
     * @return
     */
    public String postRequest() {
        // 执行请求
        try (CloseableHttpClient client = HttpClientBuilder.create().build()) {
            // 创建HttpPost请求对象
            HttpPost request = new HttpPost(this.url);
            //设置http请求的连接超时时间
            //设置http请求的读取数据超时时间
            RequestConfig requestConfig =  RequestConfig.custom().setConnectionRequestTimeout(5000).setConnectTimeout(5000).setSocketTimeout(5000).build();
            request.setConfig(requestConfig);
            //region 处理请求头
            for (var header : this.headers) {
                if (!StringUtils.isEmpty(header)) {
                    if (header.contains(":")) {
                        var hds = header.split(":");
                        request.setHeader(hds[0], UrlHelper.urlDecode(hds[1]));
                    } else {
                        throw new AllowException(0, "header错误");
                    }
                }
            }
            // 设置请求头
            if (!StringUtils.isEmpty(contentType))
            {
                request.setHeader("Content-Type", contentType);
            }
            //设置userAgent
            if(!StringUtils.isEmpty(userAgent))
            {
                request.setHeader("User-Agent", userAgent);
            }
            //endregion

            //region 处理请求体
            if(!StringUtils.isEmpty(encoding)){
                request.setEntity(new StringEntity(this.data, encoding));
            }else{
                request.setEntity(new StringEntity(this.data, "utf-8"));
            }
            //endregion

            // 发送请求并获取响应
            HttpResponse  response = client.execute(request);

            // 读取响应数据
            HttpEntity responseEntity = response.getEntity();
            return  EntityUtils.toString(responseEntity);
        } catch (SocketTimeoutException e) {
            throw new AllowException(0,"第三方接口超时");
        } catch (Exception e) {
           throw new AllowException(0,e.getMessage());
        }
    }

    /**
     * post请求
     * @param url
     * @return
     */
    public String getRequest(String url) throws IOException {
        HttpClient httpclient = HttpClientBuilder.create().build();
        HttpGet request = new HttpGet(url);
        //设置http请求的连接超时时间
        //设置http请求的读取数据超时时间
        RequestConfig requestConfig =  RequestConfig.custom().setConnectionRequestTimeout(5000).setConnectTimeout(5000).setSocketTimeout(5000).build();
        request.setConfig(requestConfig);
        //region 处理请求头
        for (var header: this.headers) {
            if(!StringUtils.isEmpty(header))
            {
                if (header.contains(":"))
                {
                    var hds = header.split(":");
                    request.setHeader(hds[0], URLEncoder.encode(hds[1],"UTF-8"));
                }
                else
                {
                    throw new AllowException(0, "header错误");
                }
            }
        }
        HttpResponse response = httpclient.execute(request);
        // 读取响应数据
        HttpEntity entity = response.getEntity();
        String responseBody = EntityUtils.toString(entity);
        return  responseBody;
    }

    public String getRequest() {
        try (CloseableHttpClient httpclient = HttpClientBuilder.create().build()) {
            HttpGet request = new HttpGet(url);
            //设置http请求的连接超时时间
            //设置http请求的读取数据超时时间
            RequestConfig requestConfig = RequestConfig.custom().setConnectionRequestTimeout(5000).setConnectTimeout(5000).setSocketTimeout(5000).build();
            request.setConfig(requestConfig);
            //region 处理请求头
            for (var header : this.headers) {
                if (!StringUtils.isEmpty(header)) {
                    if (header.contains(":")) {
                        var hds = header.split(":");
                        request.setHeader(hds[0], URLEncoder.encode(hds[1], "UTF-8"));
                    } else {
                        throw new AllowException(0, "header错误");
                    }
                }
            }
            HttpResponse response = httpclient.execute(request);
            // 读取响应数据
            HttpEntity entity = response.getEntity();
           return  EntityUtils.toString(entity);
        } catch (SocketTimeoutException e) {
            throw new AllowException(0,"第三方接口超时");
        } catch (Exception e) {
            throw new AllowException(0,e.getMessage());
        }
    }

    /**
     * 执行操作
     * @return
     */
    public String send(){
        if (smsInterfaceType == SMSInterfaceType.HTTP_GET) {
            return  getRequest();
        } else{
            return  postRequest();
        }
    }

    public String sendWithCustomCipher(){
        if (smsInterfaceType == SMSInterfaceType.HTTP_GET) {
            return  getRequest();
        } else{
            return  postRequest();
        }
    }
}
