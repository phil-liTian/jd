package com.jd.mallcoo.mp.host.service.advice;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import org.springframework.core.MethodParameter;
import org.springframework.http.MediaType;
import org.springframework.http.converter.HttpMessageConverter;
import org.springframework.http.server.ServerHttpRequest;
import org.springframework.http.server.ServerHttpResponse;
import org.springframework.web.bind.annotation.RestControllerAdvice;
import org.springframework.web.servlet.mvc.method.annotation.ResponseBodyAdvice;
import com.jd.mallcoo.mp.common.annotation.IgnoreResponseBodyAdvice;

/**
 * 将接口返回内容二次包装
 *
 * @author mallcoo
 */
@RestControllerAdvice(basePackages = {"com.jd.mallcoo.mp.host.service.controller"})
public class ResponseControllerAdvice implements ResponseBodyAdvice<Object> {
    @Override
    public boolean supports(MethodParameter returnType, Class<? extends HttpMessageConverter<?>> aClass) {
        // 如果接口返回的类型本身就是ClientResponse那就没有必要进行额外的操作，返回false
        return !returnType.getGenericParameterType().equals(ClientResponse.class);
    }

    @Override
    public Object beforeBodyWrite(Object data, MethodParameter methodParameter, MediaType mediaType, Class<? extends HttpMessageConverter<?>> aClass, ServerHttpRequest request, ServerHttpResponse response) {
        IgnoreResponseBodyAdvice ignoreResponseBodyAdvice = methodParameter.getMethodAnnotation(IgnoreResponseBodyAdvice.class);
        if (ignoreResponseBodyAdvice != null) {
            return data;
        }

        // String类型不能直接包装，所以要进行些特别的处理
        if (methodParameter.getGenericParameterType().equals(String.class)) {
            ObjectMapper objectMapper = new ObjectMapper();
            try {
                // 将数据包装在ClientResponse里后，再转换为json字符串响应给前端
                return objectMapper.writeValueAsString(new ClientResponse<>());
            } catch (JsonProcessingException e) {
                //throw new APIException("");
            }
        }

        try {
            Object dto = ((BizResult) data).getData();
        } catch (Exception e) {
            // do nothing
        }

        // 将原本的数据包装在ClientResponse里
        ClientResponse<Object> ClientResponse = new ClientResponse<>();
        return ClientResponse;
    }
}
