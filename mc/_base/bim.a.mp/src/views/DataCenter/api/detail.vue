<template>
  <div class="app-main" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>API导入明细</h1>
      </div>
      <div class="page-main">
        <el-tabs v-model="category" @tab-click="tabHandleClick">
          <el-tab-pane label="事件数据" name="event" />
          <el-tab-pane label="实体数据" name="entity" />
        </el-tabs>
        <div class="conditions">
          <div class="condition">
            <div class="item">
              <div class="lable">项目名称/ID：</div>
              <el-select v-model="mallID" filterable clearable size="small" placeholder="请选择">
                <el-option v-for="(item, index) in mallOptions" :key="index" :label="item.label" :value="item.value" />
              </el-select>
            </div>
            <div class="item" v-if="category == 'event'">
              <div class="lable">事件ID：</div>
              <el-select v-model="eventType" filterable clearable size="small" placeholder="请选择">
                <el-option v-for="item in eventOptions" :key="item.id" :label="item.name" :value="item.id" />
              </el-select>
            </div>
            <div class="item" v-if="category == 'entity'">
              <div class="lable">实体类型：</div>
              <el-select v-model="entityType" collapse-tags size="small" placeholder="全部">
                <el-option v-for="item in entityTypeOptions" :key="item.value" :label="item.label" :value="item.value" />
              </el-select>
            </div>
            <div class="item">
              <div class="lable">APP ID：</div>
              <el-input v-model.trim="appID" clearable class="keyword" size="small" prefix-icon="el-icon-search" placeholder="请输入APP ID" />
            </div>
          </div>
          <div class="condition">
            <div class="item">
              <div class="lable">Tracing ID：</div>
              <el-input v-model.trim="tracingID" clearable class="keyword" size="small" prefix-icon="el-icon-search" placeholder="请输入Tracing ID" />
            </div>
            <div class="item">
              <div class="lable">Data ID：</div>
              <el-input v-model.trim="id" clearable class="keyword" size="small" prefix-icon="el-icon-search" placeholder="请输入Data ID" />
            </div>
            <div v-if="category == 'event'" class="item">
              <div class="lable">Unique ID：</div>
              <el-input v-model.trim="uniqueID" clearable class="keyword" size="small" prefix-icon="el-icon-search" placeholder="请输入Unique ID" />
            </div>
            <div v-if="category == 'entity'" class="item">
              <div class="lable">实体ID：</div>
              <el-input v-model.trim="entityID" clearable class="keyword" size="small" prefix-icon="el-icon-search" placeholder="请输入实体ID" />
            </div>
          </div>
          <div class="condition">
            <div class="item2">
              <div class="lable">数据导入时间：</div>
              <el-date-picker
                v-model="importTimes"
                size="small"
                :clearable="false"
                :editable="false"
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                format="yyyy-MM-dd HH:mm:ss"
                :picker-options="pickerOption2"
                :default-time="['00:00:00', '23:59:59']"
              />
              <el-popover popper-class="wenhao-pop" placement="bottom-start" title="" trigger="hover" content="数据导入时间不支持跨月查询">
                <i slot="reference" :style="{ marginLeft: '5px', cursor: 'pointer' }" class="wenhao iconfont iconwenhao" />
              </el-popover>
            </div>
            <div class="item3" v-if="category == 'event'">
              <div class="lable">事件发生时间：</div>
              <el-date-picker
                v-model="eventTimes"
                size="small"
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                format="yyyy-MM-dd HH:mm:ss"
                :picker-options="pickerOption"
                :default-time="['00:00:00', '23:59:59']"
              />
            </div>
          </div>
          <div>
            <el-button type="primary" :style="{ marginLeft: '2px' }" size="small" @click="onSearch()">查询</el-button>
            <el-button v-if="$commJs._point('后台_导入数据统计_导出') && paging.total > 0" class="export_btn" @click="exportdata" type="text"
              >导出Excel</el-button
            >
          </div>
        </div>

        <div class="datatable">
          <el-table key="1" v-if="category == 'event' && maxHeight" :data="tableData" border style="width: 100%" :max-height="maxHeight">
            <el-table-column prop="mallID" width="100" label="Mall ID" />
            <el-table-column prop="mallName" width="180" label="项目名称">
              <template slot-scope="scope">
                {{ mallName }}
              </template>
            </el-table-column>
            <el-table-column prop="importTime" width="175" label="数据导入时间" />
            <el-table-column prop="eventTime" width="175" label="事件发生时间" />
            <el-table-column prop="eventType" width="150" label="事件ID" />
            <el-table-column prop="uniqueID" min-width="160" label="数据唯一ID" />
            <el-table-column align="center" fixed="right" label="操作" width="150">
              <template slot-scope="scope">
                <el-button class="operation" type="text" @click="showJson(scope.row.json)">查看详情</el-button>
              </template>
            </el-table-column>
          </el-table>
          <el-table key="2" v-if="category == 'entity' && maxHeight" :data="tableData" border style="width: 100%" :max-height="maxHeight">
            <el-table-column prop="mallID" width="100" label="Mall ID" />
            <el-table-column prop="mallName" width="180" label="项目名称">
              <template slot-scope="scope">
                {{ mallName }}
              </template>
            </el-table-column>
            <el-table-column prop="entityType" width="150" label="实体类型" />
            <el-table-column prop="importTime" width="175" label="数据导入时间" />
            <el-table-column prop="entityID" min-width="150" label="实体ID" />
            <el-table-column prop="id" min-width="150" label="Data ID" />
            <el-table-column align="center" fixed="right" label="操作" width="150">
              <template slot-scope="scope">
                <el-button class="operation" type="text" @click="showJson(scope.row.json)">查看详情</el-button>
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
        <el-dialog :close-on-click-modal="false" title="查看详情" :visible.sync="dialogVisible" width="55%">
          <div class="dialogContent">
            <pre>{{ detailJson }}</pre>
          </div>
          <span slot="footer" class="dialog-footer">
            <el-button type="primary" size="small" @click="dialogVisible = false">关 闭</el-button>
          </span>
        </el-dialog>
      </div>
    </div>
  </div>
