package com.jd.mallcoo.sms.center.service.core.Utils;

import com.jd.mallcoo.sms.center.common.enums.SMSInterfaceType;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.UrlHelper;
import okhttp3.*;
import org.apache.commons.lang3.StringUtils;
import org.springframework.util.CollectionUtils;

import java.io.IOException;
import java.net.SocketTimeoutException;
import java.net.URLDecoder;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-02-07
 */
public class McHttpHelper  extends HttpHelper{
    //public String data ;
    //public String userAgent ;
    //public String contentType ;
    //public List<String> headers ;
    //
    //public String encoding ;
    //
    //public String url;
    //
    //public List<String> parameter;
    //
    //public SMSInterfaceType smsInterfaceType;

    private  final int CONNECT_TIMEOUT=3;

    private final  int WRITE_TIMEOUT=3;

    private final  int READ_TIMEOUT=3;

    public McHttpHelper(){
        super();
    }
    public String send(){
        if (smsInterfaceType == SMSInterfaceType.HTTP_GET) {
            return  getRequest();
        } else{
            return  postRequest();
        }
    }

    /**
     * 处理入参
     * @param parameter
     */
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
     * @return
     */
    public String postRequest() {
        try{
            var client=OkHttpClientSingleton.getInstance();
            //OkHttpClient client = instance.newBuilder().addInterceptor(getTraceInterceptor()).build();
            //OkHttpClient client = new OkHttpClient.Builder()
            //        .addInterceptor(getTraceInterceptor())  // 添加TraceInterceptor拦截器
            //        .connectTimeout(CONNECT_TIMEOUT, TimeUnit.SECONDS)
            //        .writeTimeout(WRITE_TIMEOUT, TimeUnit.SECONDS)
            //        .readTimeout(READ_TIMEOUT, TimeUnit.SECONDS)
            //        .build();
            Request.Builder builder = new Request.Builder().url(url);
            //region 处理请求头
            for (var header : this.headers) {
                if (!StringUtils.isEmpty(header)) {
                    if (header.contains(":")) {
                        var hds = header.split(":");
                        builder.addHeader(hds[0], UrlHelper.urlDecode(hds[1]));
                    } else {
                        throw new AllowException(0, "header错误");
                    }
                }
            }
            MediaType mediaType =MediaType.get(this.contentType);
            // 设置请求头
            if (!StringUtils.isEmpty(this.contentType))
            {
                builder.addHeader("Content-Type", this.contentType);
            }
            //设置userAgent
            if(!StringUtils.isEmpty(this.userAgent))
            {
                builder.addHeader("User-Agent", this.userAgent);
            }
            if(this.contentType.equals("application/x-www-form-urlencoded"))
            {
                builder.post(createFormBodyFromString(this.data));
            }else
            {
                //region 处理请求体
                if(StringUtils.isEmpty(this.encoding)){
                    builder.post(RequestBody.create(mediaType,this.data));
                }else{
                    builder.post(RequestBody.create(mediaType,this.data.getBytes(this.encoding)));
                }
                //endregion
            }
            //endregion
            // 设置请求头
            Request postRequest = builder.build();
            try (Response postResponse = client.newCall(postRequest).execute()){
                return postResponse.body().string();
            }
        }catch (SocketTimeoutException e){
            throw new AllowException(0,"第三方接口超时");
        }catch (Exception e){
            throw new AllowException(0,e.getMessage());
        }
    }

    public String getRequest() {
        try {
            var client=OkHttpClientSingleton.getInstance();
            //OkHttpClient client = new OkHttpClient.Builder()
            //        .addInterceptor(getTraceInterceptor())  // 添加TraceInterceptor拦截器
            //        .connectTimeout(CONNECT_TIMEOUT, TimeUnit.SECONDS)
            //        .writeTimeout(WRITE_TIMEOUT, TimeUnit.SECONDS)
            //        .readTimeout(READ_TIMEOUT, TimeUnit.SECONDS)
            //        .build();

            Request.Builder builder = new Request.Builder().url(url);
            //region 处理请求头
            for (var header : this.headers) {
                if (!StringUtils.isEmpty(header)) {
                    if (header.contains(":")) {
                        var hds = header.split(":");
                        builder.addHeader(hds[0], UrlHelper.urlDecode(hds[1]));
                    } else {
                        throw new AllowException(0, "header错误");
                    }
                }
            }
            // 设置请求头
            if (!StringUtils.isEmpty(this.contentType))
            {
                builder.addHeader("Content-Type", this.contentType);
            }
            //设置userAgent
            if(!StringUtils.isEmpty(this.userAgent))
            {
                builder.addHeader("User-Agent", this.userAgent);
            }
            //endregion
            // 设置请求头
            Request getRequest = builder.build();
            try ( Response getResponse = client.newCall(getRequest).execute()){
                return getResponse.body().string();
            }
        }catch (SocketTimeoutException e){
            throw new AllowException(0,"第三方接口超时");
        }
        catch (Exception e){
            throw new AllowException(0,e.getMessage());
        }
    }

