package com.jd.mallcoo.custom.host.open.web.advice;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.core.service.comm.CustomRequestsService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.core.MethodParameter;
import org.springframework.http.MediaType;
import org.springframework.http.converter.HttpMessageConverter;
import org.springframework.http.server.ServerHttpRequest;
import org.springframework.http.server.ServerHttpResponse;
import org.springframework.http.server.ServletServerHttpRequest;
import org.springframework.web.bind.annotation.RestControllerAdvice;
import org.springframework.web.servlet.mvc.method.annotation.ResponseBodyAdvice;

import javax.annotation.Resource;

/**
 * 将接口返回内容二次包装
 *
 * @author mallcoo
 */
@RestControllerAdvice(basePackages = { "com.jd.mallcoo.custom.host.open.web.controller" })
public class ResponseControllerAdvice implements ResponseBodyAdvice<Object> {
    // @Resource
    // private CustomRequestsService customRequestsService;
    @Override
    public boolean supports(MethodParameter returnType, Class<? extends HttpMessageConverter<?>> aClass) {
        // 如果接口返回的类型本身就是ResultVO那就没有必要进行额外的操作，返回false
        return !returnType.getGenericParameterType().equals(ResultVO.class);
    }

    @Override
    public Object beforeBodyWrite(Object data, MethodParameter returnType, MediaType mediaType,
            Class<? extends HttpMessageConverter<?>> aClass, ServerHttpRequest request, ServerHttpResponse response) {
        // customRequestsService.CustomRequestsInc(((ServletServerHttpRequest)
        // request).getServletRequest().getRequestURI().toLowerCase());
        IgnoreResponseBodyAdvice ignoreResponseBodyAdvice = returnType
                .getMethodAnnotation(IgnoreResponseBodyAdvice.class);
        if (ignoreResponseBodyAdvice != null) {
            return data;
        }
        // String类型不能直接包装，所以要进行些特别的处理
        if (returnType.getGenericParameterType().equals(String.class)) {
            ObjectMapper objectMapper = new ObjectMapper();
            try {
                // 将数据包装在ResultVO里后，再转换为json字符串响应给前端
                return objectMapper.writeValueAsString(new ResultVO<>(data));
            } catch (JsonProcessingException e) {
                // throw new APIException("");
            }
        }

        try {
            Object dto = ((BizResult) data).getData();
        } catch (Exception e) {
            // do nothing
        }

        // 将原本的数据包装在ResultVO里
        ResultVO<Object> resultVO = new ResultVO<>(data);
        return resultVO;
    }
}
