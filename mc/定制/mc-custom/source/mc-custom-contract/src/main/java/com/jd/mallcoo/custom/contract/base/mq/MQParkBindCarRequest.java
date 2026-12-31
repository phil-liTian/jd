package com.jd.mallcoo.custom.contract.base.mq;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;

import java.time.LocalDateTime;
import java.util.ArrayList;

public class MQParkBindCarRequest implements ICustomValidate {
    /// <summary>
    /// 商场ID
    /// </summary>
    public long MallID;

    /// <summary>
    /// 车牌号
    /// </summary>
    public String PlateNo;

    /// <summary>
    /// 事件发生时间点
    /// </summary>
    public String Time;

    /// <summary>
    /// uid
    /// </summary>
    public long UID;

    /// <summary>
    /// 1|车牌绑定，2|车牌解绑
    /// </summary>
    public int Action;

    /// <summary>
    /// 0 | 普通 ，1|纯电 ，2|混动
    /// </summary>
    public int CarType;

    public Boolean baseNew() {
        return PlateNo.length() == 8;
    }

    @Override
    public String validate() {
        return null;
    }
}
