package com.jd.mallcoo.sms.center.pojo.mysql.typehandler;

import com.baomidou.mybatisplus.extension.handlers.AbstractJsonTypeHandler;
import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import org.apache.ibatis.type.JdbcType;
import org.apache.ibatis.type.MappedJdbcTypes;
import org.apache.ibatis.type.MappedTypes;

import java.util.List;

/**
 * @author mallcoo
 */
@MappedTypes({List.class})
@MappedJdbcTypes(JdbcType.VARCHAR)
public class ListIntegerTypeHandler extends AbstractJsonTypeHandler<List<Integer>> {
    @Override
    protected List<Integer> parse(String json) {
        return JsonUtil.string2Obj(json, new TypeReference<>() {
        });
    }

    @Override
    protected String toJson(List<Integer> obj) {
        return JsonUtil.obj2String(obj);
    }
}
