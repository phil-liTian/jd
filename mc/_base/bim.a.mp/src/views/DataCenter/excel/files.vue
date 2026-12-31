<template>
  <div class="app-main" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>Excel文件列表</h1>
      </div>
      <div class="page-main">
        <el-tabs v-model="category" @tab-click="tabHandleClick">
          <el-tab-pane label="事件数据" name="event" />
          <el-tab-pane label="实体数据" name="entity" />
        </el-tabs>
        <div>
          <div class="conditions">
            <div class="condition">
              <div class="item">
                <div class="lable">项目名称/ID：</div>
                <el-select v-model="params.mallID" filterable clearable size="small" placeholder="全部" @change="search">
                  <el-option v-for="(item, index) in mallOptions" :key="index" :label="item.label" :value="item.value" />
                </el-select>
              </div>
              <div class="item">
                <div class="lable">文件名：</div>
                <el-input v-model="params.fileName" clearable size="small" placeholder="请输入关键字" @input="onChangeFileName" />
              </div>
              <div class="item">
                <div class="lable" v-if="category == 'event'">事件类型：</div>
                <div class="lable" v-if="category == 'entity'">实体类型：</div>
                <el-select v-model="params.codes" multiple filterable size="small" placeholder="全部" @change="search">
                  <el-option v-for="item in dataTypes" :key="item.code" :label="item.nameCN" :value="item.code" />
                </el-select>
              </div>
            </div>
            <div class="condition">
              <div class="item">
                <div class="lable">状态：</div>
                <el-select v-model="params.importStatues" multiple collapse-tags size="small" placeholder="全部" @change="search">
                  <el-option v-for="item in statuses" :key="item.value" :label="item.text" :value="item.value" />
                </el-select>
              </div>
              <div class="item">
                <div class="lable">导入时间：</div>
                <el-date-picker
                  v-model="importTimes"
                  type="daterange"
                  size="small"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  :picker-options="pickerOption"
                  @change="search"
                />
              </div>
            </div>
          </div>
          <div>
            <el-button v-if="canImport()" size="small" :style="{ marginLeft: '15px' }" type="primary" @click="onImport">Excel数据导入</el-button>
          </div>
          <div class="datatable">
            <el-table v-if="maxHeight" :data="tableData" border style="width: 100%" :max-height="maxHeight">
              <el-table-column prop="mallID" width="90" label="Mall ID" />
              <el-table-column prop="mallName" width="200" show-overflow-tooltip label="项目名称" />
              <el-table-column prop="fileName" show-overflow-tooltip label="文件名" />
              <el-table-column v-if="category == 'event'" prop="codeName" width="120" label="事件类型" />
              <el-table-column v-if="category == 'entity'" prop="codeName" width="120" label="实体类型" />
              <el-table-column v-if="category == 'event'" prop="importMode" width="120" label="导入机制">
                <template slot-scope="scope">
                  <span>{{ scope.row.importMode == 'Overwrite' ? '覆盖' : '追加' }}</span>
                </template>
              </el-table-column>
              <el-table-column prop="importCount" width="130" label="Excel导入数据量" />
              <el-table-column prop="importTime" width="170" label="导入时间" />
              <el-table-column prop="creator" width="160" label="操作人" />
              <el-table-column prop="importStatus" width="100" label="导入状态">
                <template slot-scope="scope">
                  <span :style="getStatusColor(scope.row.importStatus)">{{ getStatusText(scope.row.importStatus) }}</span>
                </template>
              </el-table-column>
              <el-table-column align="center" fixed="right" label="操作" width="150">
                <template slot-scope="scope">
                  <el-button v-if="canPreView(scope.row)" class="operation" type="text" @click="preview(scope.row)">预览</el-button>
                  <el-button v-if="canDown(scope.row)" class="operation" type="text" @click="downFile(scope.row.id)">下载</el-button>
                  <el-button v-if="canDelete(scope.row)" class="operation" type="text" @click="deleteTask(scope.row.id)">删除</el-button>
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
          <div class="pre" v-if="dialogTableVisible">
            <el-dialog title="数据预览" :close-on-click-modal="false" fullscreen visible :before-close="closePreview">
              <div class="tips">最多可预览30行数据</div>
              <el-table border :data="previewData.rows" style="width: 100%">
                <el-table-column type="index" fixed="left" width="50" />
                <el-table-column
                  v-for="column in previewData.columns"
                  :key="column.value"
                  :prop="column.value"
                  :label="column.label"
                  :min-width="colwidth(column.label)"
                  align="center"
                >
                  <template slot="header" slot-scope="scope">
                    <span>{{ column.label }}</span
                    ><br />
                    <i style="font-size: 10px;color: #5e6a828a;">{{ column.dataType }}</i>
                  </template>
                  <template slot-scope="scope">
                    <div v-if="scope.row[column.label].cellComment" style="color:#f56c6c;">
                      <el-tooltip effect="dark" :content="scope.row[column.label].cellComment" placement="right">
                        <span> {{ scope.row[column.label].cellValue }} <i class="iconfont iconwenhao"/></span>
                      </el-tooltip>
                    </div>
                    <div v-else>
                      {{ scope.row[column.label].cellValue }}
                    </div>
                  </template>
                </el-table-column>
              </el-table>
              <span slot="footer" class="dialog-footer">
                <el-button type="primary" size="small" @click="closePreview()">关闭</el-button>
              </span>
            </el-dialog>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import moment from 'moment'
