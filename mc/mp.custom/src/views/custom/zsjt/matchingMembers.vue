<template>
  <div class="app-container">
    <div class="mg-box" v-loading="areaLoading" element-loading-text="文件上传中">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable
        ref="customTab"
        v-model="searchData"
        :SearchFun="getOperateList"
        :hasSearchBtn="false"
      >
        <template #ActionBtn>
          <el-upload
            :action="uploadUrl"
            :on-success="handleSuccess"
            :before-upload="uploading"
            :show-file-list="false"
          >
            <el-button size="small" icon="el-icon-upload2" type="primary">上传问卷文件</el-button>
          </el-upload>
        </template>

        <template #TableContent>
          <el-table-column prop="ID" width="100" label="ID"></el-table-column>
          <el-table-column prop="FileName" label="上传文件名"></el-table-column>
          <el-table-column prop="Status" width="150" label="处理状态">
            <template slot-scope="{ row }">
              <el-tag v-if="row.Status == 0" type="info">待处理</el-tag>
              <el-tag v-else-if="row.Status == 1" type="success">处理完成</el-tag>
              <el-tag v-else type="danger">处理中</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="Number" width="150" label="执行条数/总条数">
            <template slot-scope="{ row }">
              <span>{{ row.ExecutionNumber>row.TotalNumber?row.TotalNumber:row.ExecutionNumber }} / {{ row.TotalNumber }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="FailNumber" width="150" label="匹配失败条数">
            <template slot-scope="{ row }">
              <el-tag type="info">{{ row.FailNumber>row.TotalNumber?row.TotalNumber:row.FailNumber }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="CreateTime" width="200" label="创建时间/创建人">
            <template slot-scope="{ row }">
              <span>{{ row.CreateTime }},{{ row.Creator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" width="220" label="操作">
            <template slot-scope="{ row }">
              <el-button
                type="text"
                v-if="row.Status == 0"
                size="small"
                @click="matchingData(row.ID)"
                >匹配会员
              </el-button>
              <el-button type="text" v-if="row.Status == 1" size="small" @click="exportData(row.ID)"
                >导出匹配信息
              </el-button>
              <!-- 匹配中不删除 -->
              <el-button type="text" v-if="row.Status != 2" size="small" @click="gotoDelete(row.ID)"
                >删除
              </el-button>
              <el-button @click="showLogView(row.ID)" type="text" size="small">异常日志</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog title="匹配会员异常日志" :visible.sync="logDialogVisible" width="36%" center>
      <div style="text-align: center">
        <el-table :data="logList">
          <el-table-column property="CreateTime" label="时间" width="160"></el-table-column>
          <el-table-column property="Exception" label="操作"></el-table-column>
        </el-table>
      </div>
    </el-dialog>
  </div>
</template>


<script>
import customTable from "@/components/customTable";

import { mapGetters } from "vuex";
import { GetOperateList, OrderLogList, MatchingSurveyMembers, DeleteOperateByID } from "@/api/zsjt-api";

export default {
  components: {
    customTable
  },
  data() {
    return {
      uploadUrl:
        process.env.VUE_APP_Custom +
        "/zsjt/UploadSurveyList?mallID=" +
        (this.$route.query["mallID"] || this.$route.query["mallid"] || this.$route.query["mallId"]),
      areaLoading: false,
      searchData: {},
      logDialogVisible: false,
      logList: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    // this.GetAggregationList();
    // this.getRentalGlobalConfig();
  },
  methods: {
    getOperateList: GetOperateList,
    uploading(e) {
      console.log(e);
      this.areaLoading = true;
    },
    handleSuccess(e) {
      this.areaLoading = false;
      if (e.m == 0) {
        this.$message({
          type: "error",
          message: e.e
        });
      } else {
        this.$message({
          type: "success",
          message: "上传成功!"
        });
        this.$refs.customTab.getList();
      }
    },
    gotoDelete(rowID) {
      var self = this;
      self
        .$confirm("此操作将会删除该记录, 是否确认?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          DeleteOperateByID({ ID: rowID, MallId: self.mallId }).then(response => {
            if (response.m == 1) {
              self.$message({
                message: "删除成功",
                type: "success",
                onClose: () => {
                  this.$refs.customTab.getList();
                }
              });
            } else {
              self.$message.error(response.e);
            }
          });
        })
        .catch(() => {});
    },
    exportData(rowID) {
      let path =
        process.env.VUE_APP_Custom + `/zsjt/DownloadSurveyInfo?MallId=${this.mallId}&ID=${rowID}`;
      console.info(path);
      debugger;
      window.open(path);
    },
    matchingData(rowID) {
      var self = this;
      MatchingSurveyMembers({ ID: rowID, MallId: self.mallId }).then(response => {
        if (response.m == 1) {
          self.$message({
            message: "会员数据配置进行中，请稍后",
            type: "success",
            onClose: () => {
              self.$refs.customTab.getList();
            }
          });
        } else {
          self.$message.error(response.e);
        }
      });
    },
    showLogView(id) {
      OrderLogList({ ID: id, MallId: this.mallId }).then(res => {
        if (res.m == 1) {
          this.logList = res.d;
          this.logDialogVisible = true;
        }
      });
    }
  }
};
</script>
<style lang="scss" scoped>
</style>