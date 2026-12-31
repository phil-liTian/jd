package com.jd.mallcoo.cardvoucher.taskservice.util;

import lombok.Data;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 键值对
 * 对应 C#: Mc.CardVoucher.TaskService.Util.KeyValue<TKey, TValue>
 *
 * @param <TKey>   键类型
 * @param <TValue> 值类型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class KeyValue<TKey, TValue> {

    private TKey key;
    private TValue value;

    /**
     * 获取键名（兼容旧代码命名）
     *
     * @return 键名
     */
    public TKey get_Key() {
        return key;
    }

    /**
     * 设置键名（兼容旧代码命名）
     *
     * @param key 键名
     */
    public void set_Key(TKey key) {
        this.key = key;
    }

    /**
     * 获取键值（兼容旧代码命名）
     *
     * @return 键值
     */
    public TValue get_Value() {
        return value;
    }

    /**
     * 设置键值（兼容旧代码命名）
     *
     * @param value 键值
     */
    public void set_Value(TValue value) {
        this.value = value;
    }
}
