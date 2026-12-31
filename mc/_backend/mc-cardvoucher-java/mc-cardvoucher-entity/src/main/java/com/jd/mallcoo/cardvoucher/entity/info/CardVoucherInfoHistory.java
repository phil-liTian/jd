package com.jd.mallcoo.cardvoucher.entity.info;

import lombok.Data;
import lombok.EqualsAndHashCode;
import com.baomidou.mybatisplus.annotation.TableName;

/**
 * 卡券信息实体【冷表】
 */
@Data
@EqualsAndHashCode(callSuper = true)
@TableName("CardVoucherInfo_history")
@Deprecated
public class CardVoucherInfoHistory extends CardVoucherInfo {
}
