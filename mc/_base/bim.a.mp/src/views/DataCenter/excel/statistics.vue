<template>
  <div v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="page-title">
      <h2>Excel数据统计</h2>
    </div>
    <div class="page-main">
      <el-tabs v-model="category" @tab-click="tabHandleClick">
        <el-tab-pane label="事件数据" name="event" />
        <!-- <el-tab-pane label="实体数据" name="entity" /> -->
      </el-tabs>
      <div>
        <div class="conditions">
          <div class="condition">
            <div class="item">
              <div class="lable">项目名称/ID：</div>
              <el-select v-model="params.mallID" filterable clearable size="small" placeholder="全部">
                <el-option v-for="(item, index) in mallOptions" :key="index" :label="item.label" :value="item.value" />
              </el-select>
            </div>
            <div class="item">
              <div class="lable" v-if="category == 'event'">事件类型：</div>
              <div class="lable" v-if="category == 'entity'">实体类型：</div>
              <el-select v-model="params.codes" multiple filterable size="small" placeholder="全部">
                <el-option v-for="item in dataTypes" :key="item.code" :label="item.nameCN" :value="item.code" />
              </el-select>
            </div>
            <div class="item">
              <div class="lable">状态：</div>
              <el-select v-model="params.statuses" multiple collapse-tags size="small" placeholder="全部">
                <el-option v-for="item in stateOptions" :key="item.value" :label="item.text" :value="item.value" />
              </el-select>
            </div>
          </div>
          <div class="condition">
            <div class="item">
              <div class="lable">数据导入时间：</div>
              <el-date-picker
                v-model="params.importTimes"
                type="daterange"
                size="small"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                value-format="yyyy-MM-dd"
                :picker-options="pickerOption"
              />
            </div>
            <div class="item" v-if="category == 'event'">
              <div class="lable">事件发生时间：</div>
              <el-date-picker
                v-model="params.eventTimes"
                type="daterange"
                size="small"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                value-format="yyyy-MM-dd"
                :picker-options="pickerOption"
              />
            </div>
          </div>
          <div>
            <el-button type="primary" size="small" :style="{ marginLeft: '4px' }" @click="onSearch()">查询</el-button>
          </div>
        </div>
        <div class="datatable">
          <el-table :data="tableData" border style="width: 100%" max-height="650">
            <el-table-column prop="mallID" width="100" label="Mall ID" />
            <el-table-column prop="mallName" show-overflow-tooltip label="项目名称" />
            <el-table-column prop="code" v-if="category == 'event'" width="100" label="事件ID" />
            <el-table-column v-if="category == 'event'" prop="codeName" width="120" label="事件类型" />
            <el-table-column v-if="category == 'entity'" prop="codeName" width="150" label="实体类型" />
            <el-table-column v-if="category == 'event'" prop="importMode" width="100" label="导入机制">
              <template slot-scope="scope">
                <span>{{ scope.row.importMode == 'Overwrite' ? '覆盖' : '追加' }}</span>
              </template>
            </el-table-column>
            <el-table-column v-if="category == 'event'" prop="eventTime" width="165" label="事件发生时间" />
            <el-table-column prop="importTime" width="165" label="Excel导入时间" />
            <el-table-column prop="importCount" width="150" label="Excel导入数据量" />
            <el-table-column label="导出状态">
              <template slot-scope="scope">
                <span :style="getStatusColor(scope.row.exportStatus)">{{ scope.row.exportStatusText }}</span>
              </template>
            </el-table-column>
            <el-table-column v-if="category == 'event'" label="删除状态">
              <template slot-scope="scope">
                <span :style="getStatusColor(scope.row.deleteStatus)">{{ scope.row.deleteStatusText }}</span>
              </template>
            </el-table-column>
            <el-table-column v-if="category == 'event'" label="还原状态">
              <template slot-scope="scope">
                <span :style="getStatusColor(scope.row.restoreStatus)">{{ scope.row.restoreStatusText }}</span>
              </template>
            </el-table-column>
            <el-table-column align="center" fixed="right" label="操作" width="180">
              <template slot-scope="scope">
                <el-popover v-if="scope.row.remark" placement="right-start" title class="operation" width="200" trigger="click" :content="scope.row.remark">
                  <el-button slot="reference" type="text">查看原因</el-button>
                </el-popover>
                <el-button v-if="$commJs._point('BIM_F0033') && scope.row.canRestore" class="operation" type="text" @click="restore(scope.row)">还原</el-button>
                <el-button v-if="$commJs._point('BIM_F0032') && scope.row.canDelete" type="text" @click.native="openDelPop(scope.row)">删除</el-button>
                <el-button v-if="$commJs._point('BIM_F0031') && scope.row.canExport" class="operation" type="text" @click="exportData(scope.row)"
                  >导出</el-button
                >
                <el-button v-if="$commJs._point('BIM_F0031') && scope.row.canDown" class="operation" type="text">
                  <span @click="down(scope.row)">下载</span>
                </el-button>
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
      <el-dialog title="删除原因" :close-on-click-modal="false" :visible.sync="deleteDialogVisible" width="25%" :before-close="closeDelPop">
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
import BI_config from '@/utils/config'
import { getExcelImportDataTypes, getExcelImportStatisticList, exportExcelData, deleteExcelData, restoreExcelData, getUserMalls } from './../../../api/api'
export default {
  name: 'ExcelStatistics',
  components: {},
  data() {
    let lastTimeOfToday = moment(`${moment().year()}-${moment().months() + 1}-${moment().date()}`).add('d', 1)
    return {
      category: 'event',
      paging: {
        sizes: [10, 20, 30, 50],
        total: 0,
        index: 1,
        size: 0,
      },
      loading: false,
      loadingText: '',
      timer: null,
      requestCount: 0,
      statuses: {
        Exporting: '导出中',
        Exported: '导出成功',
        ExportFail: '导出失败',
        Deleteing: '删除中',
        Deleted: '删除成功',
        DeleteFail: '删除失败',
        Restoreing: '还原中',
        Restored: '还原成功',
        RestoreFail: '还原失败',
      },
      pickerOption: {
        disabledDate(time) {
          return time >= lastTimeOfToday
        },
      },
      tableData: [],
      dataTypes: [],
      params: {
        mallID: '',
        statuses: [],
        codes: [],
        importTimes: [],
        eventTimes: [],
      },
      mallOptions: [],
      deleteDialogVisible: false,
      deleteId: '',
      remark: '',
      id: '',
    }
  },
  computed: {
    stateOptions: function() {
      let options = []
      Object.keys(this.statuses).forEach(x => {
        options.push({ text: this.statuses[x], value: x })
      })
      return options
    },
  },
  beforeDestroy() {
    if (this.timer) clearTimeout(this.timer)
  },
  mounted() {},
  async created() {
    this.paging.size = this.paging.sizes[0]
    await this.getDataTypes()
    await this.getMallList()
  },

  methods: {
    tabHandleClick(tab) {
      this.getDataTypes()
      this.params.codes = []
    },

    async getDataTypes() {
      let res = await getExcelImportDataTypes(this.category)
      this.dataTypes = res.data
    },

    async getMallList() {
      let res = await getUserMalls()
      this.mallOptions = res.data.map(x => ({ label: `${x.name}(${x.id})`, value: x.id, name: x.name }))
    },

    getStatusColor(status) {
      if (status == 'Sucess') return { color: '#67c23a' }
      if (status == 'Failure') return { color: 'red' }
    },

    async onSearch() {
      let self = this
      if (!self.params.mallID) {
        self.$message('请选择项目 !')
        return
      }
      if ((!self.params.importTimes || self.params.importTimes.length != 2) && (!self.params.eventTimes || self.params.eventTimes.length != 2)) {
        this.$message('请选择数据导入时间或事件发生时间!')
        return
      }
      self.loading = true
      self.requestCount = 0
      await self.search()
      setTimeout(() => {
        self.loading = false
        self.loadingText = ''
      }, 3000)
    },

    async search() {
      let self = this
      self.requestCount = 0
      if (self.timer) clearTimeout(self.timer)
      let params = {
        mallID: self.params.mallID || 0,
        codes: self.params.codes,
        exportStatus: [],
        restoreStatus: [],
        deleteStatus: [],
        category: self.category,
        paging: {
          index: self.paging.index - 1,
          size: self.paging.size,
        },
      }
      for (var status of self.params.statuses) {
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
      if (self.params.importTimes && self.params.importTimes.length == 2) {
        params.importTimeRange = {
          start: moment(this.params.importTimes[0]).format('YYYY-MM-DD 00:00:00'),
          end: moment(this.params.importTimes[1]).format('YYYY-MM-DD 23:59:59'),
        }
      }
      if (self.params.eventTimes && self.params.eventTimes.length == 2) {
        params.eventTimeRange = {
          start: moment(this.params.eventTimes[0]).format('YYYY-MM-DD 00:00:00'),
          end: moment(this.params.eventTimes[1]).format('YYYY-MM-DD 23:59:59'),
        }
      }
      self.doSearch(params)
    },

    async doSearch(params) {
      let self = this
      let res = await getExcelImportStatisticList(params)
      res.data.list.forEach(t => {
        let mall = self.mallOptions.find(x => x.value == t.mallID)
        t.mallName = mall != null ? mall.name : t.mallID
        let dataType = self.dataTypes.find(x => x.code == t.code)
        t.codeName = dataType != null ? dataType.nameCN : t.code
      })
      self.tableData = res.data.list
      self.paging.total = res.data.paging.availCnt

      if (
        self.requestCount <= 1200 &&
        self.tableData.some(x => x.deleteStatus == 'Deleteing' || x.exportStatus == 'Exporting' || x.restoreStatus == 'Restoreing')
      ) {
        self.timer = setTimeout(() => {
          self.doSearch(params)
          self.requestCount++
        }, 5000)
      }
    },

    async handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      await this.onSearch()
    },

    async handleCurrentChange(index) {
      this.paging.index = index
      await this.onSearch()
    },

    openDelPop(row) {
      this.remark = ''
      this.deleteDialogVisible = true
      this.deleteId = row.id
    },

    closeDelPop() {
      this.deleteDialogVisible = false
      this.deleteId = ''
      this.remark = ''
    },

    async deleteRecord() {
      if (!this.deleteId) {
        this.$message('请选择要删除的数据!')
        return
      }
      if (!this.remark || this.remark.trim().length == 0) {
        this.$message('请输入删除原因!')
        return
      }
      await deleteExcelData({ ID: this.deleteId, remark: this.remark })
      this.requestCount = 0
      await this.search()
      this.closeDelPop()
    },

    async exportData(row) {
      await exportExcelData(row.id)
      this.requestCount = 0
      await this.search()
    },

    async restore(row) {
      await restoreExcelData(row.id)
      this.requestCount = 0
      await this.search()
    },

    down(row) {
      window.location.href = `${BI_config.bimapi}/dataCenter/excel/download/statistic?statisticID=${row.id}`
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