import { getExcelImportFileList, getExcelImportDataTypes, deleteExcelImportTask, getUserMalls } from '../../../api/api'
import BI_config from '@/utils/config'
export default {
  name: 'ExcelFiles',
  components: {},
  data() {
    let lastTimeOfToday = moment(`${moment().year()}-${moment().months() + 1}-${moment().date()}`).add('d', 1)
    return {
      category: this.$route.query.category || 'event',
      dialogTableVisible: false,
      previewData: {
        columns: [],
        rows: [],
      },
      importTimes: [],
      loading: false,
      loadingText: '',
      dataTypes: [],
      paging: {
        sizes: [10, 20, 30, 50],
        total: 0,
        index: 1,
        size: 0,
      },
      statuses: [
        { text: '导入中', value: 'importing' },
        { text: '导入成功', value: 'imported' },
        { text: '导入失败', value: 'importfail' },
      ],
      tableData: [],
      params: {
        mallID: '',
        fileName: '',
        importStatues: [],
        codes: [],
        category: '',
      },
      timer: null,
      requestCount: 1,
      eventTypeOptions: [],
      mallOptions: [],
      pickerOption: {
        disabledDate(time) {
          return time >= lastTimeOfToday
        },
      },

      maxHeight: 0,
    }
  },
  mounted() {},
  beforeDestroy() {
    if (this.timer) clearTimeout(this.timer)
  },
  async created() {
    this.paging.size = this.paging.sizes[0]
    this.importTimes = [
      moment()
        .add('M', -3)
        .format('YYYY-MM-DD'),
      moment().format('YYYY-MM-DD'),
    ]

    await this.getDataTypes()
    await this.getMallList()
    await this.search()
  },

  methods: {
    onImport() {
      this.$router.push({ path: `${BI_config.manageProxy}/manage/dataCenter/import/excel/${this.category}/upload` })
    },

    tabHandleClick(tab, e) {
      this.params.codes = []
      this.getDataTypes()
      this.search()
    },

    colwidth(v) {
      if (v == 'time') return 103

      let $span = document.createElement('span')
      document.body.appendChild($span)
      $span.innerText = v
      let w = $span.offsetWidth + 40
      document.body.removeChild($span)
      return w > 120 ? w : 120
    },

    async getMallList() {
      let res = await getUserMalls()
      this.mallOptions = res.data.map(x => ({ label: `${x.name}(${x.id})`, value: x.id, name: x.name }))
    },

    onChangeFileName() {
      let self = this
      if (self.timer != null) clearTimeout(self.timer)
      self.timer = setTimeout(() => {
        if (self.params.fileName) self.params.fileName = self.params.fileName.trim()
        self.search()
      }, 1000)
    },

    async getDataTypes() {
      let res = await getExcelImportDataTypes(this.category)
      this.dataTypes = res.data
    },

    canImport() {
      return this.$commJs._point('BIM_F0027')
    },

    canPreView(row) {
      return this.$commJs._point('BIM_F0029')
    },

    canDown(row) {
      return this.$commJs._point('BIM_F0030')
    },

    canDelete(row) {
      return this.$commJs._point('BIM_F0028') && row.importStatus.toLowerCase() == 'importfail'
    },

    getStatusColor(status) {
      if (['imported'].includes(status.toLowerCase())) return { color: '#00BC8F' }
      if (['importfail'].includes(status.toLowerCase())) return { color: '#DD4A3A' }
    },

    getStatusText(status) {
      let item = this.statuses.find(x => x.value == status.toLowerCase())
      if (item) return item.text
      return status
    },

    async search() {
      let self = this
      self.requestCount = 0
      let params = {
        mallID: self.params.mallID || 0,
        codes: self.params.codes,
        category: self.category,
        fileName: self.params.fileName,
        importStatues: self.params.importStatues,
        paging: {
          index: self.paging.index - 1,
          size: self.paging.size,
        },
      }
      if (self.importTimes && self.importTimes.length == 2) {
        params.importTimeRange = {
          start: moment(this.importTimes[0]).format('YYYY-MM-DD 00:00:00'),
          end: moment(this.importTimes[1]).format('YYYY-MM-DD 23:59:59'),
        }
      }
      self.doSearch(params)
      self.loading = false
      self.loadingText = ''
    },

    async doSearch(params) {
      let self = this
      if (self.timer != null) clearTimeout(self.timer)
      let res = await getExcelImportFileList(params)
      res.data.list.forEach(t => {
        let mall = self.mallOptions.find(x => x.value == t.mallID)
        t.mallName = mall != null ? mall.name : t.mallID
        let dataType = self.dataTypes.find(x => x.code == t.code)
        t.codeName = dataType != null ? dataType.nameCN : t.code
      })
      self.tableData = res.data.list
      self.paging.total = res.data.paging.availCnt
      if (self.requestCount <= 3600 && self.tableData.some(x => x.importStatus == 'Importing')) {
        self.timer = setTimeout(() => {
          self.doSearch(params)
          self.requestCount++
        }, 5000)
      }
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

    downFile(id) {
      window.location.href = `${BI_config.bimapi}/dataCenter/excel/download/import/file?id=${id}`
    },

    async deleteTask(id) {
      this.$confirm('确定删除文件，是否继续？', '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        showClose: false,
        closeOnClickModal: false,
      })
        .then(async () => {
          await deleteExcelImportTask(id)
          this.paging.index = 1
          await this.search()
        })
        .catch(() => {})
    },

    preview(row) {
      let rows = row.previewData.rows.map(x => {
        let obj = {}
        x.forEach(c => {
          obj[c.columnName] = c
        })
        return obj
      })
      this.previewData.columns = row.previewData.columns
      this.previewData.rows = rows
      this.dialogTableVisible = true
    },

    closePreview() {
      this.dialogTableVisible = false
      this.previewData.rows = null
    },

    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 420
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
        margin-right: 50px;
        display: flex;
        align-items: center;
        .lable {
          width: 100px;
          margin-right: 15px;
          text-align: right;
          color: #244159;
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
  .datatable {
    margin-top: 20px;
  }
}
:deep(.el-button) {
  height: fit-content;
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
.pre {
  .el-dialog .el-dialog__body {
    padding: 10px 20px;
  }
  .el-dialog__header {
    padding: 20px 20px 0px;
  }
  .tips {
    margin-bottom: 10px;
    color: #7b829e;
  }
  .el-dialog .el-dialog__footer {
    text-align: center;
  }
}
</style>
