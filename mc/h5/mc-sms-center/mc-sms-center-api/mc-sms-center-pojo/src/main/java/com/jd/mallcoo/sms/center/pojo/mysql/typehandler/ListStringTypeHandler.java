package com.jd.mallcoo.sms.center.pojo.mysql.typehandler;

import com.baomidou.mybatisplus.extension.handlers.AbstractJsonTypeHandler;
import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import org.apache.ibatis.type.JdbcType;
import org.apache.ibatis.type.MappedJdbcTypes;
import org.apache.ibatis.type.MappedTypes;

import java.util.List;

/**
 * String 与 List<Integer> 互转
 *
 * @author mallcoo
 */
@MappedTypes({List.class})
@MappedJdbcTypes(JdbcType.VARCHAR)
public class ListStringTypeHandler extends AbstractJsonTypeHandler<List<String>> {
    @Override
    protected List<String> parse(String json) {
        return JsonUtil.string2Obj(json, new TypeReference<>() {
        });
    }

    @Override
    protected String toJson(List<String> obj) {
        return JsonUtil.obj2String(obj);
    }
}
