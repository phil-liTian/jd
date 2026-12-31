package com.jd.mallcoo.custom.mpcore.client.bi.dto;

import java.util.List;

public class UserTagResponseModel {
    private int code;
    private List<TagModel> tags;

    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public List<TagModel> getTags() {
        return tags;
    }

    public void setTags(List<TagModel> tags) {
        this.tags = tags;
    }

    public  static  class TagModel{
        private long ProjectID;

        private String ProjectName;

        private int ProjectType;

        private List<TagInfo> CustomTags;

        private List<TagInfo> DefaultTags;

        private List<TagInfo> ThirdPartyTags;

        public long getProjectID() {
            return ProjectID;
        }

        public void setProjectID(long projectID) {
            ProjectID = projectID;
        }

        public String getProjectName() {
            return ProjectName;
        }

        public void setProjectName(String projectName) {
            ProjectName = projectName;
        }

        public int getProjectType() {
            return ProjectType;
        }

        public void setProjectType(int projectType) {
            ProjectType = projectType;
        }

        public List<TagInfo> getCustomTags() {
            return CustomTags;
        }

        public void setCustomTags(List<TagInfo> customTags) {
            CustomTags = customTags;
        }

        public List<TagInfo> getDefaultTags() {
            return DefaultTags;
        }

        public void setDefaultTags(List<TagInfo> defaultTags) {
            DefaultTags = defaultTags;
        }

        public List<TagInfo> getThirdPartyTags() {
            return ThirdPartyTags;
        }

        public void setThirdPartyTags(List<TagInfo> thirdPartyTags) {
            ThirdPartyTags = thirdPartyTags;
        }
    }

    public static class TagInfo{
        private long ExecuteCount;

        private String Name;

        private String Group;

        public long getExecuteCount() {
            return ExecuteCount;
        }

        public void setExecuteCount(long executeCount) {
            ExecuteCount = executeCount;
        }

        public String getName() {
            return Name;
        }

        public void setName(String name) {
            Name = name;
        }

        public String getGroup() {
            return Group;
        }

        public void setGroup(String group) {
            Group = group;
        }
    }
}
