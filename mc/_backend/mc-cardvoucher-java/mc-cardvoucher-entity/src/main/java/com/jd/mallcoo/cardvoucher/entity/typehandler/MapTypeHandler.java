package com.jd.mallcoo.cardvoucher.entity.typehandler;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.TypeReference;
import org.apache.ibatis.type.BaseTypeHandler;
import org.apache.ibatis.type.JdbcType;

import java.sql.CallableStatement;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.util.Map;

/**
 * Map 类型处理器
 * 用于将 Map<String, Boolean> 与 JSON 字符串互相转换
 * 适用场景: CouponExpiredNoticeTask.requestResult 等
 */
public class MapTypeHandler extends BaseTypeHandler<Map<String, Boolean>> {

    @Override
    public void setNonNullParameter(PreparedStatement ps, int i, Map<String, Boolean> parameter, JdbcType jdbcType) throws SQLException {
        ps.setString(i, JSON.toJSONString(parameter));
    }

    @Override
    public Map<String, Boolean> getNullableResult(ResultSet rs, String columnName) throws SQLException {
        String value = rs.getString(columnName);
        if (value == null) {
            return null;
        }
        return JSON.parseObject(value, new TypeReference<Map<String, Boolean>>() {});
    }

    @Override
    public Map<String, Boolean> getNullableResult(ResultSet rs, int columnIndex) throws SQLException {
        String value = rs.getString(columnIndex);
        if (value == null) {
            return null;
        }
        return JSON.parseObject(value, new TypeReference<Map<String, Boolean>>() {});
    }

    @Override
    public Map<String, Boolean> getNullableResult(CallableStatement cs, int columnIndex) throws SQLException {
        String value = cs.getString(columnIndex);
        if (value == null) {
            return null;
        }
        return JSON.parseObject(value, new TypeReference<Map<String, Boolean>>() {});
    }
}
