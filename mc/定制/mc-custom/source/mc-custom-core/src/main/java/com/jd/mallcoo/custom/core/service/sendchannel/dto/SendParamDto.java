package com.jd.mallcoo.custom.core.service.sendchannel.dto;

/**
 * @author : penghaiqing3
 * @date : 2024/6/17 10:50
 * @desc : 文件描述
 */
public class SendParamDto {
    /**
     * mallid
     */
    private Long mallId;

    /**
     * 接收人
     */
    private ReceiverDto receiver;

    /**
     * 发送内容
     */
    private TemplateDto template;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public ReceiverDto getReceiver() {
        return receiver;
    }

    public void setReceiver(ReceiverDto receiver) {
        this.receiver = receiver;
    }

    public TemplateDto getTemplate() {
        return template;
    }

    public void setTemplate(TemplateDto template) {
        this.template = template;
    }
}
