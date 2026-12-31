<template>
  <div class="home" v-loading.fullscreen.lock="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="home-top dis_flex" :style="{ width: closeLeft ? 'calc(100% - 40px)' : 'calc(100% - 290px)' }">
      <h2>操作日志</h2>
    </div>
    <div class="body">
      <div class="bzlogs">
        <div class="page-search">
          <div class="search-rr">
            <div class="row">
              <div class="col">
                <label>业务模块</label>
                <el-select v-model="module" filterable size="small" @change="onModuleChange">
                  <el-option v-for="item in modules" :key="item.id" :value="item.id" :label="item.name" />
                </el-select>
              </div>
              <div class="col">
                <label>操作内容</label>
                <el-select v-model="operatContent" filterable clearable size="small">
                  <el-option
                    v-for="item in operatContents"
                    :key="`${item.collection}_${item.operation}`"
                    :value="`${item.collection}__${item.operation}`"
                    :label="item.name"
                  />
                </el-select>
              </div>
              <div class="col">
                <label>业务实体ID</label>
                <el-input v-model.trim="param.bzRefID" clearable size="small" />
              </div>
            </div>
            <div class="row">
              <div class="col">
                <label>TraceID</label>
                <el-input v-model.trim="param.traceID" clearable size="small" />
              </div>
              <div class="col">
                <label>操作人名称</label>
                <el-input v-model.trim="param.operator" clearable size="small" />
              </div>
              <div class="col">
                <label>操作时间</label>
                <el-date-picker
                  v-model="times"
                  type="datetimerange"
                  size="small"
                  align="right"
                  unlink-panels
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  format="yyyy-MM-dd HH:mm:ss"
                  @change="onTimeChange"
                  :default-time="['00:00:00', '23:59:59']"
                >
                </el-date-picker>
              </div>
            </div>
            <div class="row searchbtn">
              <el-button type="primary" size="small" @click="searchClick">查询</el-button>
            </div>
          </div>
        </div>

        <el-table :data="bzlogs" border style="width: 100%">
          <el-table-column label="业务模块" prop="module" />
          <el-table-column label="操作内容" prop="action" />
          <el-table-column label="业务实体ID" prop="bzRefID" />
          <el-table-column label="TraceID" prop="traceID" />
          <el-table-column label="表名" prop="collection" />
          <el-table-column label="操作人名称" prop="operator" />
          <el-table-column label="操作时间" prop="operateTime" />
          <el-table-column align="center" fixed="right" label="操作" width="80">
            <template slot-scope="scope">
              <el-button type="text" style="cursor: pointer;" @click="onDetail(scope.row)">日志详情</el-button>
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
    <el-dialog class="bzlogdialog thmemBottomMenu" title="日志对比" :close-on-click-modal="false" :visible.sync="dialogVisible" size="tiny" width="80%">
      <div class="container" v-if="log">
        <div class="header">
          <div class="item"><label>业务模块：</label>{{ log.module }}</div>
          <div class="item"><label>操作内容：</label>{{ log.action }}</div>
          <div class="item"><label>操作人名称：</label>{{ log.operator }}</div>
        </div>
        <div class="header">
          <div class="item"><label>TraceID：</label>{{ log.traceID }}</div>
          <div class="item"><label>操作时间：</label>{{ log.operateTime }}</div>
          <div class="item"><label>业务实体ID：</label>{{ log.bzRefID }}</div>
        </div>
        <el-button size="mini" type="primary" class="switchBtn btn2" v-on:click="translate">重新反射</el-button>
        <el-button size="mini" type="primary" class="switchBtn btn1" v-on:click="switchView">切换视图</el-button>
        <el-tabs v-model="activeName" v-on:tab-click="handleClick">
          <el-tab-pane label="对比结果" name="compareres">
            <div class="log">
              <pre id="compareLog"></pre>
            </div>
          </el-tab-pane>
          <el-tab-pane v-if="log" :label="newTitle" name="current">
            <div class="log">
              <pre>{{ logStr }}</pre>
            </div>
          </el-tab-pane>
          <el-tab-pane v-if="prevLog" :label="oldTitle" name="prev">
            <div class="log">
              <pre>{{ logStr }}</pre>
            </div>
          </el-tab-pane>
        </el-tabs>
      </div>
    </el-dialog>
  </div>
