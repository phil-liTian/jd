package com.jd.mallcoo.cardvoucher.mp.website.config;

import org.springframework.beans.MutablePropertyValues;
import org.springframework.web.bind.WebDataBinder;
import org.springframework.web.bind.support.WebDataBinderFactory;
import org.springframework.web.context.request.NativeWebRequest;
import org.springframework.web.servlet.mvc.method.annotation.ServletModelAttributeMethodProcessor;

import java.beans.BeanInfo;
import java.beans.Introspector;
import java.beans.PropertyDescriptor;
import java.util.HashMap;
import java.util.Map;

/**
 * 大小写不敏感的表单参数绑定解析器
 *
 * <p>解决 Spring MVC 表单绑定时 @JsonProperty 不生效的问题：
 * 前端传参名（如 MPLevelType）与 JavaBeans setter（setMpLevelType）大小写不匹配，
 * 导致绑定失败。本解析器通过大小写不敏感匹配，统一处理所有 DTO 的表单绑定。</p>
 *
 * <p>同时支持嵌套属性路径（如 JoinMallList[0].Name）中各段属性名的大小写不敏感匹配。</p>
 */
public class ModelAttributeResolver extends ServletModelAttributeMethodProcessor {

    public ModelAttributeResolver(boolean annotationNotRequired) {
        super(annotationNotRequired);
    }

    @Override
    protected void bindRequestParameters(WebDataBinder binder, NativeWebRequest request) {
        Object target = binder.getTarget();
        if (target == null) {
            super.bindRequestParameters(binder, request);
            return;
        }

        // 构建目标类属性名的小写映射表：lowercase(属性名) -> 真实属性名
        Map<String, String> lowerCasePropMap = buildLowerCasePropertyMap(target.getClass());

        // 将请求参数按大小写不敏感匹配重新映射为真实属性名
        Map<String, Object> remapped = new HashMap<>();
        Map<String, String[]> paramMap = request.getParameterMap();
        for (Map.Entry<String, String[]> entry : paramMap.entrySet()) {
            String paramName = entry.getKey();
            String[] values = entry.getValue();
            String realPropName = resolvePropertyPath(paramName, lowerCasePropMap, target.getClass());
            if (values != null && values.length == 1) {
                remapped.put(realPropName, values[0]);
            } else {
                remapped.put(realPropName, values);
            }
        }

        binder.bind(new MutablePropertyValues(remapped));
    }

    /**
     * 对属性路径中的每一段做大小写不敏感映射。
     * 支持点号路径（JoinMallList[0].Name）和方括号属性路径（ExpireMsgTime[NoticeTime]）。
     * 例如：
     *   JoinMallList[0].Name       -> joinMallList[0].name
     *   ExpireMsgTime[NoticeTime]  -> expireMsgTime.noticeTime
     *   ExpireMsgTime[Ahead]       -> expireMsgTime.ahead
     */
    private String resolvePropertyPath(String paramName, Map<String, String> rootPropMap, Class<?> rootClass) {
        // 不含点号和方括号的简单属性名，直接映射
        if (!paramName.contains(".") && !paramName.contains("[")) {
            return rootPropMap.getOrDefault(paramName.toLowerCase(), paramName);
        }

        // 先将非数字方括号转为点号，统一为点号路径格式后再做大小写映射
        // ExpireMsgTime[NoticeTime] -> ExpireMsgTime.NoticeTime
        // JoinMallList[0][Name]     -> JoinMallList[0].Name（已由 Filter 处理，此处兜底）
        String normalized = convertNonIndexBracketToDot(paramName);

        StringBuilder result = new StringBuilder();
        Class<?> currentClass = rootClass;
        String remaining = normalized;

        while (!remaining.isEmpty()) {
            // 分离第一段属性名（可能带数字 [index]）
            int dotPos = remaining.indexOf('.');
            String segment;
            String rest;
            if (dotPos == -1) {
                segment = remaining;
                rest = "";
            } else {
                segment = remaining.substring(0, dotPos);
                rest = remaining.substring(dotPos + 1);
            }

            // 提取属性名和可能的数字索引后缀（如 [0]）
            int bracketPos = segment.indexOf('[');
            String propPart;
            String indexPart;
            if (bracketPos == -1) {
                propPart = segment;
                indexPart = "";
            } else {
                propPart = segment.substring(0, bracketPos);
                indexPart = segment.substring(bracketPos); // 只保留数字索引如 [0]
            }

            // 大小写不敏感映射当前段的属性名
            Map<String, String> propMap = (currentClass == rootClass)
                    ? rootPropMap
                    : buildLowerCasePropertyMap(currentClass);
            String realProp = propMap.getOrDefault(propPart.toLowerCase(), propPart);

            if (result.length() > 0) {
                result.append('.');
            }
            result.append(realProp).append(indexPart);

            // 推进到下一段，并尝试获取对应属性的类型
            currentClass = getPropertyType(currentClass, realProp);
            remaining = rest;
        }

        return result.toString();
    }

