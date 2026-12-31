package com.jd.mallcoo.common.component;

import cn.hutool.http.HttpResponse;
import cn.hutool.http.HttpUtil;
import com.jd.mallcoo.common.component.channel.ChannelConfig;
import com.jd.mallcoo.common.component.exception.HttpTimeOutException;
import com.jd.mallcoo.common.component.modul.ModulConfig;
import com.jd.mallcoo.common.component.modul.ModulEntity;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import com.jd.mallcoo.trace.utility.TraceConst;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.net.SocketTimeoutException;
import java.util.HashMap;
import java.util.Map;

/**
 * @author gelian
 * @date 2025/2/26
 */
@Component
public class HttpCommon {

    @Autowired
    private ModulConfig modulConfig;

    @Autowired
    private ChannelConfig channelConfig;

    /**
     * 调用指定券渠道接口
     *
     * @param platformType
     * @param url
     * @param request
     * @return
     */
    public <TRequest> String modulInvoke(int platformType, String url, TRequest request) throws Exception {
        ModulEntity modulEntity = modulConfig.getModulEntityDic().get(platformType);

        return invoke(url, request, modulEntity.getDomainUrl(), modulEntity.getDomainTimeout());
    }

    /**
     * 调用指定业务渠道接口
     *
     * @param changchannel
     * @param url
     * @param request
     * @return
     */
    public <TRequest> String chanelInvoke(int changchannel, String url, TRequest request) throws Exception {
        ModulEntity modulEntity = channelConfig.getChannelEntityDic().get(changchannel);

        return invoke(url, request, modulEntity.getDomainUrl(), modulEntity.getDomainTimeout());
    }

    /**
     * http调用
     *
     * @param url
     * @param request
     * @param domainUrl
     * @param domainTimeOut
     * @param <TRequest>
     * @return
     * @throws Exception
     */
    private <TRequest> String invoke(String url, TRequest request, String domainUrl, int domainTimeOut) throws Exception {
        String fullUrl = getFullUrl(domainUrl, url);
        return urlInvoke(fullUrl, request, domainTimeOut);
    }


    /**
     * http调用
     *
     * @param url
     * @param request
     * @param domainTimeOut
     * @param <TRequest>
     * @return
     * @throws Exception
     */
    public <TRequest> String urlInvoke(String url, TRequest request, int domainTimeOut) throws Exception {
        Map<String, String> headerMap = getDefaultHeader();
        String bodyJson = getRequestJson(request);

        try {
            HttpResponse response = HttpUtil.createPost(url).addHeaders(headerMap).body(bodyJson).timeout(domainTimeOut * 1000).execute();
            if (!response.isOk()) {
                throw new Exception(response.body());
            }
            //注：应该是java机制导致，没法在这里用TResponse直接序列化为对应泛型对象
            return response.body();
        } catch (Exception ex) {
            throw getException(ex);
        }
    }


    /**
     * 获取http请求的错误
     *
     * @param ex
     * @return
     * @throws Exception
     */
    private Exception getException(Exception ex) throws Exception {
        if (ex instanceof SocketTimeoutException) {
            throw new HttpTimeOutException();
        }

        if (ex.getCause() != null && ex.getCause() instanceof SocketTimeoutException) {
            throw new HttpTimeOutException();
        }

        throw ex;
    }

    /**
     * 获取完整url
     *
     * @param domainUrl
     * @param url
     * @return
     */
    private String getFullUrl(String domainUrl, String url) {
        return domainUrl + url;
    }

    /**
     * 获取默认请求头
     *
     * @return
     */
    private Map<String, String> getDefaultHeader() {
        Map<String, String> defaultHeaderMap = new HashMap<>(3);
        defaultHeaderMap.put("Content-Type", "application/json");
        //关联tracing日志
        defaultHeaderMap.put(TraceConst.HEADER_TRACE_ID_NAME, MyThreadLocalHelper.getTraceId());
        defaultHeaderMap.put(TraceConst.HEADER_RPC_ID_NAME, MyThreadLocalHelper.getRpcId());

        return defaultHeaderMap;
    }

    /**
     * 将请求对象转换为字符串
     *
     * @param request
     * @return
     */
    private <TRequest> String getRequestJson(TRequest request) {
        if (request == null) {
            return "";
        }

        return JsonUtil.obj2String(request);
    }
}