</template>
<script>
const Diff = require('diff')
import { mapState } from 'vuex'
import { getBzLogList, getBzLog, translatebzlog } from '@/api/bi'
export default {
  name: 'Bzlogs',
  data() {
    let vm = this
    return {
      relations: [
        {
          id: 'analysis',
          module: '分析模型',
          children: [
            {
              collection: 'Bookmark',
              name: '图表搭建',
              operations: [{ key: 'c', value: '_新建' }],
            },
            {
              collection: 'Bookmark_Export',
              name: '图表搭建',
              operations: [{ key: 'export', value: '_导出' }],
            },
            {
              collection: 'Bookmark',
              name: '卡片管理',
              operations: [
                { key: 'u', value: '_编辑' },
                { key: 'd', value: '_删除' },
              ],
            },
          ],
        },
        {
          id: 'userportrait',
          module: '用户画像',
          children: [
            { collection: 'EntityList_User_Export', name: '用户列表', operations: [{ key: 'export_table', value: '_导出表格' }] },
            // { collection: 'EntityList_Shop_Export', name: '店铺列表', operations: [{ key: 'export_table', value: '_导出表格' }] },
            { collection: 'EntityList_Attr_Export', name: '属性分布', operations: [{ key: 'export_excel', value: '_导出Excel' }] },
            { collection: 'EntityList_Prefer_Export', name: '偏好分析', operations: [{ key: 'export_excel', value: '_导出Excel' }] },
          ],
        },
        {
          id: 'tag',
          module: '标签管理',
          children: [
            { collection: 'Label', name: '标签' },
            { collection: 'LabelCategory', name: '标签分类' },
          ],
        },
        {
          id: 'reportList',
          module: '数据报告',
          children: [
            { collection: 'PowerPointPresentation', name: '数据报告' },
            { collection: 'PowerPointSlide', name: '幻灯片' },
          ],
        },
        {
          id: 'dashboard',
          module: '数据面板',
          children: [
            { collection: 'Dashboard', name: '页面' },
            { collection: 'Folder', name: '文件夹' },
            {
              collection: 'BookmarkToDashboard',
              name: '页面卡片',
              operations: [
                { key: 'c', value: '_添加' },
                { key: 'u', value: '_编辑' },
                { key: 'd', value: '_移除' },
              ],
            },
            {
              collection: 'Dashboard_Export',
              name: '卡片',
              operations: [
                { key: 'export_png', value: '_导出png' },
                { key: 'export_excel', value: '_导出Excel' },
              ],
            },
          ],
        },
      ],
      get collectionToModules() {
        let dic = {}
        vm.relations.forEach(x => {
          x.children.forEach(y => {
            dic[y.collection] = x.module
          })
        })
        return dic
      },
      get collectionDict() {
        let dic = {}
        vm.relations.forEach(x => {
          x.children.forEach(y => {
            dic[y.collection] = { name: y.name, operatContents: [] }
            let operations = y.operations || [
              { key: 'c', value: '_新建' },
              { key: 'u', value: '_编辑' },
              { key: 'd', value: '_删除' },
            ]
            operations.forEach(operation => {
              dic[y.collection].operatContents.push({ collection: y.collection, name: y.name + operation.value, operation: operation.key })
            })
          })
        })
        return dic
      },
      modules: [],
      module: 'analysis',
      get operatContents() {
        if (!vm.module) return []
        let collections = vm.relations.find(x => x.id == vm.module).children.map(x => x.collection)
        return [...new Set(collections)].flatMap(x => vm.collectionDict[x].operatContents)
      },
      operatContent: '',
      param: {
        bzRefID: '',
        traceID: '',
        get collections() {
          if (!vm.module) return []
          let children = vm.relations.find(x => x.id == vm.module).children
          let collections = children.map(x => x.collection)
          if (vm.operatContent) {
            let strs = vm.operatContent.split('__')
            return [strs[0]]
          }
          return [...new Set(collections)]
        },
        get operation() {
          if (vm.operatContent) {
            let strs = vm.operatContent.split('__')
            return strs[1]
          }
          return ''
        },
        operator: '',
        timeRange: null,
      },
      loading: false,
      times: [],
      bzlogs: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      log: null,
      prevLog: null,
      dialogVisible: false,
      activeName: 'compareres',
      logStr: '',
      newTitle: '',
      oldTitle: '',
      isShowJson: false,
    }
  },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
    }),
  },
  async created() {
    this.paging.size = this.paging.sizes[0]
    this.modules = this.relations.map(x => ({ id: x.id, name: x.module }))
    var startTime = this.moment().add(-2, 'd')
    var endTime = this.moment()
    this.times.push(startTime)
    this.times.push(endTime)
    this.param.timeRange = {
      start: startTime,
      end: endTime,
    }
  },
  methods: {
    onModuleChange() {
      this.operatContent = ''
    },

    onTimeChange() {
      if (this.times && this.times.length == 2) {
        this.param.timeRange = {
          start: this.moment(this.times[0]).format('YYYY-MM-DD HH:mm:ss'),
          end: this.moment(this.times[1]).format('YYYY-MM-DD HH:mm:ss'),
        }
      } else {
        this.param.timeRange = null
      }
    },

    searchClick() {
      this.paging.index = 1
      this.getBzlogs()
    },

    async getBzlogs() {
      let self = this
      if (self.param.timeRange == null || self.param.timeRange.length < 2) {
        self.$message.warning('请选择操作时间')
        return
      }
      self.loading = true
      let param = {
        bzRefID: self.param.bzRefID && self.param.bzRefID.trim(),
        traceID: self.param.traceID && self.param.traceID.trim(),
        collections: self.param.collections,
        operation: self.param.operation,
        operator: self.param.operator && self.param.operator.trim(),
        timeRange: self.param.timeRange,
        paging: {
          index: this.paging.index - 1,
          size: this.paging.size,
        },
      }

      let res = await getBzLogList(param)
      res.data.list.forEach(item => {
        item.module = this.collectionToModules[item.collection] || ''
        let operation = self.operatContents.find(x => x.collection == item.collection && x.operation == item.operation)
        if (operation) {
          item.action = operation.name
        } else {
          item.action = this.collectionDict[item.collection]?.name || item.collection
        }
      })
      self.bzlogs = res.data.list
      self.paging.total = res.data.paging.availCnt
      self.loading = false
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.getBzlogs()
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.getBzlogs()
    },

    async onDetail(log) {
      let res = await getBzLog(log.id)
      this.dialogVisible = true
      this.activeName = 'compareres'
      this.logStr = ''
      this.oldTitle = ''
      this.log = Object.assign(log, res.data.log)
      this.prevLog = res.data.prevLog
      this.newTitle = '(新)' + this.log.operateTime
      if (this.prevLog) this.oldTitle = '(旧)' + this.prevLog.operateTime
      this.comparelog()
    },

    comparelog() {
      let clogcontent = ''
      if (this.log) {
        clogcontent = this.getContent(this.log)
      }
      let logStr = clogcontent && JSON.stringify(JSON.parse(clogcontent), null, 2)
      let prevLogcontent = ''
      if (this.prevLog) {
        prevLogcontent = this.getContent(this.prevLog)
      }
      let prevLogStr = prevLogcontent && JSON.stringify(JSON.parse(prevLogcontent), null, 2)
      if (!logStr && !prevLogStr) {
        let timer = setInterval(function() {
          let element = document.getElementById('compareLog')
          if (element) {
            element.textContent = '暂无数据'
            clearInterval(timer)
          }
        }, 100)
        return
      }
      const diff = Diff.diffLines(logStr || '', prevLogStr || '')
      var fragment = document.createDocumentFragment()
      for (var i = 0; i < diff.length; i++) {
        if (diff[i].added && diff[i + 1] && diff[i + 1].removed) {
          var swap = diff[i]
          diff[i] = diff[i + 1]
          diff[i + 1] = swap
        }

        var node
        if (diff[i].removed) {
          node = document.createElement('del')
          node.appendChild(document.createTextNode(diff[i].value))
        } else if (diff[i].added) {
          node = document.createElement('ins')
          node.appendChild(document.createTextNode(diff[i].value))
        } else {
          node = document.createTextNode(diff[i].value)
        }
        fragment.appendChild(node)
      }
      let timer = setInterval(function() {
        let element = document.getElementById('compareLog')
        if (element) {
          element.textContent = ''
          element.appendChild(fragment)
          clearInterval(timer)
        }
      }, 100)
    },

    async translate() {
      await translatebzlog(this.log.id)
      await this.onDetail(this.log)
    },

    switchView() {
      this.isShowJson = !this.isShowJson
      this.handleClick({ name: this.activeName })
    },

    handleClick(tab) {
      this.activeName = tab.name
      if (this.activeName == 'current') {
        let content = this.getContent(this.log)
        if (this.log && content) {
          this.logStr = JSON.stringify(JSON.parse(content), null, 2)
        } else {
          this.logStr = '暂无数据'
        }
      } else if (this.activeName == 'prev') {
        let content = this.getContent(this.prevLog)
        if (this.prevLog && content) {
          this.logStr = JSON.stringify(JSON.parse(content), null, 2)
        } else {
          this.logStr = '暂无数据'
        }
      } else {
        this.comparelog()
      }
    },

    getContent(log) {
      return this.isShowJson ? log.jsonDoc || log.content : log.content || log.jsonDoc
    },
  },
}
</script>
<style>
.switchBtn btn1 {
  cursor: pointer;
}
del {
  background: #67c23a75;
  color: #333;
  text-decoration: none;
}

