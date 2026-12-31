<template>
  <div v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="page-title">
      <h2>埋点结果查询</h2>
    </div>
    <div class="page-main">
      <div class="page-main tracklogs">
        <div class="page-search">
          <div class="search-r">
            <div class="row">
              <div class="col">
                <label>埋点类型</label>
                <el-select v-model="activeName" size="small" @change="activeNameChange" placeholder="埋点类型">
                  <el-option key="pageView" label="页面埋点" value="pageView"> </el-option>
                  <el-option key="pageEvent" label="事件埋点" value="pageEvent"> </el-option>
                </el-select>
              </div>
              <div class="col">
                <label>埋点标识</label>
                <el-input v-model="searchParam.mark" clearable size="small" placeholder="请输入Mark标识" />
              </div>
              <div class="col">
                <label>Mall ID</label>
                <el-input v-model="searchParam.mallID" clearable size="small" placeholder="请输入Mall ID" />
              </div>
            </div>
            <div class="row">
              <div class="col">
                <label>User ID</label>
                <el-input v-model="searchParam.userID" clearable size="small" placeholder="请输入User ID" />
              </div>
              <div class="col">
                <label>创建时间</label>
                <el-date-picker
                  v-model="searchParam.times"
                  size="small"
                  type="datetimerange"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  format="yyyy-MM-dd HH:mm:ss"
                  :default-time="['00:00:00', '23:59:59']"
                />
              </div>
            </div>
            <div class="row">
              <el-button type="primary" :style="{ marginLeft: '2px' }" size="small" @click="onSearch()">查询</el-button>
            </div>
          </div>
        </div>

        <el-table :data="logs" border style="width: 100%">
          <el-table-column label="标识" prop="mark" />
          <el-table-column label="MallID" prop="mallID" />
          <el-table-column label="UserID" prop="userID" />
          <el-table-column label="BrowserInfo" prop="browserInfo" />
          <el-table-column label="采集时间" prop="createTimeString" />
          <el-table-column align="center" fixed="right" label="" width="80">
            <template slot-scope="scope">
              <el-button type="text" style="cursor: pointer;" @click="onDetail(scope.row)">详情</el-button>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          :key="pagkey"
          :current-page="paging.index"
          :page-sizes="paging.sizes"
          :page-size="paging.size"
          layout="total, sizes, prev, pager, next, jumper"
          :total="paging.total"
          @size-change="handleSizeChange"
          @current-change="handleCurrentChange"
        />
      </div>
      <el-dialog :close-on-click-modal="false" title="埋点详情" :visible.sync="dialogVisible" width="30%">
        <div style="max-height:600px;overflow-y: auto;">
          <pre>{{ selectedRow }}</pre>
        </div>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import moment from 'moment'
import { getPageEventLogs, getPageViewLogs, getMiniEventLogs, getPageVisitLogs } from './../../api/trackApi'
export default {
  name: 'TrackLogs',
  data() {
    return {
      activeName: 'pageView',
      loading: false,
      loadingText: '',
      searchParam: {
        mark: '',
        mallID: '',
        userID: '',
        times: [],
        projectID: '',
      },
      dialogVisible: false,
      selectedRow: null,
      logs: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      pagkey: 0,
    }
  },
  async created() {
    this.paging.size = this.paging.sizes[0]
    var startTime = moment().add('m', -10)
    var endTime = moment()
    this.searchParam.times.push(startTime)
    this.searchParam.times.push(endTime)
  },
  methods: {
    onDetail(row) {
      this.dialogVisible = true
      this.selectedRow = row
    },

    onSearch() {
      this.paging.index = 1
      this.getLogs()
    },

    activeNameChange() {
      this.logs = []
      this.paging = {
        sizes: [10, 20, 30],
        size: this.paging.sizes[0],
        index: 1,
        total: 0,
      }
    },

    async getLogs() {
      let self = this
      self.loading = true
      let param = {
        mark: this.searchParam.mark && this.searchParam.mark.trim(),
        paging: {
          index: this.paging.index - 1,
          size: this.paging.size || this.paging.sizes[0],
        },
      }
      let userID = this.searchParam.userID && this.searchParam.userID.trim()
      if (userID) {
        param.userID = /^\d*$/.test(userID) ? userID : -100000
      }

      let mallID = this.searchParam.mallID && this.searchParam.mallID.trim()
      if (mallID) {
        param.mallID = /^\d*$/.test(mallID) ? mallID : -100000
      }

      if (this.searchParam && this.searchParam.times && this.searchParam.times.length == 2) {
        param.timeRange = {
          start: moment(this.searchParam.times[0]).format('YYYY-MM-DD HH:mm:ss'),
          end: moment(this.searchParam.times[1]).format('YYYY-MM-DD HH:mm:ss'),
        }
      }
      let res
      if (self.activeName == 'miniEvent') {
        res = await getMiniEventLogs(param)
      } else if (self.activeName == 'pageView') {
        res = await getPageViewLogs(param)
      } else if (self.activeName == 'pageEvent') {
        res = await getPageEventLogs(param)
      }
      self.logs = res.data.list
      self.paging.total = res.data.paging.availCnt
      self.loading = false
      self.pagkey++
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.getLogs()
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.getLogs()
    },
  },
}
</script>
<style lang="scss" scoped>
.tracklogs {
  .search-r {
    float: none !important;
    label {
      &::after {
        content: ':';
      }
    }
    .row {
      display: flex;
      margin-bottom: 20px;
      .col {
        display: flex;
        margin-right: 50px;
        label {
          padding: 5px;
          flex-shrink: 0;
          width: 71px;
          text-align: right;
        }
        .el-select,
        .el-input {
          width: 200px;
        }
        span {
          margin: 5px 10px;
        }
      }
    }
  }
}
</style>
