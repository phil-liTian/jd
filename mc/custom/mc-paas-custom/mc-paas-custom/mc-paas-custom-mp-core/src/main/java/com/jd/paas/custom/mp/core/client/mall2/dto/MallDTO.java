package com.jd.paas.custom.mp.core.client.mall2.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

/**
 * 商场信息
 *
 * @author xingyuyang
 * @date 20210524
 */
public class MallDTO {

    /**
     * 商场ID
     */
    private long id;

    /**
     * 商场名称
     */
    private String name;

    /**
     * 主数据系统项目id
     */
    private String mainID;

    /**
     * 商场Logo
     */
    private String logo;

    /**
     * 街区
     */
//    private List<BlockDTO> blockList;

    /**
     * 楼层
     */
//    private List<FloorDTO> floorList;

    /**
     * 地址
     */
    private String address;

    /**
     * 所在省份
     */
    private String province;

    /**
     * 所在省份ID
     */
    private long provinceId;

    /**
     * 所在城市
     */
    private String city;

    /**
     * 所在城市ID
     */
    private long cityId;

    /**
     * 所在区县
     */
    private String district;

    /**
     * 所在区县ID
     */
    private long districtId;

    /**
     * 联系电话
     */
    private String telphone;

    /**
     * 排序权重
     */
    private int rank;

    /**
     * 是否有路径规划
     */
    private Boolean isHaveMapRoute;

    /**
     * 是否支持室内定位（web）
     */
    private Boolean isSupWebNavi;

    /**
     * 地图坐标
     */
    private Loc location;

    /**
     * 是否支持地图模块
     */
    private Boolean isSupMap;

    /**
     * 地图版本名称
     */
    private String mapVersion;

    /**
     * 是否支持导航模块
     */
    private Boolean isSupNavi;

    /**
     * 导航版本名称
     */
    private String naviVersion;

    /**
     * 是否支持定位模块
     */
    private Boolean isSupLocation;

    /**
     * 定位版本名称
     */
    private String locationVersion;


    /**
     * 是否集团商场
     */
    private Boolean isGroup;

    /**
     * 删除|-1,冻结|0,正常|1
     */
    private int status;

    /**
     * 是否上线
     */
    private boolean isOnline;

    /**
     * 商场类型（1.正式，2.测试）
     */
    private int mallType;

    /**
     * 集团ID
     */
    private Long groupID;

    /**
     * 记录创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    private long creatorId;

    /**
     * 创建人
     */
    private String creator;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getMainID() {
        return mainID;
    }

    public void setMainID(String mainID) {
        this.mainID = mainID;
    }

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

//    public List<BlockDTO> getBlockList() {
//        return blockList;
//    }
//
//    public void setBlockList(List<BlockDTO> blockList) {
//        this.blockList = blockList;
//    }
//
//    public List<FloorDTO> getFloorList() {
//        return floorList;
//    }
//
//    public void setFloorList(List<FloorDTO> floorList) {
//        this.floorList = floorList;
//    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getProvince() {
        return province;
    }

    public void setProvince(String province) {
        this.province = province;
    }

    public long getProvinceId() {
        return provinceId;
    }

    public void setProvinceId(long provinceId) {
        this.provinceId = provinceId;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public long getCityId() {
        return cityId;
    }

    public void setCityId(long cityId) {
        this.cityId = cityId;
    }

    public String getDistrict() {
        return district;
    }

    public void setDistrict(String district) {
        this.district = district;
    }

    public long getDistrictId() {
        return districtId;
    }

    public void setDistrictId(long districtId) {
        this.districtId = districtId;
    }

    public String getTelphone() {
        return telphone;
    }

    public void setTelphone(String telphone) {
        this.telphone = telphone;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }

    public Boolean getIsHaveMapRoute() {
        return isHaveMapRoute;
    }

    public void setIsHaveMapRoute(Boolean isHaveMapRoute) {
        this.isHaveMapRoute = isHaveMapRoute;
    }

    public Boolean getIsSupWebNavi() {
        return isSupWebNavi;
    }

    public void setIsSupWebNavi(Boolean isSupWebNavi) {
        this.isSupWebNavi = isSupWebNavi;
    }

    public Loc getLocation() {
        return location;
    }

    public void setLocation(Loc location) {
        this.location = location;
    }

    public Boolean getIsSupMap() {
        return isSupMap;
    }

    public void setIsSupMap(Boolean supMap) {
        isSupMap = supMap;
    }

    public String getMapVersion() {
        return mapVersion;
    }

    public void setMapVersion(String mapVersion) {
        this.mapVersion = mapVersion;
    }

    public Boolean getIsSupNavi() {
        return isSupNavi;
    }

    public void setIsSupNavi(Boolean isSupNavi) {
        this.isSupNavi = isSupNavi;
    }

    public String getNaviVersion() {
        return naviVersion;
    }

    public void setNaviVersion(String naviVersion) {
        this.naviVersion = naviVersion;
    }

    public Boolean getIsSupLocation() {
        return isSupLocation;
    }

    public void setIsSupLocation(Boolean isSupLocation) {
        this.isSupLocation = isSupLocation;
    }

    public String getLocationVersion() {
        return locationVersion;
    }

    public void setLocationVersion(String locationVersion) {
        this.locationVersion = locationVersion;
    }

    public Boolean getIsGroup() {
        return isGroup;
    }

    public void setIsGroup(Boolean isGroup) {
        this.isGroup = isGroup;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public Long getGroupID() {
        return groupID;
    }

    public void setGroupID(Long groupID) {
        this.groupID = groupID;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public boolean getIsOnline() {
        return this.isOnline;
    }

    public void setIsOnline(boolean isOnline) {
        this.isOnline = isOnline;
    }

    public int getMallType() {
        return mallType;
    }

    public void setMallType(int mallType) {
        this.mallType = mallType;
    }

}
