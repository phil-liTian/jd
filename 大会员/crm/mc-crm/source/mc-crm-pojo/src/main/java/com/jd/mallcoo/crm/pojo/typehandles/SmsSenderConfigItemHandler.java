package com.jd.mallcoo.crm.pojo.typehandles;

import com.alibaba.fastjson.JSON;
import com.baomidou.mybatisplus.extension.handlers.AbstractJsonTypeHandler;
import com.jd.mallcoo.crm.pojo.json.SmsSenderConfigItem;
import org.apache.ibatis.type.JdbcType;
import org.apache.ibatis.type.MappedJdbcTypes;
import org.apache.ibatis.type.MappedTypes;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-22
 */
@MappedTypes({List.class})
@MappedJdbcTypes(JdbcType.VARCHAR)
public class SmsSenderConfigItemHandler extends AbstractJsonTypeHandler<SmsSenderConfigItem> {
    @Override
    protected SmsSenderConfigItem parse(String json) {
        return JSON.parseObject(json, SmsSenderConfigItem.class);
    }

    @Override
    protected String toJson(SmsSenderConfigItem obj) {
        return JSON.toJSONString(obj);
    }
}
