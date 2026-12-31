<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>客户经理通知</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="searchForm" label-width="120px" size="large" :model="form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="任务名称：" prop="taskName">
                  <el-input
                    clearable
                    v-model="form.taskName"
                    placeholder="请输入任务名称"
                    maxlength="15"
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态：" prop="status">
                  <el-select
                    style="width: 100%"
                    v-model="form.status"
                    clearable
                    placeholder="请选择状态"
                  >
                    <el-option
                      v-for="item in status"
                      :key="item.value"
                      :value="item.value"
                      :label="item.name"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button
                size="small"
                type="primary"
                icon="el-icon-search"
                @click="getList"
                plain
                round
                >查询</el-button
              >
              <el-button size="small" type="" @click="resetForm" plain round>重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box" v-if="checkPermission('XingHe_AMNotifySettingManage')">
          <el-button plain size="small" type="primary" @click="addHandle">新增任务</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="table.data" ref="multipleTable" stripe>
            <el-table-column prop="taskName" label="任务名称" width="150"></el-table-column>
            <el-table-column
              prop="notifyRecipientPeople"
              label="收件对象"
              show-overflow-tooltip
            ></el-table-column>
            <el-table-column prop="sendTime" label="发送时间" width="170"></el-table-column>
            <el-table-column prop="updateTime" label="最近编辑时间" width="160"></el-table-column>
            <el-table-column prop="updator" label="操作人" width="150"></el-table-column>
            <el-table-column prop="statusName" label="状态" width="150"></el-table-column>
            <el-table-column prop="operation" label="操作" width="350" fixed="right">
              <template slot-scope="{ row }">
                <el-button
                  type="text"
                  size="large"
                  v-if="checkPermission('XingHe_AMNotifySettingView')"
                  @click="vConfigHandle(row)"
                  >查看配置</el-button
                >
                <template v-if="checkPermission('XingHe_AMNotifySettingManage')">
                  <el-button type="text" size="large" @click="eConfigHandle(row)">编辑</el-button>
                  <el-button type="text" size="large" @click="deleteHandle(row)">删除</el-button>
                  <el-button
                    type="text"
                    size="large"
                    v-if="row.status == 1"
                    @click="updataHandle(row)"
                    >暂停发送</el-button
                  >
                  <el-button
                    type="text"
                    size="large"
                    v-if="row.status == 3"
                    @click="updataHandle(row)"
                    >恢复发送</el-button
                  >
                </template>
                <el-button
                  type="text"
                  size="large"
                  @click="gotoRecordList(row)"
                  v-if="checkPermission('XingHe_AMNotifyRecord')"
                  >查看通知记录</el-button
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
            layout="total, prev, pager, next, jumper"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import dayjs from "dayjs";
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import { getAMNotifySettingList, changeAMNotifySettingStatus } from "@/api/xinghe-api";

export default {
  components: { Pagination },
  data() {
    return {
      form: {
        taskName: "",
        status: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 10,
        data: [],
        listLoading: true
      },
      status: [
        { name: "未开始", value: 0 },
        { name: "进行中", value: 1 },
        { name: "已结束", value: 2 },
        { name: "已停止", value: 3 }
      ]
    };
  },
  mounted() {
    this.getList();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    /**
     * @Desc: 查看配置
     */
    vConfigHandle(row) {
      this.$router.push({
        name: "ManagerNoticeEdit",
        query: {
          mallid: this.mallId,
          id: row.id,
          isedit: 0
        }
      });
    },
    eConfigHandle(row) {
      this.$router.push({
        name: "ManagerNoticeEdit",
        query: {
          mallid: this.mallId,
          id: row.id,
          isedit: 1
        }
      });
    },
    async addHandle() {
      this.$router.push({
        name: "ManagerNoticeEdit",
        query: {
          mallid: this.mallId
        }
      });
    },
    async getList() {
      this.table.listLoading = true;
      let {
        form,
        table: { pageIndex, pageSize }
      } = this;
      let data = { ...form, pageIndex, pageSize };
      let res = await getAMNotifySettingList(data);
      let { m, d } = res;
      if (m == 1 && d?.data) {
        this.table.total = d.data.totalCount;
        const result = d.data.data || [];
        result.map(m => {
          //有效期类型 1:长期有效 2:自定义有效期
          //显示有效期时间
          if (m.periodType == 1) {
            m.sendTime = "长期有效";
          } else if (m.periodType == 2) {
            m.sendTime =
              dayjs(m.startTime).format("YYYY-MM-DD HH:mm:ss") +
              "至" +
              dayjs(m.endTime).format("YYYY-MM-DD HH:mm:ss");
          } else {
            m.sendTime = "";
          }
          // 接收对象
          m.notifyRecipientPeople = m.notifyRecipients
            ? m.notifyRecipients.map(item => item.managerName).join(";")
            : [];
          m.statusName = this.status.find(item => item.value === m.status)?.name;
          return m;
        });
        this.table.data = result || [];
      }

      this.table.listLoading = false;
    },
    deleteHandle(row) {
      this.$confirm("确定需要删除此数据吗?", "温馨提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(async () => {
          const res = await changeAMNotifySettingStatus({
            MallID: this.mallId,
            status: 3,
            id: row.id
          });
          if (res.d?.bizCode === 1) {
            this.getList();
            this.$message({
              type: "success",
              message: "删除成功!"
            });
          }
        })
        .catch(() => {});
    },
    async updataHandle(row) {
      let status = 0;
      if (row.status === 1) {
        status = 2; // 冻结
      } else if (row.status === 3) {
        status = 1; // 启用
      }
      let data = { MallID: this.mallId, status, id: row.id };
      let res = await changeAMNotifySettingStatus(data);
      if (res.d?.bizCode === 1) {
        this.getList();
      }
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.getList();
    },
    gotoRecordList(row) {
      window.open(
        `${process.env.VUE_APP_LOCAL}a/custom/xinghe/managernotice/recordList?mallid=${this.mallId}&id=${row.id || ''}`
      );
    },
    resetForm() {
      this.$refs.searchForm.resetFields();
    }
  }
};
</script>
