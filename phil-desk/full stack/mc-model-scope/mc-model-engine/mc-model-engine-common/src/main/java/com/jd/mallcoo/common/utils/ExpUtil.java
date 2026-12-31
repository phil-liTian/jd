package com.jd.mallcoo.common.utils;

import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import org.apache.commons.lang3.StringUtils;

import java.util.Arrays;
import java.util.Optional;

/**
 * 异常信息工具类：获取详细的异常描述（包含类名、行号、完整堆栈）
 */
public class ExpUtil {

    /**
     * 获取异常的详细描述（优先取自定义消息，无消息则提取堆栈中的报错位置）
     *
     * @param throwable 异常对象
     * @return 格式：[异常类型] 消息内容 - 报错位置：类名.方法名(文件名:行号)
     */
    public static String detailMsg(Throwable throwable) {
        if (throwable == null) {
            return "未知异常（异常对象为null）";
        }

        // 1. 获取异常类型（如：java.lang.NullPointerException）
        String exceptionType = throwable.getClass().getName();
        // 2. 获取异常消息（可能为null）
        String exceptionMsg = throwable.getMessage();
        // 3. 获取最顶层异常的报错位置（类名、方法名、行号、文件名）
        StackTraceElement errorElement = getTopErrorStackTraceElement(throwable);
        String errorLocation = getErrorLocationDesc(errorElement);

        // 拼接最终消息
        StringBuilder sb = new StringBuilder();
        // 第一行：关键标识 + traceId
        sb.append("【").append(exceptionType).append("】")
                .append("traceId=").append(MyThreadLocalHelper.getTraceId()).append("\n");

        // 第二行：报错位置
        if (StringUtils.isNotBlank(errorLocation)) {
            sb.append("📍 报错位置: ").append(errorLocation).append("\n");
        }

        // 第三行：错误原因
        if (StringUtils.isNotBlank(exceptionMsg)) {
            sb.append("❗ 错误原因: ").append(exceptionMsg).append("\n");
        }

        return sb.toString();
    }

    /**
     * 获取最顶层的有效报错堆栈元素（排除框架和JDK自带的堆栈）
     * （优先取当前异常的堆栈，无则取cause链的堆栈）
     */
    private static StackTraceElement getTopErrorStackTraceElement(Throwable throwable) {
        // 1. 遍历异常链（当前异常 + cause异常）
        Throwable current = throwable;
        while (current != null) {
            StackTraceElement[] stackTrace = current.getStackTrace();
            if (stackTrace != null && stackTrace.length > 0) {
                // 2. 筛选出业务代码的堆栈（排除spring、jdk等框架包）
                Optional<StackTraceElement> targetElement = Arrays.stream(stackTrace)
                        .findFirst();
                // 3. 若找到业务代码堆栈则返回，否则返回第一个堆栈元素（兜底）
                return targetElement.orElse(stackTrace[0]);
            }
            // 继续查找cause异常
            current = current.getCause();
        }
        // 极端情况：无任何堆栈信息
        return null;
    }

    /**
     * 判断堆栈元素是否为业务代码（排除框架和JDK包）
     * 可根据项目包名调整过滤规则
     */
    private static boolean isBusinessStackTraceElement(StackTraceElement element) {
        String className = element.getClassName();
        // 排除框架包（根据实际项目调整，这里列举常见框架）
        String[] excludePackages = {
                "org.springframework.",
                "java.",
                "javax.",
                "sun.",
                "com.sun.",
                "jdk.",
                "org.apache.",
                "cn.hutool.", // 若使用hutool等工具包，可根据需要排除
                "com.alibaba."  // 若使用阿里框架，可根据需要排除
        };

        // 业务代码包名前缀（根据实际项目调整！！！）
        String[] businessPackages = {
                "com.jd.mallcoo.", // 你的项目根包
                "com.jd."  // 其他业务包（如有）
        };

        // 规则：1. 不在排除包内 2. 在业务包内
        boolean notInExclude = Arrays.stream(excludePackages)
                .noneMatch(className::startsWith);
        boolean inBusiness = Arrays.stream(businessPackages)
                .anyMatch(className::startsWith);

        return notInExclude && inBusiness;
    }

    /**
     * 格式化报错位置描述
     */
    private static String getErrorLocationDesc(StackTraceElement element) {
        if (element == null) {
            return "未知位置";
        }
        // 格式：类名.方法名(文件名:行号)
        return String.format("%s.%s(%s:%d)",
                element.getClassName(),
                element.getMethodName(),
                element.getFileName(),
                element.getLineNumber());
    }

}