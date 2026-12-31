package com.jd.mallcoo.mp.common.client.tuan.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 团购列表结果模型
 * 对应 C#: TuanListResult
 */
@Data
@Accessors(chain = true)
public class TuanListModel {

    /**
     * 团购列表
     */
    private List<TuanItemModel> tuans;

    /**
     * 总数
     */
    private Long count;
}
