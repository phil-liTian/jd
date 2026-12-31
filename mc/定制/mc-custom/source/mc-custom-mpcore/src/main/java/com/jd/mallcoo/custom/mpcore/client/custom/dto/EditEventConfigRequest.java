package com.jd.mallcoo.custom.mpcore.client.custom.dto;

import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;
import com.jd.mallcoo.custom.mp.contract.base.KVType;

import java.util.HashMap;
import java.util.List;
import java.util.Map;

public class EditEventConfigRequest implements ICustomValidate {
    private String ExChangeName;
    private String exchangeType;
    private String RouteKey;
    private String QueueName;
    private Integer EventType;
    private String GroupId;
    private String Url;
    private String EventId;
    private String EventName;
    private String MallExConfigKey = "test";
    private Integer ServiceCount;
    private String MQConnectionStr;
    private List<Long> execMallids;
    private Map<String, String> extendConfig;

    private List<KVType<String>> extendConfigList;
    private Boolean edit;


    /**
     * 创建人ID
     */
    private Long CreatorID;

    /**
     * 创建人
     */
    private String Creator;


    /**
     * 修改人ID
     */
    private Long UpdatorID;

    /**
     * 修改人
     */
    private String Updator;

    /**
     * 数据id
     */
    private Long ID;

    public Boolean getEdit() {
        return edit;
    }

    public void setEdit(Boolean edit) {
        this.edit = edit;
    }

    public List<KVType<String>> getExtendConfigList() {
        return extendConfigList;
    }

    public void setExtendConfigList(List<KVType<String>> extendConfigList) {
        this.extendConfigList = extendConfigList;
    }

    public Map<String, String> getExtendConfig() {
        if (extendConfig == null && extendConfigList != null) {
            extendConfig = new HashMap<>();
            for (KVType<String> kv : extendConfigList) {
                extendConfig.put(kv.getKey(), kv.getVal());
            }
        }
        return extendConfig;
    }


    public List<Long> getExecMallids() {
        return execMallids;
    }

    public void setExecMallids(List<Long> execMallids) {
        this.execMallids = execMallids;
    }

    @JsonProperty("MQConnectionStr")
    public String getMQConnectionStr() {
        return MQConnectionStr;
    }

    public void setMQConnectionStr(String MQConnectionStr) {
        this.MQConnectionStr = MQConnectionStr;
    }

    @JsonProperty("ServiceCount")
    public Integer getServiceCount() {
        return ServiceCount;
    }

    public void setServiceCount(Integer serviceCount) {
        ServiceCount = serviceCount;
    }

    @JsonProperty("ExChangeName")
    public String getExChangeName() {
        return ExChangeName;
    }

    public void setExChangeName(String exChangeName) {
        ExChangeName = exChangeName;
    }

    public String getExchangeType() {
        return exchangeType;
    }

    public void setExchangeType(String exchangeType) {
        this.exchangeType = exchangeType;
    }

    @JsonProperty("RouteKey")
    public String getRouteKey() {
        return RouteKey;
    }

    public void setRouteKey(String routeKey) {
        RouteKey = routeKey;
    }

    @JsonProperty("QueueName")
    public String getQueueName() {
        return QueueName;
    }

    public void setQueueName(String queueName) {
        QueueName = queueName;
    }

    @JsonProperty("EventType")
    public Integer getEventType() {
        return EventType;
    }

    public void setEventType(Integer eventType) {
        EventType = eventType;
    }

    @JsonProperty("GroupId")
    public String getGroupId() {
        return GroupId;
    }

    public void setGroupId(String groupId) {
        GroupId = groupId;
    }

    @JsonProperty("Url")
    public String getUrl() {
        return Url;
    }

    public void setUrl(String url) {
        Url = url;
    }

    @JsonProperty("EventId")
    public String getEventId() {
        return EventId;
    }

    public void setEventId(String eventId) {
        EventId = eventId;
    }

    @JsonProperty("EventName")
    public String getEventName() {
        return EventName;
    }

    public void setEventName(String eventName) {
        EventName = eventName;
    }

    @JsonProperty("MallExConfigKey")
    public String getMallExConfigKey() {
        return MallExConfigKey;
    }

    public void setMallExConfigKey(String mallExConfigKey) {
        MallExConfigKey = mallExConfigKey;
    }

    @JsonProperty("CreatorID")
    public Long getCreatorID() {
        return CreatorID;
    }

    public void setCreatorID(Long creatorID) {
        CreatorID = creatorID;
    }

    @JsonProperty("Creator")
    public String getCreator() {
        return Creator;
    }

    public void setCreator(String creator) {
        Creator = creator;
    }

    @JsonProperty("UpdatorID")
    public Long getUpdatorID() {
        return UpdatorID;
    }

    public void setUpdatorID(Long updatorID) {
        UpdatorID = updatorID;
    }

    @JsonProperty("Updator")
    public String getUpdator() {
        return Updator;
    }

    public void setUpdator(String updator) {
        Updator = updator;
    }

    @JsonProperty("ID")
    public Long getID() {
        return ID;
    }

    public void setID(Long ID) {
        this.ID = ID;
    }

    @Override
    public String validate() {
        String msg = null;
        if (extendConfigList != null) {
            for (KVType<String> kv : extendConfigList) {
                msg = kv.validate();
                if (!StrUtil.isEmpty(msg)) {
                    return msg;
                }
            }
        }
        return msg;
    }
}
