<template>
  <div class="app-main apidata" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>API导入数据统计</h1>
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
              <el-select v-model="mallID" filterable clearable size="small" placeholder="全部">
                <el-option v-for="(item, index) in mallOptions" :key="index" :label="item.label" :value="item.value" />
              </el-select>
            </div>
            <div class="item" v-if="category == 'event'">
              <div class="lable">事件类型：</div>
              <el-select v-model="eventTypes" multiple filterable collapse-tags size="small" placeholder="全部">
                <el-option v-for="item in eventTypeOptions" :key="item.id" :label="item.name" :value="item.id" />
              </el-select>
            </div>
            <div class="item" v-if="category == 'entity'">
              <div class="lable">实体类型：</div>
              <el-select v-model="entityTypes" multiple collapse-tags size="small" placeholder="全部">
                <el-option v-for="item in entityTypeOptions" :key="item.value" :label="item.label" :value="item.value" />
              </el-select>
            </div>
            <div class="item">
              <div class="lable">状态：</div>
              <el-select v-model="statusList" multiple collapse-tags size="small" placeholder="全部">
                <el-option v-for="item in stateOptions" :key="item.value" :label="item.text" :value="item.value" />
              </el-select>
            </div>
          </div>
          <div class="condition">
            <div class="item">
              <div class="lable">数据导入时间：</div>
              <el-date-picker
                v-model="importTimes"
                type="daterange"
                :picker-options="pickerOption"
                size="small"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                value-format="yyyy-MM-dd"
                @change="checkImportTime"
              />
            </div>
            <div class="item" v-if="category == 'event'">
              <div class="lable">事件发生时间：</div>
              <el-date-picker
                v-model="eventTimes"
                :picker-options="pickerOption"
                type="daterange"
                size="small"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                value-format="yyyy-MM-dd"
                @change="checkEventTime"
              />
            </div>
            <div class="item" v-if="category == 'entity'">
              <div class="lable">实体ID：</div>
              <el-input v-model="entityID" clearable class="keyword" size="small" prefix-icon="el-icon-search" placeholder="请输入实体ID" />
            </div>
          </div>
          <div>
            <el-button type="primary" size="small" :style="{ marginLeft: '4px' }" @click="onSearch()">查询</el-button>
            <div class="export_btn">
              <el-button v-if="paging.total > 0" @click="exportdata" type="text">一键导出</el-button>
              <el-button v-if="showBatchDeleteBtn()" type="text" @click="openBatchDeleteDialogVisible">批量删除</el-button>
            </div>
          </div>
        </div>
        <div class="datatable">
          <el-table :key="category" :data="recordList" border style="width: 100%" max-height="650">
            <el-table-column v-if="showBatchDeleteBtn()" align="center">
              <template slot="header" slot-scope="scope">
                <el-checkbox v-model="checkedAll" :indeterminate="isIndeterminate" @change="checkAll">全选</el-checkbox>
              </template>
              <template slot-scope="scope">
                <el-checkbox v-if="scope.row.canDelete" v-model="scope.row.checked" @change="v => checkedCanDeleteRecord(v, scope.row.id)" />
              </template>
            </el-table-column>
            <el-table-column prop="mallID" width="100" label="Mall ID" />
            <el-table-column prop="mallName" label="项目名称" />
            <el-table-column prop="eventType" v-if="category == 'event'" width="100" label="事件ID" />
            <el-table-column prop="entityID" v-if="category == 'entity'" label="实体ID" />
            <el-table-column prop="eventName" v-if="category == 'event'" label="事件类型">
              <template slot-scope="scope">
                {{ getEventTypeName(scope.row) }}
              </template>
            </el-table-column>
            <el-table-column prop="entityType" v-if="category == 'entity'" width="140" label="实体类型">
              <template slot-scope="scope">
                {{ getEntityTypeName(scope.row) }}
              </template>
            </el-table-column>
            <el-table-column prop="importTime" width="170" label="数据导入时间" />
            <el-table-column prop="eventTime" v-if="category == 'event'" width="170" label="事件发生时间" />
            <el-table-column prop="importCount" width="150" label="API导入数据量" />
            <el-table-column prop="distinctCount" width="150" label="重复导入数据量" />
            <el-table-column width="80" label="导出状态">
              <template slot-scope="scope">
                <span :style="getStatusColor(scope.row.exportStatus)">{{ scope.row.exportStatusText }}</span>
              </template>
            </el-table-column>
            <el-table-column width="80" v-if="category == 'event'" label="删除状态">
              <template slot-scope="scope">
                <span :style="getStatusColor(scope.row.deleteStatus)">{{ scope.row.deleteStatusText }}</span>
              </template>
            </el-table-column>
            <el-table-column width="80" v-if="category == 'event'" label="还原状态">
              <template slot-scope="scope">
                <span :style="getStatusColor(scope.row.restoreStatus)">{{ scope.row.restoreStatusText }}</span>
              </template>
            </el-table-column>
            <el-table-column align="center" fixed="right" label="操作" width="110">
              <template slot="header" slot-scope="scope">
                操作
              </template>
              <template slot-scope="scope">
                <el-button v-if="$commJs._point('后台_导入数据统计_导出') && scope.row.canExport" class="operation" type="text" @click="exportData(scope.row)"
                  >导出</el-button
                >
                <el-button v-if="$commJs._point('后台_导入数据统计_导出') && scope.row.canDown" class="operation" type="text">
                  <span @click="down(scope.row)">下载</span>
                </el-button>
                <el-button v-if="showRestoreBtn(scope.row)" class="operation" type="text" @click="restore(scope.row)">还原</el-button>
                <el-button v-if="showDeleteBtn(scope.row)" type="text" @click.native="openDelPop(scope.row)">删除</el-button>
                <el-popover v-if="scope.row.remark" placement="right-start" title class="operation" width="200" trigger="click" :content="scope.row.remark">
                  <el-button slot="reference" type="text">查看原因</el-button>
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
      <el-dialog :close-on-click-modal="false" title="删除原因" :visible.sync="deleteDialogVisible" width="25%" :before-close="closeDelPop">
        <div>
          <el-input v-model="remark" :rows="6" size="small" type="textarea" class="textarea" maxlength="100" placeholder="可输入备注信息，100字以内" />
        </div>
        <span slot="footer" class="dialog-footer">
          <el-button size="small" @click="closeDelPop()">取 消</el-button>
          <el-button size="small" type="primary" @click="deleteRecord()">确 定</el-button>
        </span>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import moment from 'moment'
