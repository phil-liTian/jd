package com.jdd.mallcoo.crm.risk.control.entity.typehandler;

import com.alibaba.fastjson.JSON;
import com.baomidou.mybatisplus.extension.handlers.AbstractJsonTypeHandler;
import com.jdd.mallcoo.crm.risk.control.entity.json.RiskConsume;
import org.apache.ibatis.type.JdbcType;
import org.apache.ibatis.type.MappedJdbcTypes;
import org.apache.ibatis.type.MappedTypes;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-22
 */
@MappedTypes({List.class})
@MappedJdbcTypes(JdbcType.VARCHAR)
public class RiskConsumeTypeHandler extends AbstractJsonTypeHandler<List<RiskConsume>> {
    @Override
    protected List<RiskConsume> parse(String json) {
        return JSON.parseArray(json, RiskConsume.class);
    }

    @Override
    protected String toJson(List<RiskConsume> obj) {
        return JSON.toJSONString(obj);
    }
}
