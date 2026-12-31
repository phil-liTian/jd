package com.jd.mallcoo.service.service.inference.router;

import java.util.List;

/**
 * 能力域路由（plan_routing domains[] 元素）
 *
 * @author mallcoo
 */
public class RoutingDomain {

    /** 能力域ID */
    private Long capabilityId;

    /** 路由ID */
    private Long routeId;

    /** 路由版本号 */
    private String routeVersion;

    /** 路由字段列表 */
    private List<RoutingField> fields;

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

    public List<RoutingField> getFields() {
        return fields;
    }

    public void setFields(List<RoutingField> fields) {
        this.fields = fields;
    }
}
