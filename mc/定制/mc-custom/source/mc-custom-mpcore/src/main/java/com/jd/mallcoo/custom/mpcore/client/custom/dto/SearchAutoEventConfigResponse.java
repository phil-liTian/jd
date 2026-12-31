package com.jd.mallcoo.custom.mpcore.client.custom.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.KVType;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

public class SearchAutoEventConfigResponse {
    @JsonProperty("m_Item2")
    private Long count;
    @JsonProperty("m_Item1")
    private List<AutoEventConfig> data;

    public Long getCount() {
        return count;
    }

    public void setCount(Long count) {
        this.count = count;
    }

    public List<AutoEventConfig> getData() {
        return data;
    }

    public void setData(List<AutoEventConfig> data) {
        this.data = data;
    }

    public  static  class  AutoEventConfig {
        /**
         * 交换机类型
         * direct，
         * topic
         */
        private String exchangeType;
        /**
         * 分组id
         */
        private String GroupId;
        /**
         * 自定义事件处理地址
         */
        private String Url;

        /**
         * 事件id
         */
        private String EventId;

        /**
         * 事件名称
         */
        private String EventName;

        /**
         * 交换机名称
         */
        private String ExChangeName;

        /**
         * 路由Key
         */
        private String RouteKey;

        /**
         * 队列名称
         */
        private String QueueName;

        /**
         * 扩展配置Key
         */
        private String MallExConfigKey;

        /**
         * 事件类型
         * 1：添加订阅
         * 0：取消订阅
         */
        private Integer EventType;

        /**
         * 创建人ID
         */
        private Long CreatorID ;

        /**
         * 创建人
         */
        private String Creator ;


        /**
         * 修改人ID
         */
        private Long UpdatorID ;

        /**
         * 修改人
         */
        private String Updator ;
        /**
         * 数据id
         */
        private Long ID ;
        private Integer ServiceCount;
        private String MQConnectionStr;
        private List<Long> execMallids;
        private Map<String,String> extendConfig;

        private List<KVType<String>> extendConfigList;

        @JsonProperty("ExtendConfig")
        public Map<String, String> getExtendConfig() {
            if (extendConfig == null) {
                extendConfig = new HashMap<>();
                if (extendConfigList != null) {
                    for (KVType<String> kv : extendConfigList) {
                        extendConfig.put(kv.getKey(), kv.getVal());
                    }
                }
            }
            return extendConfig;
        }

        public void setExtendConfig(Map<String, String> extendConfig) {
            this.extendConfig = extendConfig;
        }

        public List<KVType<String>> getExtendConfigList() {
            if(extendConfigList==null){
                extendConfigList=new ArrayList<>();
                if(extendConfig!=null){
                    for (String s : extendConfig.keySet()) {
                        extendConfigList.add(new KVType<>(){{
                            setKey(s);
                            setVal(extendConfig.get(s));
                        }});
                    }
                }
            }
            return extendConfigList;
        }

        public void setExtendConfigList(List<KVType<String>> extendConfigList) {
            this.extendConfigList = extendConfigList;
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

        public String getExchangeType() {
            return exchangeType;
        }

        public void setExchangeType(String exchangeType) {
            this.exchangeType = exchangeType;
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

        @JsonProperty("ExChangeName")
        public String getExChangeName() {
            return ExChangeName;
        }

        public void setExChangeName(String exChangeName) {
            ExChangeName = exChangeName;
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

        @JsonProperty("MallExConfigKey")
        public String getMallExConfigKey() {
            return MallExConfigKey;
        }

        public void setMallExConfigKey(String mallExConfigKey) {
            MallExConfigKey = mallExConfigKey;
        }

        @JsonProperty("EventType")
        public Integer getEventType() {
            return EventType;
        }

        public void setEventType(Integer eventType) {
            EventType = eventType;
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
    }
}
