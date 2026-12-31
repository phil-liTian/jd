<template>
  <div v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>下载审核</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="130px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="项目名称">
                  <el-select v-model="selectedProjectID" filterable placeholder="全部" clearable size="large" @change="onSearch">
                    <el-option v-for="item in projects" :key="item.id" :value="item.id" :label="item.name" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="审核状态">
                  <el-select v-model="auditStatus" clearable placeholder="全部" size="large" @change="onSearch">
                    <el-option v-for="item in statusOptions" :key="item.id" :value="item.id" :label="item.name" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>
        <div class="mg-result-box">
          <el-table :data="records" border stripe style="width: 100%">
            <el-table-column label="项目名称">
              <template slot-scope="scope">
                {{ projectJson[scope.row.projectID] }}
              </template>
            </el-table-column>
            <el-table-column label="文件名称" prop="fileName" />
            <el-table-column label="任务类型" prop="taskType" />
            <el-table-column label="创建人" prop="creator" width="165" />
            <el-table-column label="创建时间" prop="createTime" width="165" />
            <el-table-column label="审核人" prop="auditor" width="165" />
            <el-table-column label="审核时间" prop="auditTime" width="165" />
            <el-table-column label="审核状态" width="110">
              <template slot-scope="scope">
                <span :style="{ color: getstatuscolor(scope.row) }">{{ getstatustext(scope.row) }}</span>
              </template>
            </el-table-column>
            <el-table-column align="center" fixed="right" label="操作" width="80">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  style="cursor: pointer;"
                  v-if="scope.row.auditStatus == 1 && $commJs._point('BIM_F0056')"
                  v-on:click="opendialog(scope.row.id)"
                  >审核</el-button
                >
                <el-popover
                  v-if="scope.row.auditStatus == 2"
                  placement="bottom-end"
                  title
                  class="operation"
                  width="200"
                  trigger="click"
                  :content="scope.row.auditRejectReason"
                >
                  <el-button slot="reference" type="text" style="cursor: pointer;">查看原因</el-button>
                </el-popover>
              </template>
            </el-table-column>
          </el-table>
          <el-pagination
            :current-page="paging.index"
            :page-sizes="paging.sizes"
            :page-size="paging.size"
            layout="total, sizes, prev, pager, next, jumper"
            :total="paging.total"
            @size-change="handleSizeChange"
            @current-change="handleCurrentChange"
          />
        </div>
      </div>
    </div>

    <el-dialog title="审核" :visible.sync="dialogVisible" width="30%" :before-close="handleClose">
      <div>
        <el-radio-group v-model="auditModel.isApprove" @change="onRadioChange">
          <el-radio :label="true">审核通过</el-radio>
          <el-radio :label="false">审核驳回</el-radio>
        </el-radio-group>
        <div v-if="auditModel.hasError" style="margin-top: 10px;color: red;">
          请输入驳回原因
        </div>
        <el-input
          v-if="auditModel.isApprove == false"
          style="margin-top: 10px;"
          type="textarea"
          maxlength="100"
          :autosize="{ minRows: 4, maxRows: 8 }"
          @input="watchrejectReason"
          placeholder="请输入驳回原因，100字以内"
          v-model="auditModel.rejectReason"
        >
        </el-input>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button size="small" @click="handleClose">取 消</el-button>
        <el-button size="small" type="primary" @click="save">保 存</el-button>
      </span>
    </el-dialog>
  </div>
</template>
<script>
import { getProjectList, getDownTaskAuditList, auditDownTask } from './../../api/api'
export default {
  data() {
    return {
      loading: false,
      loadingText: '',
      projects: [],
      projectJson: {},
      filename: '',
      auditStatus: null,
      selectedProjectID: null,
      statusOptions: [
        {
          id: 1,
          name: '待审核',
        },
        {
          id: 2,
          name: '审核驳回',
        },
        {
          id: 3,
          name: '审核通过',
        },
      ],
      records: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      dialogVisible: false,
      auditModel: {
        isApprove: true,
        rejectReason: '',
        id: '',
        hasError: false,
      },
    }
  },
  async created() {
    this.paging.size = this.paging.sizes[0]
    await this.getProjects()
    await this.getRecords()
  },
  methods: {
    async getProjects() {
      let res = await getProjectList()
      res.data.forEach(x => {
        x.pname = x.name
        x.name = `${x.name}(${x.id})`
        x.id = x.id + ''
      })
      this.projects = res.data
      this.projects.forEach(x => (this.projectJson[x.id] = x.name))
    },

    onSearch() {
      this.paging.index = 1
      this.getRecords()
    },

    async getRecords() {
      let self = this
      self.loading = true
      let param = {
        paging: {
          index: this.paging.index - 1,
          size: this.paging.size,
        },
      }
      if (this.auditStatus >= 0) {
        param.auditStatus = this.auditStatus
      }
      if (this.selectedProjectID > 0) {
        param.projectID = this.selectedProjectID
      }
      let res = await getDownTaskAuditList(param)
      self.records = res.data.list
      self.paging.total = res.data.paging.availCnt
      self.loading = false
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.getRecords()
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.getRecords()
    },

    getstatustext(row) {
      return this.statusOptions.find(x => x.id == row.auditStatus).name
    },
    getstatuscolor(row) {
      if (row.auditStatus == 2) {
        return 'red'
      }
      if (row.auditStatus == 3 || !row.auditStatus) {
        return '#4cab57'
      }
      return `#333`
    },
    opendialog(id) {
      this.auditModel.id = id
      this.auditModel.isApprove = true
      this.auditModel.rejectReason = ''
      this.auditModel.hasError = false
      this.dialogVisible = true
    },

    handleClose() {
      this.dialogVisible = false
    },

    onRadioChange() {
      this.auditModel.hasError = false
      this.auditModel.rejectReason = ''
    },

    watchrejectReason() {
      this.auditModel.hasError = !this.auditModel.isApprove && !(this.auditModel.rejectReason && this.auditModel.rejectReason.trim().length > 0)
    },

    async save() {
      this.watchrejectReason()
      if (this.auditModel.hasError) {
        return
      }
      await auditDownTask(this.auditModel)
      this.$message.success('保存成功！')
      this.handleClose()
      await this.getRecords()
    },
  },
}
</script>
<style lang="scss" scoped>
</style>
