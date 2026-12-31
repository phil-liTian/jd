package com.jd.paas.custom.common.annotation;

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
 * @Author penghaiqing3
 * @Date 2025/1/16 17:56
 * @Desc TODO
 */
@Component
public class CustomTraceInterceptor extends BasePathMatchInterceptor {
    private static final Logger logger = LoggerFactory.getLogger(CustomTraceInterceptor.class);
    private final Charset UTF8 = Charset.forName("UTF-8");

    public CustomTraceInterceptor() {
    }

    public Response doIntercept(Chain chain) throws IOException {
        Request request = chain.request();
        Response response = chain.proceed(request);
        String rpcId = TraceUtil.versionIncr(MyThreadLocalHelper.getRpcId());
        MyThreadLocalHelper.setRpcId(rpcId);
        Request.Builder requestBuilder = request.newBuilder().addHeader("R-TraceId", MyThreadLocalHelper.getTraceId()).addHeader("R-RpcId", rpcId);
        String requestStr = this.RequestBodyHandle(request, requestBuilder);
        Request newRequest = requestBuilder.build();
        ZonedDateTime startTime = ZonedDateTime.now();
        if (ConfigUtil.getTraceEnabledFlag()) {
            this.sendMsg(newRequest, requestStr, response, startTime, ZonedDateTime.now());
        }

        return response;
    }

    private String RequestBodyHandle(Request request, Request.Builder requestBuilder) {
        String requestStr = this.getRequestBodyString(request);
        if ("GET".equalsIgnoreCase(request.method())) {
            return requestStr;
        } else {
            JsonNode requestNode = TraceJsonUtil.parseJsonNode(requestStr);
            if (requestNode != null && requestNode.isObject()) {
                ObjectNode requestObjNode = (ObjectNode)requestNode;
                String requestContent = null;
                JsonNode headerNode = requestNode.get("Header");
                if (headerNode == null) {
                    requestObjNode = requestObjNode.putPOJO("Header", this.getNewHeader());
                    requestContent = JsonUtil.serialize(requestObjNode);
                    requestBuilder.method(request.method(), RequestBody.create(request.body().contentType(), requestContent));
                }

                if (StringUtils.isEmpty(requestContent)) {
                    requestContent = JsonUtil.serialize(requestObjNode);
                }

                return requestContent;
            } else {
                return requestStr;
            }
        }
    }

    private RestHeader getNewHeader() {
        RestHeader newHeader = new RestHeader();
        newHeader.TraceID = MyThreadLocalHelper.getTraceId();
        newHeader.Version = "1.0.15";
        newHeader.RpcID = MyThreadLocalHelper.getRpcId();
        return newHeader;
    }

    private String getRequestBodyString(Request request) {
        if ("GET".equalsIgnoreCase(request.method())) {
            return request.url().query();
        } else {
            RequestBody requestBody = request.body();
            if (requestBody == null) {
                return null;
            } else {
                Buffer buffer = new Buffer();

                try {
                    requestBody.writeTo(buffer);
                } catch (IOException var6) {
                    logger.error("sdk version：1.0.15getRequestBodyString Error，", var6);
                }

                Charset charset = this.UTF8;
                MediaType contentType = requestBody.contentType();
                if (contentType != null) {
                    charset = contentType.charset(this.UTF8);
                }

                return buffer.readString(charset);
            }
        }
    }

    private String getResponseBodyString(Response response) {
        ResponseBody body = response.body();
        if (body == null) {
            return null;
        } else {
            try {
                BufferedSource source = body.source();
                source.request(Long.MAX_VALUE);
                Buffer buffer = source.getBuffer();
                return buffer.clone().readString(this.UTF8);
            } catch (IOException var5) {
                logger.error("sdk version：1.0.15getRequestBodyString", var5);
                return null;
            }
        }
    }

    private void sendMsg(Request request, String requestStr, Response response, ZonedDateTime startTime, ZonedDateTime endTime) {
        try {
            String errMsg = null;
            String responseStr = null;
            if (response.isSuccessful()) {
                responseStr = this.getResponseBodyString(response);
            } else {
                errMsg = String.format("httpCode：%s，Exception：%s", response.code(), response.message());
            }

            TraceMsgEntity msgEntity = TraceUtil.getTraceMsgEntity(request.method(), requestStr, responseStr, startTime, endTime, "Client", MyThreadLocalHelper.getRpcId(), errMsg);
            HttpUrl url = request.url();
            msgEntity.ServerHost = url.host();
            msgEntity.InvokeID = url.uri().getPath();
            msgEntity.Protocol = url.scheme();
            TraceUtil.setPathAndQuery(url.query(), msgEntity);
            TraceMsgProducer traceMsgProducer = (TraceMsgProducer) SpringContextUtil.getBean(TraceMsgProducer.class);
            traceMsgProducer.sendMsg(msgEntity);
        } catch (Exception var11) {
            logger.error("sdk version：1.0.15TraceInterceptor.sendTraceMsgErr", var11);
        }

    }
}
