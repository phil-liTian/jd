package com.jd.mallcoo.crm.web.advices;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.crm.common.utils.FastJsonUtil;
import com.jd.mallcoo.crm.pojo.User;
import com.jd.mallcoo.crm.repository.UserRepository;
import com.jd.mallcoo.crm.service.UserActiveService;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.io.IOUtils;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.MethodParameter;
import org.springframework.http.MediaType;
import org.springframework.http.converter.HttpMessageConverter;
import org.springframework.http.server.ServerHttpRequest;
import org.springframework.http.server.ServerHttpResponse;
import org.springframework.http.server.ServletServerHttpRequest;
import org.springframework.web.bind.annotation.RestControllerAdvice;
import org.springframework.web.servlet.mvc.method.annotation.ResponseBodyAdvice;
import org.springframework.web.util.ContentCachingRequestWrapper;

import javax.servlet.http.HttpServletRequest;
import java.nio.charset.Charset;
import java.nio.charset.StandardCharsets;
import java.util.Set;

/**
 * @author zzc
 */
@RestControllerAdvice(basePackages = {"com.jd.mallcoo.crm.web.controllers"})
public class ResponseControllerAdvice implements ResponseBodyAdvice<Object> {

    @Autowired
    private UserRepository userRepo;
    @Autowired
    private UserActiveService userActiveService;

    private Set<String> actionSet = Set.of("register");

    private static final Logger logger = LoggerFactory.getLogger(ResponseControllerAdvice.class);


    @Override
    public boolean supports(MethodParameter returnType, Class<? extends HttpMessageConverter<?>> aClass) {
        // 如果接口返回的类型本身就是ResultVO那就没有必要进行额外的操作，返回false
        return !returnType.getGenericParameterType().equals(ResultVO.class);
    }

    @Override
    public Object beforeBodyWrite(Object data, MethodParameter returnType, MediaType mediaType, Class<? extends HttpMessageConverter<?>> aClass, ServerHttpRequest request, ServerHttpResponse response) {
        // String类型不能直接包装，所以要进行些特别的处理
        if (returnType.getGenericParameterType().equals(String.class)) {
            ObjectMapper objectMapper = new ObjectMapper();
            try {
                // 将数据包装在ResultVO里后，再转换为json字符串响应给前端
                return objectMapper.writeValueAsString(new ResultVO<>(data));
            } catch (JsonProcessingException e) {
                //throw new APIException("");
            }
        }

        try {
            if (actionSet.contains(returnType.getMethod().getName())) {
                String responseJson = FastJsonUtil.toJsonString(data);
                Long userId = FastJsonUtil.eval(responseJson, "$.data.userId", Long.class);
                Long projectId = FastJsonUtil.eval(responseJson, "$.data.projectId", Long.class);
                if (userId != null && projectId != null) {
                    userActiveService.addUserActive(userId, projectId);
                } else {
                    String requestJson = IOUtils.toString(request.getBody(), StandardCharsets.UTF_8);
                    userId = FastJsonUtil.eval(requestJson, "$.userId", Long.class);
                    projectId = FastJsonUtil.eval(responseJson, "$.projectId", Long.class);
                    if (userId != null && projectId != null) {
                        userActiveService.addUserActive(userId, projectId);
                    } else {
                        String mobile = FastJsonUtil.eval(requestJson, "$.mobile", String.class);
                        Long groupId = FastJsonUtil.eval(requestJson, "$.groupId", Long.class);
                        projectId = FastJsonUtil.eval(responseJson, "$.projectId", Long.class);
                        if (StringUtils.isNotEmpty(mobile) && groupId != null && projectId != null) {
                            User user = userRepo.selectNormalUserByGroupIdAndMobile(groupId, mobile);
                            if (user != null) {
                                userActiveService.addUserActive(user.getId(), projectId);
                            }
                        }
                    }
                }
            }
        } catch (Exception ex) {
            logger.error("userActiveErr", ex);
        }
        // 将原本的数据包装在ResultVO里
        ResultVO<Object> resultVO = new ResultVO<>(data);
        return resultVO;
    }
}
