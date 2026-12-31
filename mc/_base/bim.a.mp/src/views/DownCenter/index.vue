<template>
  <div v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)" class="app-main">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>下载列表</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="130px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="项目名称">
                  <el-select v-model="projectID" filterable placeholder="全部" clearable size="large" @change="onSearch">
                    <el-option v-for="item in projects" :key="item.id" :value="item.id" :label="item.name" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="文件名称">
                  <el-input v-model="filename" clearable size="large" @input="onInput" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="导出状态">
                  <el-select v-model="exportStatus" clearable placeholder="全部" size="large" @change="onSearch">
                    <el-option v-for="item in statusOptions" :key="item.id" :value="item.id" :label="item.name" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="导出时间">
                  <el-date-picker
                    v-model="times"
                    type="daterange"
                    size="large"
                    align="right"
                    unlink-panels
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    format="yyyy-MM-dd"
                    :picker-options="pickerOptions"
                    @change="onSearch"
                  >
                  </el-date-picker>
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
            <el-table-column label="任务类型" prop="taskType" width="185" />
            <el-table-column label="创建人" prop="creator" width="165" />
            <el-table-column label="创建时间" prop="taskCreateTime" width="165" />
            <el-table-column label="文件生成时间" prop="taskFinishTime" width="165" />
            <el-table-column label="导出状态" width="170">
              <template slot-scope="scope">
                <span :style="{ color: getexportstatuscolor(scope.row) }">{{ getexportstatustext(scope.row) }}</span>
              </template>
            </el-table-column>
            <el-table-column align="center" v-if="$commJs._point('后台_下载中心_下载')" fixed="right" label="操作" width="80">
              <template slot-scope="scope">
                <el-button v-if="candown(scope.row)" type="text" style="cursor: pointer;" @click="downloadFile(scope.row.id)">下载</el-button>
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
    <authen v-if="authenvisible" :visible="authenvisible" @close="closeauthen" :id="selectedID" />
  </div>
</template>
<script>
import moment from 'moment'
import config from '@/utils/config'
import authen from './authen.vue'
import { getProjectList, getDownTaskList, canDownFile } from './../../api/api'
export default {
  name: 'DownRecords',
  components: { authen },
  data() {
    return {
      timer: null,
      loading: false,
      loadingText: '',
      projects: [],
      projectJson: {},
      projectID: null,
      filename: '',
      exportStatus: null,
      times: [],
      statusOptions: [
        {
          id: 0,
          name: '导出中',
        },
        {
          id: 1,
          name: '导出成功',
        },
        {
          id: 2,
          name: '导出失败',
        },
      ],
      pickerOptions: {
        shortcuts: [
          {
            text: '最近一周',
            onClick(picker) {
              const end = new Date()
              const start = new Date()
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 7)
              picker.$emit('pick', [start, end])
            },
          },
          {
            text: '最近一个月',
            onClick(picker) {
              const end = new Date()
              const start = new Date()
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 30)
              picker.$emit('pick', [start, end])
            },
          },
          {
            text: '最近三个月',
            onClick(picker) {
              const end = new Date()
              const start = new Date()
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 90)
              picker.$emit('pick', [start, end])
            },
          },
        ],
      },
      selectedID: '',
      authenvisible: false,
      records: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      isDowning: false,
    }
  },
  async created() {
    this.paging.size = this.paging.sizes[0]
    await this.getProjects()
    if (/^\d+$/.test(this.$route.params.projectID) && this.projectJson[this.$route.params.projectID]) {
      this.projectID = this.$route.params.projectID
    }
    var startTime = moment().add('d', -1)
    var endTime = moment()
    this.times.push(startTime)
    this.times.push(endTime)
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

    onInput() {
      if (this.timer != null) clearTimeout(this.timer)
      let self = this
      this.timer = setTimeout(() => {
        self.onSearch()
      }, 1000)
    },

    onSearch() {
      this.paging.index = 1
      this.getRecords()
    },

    async getRecords() {
      let self = this
      self.loading = true
      let param = {
        filename: this.filename && this.filename.trim(),
        paging: {
          index: this.paging.index - 1,
          size: this.paging.size,
        },
      }
      if (this.exportStatus >= 0) {
        param.Status = this.exportStatus
      }
      if (this.projectID > 0) {
        param.projectID = this.projectID
      }
      if (this.times && this.times.length == 2) {
        param.timeRange = {
          start: moment(this.times[0]).format('YYYY-MM-DD 00:00:00'),
          end: moment(this.times[1]).format('YYYY-MM-DD 23:59:59'),
        }
      }
      let res = await getDownTaskList(param)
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

    async downloadFile(id) {
      if (this.$TenantMode == 'TKL') {
        this.selectedID = id
        this.authenvisible = true
      } else {
        let res = await canDownFile()
        if (res.data || this.isDowning) {
          this.$message.warning('您有下载任务正在执行，请稍后点击~')
          return
        }
        this.isDowning = true
        let a = document.createElement('a')
        a.href = `${config.bimapi}/downCenter/download?id=${id}`
        document.body.appendChild(a)
        a.click()
        document.body.removeChild(a)
        this.$message.success('文件下载中，请稍后！')
        setTimeout(() => {
          this.isDowning = false
        }, 2000)
      }
    },

    closeauthen() {
      this.selectedID = ''
      this.authenvisible = false
    },

    getexportstatustext(row) {
      var exportStatusStr = this.statusOptions.find(x => x.id == row.status).name
      var auditStatusStr = ''
      switch (row.auditStatus) {
        case 1:
          auditStatusStr = ' (待审核)'
          break
        case 2:
          auditStatusStr = ' (审核驳回)'
          break
        case 3:
          auditStatusStr = ''
          break
      }
      return `${exportStatusStr}${auditStatusStr}`
    },

    getexportstatuscolor(row) {
      if (row.status == 2 || row.auditStatus == 2) {
        return 'red'
      }
      if (row.status == 1 && (row.auditStatus == 3 || !row.auditStatus)) {
        return '#4cab57'
      }
      return `#333`
    },

    candown(row) {
      return row.status == 1 && (row.auditStatus == 3 || !row.auditStatus)
    },
  },
}
</script>
<style lang="scss" scoped>
</style>
