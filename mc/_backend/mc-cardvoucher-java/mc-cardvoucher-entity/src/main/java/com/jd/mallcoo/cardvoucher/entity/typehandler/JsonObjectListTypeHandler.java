package com.jd.mallcoo.cardvoucher.entity.typehandler;

import com.alibaba.fastjson.JSON;
import org.apache.ibatis.type.BaseTypeHandler;
import org.apache.ibatis.type.JdbcType;

import java.sql.CallableStatement;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.util.List;

/**
 * JSON 对象列表泛型类型处理器基类
 * 用于将 List<T> 与 JSON 字符串互相转换
 * 各具体实体需创建子类指定泛型类型
 *
 * @param <T> 列表元素类型
 */
public class JsonObjectListTypeHandler<T> extends BaseTypeHandler<List<T>> {

    private final Class<T> type;

    public JsonObjectListTypeHandler(Class<T> type) {
        this.type = type;
    }

    @Override
    public void setNonNullParameter(PreparedStatement ps, int i, List<T> list, JdbcType jdbcType) throws SQLException {
        ps.setString(i, JSON.toJSONString(list));
    }

    @Override
    public List<T> getNullableResult(ResultSet rs, String columnName) throws SQLException {
        String json = rs.getString(columnName);
        return json == null ? null : JSON.parseArray(json, type);
    }

    @Override
    public List<T> getNullableResult(ResultSet rs, int columnIndex) throws SQLException {
        String json = rs.getString(columnIndex);
        return json == null ? null : JSON.parseArray(json, type);
    }

    @Override
    public List<T> getNullableResult(CallableStatement cs, int columnIndex) throws SQLException {
        String json = cs.getString(columnIndex);
        return json == null ? null : JSON.parseArray(json, type);
    }
}
