package com.jd.mallcoo.invoicecenter.common.utils;

/**
 * @author : penghaiqing3
 * @date : 2023/11/3 16:44
 * @desc : 文件描述
 */
public class ExptUtil {

    public static String getStackTrace(Throwable e) {
        StringBuilder sb = new StringBuilder();
        StackTraceElement[] stackArray = e.getStackTrace();
        for (int i = 0; i < stackArray.length; i++) {
            StackTraceElement element = stackArray[i];
            sb.append(element.toString() + " ");
        }
        return sb.toString();
    }
}
