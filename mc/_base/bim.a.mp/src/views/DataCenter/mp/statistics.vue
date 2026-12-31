<template>
  <div v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="page-title">
      <h2>MP数据统计</h2>
    </div>
    <div class="page-main">
      <div class="conditions">
        <div class="condition">
          <div class="item">
            <div class="lable">项目名称/ID：</div>
            <el-select v-model="mallID" filterable clearable size="small" placeholder="全部">
              <el-option v-for="(item, index) in mallOptions" :key="index" :label="item.label" :value="item.value" />
            </el-select>
          </div>
          <div class="item">
            <div class="lable">事件类型：</div>
            <el-select v-model="eventTypes" multiple collapse-tags filterable size="small" placeholder="全部">
              <el-option v-for="item in eventOptions" :key="item" :label="item" :value="item" />
            </el-select>
          </div>
          <div class="item">
            <div class="lable">数据同步时间：</div>
            <el-date-picker
              v-model="syncTimes"
              :picker-options="pickerOption"
              type="daterange"
              size="small"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              format="yyyy-MM-dd"
            />
          </div>
        </div>
        <div>
          <el-button type="primary" :style="{ marginLeft: '2px' }" size="small" @click="onSearch()">查询</el-button>
        </div>
      </div>
      <div class="datatable">
        <el-table :data="tableData" border style="width: 100%" max-height="650">
          <el-table-column prop="mallID" min-width="80" label="Mall ID" />
          <el-table-column prop="mallName" min-width="140" label="项目名称" />
          <el-table-column prop="eventID" label="事件ID" />
          <el-table-column prop="eventName" label="事件类型" />
          <el-table-column prop="syncTime" min-width="120" label="数据同步时间" />
          <el-table-column prop="whaleCount" min-width="140" label="同步数仓数据量" />
          <el-table-column prop="count" min-width="120" label="导入BI数据量" />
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
</template>
<script>
import moment from 'moment'
import { getMpImportEvents, getMpImportDataStatistics, getUserMalls } from './../../../api/api'
export default {
  name: 'MpStatistics',
  components: {},
  data() {
    let lastTimeOfToday = moment(`${moment().year()}-${moment().months() + 1}-${moment().date()}`).add('d', 1)
    return {
      paging: {
        sizes: [10, 20, 30, 50],
        total: 0,
        index: 1,
        size: 0,
      },
      loading: false,
      loadingText: '',
      tableData: [],
      mallID: null,
      eventTypes: [],
      syncTimes: [],
      eventOptions: [],
      mallOptions: [],
      pickerOption: {
        disabledDate(time) {
          return time >= lastTimeOfToday
          // return time <= beforeThreeMonth || time >= lastTimeOfToday
        },
      },
    }
  },
  mounted() {},
  async created() {
    this.paging.size = this.paging.sizes[0]
    // this.syncTimes = [moment(`${moment().year()}-${moment().months() + 1}-${moment().date()}`).add('d', -1), moment()]
    this.getEventTypes()
    this.getMallList()
  },

  methods: {
    async getEventTypes() {
      let res = await getMpImportEvents()
      this.eventOptions = res.data
    },

    async getMallList() {
      let res = await getUserMalls()
      this.mallOptions = res.data.map(x => ({ label: `${x.name}(${x.id})`, value: x.id }))
    },

    onSearch() {
      this.paging.index = 1
      this.search()
    },

    async search() {
      let self = this
      if (!self.syncTimes || self.syncTimes.length != 2) {
        this.$message('请选择数据同步时间 !')
        return
      }
      self.loading = true
      self.loadingText = '正在加载中，请稍候!'
      let params = {
        mallID: self.mallID || 0,
        eventTypes: self.eventTypes,
        paging: {
          index: self.paging.index - 1,
          size: self.paging.size,
        },
      }
      if (self.syncTimes && self.syncTimes.length == 2) {
        params.syncTimeRange = {
          start: moment(this.syncTimes[0]).format('YYYY-MM-DD 00:00:00'),
          end: moment(this.syncTimes[1]).format('YYYY-MM-DD 23:59:59'),
        }
      }
      var res = await getMpImportDataStatistics(params)
      self.tableData = res.data.list
      self.paging.total = res.data.paging.availCnt
      self.loading = false
      self.loadingText = ''
    },

    async handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      await this.search()
    },

    async handleCurrentChange(index) {
      this.paging.index = index
      await this.search()
    },
  },
}
</script>
<style lang="scss" scoped>
.page-main {
  .conditions {
    margin-bottom: 20px;
    .condition {
      display: flex;
      align-items: center;
      line-height: 44px;
      .item {
        margin-right: 50px;
        display: flex;
        align-items: center;
        > .el-range-editor {
          width: 230px;
        }
        > .el-input,
        .el-select {
          width: 230px;
        }
      }
    }
  }
}
</style>
