package com.jd.mallcoo.cardvoucher.entity.keep;

import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 操作日志实体 - 存档
 */
@Data
@EqualsAndHashCode(callSuper = true)
@TableName("OperatingLog_Keep")
public class OperatingLogKeep extends OperatingLog {
}