<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box" v-loading="areaLoading" element-loading-text="文件上传中">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="5">
                <el-form-item label="开卡时间">
                  <el-date-picker
                    v-model="searchData.OpenTime"
                    type="daterange"
                    align="right"
                    value-format="yyyy-MM-dd"
                    unlink-panels
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                  >
                  </el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-row>
            <el-col :span="2">
              <el-upload
                :action="uploadUrl"
                :on-success="handleSuccess"
                :before-upload="uploading"
                :show-file-list="false"
              >
                <el-button size="small" icon="el-icon-upload2" type="primary">批量开卡</el-button>
              </el-upload>
            </el-col>
            <el-col :span="4" style="margin-top: 6px">
              <a
                style="margin-left: 20px; color: blue; text-decoration: underline; cursor: pointer"
                href="https://oss-t.mallcoo.cn/public/6dy4e8a0-847b-41de-a254-074041ff5156.xlsx"
                >点击这里下载模板</a
              >
            </el-col>
          </el-row>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="ID" label="ID" width="50"></el-table-column>
            <el-table-column prop="MallName" label="商场名称" width="180"></el-table-column>
            <el-table-column prop="StatusStr" label="执行状态" width="100">
              <template slot-scope="{ row }">
                <el-tag v-if="row.Status == 0" type="info">{{ row.StatusStr }}</el-tag>
                <el-tag v-else-if="row.Status == 2" type="success">{{ row.StatusStr }}</el-tag>
                <el-tag v-else type="danger">{{ row.StatusStr }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="OpenTotal" label="开卡总数" width="100"></el-table-column>
            <el-table-column prop="SucCount" label="成功数" width="100"> </el-table-column>
            <el-table-column prop="FailCount" label="失败数" width="100"> </el-table-column>
            <el-table-column prop="StartTime" label="执行开始时间" width="160">
              <template slot-scope="{ row }">
                <span v-if="row.Status != 0">{{ row.StartTime }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="FinishTime" label="执行结束时间" width="160">
              <template slot-scope="{ row }">
                <span v-if="row.Status == 2">{{ row.FinishTime }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="UpdateTime" label="最后修改" width="160">
              <template slot-scope="{ row }">
                <span v-html="row.UpdateTime + '<br/>' + row.Updator"></span>
              </template>
            </el-table-column>
            <el-table-column prop="operation" label="操作">
              <template slot-scope="{ row }">
                <el-button
                  v-if="row.Status == 0"
                  @click="processOpenCard(row.ID)"
                  type="text"
                  size="small"
                  >执行</el-button
                >
                <el-button
                  v-if="row.Status == 0"
                  @click="deleteTask(row.ID)"
                  type="text"
                  size="small"
                  >删除</el-button
                >
                <el-button
                  type="text"
                  v-if="row.Status != 0"
                  @click="openCardLog(row.ID)"
                  size="small"
                  >开卡日志</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
      <el-dialog title="开卡日志" :visible.sync="dialogTableVisible" width="60%">
        <el-checkbox-group v-model="openResult" @change="resultChange" style="padding-bottom: 10px">
          <el-checkbox label="1">成功</el-checkbox>
          <el-checkbox label="0">失败</el-checkbox>
        </el-checkbox-group>
        <el-table :data="logTableData">
          <el-table-column prop="Mobile" label="手机号" width="120"></el-table-column>
          <el-table-column prop="IsSuccess" label="开卡结果" width="100">
            <template slot-scope="{ row }">
              <el-tag v-if="row.IsSuccess" type="success">成功</el-tag>
              <el-tag v-else type="danger">失败</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="Desc" label="备注"></el-table-column>
          <el-table-column prop="Creator" label="操作人" width="140"></el-table-column>
          <el-table-column prop="CreateTime" label="时间" width="160"></el-table-column>
        </el-table>
        <div class="mg-pagination-box">
          <pagination
            v-show="logTable.total > 0"
            :total="logTable.total"
            :page.sync="logTable.pageIndex"
            :limit.sync="logTable.pageSize"
            @pagination="logPaginationFunc"
          />
        </div>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination

import { BatchOpenCardList, ProcessOpenCard, OpenCardLogList, DeleteOpenCard } from "@/api/common";
import { mapGetters } from "vuex";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        OpenTime: null,
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        listLoading: true
      },
      tableData: [],
      uploadUrl:
        process.env.VUE_APP_Custom +
        "/member/BatchOpenImport?mallID=" +
        (this.$route.query["mallID"] || this.$route.query["mallid"] || this.$route.query["mallId"]),
      logTable: {
        pageIndex: 1,
        pageSize: 5,
        total: 20,
        listLoading: true,
        isSuccess: null
      },
      logTableData: [],
      dialogTableVisible: false,
      selectRecordID: 0,
      openResult: [],
      areaLoading: false
    };
  },
  mounted() {
    this.getList();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    getList(index) {
      if (index) {
        this.table.pageIndex = this.searchData.PageIndex = 1;
        this.table.listLoading = true;
      }
      if (this.searchData.OpenTime) {
        this.searchData.StartDate = this.searchData.OpenTime[0] + " 00:00:00";
        this.searchData.EndDate = this.searchData.OpenTime[1] + " 23:59:59";
      }
      this.searchData.pageInfo = { pageIndex: this.table.pageIndex, pageSize: this.table.pageSize };
      BatchOpenCardList(this.searchData).then(res => {
        this.tableData = res.d;
        this.table.total = res.c;
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = this.searchData.PageIndex = e.page;
      this.table.pageSize = this.searchData.PageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    logPaginationFunc(e) {
      this.logTable.pageIndex = e.page;
      this.logTable.pageSize = e.limit;
      this.logTable.listLoading = true;
      this.getLogList();
    },
    openCardLog(id) {
      this.selectRecordID = id;
      this.getLogList(1);
      this.dialogTableVisible = true;
    },
    resultChange(e) {
      this.getLogList(1);
    },
    getLogList(index) {
      if (index) {
        this.logTable.pageIndex = index;
        this.logTable.listLoading = true;
      }
      this.logTable.RecordID = this.selectRecordID;
      if (this.openResult != null) {
        if (this.openResult.length == 1) this.logTable.isSuccess = this.openResult[0] == 1;
        else this.logTable.isSuccess = null;
      }
      this.logTable.pageInfo = {
        pageIndex: this.logTable.pageIndex,
        pageSize: this.logTable.pageSize
      };
      OpenCardLogList(this.logTable).then(res => {
        this.logTableData = res.d;
        this.logTable.total = res.c;
        this.logTable.listLoading = false;
      });
    },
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
        this.getList(1);
      }
    },
    processOpenCard(id) {
      // 执行开卡
      ProcessOpenCard({ ID: id }).then(res => {
        this.$message({
          type: "success",
          message: "执行成功,开卡中"
        });
        setTimeout(() => {
          this.getList(1);
        }, 2000);
      });
    },
    deleteTask(id) {
      // 删除任务
      this.$confirm("此操作将会删除该开卡任务, 是否确认删除?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          DeleteOpenCard({ ID: id }).then(res => {
            this.$message({
              type: "success",
              message: "删除成功"
            });
            this.getList(1);
          });
        })
        .catch(() => {});
    }
  }
};
</script>
<style scoped>
.el-dialog__body {
  padding: 10px 20px !important;
}
</style>
