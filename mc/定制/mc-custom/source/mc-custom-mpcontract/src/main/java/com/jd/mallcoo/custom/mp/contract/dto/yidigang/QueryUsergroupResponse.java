package com.jd.mallcoo.custom.mp.contract.dto.yidigang;

import java.util.List;

public class QueryUsergroupResponse extends  TJDResponse {
    private List<UserGroup> usergroupList;

    public List<UserGroup> getUsergroupList() {
        return usergroupList;
    }

    public void setUsergroupList(List<UserGroup> usergroupList) {
        this.usergroupList = usergroupList;
    }

    public static class UserGroup {
        private String pmParkId;
        private String groupName;
        private String usergroupId;

        public String getPmParkId() {
            return pmParkId;
        }

        public void setPmParkId(String pmParkId) {
            this.pmParkId = pmParkId;
        }

        public String getGroupName() {
            return groupName;
        }

        public void setGroupName(String groupName) {
            this.groupName = groupName;
        }

        public String getUsergroupId() {
            return usergroupId;
        }

        public void setUsergroupId(String usergroupId) {
            this.usergroupId = usergroupId;
        }
    }
}
