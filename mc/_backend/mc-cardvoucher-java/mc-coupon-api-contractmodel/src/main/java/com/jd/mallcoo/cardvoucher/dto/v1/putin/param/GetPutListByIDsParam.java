package com.jd.mallcoo.cardvoucher.dto.v1.putin.param;

import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 根据ID集合获取投放列表参数
 */
@Data
public class GetPutListByIDsParam implements Serializable {
    private static final long serialVersionUID = 1L;

    //
    // 摘要:
    //     集团ID【集团业务必填，否则请勿传入】
    private long GroupID;

    //
    // 摘要:
    //     商场ID【商场业务必填，集团业务请勿传入】
    private long MallID;

    //
    // 摘要:
    //     投放ID集合
    private List<Long> PICMIDList;
}
