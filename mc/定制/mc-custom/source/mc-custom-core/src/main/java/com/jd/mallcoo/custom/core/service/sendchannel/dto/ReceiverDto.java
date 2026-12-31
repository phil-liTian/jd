package com.jd.mallcoo.custom.core.service.sendchannel.dto;

/**
 * @author : penghaiqing3
 * @date : 2024/6/17 10:51
 * @desc : 文件描述
 */
public class ReceiverDto {

    /**
     * 接收人账户
     */
    private String receiverId;

    /**
     * 接收人姓名
     */
    private String receiverName;

    public String getReceiverId() {
        return receiverId;
    }

    public void setReceiverId(String receiverId) {
        this.receiverId = receiverId;
    }

    public String getReceiverName() {
        return receiverName;
    }

    public void setReceiverName(String receiverName) {
        this.receiverName = receiverName;
    }
}
