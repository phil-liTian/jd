<template>
  <div>
    <el-table v-loading="table.listLoading" :data="this.table.pageData" ref="multipleTable" stripe>
      <el-table-column prop="missionID" label="任务ID" width="90"></el-table-column>
      <el-table-column
        prop="missionName"
        label="任务名称"
        width="220"
        :show-overflow-tooltip="true"
      ></el-table-column>
      <el-table-column prop="completeTime" label="完成时间" width="180"></el-table-column>
      <el-table-column label="完成进度" width="230">
        <template slot-scope="scope">
          <el-input-number
            v-show="scope.row.editprogressCount"
            controls-position="right"
            :min="0"
            size="small"
            :key="'input' + scope.row.id"
            style="width: 40%"
            :ref="`editprogressCount${scope.row.id}`"
            :value="scope.row.progressCount"
            v-model="scope.row.progressCount"
          ></el-input-number>
          <span v-show="scope.row.editprogressCount">/{{ scope.row.limitCount }}</span>
          <span v-show="!scope.row.editprogressCount">{{ convertProgress(scope.row) }}</span>
          <i
            v-show="scope.row.editprogressCount"
            @click="doSaveRow(scope.row, 0)"
            class="el-icon-check"
          ></i>
          <i
            v-show="scope.row.editprogressCount"
            @click="cancleupdate(scope.row)"
            class="el-icon-close"
          ></i>
        </template>
      </el-table-column>
      <el-table-column label="奖励领取状态" width="110">
        <template slot-scope="scope">
          {{ convertprizeReceiveStatus(scope.row.prizeReceiveStatus) }}
        </template>
      </el-table-column>
      <el-table-column
        prop="prizeReceiveRemark"
        label="备注"
        width="120"
        :show-overflow-tooltip="true"
      >
      </el-table-column>
      <el-table-column prop="operation" fixed="right" label="操作" min-width="110">
        <template slot-scope="scope">
          <el-button
            type="text"
            v-if="scope.row.limitCount > 0"
            size="small"
            @click="doEditRow(scope.row)"
            >调整进度</el-button
          >
        </template>
      </el-table-column>
    </el-table>
    <pagination
      v-show="table.totalCount > 0"
      :total="table.totalCount"
      :page.sync="table.pageIndex"
      :limit.sync="table.pageSize"
      @pagination="pagination"
    />
  </div>
</template>
<script>
import Pagination from "@/components/Pagination";
import { getUserMissionList, changProgressCount } from "@/api/medaluser";
export default {
  components: { Pagination },
  data() {
    return {
      table: {
        pageIndex: 1,
        pageSize: 5,
        totalCount: 0,
        pageData: [],
        listLoading: true
      },
      orginData: []
    };
  },
  watch: {
    userID(val) {
      this.getList();
    }
  },
  props: {
    userID: Number
  },
  created() {
    this.getList();
  },
  methods: {
    convertprizeReceiveStatus(status) {
      if (status == 0) {
        return "未领取";
      } else if (status == 1) {
        return "已领取";
      } else if (status == 2) {
        return "领取失败";
      }
    },
    convertProgress(row) {
      if (row.limitCount > 0) {
        return row.progressCount + "/" + row.limitCount;
      } else {
        return "";
      }
    },
    async doSaveRow(row) {
      var oldprocesscount = this.orginData.find(n => n.id == row.id).progressCount;
      if (oldprocesscount >= row.limitCount && row.progressCount < row.limitCount) {
        this.$message.error("当前任务已完成，无法修改为未完成");
        return;
      }
      var completeHandle = row.progressCount >= row.limitCount && oldprocesscount < row.limitCount;
      row.completeHandle = completeHandle;
      if (completeHandle) {
        this.$confirm("手动完成进度，将发放该条任务对应的奖励, 是否继续?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
          .then(async () => {
            await this.missionComplete(row);
          })
          .catch(() => {
            this.cancleupdate(row);
          });
      } else {
        await this.missionComplete(row);
      }
    },
    async missionComplete(row) {
      let { pageData } = this.table;
      var param = { id: row.id, missionID: row.missionID };
      pageData.find(n => n.id == row.id).editprogressCount = false;
      param.progressCount = row.progressCount;
      param.completeHandle = row.completeHandle;

      var res = await changProgressCount(param);
      if (res.d) {
        this.$message.success("操作成功");
      } else {
        this.$message.error(res.m);
      }
      this.getList();
    },
    cancleupdate(row) {
      let { pageData } = this.table;
      var oldprocesscount = this.orginData.find(n => n.id == row.id).progressCount;
      row.progressCount = oldprocesscount;
      pageData.find(n => n.id == row.id).editprogressCount = false;
      this.table.pageData = [...pageData];
    },
    doEditRow(row) {
      let { pageData } = this.table;
      let index = pageData.findIndex(n => n.id == row.id);
      let data = JSON.parse(JSON.stringify(pageData.find(n => n.id == row.id)));
      data.editprogressCount = true;
      this.table.pageData.splice(index, 1, data);
    },
    closeDialog() {
      this.table.pageData.forEach(element => {
        var oldprocesscount = this.orginData.find(n => n.id == element.id).progressCount;
        element.progressCount = oldprocesscount;
        element.editprogressCount = false;
      });
      console.log(this.table.pageData);
    },
    async getList() {
      this.table.listLoading = true;
      getUserMissionList({
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize,
        userID: this.userID
      })
        .then(res => {
          this.table.listLoading = false;
          if (res.m == 1) {
            this.table.pageData = res.d.data;
            this.table.totalCount = res.d.totalCount;
            this.orginData = _.cloneDeep(res.d.data);
          } else {
            this.table.pageData = [];
            this.table.totalCount = 0;
          }
        })
        .catch(async () => {
          this.table.listLoading = false;
        });
    },
    pagination(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    }
  }
};
</script>
<style scoped>
.el-icon-check {
  margin-left: 5px;
  cursor: pointer;
  font-size: 19px;
  font-weight: bolder;
  color: green;
}
.el-icon-close {
  margin-left: 5px;
  cursor: pointer;
  font-size: 19px;
  font-weight: bolder;
  color: red;
}</style
>>
