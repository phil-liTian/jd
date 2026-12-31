package com.jd.mallcoo.mp.user.passport.web.advices;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.core.MethodParameter;
import org.springframework.http.MediaType;
import org.springframework.http.converter.HttpMessageConverter;
import org.springframework.http.server.ServerHttpRequest;
import org.springframework.http.server.ServerHttpResponse;
import org.springframework.web.bind.annotation.RestControllerAdvice;
import org.springframework.web.servlet.mvc.method.annotation.ResponseBodyAdvice;

/**
 * @author zzc
 */
@RestControllerAdvice(basePackages = {"com.jd.mallcoo.mp.user.passport.web.controllers"})
public class ResponseControllerAdvice implements ResponseBodyAdvice<Object> {
    @Override
    public boolean supports(MethodParameter returnType, Class<? extends HttpMessageConverter<?>> aClass) {
        // 如果接口返回的类型本身就是ResultVO那就没有必要进行额外的操作，返回false
        return !returnType.getGenericParameterType().equals(ResultVO.class);
    }

    @Override
    public Object beforeBodyWrite(Object data, MethodParameter returnType, MediaType mediaType, Class<? extends HttpMessageConverter<?>> aClass, ServerHttpRequest request, ServerHttpResponse response) {
        // 如果方法标注了@IgnoreResponseAdvice注解，则不进行处理
        if (returnType.getMethodAnnotation(IgnoreResponseBodyAdvice.class) != null) {
            return data;
        }
        // String类型不能直接包装，所以要进行些特别的处理
        if (returnType.getGenericParameterType().equals(String.class)) {
            ObjectMapper objectMapper = new ObjectMapper();
            try {
                // 将数据包装在ResultVO里后，再转换为json字符串响应给前端
                ResultVO result = new ResultVO<>(data);
                return objectMapper.writeValueAsString(result);
            } catch (JsonProcessingException e) {
                //throw new APIException("");
            }
        }
        // 将原本的数据包装在ResultVO里
        ResultVO result = new ResultVO<>(data);
        return result;
    }
}