ins {
  text-decoration: none;
  color: #b30000;
  background: #fadad7;
}
</style>
<style lang="scss" scoped>
.home {
  width: 100%;
  .body {
    background: #fff;
    margin-bottom: 20px;
    padding: 60px 20px 20px;
    z-index: 222;
    border-top: 1px solid #e9ecef;
    .bzlogs {
      margin-top: 10px;
      .search-rr {
        .row {
          display: flex;
          margin-bottom: 20px;
          .col {
            margin-right: 50px;
            display: flex;
            label {
              flex-shrink: 0;
              width: 80px;
              line-height: 32px;
              margin-right: 5px;
              display: inline-block;
              text-align: right;
              &::after {
                content: ':';
              }
            }
            > .el-select,
            .el-input {
              width: 190px;
            }
          }
        }
      }
    }
    .searchbtn {
      margin-top: 15px;
      margin-bottom: 10px;
      margin-left: 28px;
      .el-button {
        width: 64px;
        border-radius: 20px;
      }
    }
  }
}

.bzlogdialog {
  .container {
    .btn1 {
      position: absolute;
      right: 30px;
      margin-top: 6px;
      z-index: 22;
    }
    .btn2 {
      position: absolute;
      right: 124px;
      margin-top: 6px;
      z-index: 22;
    }
    padding: 0 30px;
    .header {
      display: flex;
      .item {
        flex: 1;
        padding: 6px;
        padding-left: 0;
      }
      :last-child {
        padding-bottom: 10px;
      }
    }
    .log {
      border: 1px solid #ccc;
      padding: 15px;
      background: #f5f5f5;
      max-height: 400px;
      overflow-y: scroll;
    }
  }
}
</style>
