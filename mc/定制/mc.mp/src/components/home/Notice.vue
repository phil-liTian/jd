<template>
  <div class="app-box app-notice-box mb-10">
    <a class="notice-more" :href="url" target="_blank">更多</a>
    <span class="notice-title">平台公告</span>
    <el-tabs v-model="activeName">
      <el-tab-pane label="平台公告" name="first">
        <el-timeline class="notice-timeline">
          <el-timeline-item v-for="(item, index) in activities" :key="index" :icon="item.icon" :type="item.type"
            :color="item.color" :size="item.size" :timestamp="item.timestamp">
            <a class="no-decoration" :href="item.docsrc" target="_blank"><span class="gray">{{ item.formatDate }}</span>
              {{ item.title }}</a>
          </el-timeline-item>
        </el-timeline>
      </el-tab-pane>
    </el-tabs>
  </div>
</template>
<script>
import { getDocsNoticeList } from "@/api/home/index";
import config from "@/utils/config";
export default {
  name: "Notice",
  props: ["mallid"],
  data () {
    return {
      activeName: "first",
      activities: [
        // {
        //   icon: "iconfont icon-info",
        //   content:
        //     "3/23 项目微信直播创建小程序平项目微信直播创建小程序平项目微信直播创建小程序平项目微信直播创建小程序平项目微信直播创建小程序平"
        // },
        // { content: "3/23 项目微信直播创建小程序平" },
        // { content: "3/23 项目微信直播创建小程序平" },
        // { content: "3/23 项目微信直播创建小程序平" },
        // { content: "3/23 项目微信直播创建小程序平" },
        // { content: "3/23 项目微信直播创建小程序平" },
        // { content: "3/23 项目微信直播创建小程序平" },
        // { content: "3/23 项目微信直播创建小程序平" }
      ],
      url: ""
    };
  },
  created () {

    this.url = `//${config.mpHost}/a/mdocs/Doc/Home`

  },
  mounted () {
    this.getDocsNoticeListData();
  },
  methods: {
    handleClick (tab, event) {
      console.log(tab, event);
      this.CategoryID = parseInt(tab.index) + 1;
      this.getNoticeListData();
    },
    getDocsNoticeListData () {
      let pageSize = 6;
      getDocsNoticeList({ pageSize }).then(res => {
        if (res.m == 1 && res.d) {
          let result = res.d;
          result.forEach((item, index) => {
            if (item.updateTime) {
              var dayjs = require("dayjs");
              var d = dayjs(item.updateTime);
              let month = d.$M + 1;
              let day = d.$D;
              item.formatDate =
                (month < 10 ? "0" + month : month) + "/" + (day < 10 ? "0" + day : day);
            } else {
              item.formatDate = "";
            }
            if (index == 0) {
              item.color = "#409eff";
            }
          });
          this.activities = result;
        }
      });
    }
  }
};
</script>
<style scoped lang="scss">
.notice-timeline {
  padding: 0px;
}

::v-deep .el-tabs__nav-wrap {
  padding: 0px 15px !important;

  .el-tabs__item {
    padding: 0 10px;
    font-size: 16px;
    height: 58px;
    line-height: 58px;
  }

  &::after {
    height: 1px;
  }
}

::v-deep .el-timeline-item__node--normal {
  left: 1px;
  width: 8px;
  height: 8px;
}

::v-deep .el-timeline-item__wrapper {
  top: -1px;
}

::v-deep .el-timeline-item:first-child {
  .el-timeline-item__node {
    border-color: #b3d8ff;
  }
}

::v-deep .el-timeline-item:last-child {
  padding-bottom: 0;
}

::v-deep .el-timeline-item__content {
  color: #303133;
  height: 18px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

::v-deep .el-timeline-item__node {
  border-radius: 50% !important;
  background-color: #c0c4cc;
  border: 3px solid #eee;
}

::v-deep .el-timeline-item {
  padding-bottom: 14px;
}

::v-deep .el-tabs__nav {
  visibility: hidden;
}

.app-notice-box {
  position: relative;
}

.notice-title {
  position: absolute;
  top: 18px;
  left: 15px;
  font-size: 18px;
  font-weight: bold;
}

.notice-more {
  text-decoration: none;
  position: absolute;
  top: 22px;
  right: 15px;
  font-size: 14px;
  color: #409eff;
  cursor: pointer;
  z-index: 2;

  &:hover {
    text-decoration: underline;
  }
}

.no-decoration {
  text-decoration: none;
  color: #303133;
}

.no-decoration:hover {
  text-decoration: underline;
}

.gray {
  color: #909399;
  padding-right: 8px;
}
</style>
