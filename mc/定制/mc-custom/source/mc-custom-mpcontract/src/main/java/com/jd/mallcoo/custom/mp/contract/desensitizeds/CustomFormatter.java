package com.jd.mallcoo.custom.mp.contract.desensitizeds;

import com.jd.mallcoo.custom.common.utils.JsonUtil;

import java.util.function.Function;

public class CustomFormatter implements Function<DesensitizedModel, Object> {
    @Override
    public Object apply(DesensitizedModel o) {
        if (o.getObject() == null) {
            return o.getObject();
        }
        try {
            var value = JsonUtil.obj2String(o.getObject());
            return value.replaceAll(o.getRegex(), o.getReplacement());
        }catch (Exception ex){
            return o.getObject();
        }
    }
}
