package com.jd.mallcoo.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 方案路由配置（嵌入式子文档）
 *
 * @author mallcoo
 */
public class PlanRoute {
    /** 能力域ID */
    @Field("capability_id")
    private Long capabilityId;

    /** 路由模板ID */
    @Field("route_id")
    private Long routeId;

    public Long getCapabilityId() { return capabilityId; }
    public void setCapabilityId(Long capabilityId) { this.capabilityId = capabilityId; }
    public Long getRouteId() { return routeId; }
    public void setRouteId(Long routeId) { this.routeId = routeId; }
}
