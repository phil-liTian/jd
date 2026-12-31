package com.jd.mallcoo.mp.pojo.dto;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 二元组数据结构
 * @param <T1> 第一个元素类型
 * @param <T2> 第二个元素类型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class Tuple<T1, T2> {
    private T1 first;
    private T2 second;
    
    /**
     * 创建二元组
     */
    public static <T1, T2> Tuple<T1, T2> of(T1 first, T2 second) {
        return new Tuple<>(first, second);
    }
}
