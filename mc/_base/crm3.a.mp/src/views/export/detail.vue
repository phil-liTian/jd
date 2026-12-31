<template>
  <div class="app-container">
    <div class="pg-box">
      <page-head :name="$route.meta.title" :link="-1"></page-head>
      <div class="pg-con-box">
        <div class="pg-edit-box">
          <el-tabs v-model="activeName" @tab-click="tabHandle">
            <el-tab-pane label="任务基础信息" name="infoone">
              <el-form ref="form" :model="form" label-width="230px">
                <el-form-item label="创建人：">{{ form.creater }}</el-form-item>
                <el-form-item label="任务创建时间">{{ form.taskCreateTime }}</el-form-item>
                <el-form-item label="任务名称：">{{ form.taskName }}</el-form-item>
                <el-form-item label="数据来源:">{{ form.exportDataSource }}</el-form-item>
                <el-form-item label="状态:">{{ exportStatus[form.exportStatus] }}</el-form-item>
                <el-form-item label="任务完成时间" prop="name">{{ form.taskFinishTime }}</el-form-item>
                <el-form-item>
                  <el-button size="medium" @click="goBack">返回</el-button>
                </el-form-item>
              </el-form>
            </el-tab-pane>
            <el-tab-pane label="下载记录" name="infotwo">
              <div class="pg-result-box">
                <el-table
                  v-if="form.downloadRecordList.length"
                  v-loading="loading"
                  :data="form.downloadRecordList"
                  ref="multipleTable"
                  stripe
                >
                  <el-table-column prop="id" label="记录ID"></el-table-column>
                  <el-table-column prop="createTime" label="下载时间"></el-table-column>
                  <el-table-column prop="downloadIp" label="操作IP"></el-table-column>
                  <el-table-column prop="downloadDevice" label="设备名称"></el-table-column>
                </el-table>
                <EmptyArea v-else />
              </div>
            </el-tab-pane>
          </el-tabs>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { getExportTaskDetail } from "@/api/export/index";

import { exportStatus } from "@/utils/enum";
import EmptyArea from "@/components/user/empty";
export default {
  components: {
    EmptyArea,
  },
  data() {
    return {
      activeName: "infoone",
      queryId: 0,
      form: {
        id: "",
        exportDataSource: "",
        taskName: "",
        exportStatus: 0,
        taskCreateTime: null,
        taskFinishTime: null,
        creater: "",
        downloadRecordList: [],
      },
      exportStatus,
      loading: true,
    };
  },
  mounted() {
    let { taskId } = this.$route.query;
    this.queryId = taskId;
    this.getExportTaskDetail();
  },
  methods: {
    //获取任务详情
    getExportTaskDetail() {
      getExportTaskDetail({ taskId: this.queryId }).then((result) => {
        this.form = result.data;
        this.loading = false;
      });
    },
    tabHandle() {},
    goBack() {
      this.$router.back();
    },
  },
};
</script>
<style scoped>
.radio-tip {
  font-size: 14px;
  color: #ccc;
}
</style>
