package com.jd.mallcoo.custom.mp.contract.dto.message;

import com.jd.mallcoo.custom.mp.contract.base.KVType;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 16:41
 * @desc : 文件描述
 */
public class InitSettingDataDto {
    /**
     * 通知节点
     */
    @ApiModelProperty(value = "通知节点")
    private List<KVType<Integer>> notifyNodes;

    /**
     * 可选字段
     */
    @ApiModelProperty(value = "可选字段")
    private List<KVType<String>> fieldArgs;

    /**
     * 消息类型
     */
    @ApiModelProperty(value = "消息类型")
    private List<KVType<Integer>> messageTypes;

    /**
     * 发送渠道
     */
    @ApiModelProperty(value = "发送渠道")
    private List<KVType<Integer>> channels;


    public List<KVType<Integer>> getNotifyNodes() {
        return notifyNodes;
    }

    public void setNotifyNodes(List<KVType<Integer>> notifyNodes) {
        this.notifyNodes = notifyNodes;
    }

    public List<KVType<String>> getFieldArgs() {
        return fieldArgs;
    }

    public void setFieldArgs(List<KVType<String>> fieldArgs) {
        this.fieldArgs = fieldArgs;
    }

    public List<KVType<Integer>> getMessageTypes() {
        return messageTypes;
    }

    public void setMessageTypes(List<KVType<Integer>> messageTypes) {
        this.messageTypes = messageTypes;
    }

    public List<KVType<Integer>> getChannels() {
        return channels;
    }

    public void setChannels(List<KVType<Integer>> channels) {
        this.channels = channels;
    }
}
