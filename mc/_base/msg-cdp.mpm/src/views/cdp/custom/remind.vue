<template>
  <div>
    <el-dialog
      title="消息发送"
      :visible.sync="disableDialog"
      width="1000px"
      @close="closeHandle">
      <el-form :model="searchForm" ref="searchForm" label-width="100px" :inline="true" size="small">
        <el-form-item label="客户联系人">
          <el-input v-model="searchForm.name" placeholder="请输入"></el-input>
        </el-form-item>
        <el-form-item label="发送状态">
          <el-select v-model="searchForm.status" placeholder="请选择" clearable>
            <el-option v-for="item in options"
              :key="item.value"
              :label="item.label"
              :value="item.value">
            </el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <div style="padding-left: 100px;margin-bottom: 24px;">
        <el-button size="small" icon="el-icon-search" @click="getList" round>查 询</el-button>
        <el-button size="small" type="" icon="el-icon-refresh-right" @click="reset" round>重 置</el-button>
      </div>
      <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="table.pageData" ref="multipleTable" stripe>
            <el-table-column type="index" label="序号" width="50"></el-table-column>
            <el-table-column prop="name" label="客户联系人" width=""></el-table-column>
            <el-table-column prop="customerCount" label="发送客户数" width="" v-if="$route.meta.pushName !== 'CdpCustomgroupConfigsGroup'"></el-table-column>
            <el-table-column prop="sendStatus" label="发送状态" width="">
              <template slot-scope="{ row }">
                <span>{{ {0: '未发送', 2: '已发送'}[row.sendStatus] }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="sendTime" label="发送时间" width=""></el-table-column>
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
      <span slot="footer">
        <template v-if="taskStatus === 6">
          <el-button plain size="small" @click="disableDialog = false">暂不提醒</el-button>
          <el-button size="small" type="primary" @click="confirmHanlde" :loading="confirmLoading">确认提醒</el-button>
        </template>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { getRemindSendPageList, remindSend } from "@/api/custom";
import Pagination from "@/components/Pagination";
export default {
  components: {
    Pagination
  },
  props: ['mallId'],
  data() {
    return {
      searchForm: {
        name: '',
        status: ''
      },
      options: [
        { label: '未发送', value: 0 },
        { label: '已发送', value: 2 },
      ],
      table: {
        pageData: [],
        listLoading: false,
        total: 0,
        pageIndex: 1,
        pageSize: 10,
      },
      disableDialog: false,
      taskId: '',
      taskStatus: '',
      confirmLoading: false,
      getRemindSendPageList_url: '',
      remindSend_url: ''
    }
  },
  mounted() {
    const routeType = this.$route.meta.pushName
    switch (routeType) {
      case 'CdpCustomgroupConfigs':
      this.remindSend_url = 'remindSend'
      this.getRemindSendPageList_url = 'getRemindSendPageList'
        break;
      case 'CdpCustomgroupConfigsGroup':
      this.remindSend_url = 'remindGroupSend'
      this.getRemindSendPageList_url = 'getGroupRemindSendPageList'
        break;
      case 'CdpCustomgroupConfigsMoment':
      this.remindSend_url = 'remindMomentSend'
      this.getRemindSendPageList_url = 'getMomentRemindSendPageList'
        break;
    }
  },
  methods: {
    async confirmHanlde() {
      this.confirmLoading = true
      const res = await remindSend({
        mallId: this.mallId,
        taskId: this.taskId
      }, this.remindSend_url)
      if(res.m === 1 && res.d?.confirmResult) {
        this.$message.success('提醒发送成功')
        this.disableDialog = false
      }else {
        this.$message.error(res.e)
      }
      this.confirmLoading = false
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.getList();
    },
    async getList() {
      this.table.listLoading = true
      const res = await getRemindSendPageList({
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize,
        mallId: this.mallId,
        qyWxUserName: this.searchForm.name,
        sendStatus: this.searchForm.status,
        taskId: this.taskId
      }, this.getRemindSendPageList_url)
      if(res.m === 1 && res.d) {
        const { totalCount, list } = res.d
        this.table.pageData = list
        this.table.total = totalCount
      }
      this.table.listLoading = false
    },
    showHandle(row) {
      this.taskId = row.id
      this.taskStatus = row.taskStatus
      this.getList()
      this.disableDialog = true
    },
    reset() {
      this.table.pageIndex = 1
      this.searchForm.name = ''
      this.searchForm.status = ''
      this.getList()
    },
    closeHandle() {
      this.table.pageIndex = 1
      this.searchForm.name = ''
      this.searchForm.status = ''
      this.table.pageData = []
      this.table.total = 0
    }
  },
}
</script>