package com.jd.mallcoo.crm.common.utils;

import org.apache.commons.lang3.StringUtils;

import java.lang.reflect.Array;
import java.text.MessageFormat;
import java.util.ArrayList;
import java.util.List;

public class MessageFormatUtil {
    public static String Format(String format, Object... args) {
        if (StringUtils.isNotEmpty(format) && args.length > 0) {
            List<String> list = new ArrayList<>();
            for (var arg : args) {
                list.add(arg.toString());
            }
            return MessageFormat.format(format, list.toArray());
        }
        return "";
    }
}
