package com.jd.mallcoo.track.rest.handlermethodargumentresolver;

import org.apache.commons.lang3.StringUtils;
import org.jetbrains.annotations.Nullable;
import org.springframework.core.MethodParameter;
import org.springframework.core.convert.ConversionService;
import org.springframework.web.bind.support.WebDataBinderFactory;
import org.springframework.web.context.request.NativeWebRequest;
import org.springframework.web.method.support.HandlerMethodArgumentResolver;
import org.springframework.web.method.support.ModelAndViewContainer;

import javax.servlet.http.HttpServletRequest;
import java.math.BigDecimal;
import java.text.MessageFormat;
import java.util.Optional;

/**
 * 请求参数修正处理器，用于处理和修正请求参数。
 * <p>支持参数默认值、类型转换、undefined 值处理等功能。</p>
 *
 * @author gonghaimin
 */
public class RequestParamArgumentRectifyResolver implements HandlerMethodArgumentResolver {

    /**
     * 类型转换服务
     */
    private ConversionService conversionService;

    /**
     * 构造函数
     *
     * @param conversionService 类型转换服务
     */
    public RequestParamArgumentRectifyResolver(ConversionService conversionService) {
        this.conversionService = conversionService;
    }

    /**
     * 判断是否支持处理该参数
     * <p>支持没有注解的参数或带有 @RequestParamRectifier 注解的参数。</p>
     *
     * @param parameter 方法参数
     * @return 是否支持处理
     */
    @Override
    public boolean supportsParameter(MethodParameter parameter) {
        return !parameter.hasParameterAnnotations() || parameter.hasParameterAnnotation(RequestParamRectifier.class);
    }

    /**
     * 解析方法参数值
     * <p>从请求中获取参数值，进行默认值处理和类型转换。</p>
     *
     * @param parameter 方法参数
     * @param mavContainer 模型和视图容器
     * @param webRequest 原生 Web 请求
     * @param binderFactory 数据绑定工厂
     * @return 解析后的参数值
     * @throws Exception 参数解析异常
     */
    @Override
    public Object resolveArgument(MethodParameter parameter, ModelAndViewContainer mavContainer, NativeWebRequest webRequest, WebDataBinderFactory binderFactory) throws Exception {
        // 获取 HTTP 请求对象
        var request = webRequest.getNativeRequest(HttpServletRequest.class);
        // 初始化默认值和必填标识
        var defaultValue = StringUtils.EMPTY;
        var required = false;
        var requestParamRectifier = parameter.getParameterAnnotation(RequestParamRectifier.class);
        if (requestParamRectifier != null) {
            defaultValue = requestParamRectifier.defaultValue();
            required = requestParamRectifier.required();
        }
        // 获取参数类型、名称和值
        var parameterType = parameter.getParameterType();
        var parameterName = parameter.getParameterName();
        var parameterValue = request.getParameter(parameterName);
        // 获取处理后的参数值或默认值
        var value = getValueOrDefaultValue(required, parameterType, parameterName, defaultValue, parameterValue);
        // 尝试类型转换
        if (conversionService.canConvert(String.class, parameterType)) {
            try {
                return conversionService.convert(value, parameterType);
            } catch (Exception e) {
                throw new IllegalArgumentException(MessageFormat.format("接口参数错误【{0}={1}】，参数类型为{2}", parameterName, value, parameterType.getName()));
            }
        }
        return value;
    }

    /**
     * 获取参数值或默认值
     * <p>处理 undefined 值，根据参数类型和必填要求返回合适的值。</p>
     *
     * @param required 是否必填
     * @param parameterType 参数类型
     * @param parameterName 参数名称
     * @param defaultValue 默认值
     * @param parameterValue 参数值
     * @return 处理后的参数值
     * @throws Exception 参数验证异常
     */
    @Nullable
    private String getValueOrDefaultValue(boolean required, Class<?> parameterType, String parameterName, String defaultValue, String parameterValue) throws Exception {
        // 处理 undefined 值
        if ("undefined".equals(parameterValue)) {
            if (required) {
                if (parameterType == Boolean.class)
                    return Optional.ofNullable(defaultValue).orElse("false");

                if (parameterType == Integer.class || parameterType == Double.class || parameterType == Long.class || parameterType == BigDecimal.class)
                    return Optional.ofNullable(defaultValue).orElse("0");
            }
            return defaultValue;
        }
        // 获取参数值或默认值
        var value = Optional.ofNullable(parameterValue).orElse(defaultValue);
        // 验证必填参数
        if (required && StringUtils.isBlank(value)) {
            throw new IllegalArgumentException(MessageFormat.format("接口参数{0}必填，参数类型为{1} ", parameterName, parameterType.getName()));
        }
        return value;
    }
}