import config from '@/utils/config'
import {
  getApiDataRecords,
  exportApiDataRecords,
  getApiImportEntityTypes,
  exportOrcaDataByApi,
  deleteOrcaDataByApi,
  getApiEventTypes,
  restoreOrcaDataByApi,
  getUserMalls,
} from './../../../api/api'
export default {
  name: 'ApiStatistics',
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
      category: 'event',
      mallOptions: [],
      loading: false,
      loadingText: '',
      recordList: [],
      mallID: '',
      statusList: [],
      eventTypes: [],
      entityTypes: [],
      importTimes: [],
      eventTimes: [],
      entityID: '',
      eventTypeOptions: [],
      entityTypeOptions: [],
      checkedAll: false,
      isIndeterminate: false,
      deleteDialogVisible: false,
      deleteIdGroup: [],
      remark: '',
      pickerOption: {
        disabledDate(time) {
          return time >= lastTimeOfToday
          //return time <= beforeThreeMonth || time >= lastTimeOfToday
        },
      },
    }
  },
  computed: {
    stateOptions: function() {
      let statuses = {
        Exporting: '导出中',
        Exported: '导出成功',
        ExportFail: '导出失败',
        Deleteing: '删除中',
        Deleted: '删除成功',
        DeleteFail: '删除失败',
        Restoreing: '还原中',
        Restored: '还原成功',
        RestoreFail: '还原失败',
      }
      if (this.category == 'entity') {
        statuses = {
          Exporting: '导出中',
          Exported: '导出成功',
          ExportFail: '导出失败',
        }
      }
      return Object.keys(statuses).map(x => ({ text: statuses[x], value: x }))
    },
  },
  mounted() {},
  beforeDestroy() {},

  async created() {
    let self = this
    self.paging.size = self.paging.sizes[0]
    await self.getEntityTypes()
    await self.getEventTypes()
    await self.getMallList()
  },

  methods: {
    showBatchDeleteBtn() {
      if (this.$TenantMode == 'TKL') return false
      return this.category == 'event' && this.$commJs._point('后台_导入数据统计_删除') && this.recordList && this.recordList.some(x => x.canDelete)
    },

    showDeleteBtn(row) {
      if (this.$TenantMode == 'TKL') return false
      return this.category == 'event' && this.$commJs._point('后台_导入数据统计_删除') && row.canDelete
    },

    showRestoreBtn(row) {
      if (this.$TenantMode == 'TKL') return false
      return this.category == 'event' && this.$commJs._point('后台_导入数据统计_还原') && row.canRestore
    },

    checkImportTime() {
      if (this.importTimes && this.importTimes.length == 2) {
        let start = moment(this.importTimes[0])
        let end = moment(this.importTimes[1])
        let d = end.diff(start, 'days')
        if (d > 61) {
          this.$message('数据导入时间跨度不能超过2个月 !')
          this.importTimes = []
        }
      }
    },

    checkEventTime() {
      if (this.eventTimes && this.eventTimes.length == 2) {
        let start = moment(this.eventTimes[0])
        let end = moment(this.eventTimes[1])
        let d = end.diff(start, 'days')
        if (d > 61) {
          this.$message('事件发生时间跨度不能超过2个月 !')
          this.eventTimes = []
        }
      }
    },

    openBatchDeleteDialogVisible() {
      this.deleteIdGroup = this.recordList.filter(x => x.checked == true).map(x => x.id)
      if (this.deleteIdGroup.length == 0) {
        this.$message('请选择要删除的数据!')
        return
      }
      this.deleteDialogVisible = true
    },

    hasDeletePermission() {
      return this.$commJs._point('后台_导入数据统计_删除')
    },

    getEntityTypeName(row) {
      let item = this.entityTypeOptions.find(x => x.value == row.entityType)
      return item != null ? item.label : row.entityType
    },

    getEventTypeName(row) {
      let item = this.eventTypeOptions.find(x => x.id == row.eventType)
      return item != null ? item.name : row.eventType
    },

    getStatusColor(status) {
      if (status == 'Sucess') return { color: '#67c23a' }
      if (status == 'Failure') return { color: 'red' }
    },

    checkAll(value) {
      this.recordList.forEach(x => {
        if (x.canDelete) x.checked = value
      })
      this.isIndeterminate = false
    },

    tabHandleClick() {
      this.entityTypes = []
      this.eventTypes = []
      this.recordList = []
      this.statusList = []
      this.entityID = ''
      this.paging.total = 0
      this.checkedAll = false
    },

    checkedCanDeleteRecord(value, id) {
      let checkedCount = this.recordList.filter(x => x.checked).length
      let allCount = this.recordList.filter(x => x.canDelete).length
      this.checkedAll = checkedCount == allCount
      this.isIndeterminate = checkedCount > 0 && checkedCount < allCount
    },

    async getEntityTypes() {
      let res = await getApiImportEntityTypes()
      this.entityTypeOptions = res.data.map(x => ({ label: x.name, value: x.code }))
    },

    async getEventTypes() {
      let res = await getApiEventTypes()
      this.eventTypeOptions = res.data
    },

    async getMallList() {
      let res = await getUserMalls()
      this.mallOptions = res.data.map(x => ({ label: `${x.name}(${x.id})`, value: x.id, name: x.name }))
    },

    async search() {
      let self = this
      if (!self.mallID) {
        this.$message('请选择项目 !')
        return
      }
      if (self.category == 'entity') {
        if (!self.importTimes || self.importTimes.length != 2) {
          this.$message('请选择数据导入时间!')
          return
        }
      }
      if (self.category == 'event') {
        if ((!self.importTimes || self.importTimes.length != 2) && (!self.eventTimes || self.eventTimes.length != 2)) {
          this.$message('请选择数据导入时间或事件发生时间!')
          return
        }
      }

      let params = {
        mallID: self.mallID,
        eventTypes: self.eventTypes,
        entityTypes: self.entityTypes,
        category: this.category,
        exportStatus: [],
        restoreStatus: [],
        deleteStatus: [],
        entityID: (self.entityID || '').trim(),
        paging: {
          index: self.paging.index - 1,
          size: self.paging.size,
        },
      }
      for (var status of self.statusList) {
        switch (status) {
          case 'Exporting':
            params.exportStatus.push('Exporting')
            break
          case 'Exported':
            params.exportStatus.push('Sucess')
            break
          case 'ExportFail':
            params.exportStatus.push('Failure')
            break
          case 'RestoreFail':
            params.restoreStatus.push('Failure')
            break
          case 'Restored':
            params.restoreStatus.push('Sucess')
            break
          case 'Restoreing':
            params.restoreStatus.push('Restoreing')
            break
          case 'Deleteing':
            params.deleteStatus.push('Deleteing')
            break
          case 'Deleted':
            params.deleteStatus.push('Sucess')
            break
          case 'DeleteFail':
            params.deleteStatus.push('Failure')
            break
        }
      }
      if (self.importTimes && self.importTimes.length == 2) {
        params.importTimeRange = {
          start: moment(this.importTimes[0]).format('YYYY-MM-DD 00:00:00'),
          end: moment(this.importTimes[1]).format('YYYY-MM-DD 23:59:59'),
        }
      }

      if (self.eventTimes && self.eventTimes.length == 2) {
        params.eventTimeRange = {
          start: moment(this.eventTimes[0]).format('YYYY-MM-DD 00:00:00'),
          end: moment(this.eventTimes[1]).format('YYYY-MM-DD 23:59:59'),
        }
      }

      let res = await getApiDataRecords(params)
      res.data.list.forEach(x => {
        x.checked = false
        x.mall = self.mallOptions.find(m => m.value == x.mallID)?.name || x.mallName
      })

      self.params = params
      self.checkedAll = false
      self.recordList = res.data.list
      self.paging.total = res.data.paging.availCnt
    },

    async exportdata() {
      try {
        this.loading = true
        let res = await exportApiDataRecords(this.params)
        window.location.href = `${config.bimapi}/dataCenter/interface/statistic/download?filePath=${encodeURIComponent(res.data)}&category=${
          this.params.category
        }`
        this.loading = false
      } catch (error) {}
    },

    openDelPop(row) {
      this.remark = ''
      this.deleteDialogVisible = true
      this.deleteIdGroup = [row.id]
    },

    closeDelPop() {
      this.deleteDialogVisible = false
      this.deleteIdGroup = []
      this.remark = ''
    },

    async deleteRecord() {
      if (!this.remark || this.remark.trim().length == 0) {
        this.$message('请输入删除原因!')
        return
      }
      await deleteOrcaDataByApi({ IdGroup: this.deleteIdGroup, remark: this.remark })
      this.closeDelPop()
      await this.search()
    },

    async restore(row) {
      await restoreOrcaDataByApi(row.id)
      await this.search()
    },

    async exportData(row) {
      await exportOrcaDataByApi(row.id)
      await this.search()
    },

    async handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.loading = true
      this.loadingText = '正在加载中，请稍候!'
      await this.search()
      this.loading = false
      this.loadingText = ''
    },

    async handleCurrentChange(index) {
      this.paging.index = index
      this.loading = true
      this.loadingText = '正在加载中，请稍候!'
      await this.search()
      this.loading = false
      this.loadingText = ''
    },

    async onSearch() {
      this.paging.index = 1
      this.loading = true
      this.loadingText = '正在加载中，请稍候!'
      await this.search()
      this.loading = false
      this.loadingText = ''
    },

    down(row) {
      window.location.href = `${config.bimapi}/dataCenter/interface/download?id=${row.id}`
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
    }
  }
  .export_btn {
    float: right;
  }
}
</style>
<style lang="scss">
.operation {
  margin-right: 5px;
}
.el-popover {
  .popover-content {
    margin: 10px 0;
  }
  .popover-btns {
    float: right;
    margin-top: 10px;
  }
}
</style>
