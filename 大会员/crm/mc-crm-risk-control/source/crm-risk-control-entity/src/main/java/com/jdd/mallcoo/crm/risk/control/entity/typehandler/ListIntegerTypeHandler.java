package com.jdd.mallcoo.crm.risk.control.entity.typehandler;

import com.alibaba.fastjson.JSON;
import com.baomidou.mybatisplus.extension.handlers.AbstractJsonTypeHandler;
import org.apache.ibatis.type.JdbcType;
import org.apache.ibatis.type.MappedJdbcTypes;
import org.apache.ibatis.type.MappedTypes;

import java.util.List;

@MappedTypes({List.class})
@MappedJdbcTypes(JdbcType.VARCHAR)
public class ListIntegerTypeHandler extends AbstractJsonTypeHandler<List<Integer>> {
    @Override
    protected List<Integer> parse(String json) {
        return JSON.parseArray(json, Integer.class);
    }

    @Override
    protected String toJson(List<Integer> obj) {
        return JSON.toJSONString(obj);
    }
}
