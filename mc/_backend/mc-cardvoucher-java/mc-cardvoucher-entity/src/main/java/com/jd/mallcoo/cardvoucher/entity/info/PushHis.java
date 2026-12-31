package com.jd.mallcoo.cardvoucher.entity.info;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.typehandler.JsonTypeHandler;
import lombok.Data;

/**
 * 推送
 */
@Data
@TableName(value = "PushHis", autoResultMap = true)
public class PushHis {

    /**
     * 自动增长列
     */
    @TableId(type = IdType.AUTO)
    private long id;

    /**
     * 商场ID
     */
    @TableField("MallID")
    private long mallID;

    /**
     * 用户ID
     */
    @TableField("UserID")
    private long userID;

    /**
     * 当天日期天数
     */
    @TableField("NowaDays")
    private long nowaDays;

    /**
     * 推送类型 PushType
     */
    @TableField("PushType")
    private int pushType;

    /**
     * 推送状态 PushState
     */
    @TableField("PushState")
    private int pushState;

    /**
     * 返回描述
     * @deprecated 废弃，在券过期消息推送调用UpdatePushHisState时，会报错The property 'Code' of type 'Mc.MessageCenter.Protocol.Response' cannot use element name 'Code' because it is already being used by property 'Code' of type 'Raven.Rpc.IContractModel.ResponseModel`1[[System.Int32, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]]'.
     */
    @Deprecated
    @TableField(value = "ResponseMsg", typeHandler = JsonTypeHandler.class)
    private Object responseMsg;

    /**
     * 返回描述String
     */
    @TableField("ResponseMsgStr")
    private String responseMsgStr;
}