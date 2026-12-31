package com.jd.mallcoo.crm.pojo.typehandles;

import com.alibaba.fastjson.JSON;
import com.baomidou.mybatisplus.extension.handlers.AbstractJsonTypeHandler;
import com.jd.mallcoo.crm.pojo.json.MallCardPreDeDetail;
import org.apache.ibatis.type.JdbcType;
import org.apache.ibatis.type.MappedJdbcTypes;
import org.apache.ibatis.type.MappedTypes;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-17
 */
@MappedTypes({List.class})
@MappedJdbcTypes(JdbcType.VARCHAR)
public class MemberPreDeDetailTypeHandler extends AbstractJsonTypeHandler<List<MallCardPreDeDetail>> {
    @Override
    protected List<MallCardPreDeDetail> parse(String json) {
        return JSON.parseArray(json, MallCardPreDeDetail.class);
    }

    @Override
    protected String toJson(List<MallCardPreDeDetail> obj) {
        return JSON.toJSONString(obj);
    }
}
