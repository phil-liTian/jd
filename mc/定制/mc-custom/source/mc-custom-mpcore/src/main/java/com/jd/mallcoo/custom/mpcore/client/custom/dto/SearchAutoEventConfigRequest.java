package com.jd.mallcoo.custom.mpcore.client.custom.dto;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;

public class SearchAutoEventConfigRequest extends BasePageRequestV2 {
    private String ExChangeName;
    private String RouteKey;
    private String QueueName;
    private String GroupId;
    private String EventId;
    private String EventName;
    private Integer EventType;
    private PageModel PageInfo;

    public Integer getEventType() {
        return EventType;
    }

    public void setEventType(Integer eventType) {
        EventType = eventType;
    }

    public String getExChangeName() {
        return ExChangeName;
    }

    public void setExChangeName(String exChangeName) {
        ExChangeName = exChangeName;
    }

    public String getRouteKey() {
        return RouteKey;
    }

    public void setRouteKey(String routeKey) {
        RouteKey = routeKey;
    }

    public String getQueueName() {
        return QueueName;
    }

    public void setQueueName(String queueName) {
        QueueName = queueName;
    }

    public String getGroupId() {
        return GroupId;
    }

    public void setGroupId(String groupId) {
        GroupId = groupId;
    }

    public String getEventId() {
        return EventId;
    }

    public void setEventId(String eventId) {
        EventId = eventId;
    }

    public String getEventName() {
        return EventName;
    }

    public void setEventName(String eventName) {
        EventName = eventName;
    }

    public PageModel getPageInfo() {
        return PageInfo;
    }

    public void setPageInfo(PageModel pageInfo) {
        PageInfo = pageInfo;
    }

    public  static  class  PageModel{
        private Integer PageIndex;
        private Integer PageSize;

        public Integer getPageIndex() {
            return PageIndex;
        }

        public void setPageIndex(Integer pageIndex) {
            PageIndex = pageIndex;
        }

        public Integer getPageSize() {
            return PageSize;
        }

        public void setPageSize(Integer pageSize) {
            PageSize = pageSize;
        }
    }

    @Override
    public String validate() {
        this.PageInfo=new PageModel(){{
            setPageIndex(getPageModel().getPageIndex());
            setPageSize(getPageModel().getPageSize());
        }};
        return null;
    }
}
