package com.jd.mallcoo.cardvoucher.mp.website.advice;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.cardvoucher.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.core.MethodParameter;
import org.springframework.http.MediaType;
import org.springframework.http.converter.HttpMessageConverter;
import org.springframework.http.server.ServerHttpRequest;
import org.springframework.http.server.ServerHttpResponse;
import org.springframework.web.bind.annotation.RestControllerAdvice;
import org.springframework.web.servlet.mvc.method.annotation.ResponseBodyAdvice;

/**
 * 将接口返回内容二次包装
 *
 * @author mallcoo
 */
@RestControllerAdvice(basePackages = {"com.jd.mallcoo.cardvoucher.mp.website.controller"})
public class ResponseControllerAdvice implements ResponseBodyAdvice<Object> {

    private static final ObjectMapper OBJECT_MAPPER = new ObjectMapper();

    @Override
    public boolean supports(MethodParameter methodParameter, Class<? extends HttpMessageConverter<?>> aClass) {
        // 如果接口返回的类型本身就是ResultVO那就没有必要进行额外的操作，返回false
        IgnoreResponseBodyAdvice ignoreResponseBodyAdvice = methodParameter.getMethodAnnotation(IgnoreResponseBodyAdvice.class);
        if (ignoreResponseBodyAdvice != null) {
            return false;
        }
        return !methodParameter.getGenericParameterType().equals(ResultVO.class);
    }

    @Override
    public Object beforeBodyWrite(Object data, MethodParameter methodParameter, MediaType mediaType, Class<? extends HttpMessageConverter<?>> aClass, ServerHttpRequest request, ServerHttpResponse response) {
        IgnoreResponseBodyAdvice ignoreResponseBodyAdvice = methodParameter.getMethodAnnotation(IgnoreResponseBodyAdvice.class);
        if (ignoreResponseBodyAdvice != null) {
            return data;
        }
        // String类型不能直接包装，所以要进行些特别的处理
        if (methodParameter.getGenericParameterType().equals(String.class)) {
            try {
                // 将数据包装在ResultVO里后，再转换为json字符串响应给前端
                return OBJECT_MAPPER.writeValueAsString(new ResultVO<>(data));
            } catch (JsonProcessingException e) {
                //throw new APIException("");
            }
        }

//
//        try {
//            Object dto = ((BizResult) data).getData();
//        } catch (Exception e) {
//            // do nothing
//        }

        // 将原本的数据包装在ResultVO里
        ResultVO<Object> resultVO = new ResultVO<>(data);
        return resultVO;
    }
}
