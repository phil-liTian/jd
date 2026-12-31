package com.jd.mallcoo.open.contract.mpapi;

/**
 * @author zhangzhiheng19
 */
public class GetAppListPageRequest extends BasePageRequest {

    private String id;

    private String name;

    private String createTimeStart;

    private String createTimeEnd;

    private Integer state;

    private Long devId;

    private Long mallId;

    private Long mallGroupId;

    private Integer orgType;

    public Long getDevId() {
        return devId;
    }

    public void setDevId(Long devId) {
        this.devId = devId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(String createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public String getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(String createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }

    public Integer getState() {
        return state;
    }

    public void setState(Integer state) {
        this.state = state;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getMallGroupId() {
        return mallGroupId;
    }

    public void setMallGroupId(Long mallGroupId) {
        this.mallGroupId = mallGroupId;
    }

    public Integer getOrgType() {
        return orgType;
    }

    public void setOrgType(Integer orgType) {
        this.orgType = orgType;
    }
}
