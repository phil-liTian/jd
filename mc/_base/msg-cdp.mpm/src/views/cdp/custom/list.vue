<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large" :model="form">
            <el-row :gutter="24">
              <el-col :span="11">
                <el-form-item label="任务名称">
                  <el-input
                    clearable
                    v-model="form.taskName"
                    placeholder="请输入任务名称"
                    maxlength="15"
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="11">
                <el-form-item label="状态">
                  <el-select
                    style="width: 100%"
                    v-model="form.pushTaskStatus"
                    clearable
                    placeholder="请选择状态"
                  >
                    <el-option
                      v-for="item in StatusOptions"
                      :key="item.value"
                      :value="item.value"
                      :label="item.name"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" @click="getList" round>查询</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box" v-if="checkPermission(addPermision)">
          <el-button plain size="small" type="primary" @click="addHandle">新增任务</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="table.pageData" ref="multipleTable" stripe>
            <el-table-column prop="taskName" label="任务名称" width=""></el-table-column>
            <el-table-column
              prop="receiveUserDesc"
              label="收件对象"
              show-overflow-tooltip
            ></el-table-column>
            <el-table-column prop="exceptSendTime" label="发送时间" width="170"></el-table-column>
            <el-table-column prop="updateTime" label="最近编辑时间" width="150"></el-table-column>
            <el-table-column prop="updater" label="操作人" width="120"></el-table-column>
            <el-table-column prop="taskStatusDesc" label="发送状态" width="120">
              <template slot-scope="{ row }">
                <el-link :type="StatusType[row.taskStatus]" :underline="false">{{
                  row.taskStatusDesc
                }}</el-link>
              </template>
            </el-table-column>
            <el-table-column prop="" label="执行数(人)" width="120">
              <template slot-scope="{ row }">
                <span>{{ row.executeSuccessCount + '/' + row.executeAllCount }}</span>
              </template>
            </el-table-column>
            <template v-if="$route.meta.pushName === 'CdpCustomgroupConfigsGroup'">
              <el-table-column
                prop="receiveCount"
                label="发送数(群)"
                width="120"
              ></el-table-column>
              <el-table-column
                prop="receiveCount"
                label="接收数(群)"
                width="120"
              ></el-table-column>`
            </template>
            <template v-else>
              <el-table-column
                prop="totalUserCount"
                label="发送人数(人)"
                width="120"
              ></el-table-column>
              <el-table-column
                prop="totalSendCount"
                label="接收人数(人)"
                width="120"
              ></el-table-column>
            </template>
            <el-table-column prop="operation" label="操作" width="" fixed="right">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  @click="vConfigHandle(scope.row)"
                  v-if="scope.row.taskStatus && ![1, 2].includes(scope.row.taskStatus)"
                >
                  查看配置
                </el-button>
                <span>
                  <el-button
                    type="text"
                    size="small"
                    @click="vSendDetailHandle(scope.row)"
                    v-if="scope.row.taskStatus && ![1, 2, 6].includes(scope.row.taskStatus)"
                    v-show="scope.row.specialType !== 1"
                  >
                    查看发送详情
                  </el-button>
                </span>
                <template v-if="checkPermission('BatchMessageOperate')">
                  <span v-if="scope.row.taskStatus && [1, 2].includes(scope.row.taskStatus)">
                    <span class="mg-r-10">
                      <el-button type="text" size="small" @click="eConfigHandle(scope.row)">
                        编辑
                      </el-button>
                    </span>
                    <el-button type="text" size="small" @click="deleteHandle(scope.row)">
                      删除
                    </el-button>
                  </span>
                </template>
                <el-button
                  type="text"
                  size="small"
                  @click="remindHandle(scope.row)"
                  v-if="scope.row.taskStatus && [6].includes(scope.row.taskStatus) && $route.meta.pushName !== 'CdpCustomgroupConfigsMoment'"
                >
                  提醒发送
                </el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="remindHandle(scope.row)"
                  v-if="scope.row.taskStatus && [20, 21].includes(scope.row.taskStatus) && $route.meta.pushName !== 'CdpCustomgroupConfigsMoment'"
                >
                  提醒记录
                </el-button>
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
    <Remind ref="remind" :mallId="mallId" />
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import Remind from './remind.vue'
import { getUsefulEvent } from "@/api/mass";
import { getTaskList, deleteTask } from "@/api/custom"

import { parseTime, getDay } from "@/utils/index";
export default {
  components: { Pagination, Remind },
  data() {
    return {
      form: {
        taskName: "",
        pushTaskStatus: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 10,
        pageData: [{}],
        listLoading: true
      },
      ingnumber: 10,
      StatusOptions: [
        { name: "草稿", value: 1 },
        { name: "等待发送", value: 2 },
        { name: "发送中", value: 6 },
        { name: "发送完成", value: 8 },
        { name: "任务被删除", value: 10 },
        { name: "全部成功", value: 20 },
        { name: "部分成功", value: 21 },
        { name: "全部失败", value: 22 }
      ],
      StatusType: {
        1: "",
        2: "info",
        6: "warning",
        8: "success",
        10: "danger",
        20: "success",
        21: "success",
        22: "danger"
      },
      deleteUrl: '',
      addPermision: 'customerBatchSetting',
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
     * @Author: fdb
     * @Date: 2022-02-22 16:46:42
     * @Desc: 查看配置
     */
    vConfigHandle(row) {
      this.$router.push({
        name: this.$route.meta.pushName,
        query: {
          mallID: this.mallId,
          id: row.id,
          isedit: 0
        }
      });
    },
    /**
     * @Author: fdb
     * @Date: 2022-02-22 16:47:00
     * @Desc: 编辑
     */
    eConfigHandle(row) {
      this.$router.push({
        name: this.$route.meta.pushName,
        query: {
          mallID: this.mallId,
          id: row.id,
          isedit: 1
        }
      });
    },
    /**
     * @Author: fdb
     * @Date: 2022-02-22 16:48:19
     * @Desc: 查看发送详情
     */
    vSendDetailHandle(row) {
      let { expectSendTime, updateTime, sendRecordId } = row;
      let time = expectSendTime ? expectSendTime : updateTime;
      let startTime = getDay(0, time);
      let endTime = getDay(3, time, 2);
      let { mallId } = this;
      this.$router.push({
        name: "CdpMsgsendDetails",
        query: { mallID: mallId, recordId: sendRecordId, startTime, endTime }
      });
    },
    parseTime,
    async addHandle() {
      let { mallId } = this;
      let res = await getUsefulEvent({ mallId });
      let { m, e } = res;

      if (m != 1) {
        return;
      }
      this.$router.push({
        name: this.$route.meta.pushName,
        query: { mallID: mallId }
      });
    },
    async getList() {
      this.table.listLoading = true;
      let {
        mallId,
        form,
        table: { pageIndex, pageSize }
      } = this;
      let channelSource = ''
      const routeType = this.$route.meta.pushName
      let url = 'getTaskList'
      switch (routeType) {
        case 'CdpCustomgroupConfigs':
        channelSource = 'customerBatch'
        this.deleteUrl = 'deleteTask'
        this.addPermision = 'customerBatchSetting'
          break;
        case 'CdpCustomgroupConfigsGroup':
        channelSource = 'customerGroupBatch'
        url = 'getGroupTaskList'
        this.deleteUrl = 'deleteGroupTask'
        this.addPermision = 'customerGroupBatchSetting'
          break;
        case 'CdpCustomgroupConfigsMoment':
        channelSource = 'customerMomentBatch'
        url = 'getMomentTaskList'
        this.deleteUrl = 'deleteMomentTask'
        this.addPermision = 'customerMomentBatchSetting'
          break;
      }
      let data = { ...form, pageIndex, pageSize, mallId, channelSource };
      let res = await getTaskList(data, url);
      let { m, d } = res;
      if (m == 1) {
        this.table.pageData = d.list || [];
        this.table.total = d.totalCount;
        const list = d.list || [];
        list.map(m => {
          if(m.sendTimeStart && m.sendTimeFinish) {
            m.exceptSendTime = m.sendTimeStart +'至'+ m.sendTimeFinish
          } else if(m.sendTimeStart) {
            m.exceptSendTime = m.sendTimeStart +'至待发送完成'
          } else {
            m.exceptSendTime = ''
          }
          return m
        })
      }

      this.table.listLoading = false;
    },
    deleteHandle(row) {
      this.$confirm("确定需要删除此数据吗?", "温馨提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          deleteTask({
            pushTaskId: row.id,
            mallId: this.mallId
          }, this.deleteUrl).then(res => {
            if (res.m == 1) {
              this.$message({
                type: "success",
                message: "删除成功!",
                onClose: () => {
                  this.getList();
                }
              });
            }
          });
        })
        .catch(() => {});
    },

    searchFuc() {
      this.table.pageIndex = 1;
      this.getList();
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.getList();
    },
    remindHandle(row) {
      this.$refs.remind.showHandle(row)
    }
  }
};
</script>
<style lang="scss" scoped>
.el-button--text {
  margin-right: 8px;
}
</style>
