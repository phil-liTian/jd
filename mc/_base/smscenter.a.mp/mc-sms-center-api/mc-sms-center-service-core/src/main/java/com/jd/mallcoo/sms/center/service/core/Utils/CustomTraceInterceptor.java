package com.jd.mallcoo.sms.center.service.core.Utils;

import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.node.ObjectNode;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.BasePathMatchInterceptor;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.framework.utils.SpringContextUtil;
import com.jd.mallcoo.rpc.rest.entity.RestHeader;
import com.jd.mallcoo.trace.utility.*;
import okhttp3.*;
import okio.Buffer;
import okio.BufferedSource;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import java.io.IOException;
import java.nio.charset.Charset;
import java.time.ZonedDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-03-05
 */
@Component
public class CustomTraceInterceptor  extends BasePathMatchInterceptor {

    private static final Logger logger = LoggerFactory.getLogger(TraceInterceptor.class);

    private final Charset UTF8 = Charset.forName("UTF-8");

    @Override
    public Response doIntercept(Chain chain) throws IOException {
        Request request = chain.request();
        Response response = chain.proceed(request);
        //记录请求日志
        if (ConfigUtil.getTraceEnabledFlag()) {
            String rpcId = TraceUtil.versionIncr(MyThreadLocalHelper.getRpcId());
            MyThreadLocalHelper.setRpcId(rpcId);

            Request.Builder requestBuilder = request.newBuilder()
                    .addHeader(TraceConst.HEADER_TRACE_ID_NAME, MyThreadLocalHelper.getTraceId())
                    .addHeader(TraceConst.HEADER_RPC_ID_NAME, rpcId);

            //Request Body 处理
            String requestStr = RequestBodyHandle(request, requestBuilder);

            Request newRequest = requestBuilder.build();

            ZonedDateTime startTime = ZonedDateTime.now();
            sendMsg(newRequest, requestStr, response, startTime, ZonedDateTime.now());
        }
        return response;
    }

    /**
     * Request Body 处理
     *
     * @param request        原始Request对象
     * @param requestBuilder 新构建中的Request对象
     */
    private String RequestBodyHandle(Request request, Request.Builder requestBuilder) {
        String requestStr = getRequestBodyString(request);

        //如果是get请求，则没有必要去处理Request Body
        if (TraceConst.HTTP_GET.equalsIgnoreCase(request.method())) {
            return requestStr;
        }

        //获取Request Body值（如果没有则不处理）
        JsonNode requestNode = TraceJsonUtil.parseJsonNode(requestStr);
        if (requestNode == null) {
            return requestStr;
        }

        ObjectNode requestObjNode = (ObjectNode) requestNode;
        String requestContent = null;

        //处理request body 中的 Header对象（兼容C#）
        JsonNode headerNode = requestNode.get(TraceConst.HEADER_NAME);
        if (headerNode == null) {
            //当并未从请求的body中获取到Header对象时，需要重新构建一个
            requestObjNode = requestObjNode.putPOJO(TraceConst.HEADER_NAME, getNewHeader());
            requestContent = JsonUtil.serialize(requestObjNode);
            //重新将其写入request body中
            requestBuilder.method(request.method(), RequestBody.create(request.body().contentType(), requestContent));
        }

        if (StringUtils.isEmpty(requestContent)) {
            requestContent = JsonUtil.serialize(requestObjNode);
        }
        return requestContent;
    }

    /**
     * 获取一个新的Request Body 中的Header实例
     *
     * @return
     */
    private RestHeader getNewHeader() {
        RestHeader newHeader = new RestHeader();
        newHeader.TraceID = MyThreadLocalHelper.getTraceId();
        newHeader.Version = TraceConst.SDK_V;
        newHeader.RpcID = MyThreadLocalHelper.getRpcId();

        return newHeader;
    }

    /**
     * 获取 request body字符串
     *
     * @param request 请求对象
     * @return
     */
    private String getRequestBodyString(Request request) {
        if (TraceConst.HTTP_GET.equalsIgnoreCase(request.method())) {
            return request.url().query();
        }

        RequestBody requestBody = request.body();
        if (requestBody == null) {
            return null;
        }

        Buffer buffer = new Buffer();
        try {
            requestBody.writeTo(buffer);
        } catch (IOException e) {
            logger.error("sdk version：" + TraceConst.SDK_V + "getRequestBodyString Error，", e);
        }

        Charset charset = UTF8;
        MediaType contentType = requestBody.contentType();
        if (contentType != null) {
            charset = contentType.charset(UTF8);
        }
        return buffer.readString(charset);
    }

    /**
     * 获取Response Body字符串
     *
     * @param response
     * @return
     */
    private String getResponseBodyString(Response response) {
        ResponseBody body = response.body();
        if (body == null) {
            return null;
        }
        try {
            BufferedSource source = body.source();
            source.request(Long.MAX_VALUE);
            Buffer buffer = source.getBuffer();
            return buffer.clone().readString(UTF8);
        } catch (IOException ex) {
            logger.error("sdk version：" + TraceConst.SDK_V + "getRequestBodyString", ex);
        }
        return null;
    }

    /**
     * 记录client请求日志
     *
     * @param request    请求的Request对象
     * @param requestStr 传入请求的内容字符串
     * @param response   返回的response对象
     * @param startTime  请求开始时间
     * @param endTime    请求结束时间
     */
    private void sendMsg(Request request, String requestStr, Response response, ZonedDateTime startTime, ZonedDateTime endTime) {
        try {
            //调用失败的信息
            String errMsg = null;
            //获取响应的内容
            String responseStr = null;
            if (response.isSuccessful()) {
                responseStr = getResponseBodyString(response);
            } else {
                errMsg = String.format("httpCode：%s，Exception：%s", response.code(), response.message());
            }

            //获取带部分信息的tracing消息体
            TraceMsgEntity msgEntity = TraceUtil.getTraceMsgEntity(request.method(), requestStr, responseStr, startTime, endTime
                    , TraceConst.CONTEXT_TYPE_CLIENT, MyThreadLocalHelper.getRpcId(), errMsg);
            HttpUrl url = request.url();

            msgEntity.ServerHost = url.host();
            msgEntity.InvokeID = url.uri().getPath();
            msgEntity.Protocol = url.scheme();

            //设置Request的Query
            TraceUtil.setPathAndQuery(url.query(), msgEntity);

            TraceMsgProducer traceMsgProducer = SpringContextUtil.getBean(TraceMsgProducer.class);
            traceMsgProducer.sendMsg(msgEntity);
        } catch (Exception ex) {
            logger.error("sdk version：" + TraceConst.SDK_V + "TraceInterceptor.sendTraceMsgErr", ex);
        }
    }
}