    //region 废弃
    public String postRequest(String url) throws IOException {
        return super.postRequest(url);
    }

    public String getRequest(String url) throws IOException {
        return super.getRequest(url);
    }
    //endregion

    //region
    public RequestBody createFormBodyFromString(String formData) throws IOException {
        FormBody.Builder formBodyBuilder = new FormBody.Builder();
        String[] params = formData.split("&");
        for (String param : params) {
            String[] keyValue = param.split("=");
            if (keyValue.length == 2) {
                formBodyBuilder.add(URLDecoder.decode(keyValue[0], "UTF-8"), URLDecoder.decode(keyValue[1], "UTF-8"));
            }
        }
        return formBodyBuilder.build();
    }
    //endregion


    /**
     * 使用自定义密码套件发送请求
     * @return 响应内容
     */
    public String sendWithCustomCipher(){
        if (smsInterfaceType == SMSInterfaceType.HTTP_GET) {
            return  getRequestWithCustomCipher();
        } else{
            return  postRequestWithCustomCipher();
        }
    }
    /**
     * 使用自定义密码套件的POST请求
     * @return 响应内容
     */
    public String postRequestWithCustomCipher() {
        try{
            var client = OkHttpClientSingleton.getInstanceWithCustomCipherSuites();
            
            Request.Builder builder = new Request.Builder().url(url);
            //region 处理请求头
            for (var header : this.headers) {
                if (!StringUtils.isEmpty(header)) {
                    if (header.contains(":")) {
                        var hds = header.split(":");
                        builder.addHeader(hds[0], UrlHelper.urlDecode(hds[1]));
                    } else {
                        throw new AllowException(0, "header错误");
                    }
                }
            }
            MediaType mediaType =MediaType.get(this.contentType);
            // 设置请求头
            if (!StringUtils.isEmpty(this.contentType))
            {
                builder.addHeader("Content-Type", this.contentType);
            }
            //设置userAgent
            if(!StringUtils.isEmpty(this.userAgent))
            {
                builder.addHeader("User-Agent", this.userAgent);
            }
            if(this.contentType.equals("application/x-www-form-urlencoded"))
            {
                builder.post(createFormBodyFromString(this.data));
            }else
            {
                //region 处理请求体
                if(StringUtils.isEmpty(this.encoding)){
                    builder.post(RequestBody.create(mediaType,this.data));
                }else{
                    builder.post(RequestBody.create(mediaType,this.data.getBytes(this.encoding)));
                }
                //endregion
            }
            //endregion
            // 设置请求头
            Request postRequest = builder.build();
            try (Response postResponse = client.newCall(postRequest).execute()){
                return postResponse.body().string();
            }
        }catch (SocketTimeoutException e){
            throw new AllowException(0,"第三方接口超时");
        }catch (Exception e){
            throw new AllowException(0,e.getMessage());
        }
    }


    /**
     * 使用自定义密码套件的GET请求
     * @return 响应内容
     */
    public String getRequestWithCustomCipher() {
        try {
            var client = OkHttpClientSingleton.getInstanceWithCustomCipherSuites();

            Request.Builder builder = new Request.Builder().url(url);
            //region 处理请求头
            for (var header : this.headers) {
                if (!StringUtils.isEmpty(header)) {
                    if (header.contains(":")) {
                        var hds = header.split(":");
                        builder.addHeader(hds[0], UrlHelper.urlDecode(hds[1]));
                    } else {
                        throw new AllowException(0, "header错误");
                    }
                }
            }
            // 设置请求头
            if (!StringUtils.isEmpty(this.contentType))
            {
                builder.addHeader("Content-Type", this.contentType);
            }
            //设置userAgent
            if(!StringUtils.isEmpty(this.userAgent))
            {
                builder.addHeader("User-Agent", this.userAgent);
            }
            //endregion
            // 设置请求头
            Request getRequest = builder.build();
            try ( Response getResponse = client.newCall(getRequest).execute()){
                return getResponse.body().string();
            }
        }catch (SocketTimeoutException e){
            throw new AllowException(0,"第三方接口超时");
        }
        catch (Exception e){
            throw new AllowException(0,e.getMessage());
        }
    }
}
