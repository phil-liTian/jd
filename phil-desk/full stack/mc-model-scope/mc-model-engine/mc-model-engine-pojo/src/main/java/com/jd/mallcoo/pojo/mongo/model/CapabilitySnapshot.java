package com.jd.mallcoo.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 能力域快照（capability_snapshots 数组子文档）
 *
 * @author mallcoo
 */
public class CapabilitySnapshot {

    /** 能力域ID */
    @Field("capability_id")
    private Long capabilityId;

    /** 路由ID */
    @Field("route_id")
    private Long routeId;

    /** 路由版本号 */
    @Field("route_version")
    private String routeVersion;

    public Long getCapabilityId() {
        return capabilityId;
    }

    public void setCapabilityId(Long capabilityId) {
        this.capabilityId = capabilityId;
    }

    public Long getRouteId() {
        return routeId;
    }

    public void setRouteId(Long routeId) {
        this.routeId = routeId;
    }

    public String getRouteVersion() {
        return routeVersion;
    }

    public void setRouteVersion(String routeVersion) {
        this.routeVersion = routeVersion;
    }
}