    /**
     * 将参数名中的非数字方括号转为点号。
     * 数字索引方括号（[0]、[1]）保留，供 Spring 做 List 访问。
     * 例如：ExpireMsgTime[NoticeTime] -> ExpireMsgTime.NoticeTime
     *       JoinMallList[0][Name]     -> JoinMallList[0].Name
     */
    private String convertNonIndexBracketToDot(String key) {
        if (key == null || !key.contains("[")) {
            return key;
        }
        StringBuilder sb = new StringBuilder();
        int i = 0;
        while (i < key.length()) {
            char c = key.charAt(i);
            if (c == '[') {
                int close = key.indexOf(']', i);
                if (close == -1) {
                    sb.append(key.substring(i));
                    break;
                }
                String content = key.substring(i + 1, close);
                if (content.isEmpty()) {
                    // 空方括号跳过
                } else if (content.matches("\\d+")) {
                    // 数字索引保留
                    sb.append('[').append(content).append(']');
                } else {
                    // 属性名转为点号
                    sb.append('.').append(content);
                }
                i = close + 1;
            } else {
                sb.append(c);
                i++;
            }
        }
        return sb.toString();
    }

    /**
     * 获取指定属性名对应的类型（List/数组取元素类型，其余直接取属性类型）。
     * 若无法获取则返回 Object.class，后续段将原样保留。
     */
    private Class<?> getPropertyType(Class<?> clazz, String propName) {
        if (clazz == null || clazz == Object.class) {
            return Object.class;
        }
        try {
            BeanInfo beanInfo = Introspector.getBeanInfo(clazz, Object.class);
            for (PropertyDescriptor pd : beanInfo.getPropertyDescriptors()) {
                if (pd.getName().equalsIgnoreCase(propName) && pd.getReadMethod() != null) {
                    Class<?> type = pd.getPropertyType();
                    // 对于 List，尝试从泛型获取元素类型
                    if (java.util.Collection.class.isAssignableFrom(type)) {
                        java.lang.reflect.Type generic = pd.getReadMethod().getGenericReturnType();
                        if (generic instanceof java.lang.reflect.ParameterizedType) {
                            java.lang.reflect.Type[] args = ((java.lang.reflect.ParameterizedType) generic).getActualTypeArguments();
                            if (args.length > 0 && args[0] instanceof Class) {
                                return (Class<?>) args[0];
                            }
                        }
                    }
                    return type;
                }
            }
        } catch (Exception ignored) {
        }
        return Object.class;
    }

    private Map<String, String> buildLowerCasePropertyMap(Class<?> clazz) {
        Map<String, String> map = new HashMap<>();
        try {
            BeanInfo beanInfo = Introspector.getBeanInfo(clazz, Object.class);
            for (PropertyDescriptor pd : beanInfo.getPropertyDescriptors()) {
                if (pd.getWriteMethod() != null) {
                    map.put(pd.getName().toLowerCase(), pd.getName());
                }
            }
        } catch (Exception ignored) {
        }
        return map;
    }
}