</template>
<script>
import moment from 'moment'
import BI_config from '@/utils/config'
import { getApiEventTypes, exportApiDataDetails, getApiDataDetails, getUserMalls, getApiImportEntityTypes } from './../../../api/api'
export default {
  name: 'ApidataDetail',
  components: {},
  data() {
    let lastMonth = moment().add('M', -2)
    let day = lastMonth.date()
    let beforeTwoMonth = lastMonth.add('d', -day)
    let lastTimeOfToday = moment(`${moment().year()}-${moment().months() + 1}-${moment().date()}`).add('d', 1)
    let vm = this
    return {
      paging: {
        sizes: [10, 20, 30, 50],
        total: 0,
        index: 1,
        size: 0,
      },
      category: 'event',
      loading: false,
      loadingText: '',
      tableData: [],
      mallID: null,
      appID: null,
      id: null,
      entityTypeOptions: [{ label: '店铺', value: 'shop' }],
      uniqueID: null,
      tracingID: null,
      eventType: null,
      entityType: null,
      entityID: null,
      importTimes: [],
      eventTimes: [],
      eventOptions: [],
      mallOptions: [],
      dialogVisible: false,
      detailJson: '',
      selectedDate: null,
      pickerOption: {
        disabledDate(time) {
          return time >= lastTimeOfToday
          //return time <= beforeThreeMonth || time >= lastTimeOfToday
        },
      },
      pickerOption2: {
        disabledDate(time) {
          if (vm.selectedDate) {
            let nextMonth = moment(vm.selectedDate).add('M', 1)
            let lastDayOfMonth = nextMonth.add('d', -nextMonth.date())
            if (time > lastDayOfMonth) {
              return true
            }
          }
          return time <= beforeTwoMonth || time >= lastTimeOfToday
        },
        onPick(date) {
          if (date.minDate && !date.maxDate) {
            vm.selectedDate = date.minDate
          } else if (date.minDate && date.maxDate && date.minDate.getMonth() != date.maxDate.getMonth()) {
            vm.selectedDate = date.minDate
          } else {
            vm.selectedDate = null
          }
        },
      },

      maxHeight: 0,
    }
  },
  computed: {
    mallName: function() {
      return this.mallOptions.find(x => x.value == this.mallID)?.name
    },
  },
  mounted() {},
  async created() {
    await this.getEntityTypes()
    this.paging.size = this.paging.sizes[0]
    this.importTimes = [moment(`${moment().year()}-${moment().months() + 1}-${moment().date()}`).add('d', -1), moment()]
    this.getEventTypes()
    this.getMallList()
  },

  methods: {
    showJson(json) {
      this.detailJson = JSON.stringify(JSON.parse(json), null, 4)
      this.dialogVisible = true
    },

    async getEntityTypes() {
      let res = await getApiImportEntityTypes()
      this.entityTypeOptions = res.data.map(x => ({ label: x.name, value: x.code }))
    },

    async getEventTypes() {
      let res = await getApiEventTypes()
      this.eventOptions = res.data
    },

    async getMallList() {
      let res = await getUserMalls()
      this.mallOptions = res.data.map(x => ({ label: `${x.name}(${x.id})`, value: x.id, name: x.name }))
    },

    async exportdata() {
      if (this.paging.total > 500000) {
        this.$message.info('数据条数已超过50万，不支持导出，请您缩小查询范围')
        return
      }
      let params = this.getparam()
      let res = await exportApiDataDetails(params)
      let projectID = res.data
      const h = this.$createElement
      this.$msgbox({
        title: '提示',
        message: h('div', null, [h('div', null, '下载任务创建成功，稍后请在下载中心查看！ ')]),
        confirmButtonText: '确定',
        type: 'warning',
        callback: () => {
          window.open(`${BI_config.manageProxy}/manage/downCenter/list/${projectID}`)
        },
      })
    },

    onSearch() {
      this.paging.index = 1
      this.search()
    },

    async search() {
      let self = this
      let valid = self.id || self.uniqueID || self.tracingID
      if (!valid) {
        if (!this.mallID) {
          this.$message('请选择项目 !')
          return
        }
        if (this.category == 'event' && !this.eventType) {
          this.$message('请选择事件ID !')
          return
        }
        if (this.category == 'entity' && !this.entityType) {
          this.$message('请选择实体类型 !')
          return
        }
      }
      if (!this.importTimes || this.importTimes.length != 2) {
        this.$message('请选择数据导入时间 !')
        return
      }
      self.loading = true
      self.loadingText = '正在加载中，请稍候!'
      let params = self.getparam()
      let res = await getApiDataDetails(params)
      self.tableData = res.data.list
      self.paging.total = res.data.paging.availCnt > 10000 ? 10000 : res.data.paging.availCnt
      self.paging.availPage = Math.ceil(self.paging.total / self.paging.size)
      self.loading = false
      self.loadingText = ''
    },
    getparam() {
      let self = this
      let params = {
        mallID: self.mallID || 0,
        eventType: self.eventType,
        pageIndex: self.paging.index - 1,
        entityType: self.entityType,
        entityID: self.entityID,
        pageSize: self.paging.size,
        id: self.id,
        appID: self.appID,
        uniqueID: self.uniqueID,
        tracingID: self.tracingID,
      }

      if (self.importTimes && self.importTimes.length == 2) {
        params.importTimeRange = {
          start: moment(this.importTimes[0]).format('YYYY-MM-DD HH:mm:ss'),
          end: moment(this.importTimes[1]).format('YYYY-MM-DD HH:mm:ss'),
        }
      }

      if (self.eventTimes && self.eventTimes.length == 2) {
        params.eventTimeRange = {
          start: moment(this.eventTimes[0]).format('YYYY-MM-DD HH:mm:ss'),
          end: moment(this.eventTimes[1]).format('YYYY-MM-DD HH:mm:ss'),
        }
      }
      return params
    },
    tabHandleClick() {
      this.eventType = null
      this.entityType = null
      this.id = null
      this.uniqueID = null
      this.appID = null
      this.tracingID = null
      this.entityID = null
      this.eventTimes = []
      this.tableData = []
      this.paging.total = 0
      if (this.category == 'entity') {
        this.entityType = 'shop'
      }
    },

    async handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.search()
    },

    async handleCurrentChange(index) {
      this.paging.index = index
      this.search()
    },

    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 450
    },
  },
  mounted() {
    const _this = this
    _this.initHeight()
    window.onresize = function() {
      _this.initHeight()
    }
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
        width: 476px;
        display: flex;
        align-items: center;
        .lable {
          width: 100px;
          text-align: right;
        }
        > .el-range-editor {
          width: 230px;
        }
        > .el-input,
        .el-select {
          width: 230px;
        }
      }
      .item2 {
        display: flex;
        align-items: center;
        > .el-range-editor {
          width: 340px;
        }
      }
      .item3 {
        margin-left: 36px;
        display: flex;
        align-items: center;
        > .el-range-editor {
          width: 340px;
        }
      }
    }
  }
  .datatable {
    margin-top: 20px;
  }
  .dialogContent {
    max-height: 300px;
    overflow-y: scroll;
  }
  .export_btn {
    float: right;
  }
}
</style>
