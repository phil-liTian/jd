package com.jd.mallcoo.custom.common.utils.otm;

import cn.hutool.core.util.ObjectUtil;
import cn.hutool.core.util.StrUtil;

import java.lang.reflect.Field;
import java.lang.reflect.InvocationTargetException;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;

public  class ObjToMapUtils {
    private static List<Field> getField(String className) {
        List<Field> result = new ArrayList<>();
        try {
            var c = Class.forName(className);
            result.addAll(Arrays.asList(c.getDeclaredFields()));
            var supc = c.getSuperclass();
            if (supc != null) {
                result.addAll(getField(supc.getName()));
            }
        } catch (ClassNotFoundException e) {
        }
        return result;
    }

    public static <T> Map<String, String> objToMap(T t, String bfname) {
        Map<String, String> map = new HashMap<>();

        try {
            Class c = t.getClass();
            List<Field> fields = new ArrayList<>();
            fields.addAll(Arrays.asList(c.getDeclaredFields()));
            var supc = c.getSuperclass();
            if (supc != null) {
                fields.addAll(getField(supc.getName()));
            }
            for (var f : fields) {
                ObjToMapAnnotation an = f.getAnnotation(ObjToMapAnnotation.class);
                if (an != null) {
                    f.setAccessible(true);
                    var obj = f.get(t);
                    String key = an.key();
                    if (StrUtil.isBlank(key)) {
                        key = f.getName();
                    }
                    if (obj == null) {
                        if (!StrUtil.isBlank(bfname)) {
                            map.put(String.format("%s.%s", bfname, key), obj + "");
                        } else {
                            map.put(key, obj + "");
                        }
                        continue;
                    }
                    if (ObjectUtil.isBasicType(obj) || obj.getClass() == String.class || obj.getClass() == LocalDateTime.class || obj.getClass() == BigDecimal.class) {
                        String value = "";
                        if (obj.getClass() == LocalDateTime.class) {
                            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
                            value = ((LocalDateTime) obj).format(formatter);
                        } else {
                            value = obj.toString();
                        }
                        if (!StrUtil.isBlank(bfname)) {
                            map.put(String.format("%s.%s", bfname, f.getName()), value);
                        } else {
                            map.put(f.getName(), value);
                        }
                    } else {
                        map.putAll(objToMap(obj, f.getName()));
                    }
                }
            }
            var methods = c.getMethods();
            for (var m : methods) {
                ObjToMapAnnotation an = m.getAnnotation(ObjToMapAnnotation.class);
                if (an != null) {
                    String key = an.key();
                    if (StrUtil.isBlank(key)) {
                        key = m.getName();
                    }
                    var val = (String) m.invoke(t);
                    map.put(key,val);
                }
            }
        } catch (Exception e) {
            e.printStackTrace();
        }


        return map;
    }
}
