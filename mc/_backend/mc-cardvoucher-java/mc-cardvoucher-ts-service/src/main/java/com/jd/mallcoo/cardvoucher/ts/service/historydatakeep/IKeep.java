package com.jd.mallcoo.cardvoucher.ts.service.historydatakeep;

import java.util.List;

/**
 * 数据切割-历史数据留存接口
 */
public interface IKeep<TEntity> {

    /**
     * 开始处理
     */
    void doit();

    /**
     * 获取需要分割的数据集合
     *
     * @return 数据集合
     */
    List<TEntity> getList();

    /**
     * 保存需要分割的数据集合到留存表中
     *
     * @param list 数据集合
     */
    void keep(List<TEntity> list);

    /**
     * 根据Key在原始表中去删除已经留存的数据
     *
     * @param list 数据集合
     */
    void remove(List<TEntity> list);
}

///**
// * 数据切割-历史数据留存（泛型接口）
// *
// * @param <TEntity> 实体类型
// */
//interface IKeep<TEntity> extends IKeep {
//
//    /**
//     * 获取需要分割的数据集合
//     *
//     * @return 数据集合
//     */
//    List<TEntity> getList();
//
//    /**
//     * 保存需要分割的数据集合到留存表中
//     *
//     * @param list 数据集合
//     */
//    void keep(List<TEntity> list);
//
//    /**
//     * 根据Key在原始表中去删除已经留存的数据
//     *
//     * @param list 数据集合
//     */
//    void remove(List<TEntity> list);
//}
