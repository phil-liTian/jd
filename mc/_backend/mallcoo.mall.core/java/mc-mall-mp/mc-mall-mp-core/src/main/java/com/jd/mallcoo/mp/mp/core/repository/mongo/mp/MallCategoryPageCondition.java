package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

/** 业态分页筛选条件。 */
public record MallCategoryPageCondition(Long mallId, String name, Integer parentCode, Integer level,
                                        Integer status, int pageIndex, int pageSize) {
}
