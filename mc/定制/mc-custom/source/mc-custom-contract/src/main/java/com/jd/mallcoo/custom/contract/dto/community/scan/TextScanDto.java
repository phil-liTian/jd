package com.jd.mallcoo.custom.contract.dto.community.scan;

import java.util.List;

public class TextScanDto {
    private List<String> scenes;

    private List<TaskItem> tasks;
    public static class TaskItem{
        /**
         *
         */
        private String dataId;

        private String content;

        public String getDataId() {
            return dataId;
        }

        public void setDataId(String dataId) {
            this.dataId = dataId;
        }

        public String getContent() {
            return content;
        }

        public void setContent(String content) {
            this.content = content;
        }
    }

    public List<String> getScenes() {
        return scenes;
    }

    public void setScenes(List<String> scenes) {
        this.scenes = scenes;
    }

    public List<TaskItem> getTasks() {
        return tasks;
    }

    public void setTasks(List<TaskItem> tasks) {
        this.tasks = tasks;
    }
}
