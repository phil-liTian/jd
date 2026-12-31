<template>
  <div v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box bzlogs">
      <div class="mg-tit-bar">
        <h1>操作日志</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="130px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="项目名称">
                  <el-select v-model="projectID" clearable filterable size="large" @change="onSearch">
                    <el-option v-for="item in projects" :key="item.id" :value="item.id" :label="item.name" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="业务模块">
                  <el-select v-model="module" filterable size="large" @change="onSearch">
                    <el-option v-for="item in modules" :key="item.id" :value="item.id" :label="modulesobj[item.name]" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="操作内容">
                  <el-input v-model="action" clearable size="large" @input="onInput" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="业务实体ID">
                  <el-input v-model="refID" clearable size="large" @input="onInput" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="操作人名称">
                  <el-input v-model="operatorName" clearable size="large" @input="onInput" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="操作时间">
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
                    @change="onSearch"
                  >
                  </el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>
        <div class="mg-result-box">
          <el-table :data="bzlogs" border style="width: 100%">
            <el-table-column label="业务模块" prop="module">
              <template slot-scope="scope">
                <span>{{ modulesobj[scope.row.module] }}</span>
              </template>
            </el-table-column>
            <el-table-column label="操作内容" prop="action" />
            <el-table-column label="项目名称" prop="projectName" />
            <el-table-column label="表名" prop="collectionName" />
            <el-table-column label="业务实体ID" prop="refID" />
            <el-table-column label="操作人ID" prop="operatorID" />
            <el-table-column label="操作人名称" prop="operatorName" />
            <el-table-column label="操作时间" prop="createTime" />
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
    </div>
    <el-dialog class="bzlogdialog" title="日志对比" :close-on-click-modal="false" :visible.sync="dialogVisible" size="tiny" width="60%">
      <div class="container" v-if="selectedLog">
        <div class="header">
          <div class="item"><label>业务模块：</label>{{ selectedLog.module }}</div>
          <div class="item"><label>操作内容：</label>{{ selectedLog.action }}</div>
          <div class="item"><label>操作人名称：</label>{{ selectedLog.operatorName }}</div>
        </div>
        <div class="header">
          <div class="item"><label>操作人ID：</label>{{ selectedLog.operatorID }}</div>
          <div class="item"><label>操作时间：</label>{{ selectedLog.createTime }}</div>
          <div class="item"><label>业务实体ID：</label>{{ selectedLog.refID }}</div>
        </div>
        <el-tabs v-model="activeName" v-on:tab-click="handleClick">
          <el-tab-pane label="对比结果" name="compareres">
            <div class="log">
              <pre id="compareLog"></pre>
            </div>
          </el-tab-pane>
          <el-tab-pane v-if="currentLog" :label="currentTabTitle" name="current">
            <div class="log">
              <pre>{{ logStr }}</pre>
            </div>
          </el-tab-pane>
          <el-tab-pane v-if="prevLog" :label="prevTabTitle" name="prev">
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
import moment from 'moment'
import { getProjectList, getBzlogs, getBzlogDetail } from './../../api/api'
export default {
  name: 'Bzlogs',
  data() {
    return {
      timer: null,
      loading: false,
      loadingText: '',
      projects: [],
      projectID: '',
      module: '',
      action: '',
      refID: '',
      operatorName: '',
      times: [],
      modules: [
        {
          id: '项目管理',
          name: '项目管理',
        },
        // {
        //   id: '权限管理',
        //   name: '用户管理',
        // },
        {
          id: '下载中心',
          name: '下载中心',
        },
        {
          id: '模板管理',
          name: '模板管理',
        },
        // {
        //   id: 'API数据管理',
        //   name: 'API数据管理',
        // },
        {
          id: '数据源管理',
          name: '数据源管理',
        },
      ],
      bzlogs: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      selectedLog: null,
      dialogVisible: false,
      activeName: 'compareres',
      currentLog: null,
      prevLog: null,
      logStr: '',
      currentTabTitle: '',
      prevTabTitle: '',

      modulesobj: {
        项目管理: '项目组管理',
        模板管理: '数据建模',
        数据源管理: '数据上传',
      },
    }
  },
  async created() {
    this.paging.size = this.paging.sizes[0]
    this.module = this.modules[0].id
    await this.getProjects()
    var startTime = moment().add('d', -1)
    var endTime = moment()
    this.times.push(startTime)
    this.times.push(endTime)
    this.getBzlogs()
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
      if (this.projects.length > 0 && !this.selectedProjectID) {
        this.selectedProjectID = this.projects[0].id
        this.selectedProjectName = this.projects[0].pname
      }
      if (this.projects.length > 0 && this.selectedProjectID) {
        var temp = this.projects.find(x => x.id == this.selectedProjectID)
        if (temp) {
          this.selectedProjectName = temp.pname
        }
      }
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
      this.getBzlogs()
    },

    async getBzlogs() {
      let self = this
      self.loading = true
      let param = {
        projectID: self.projectID,
        module: self.module,
        action: self.action && self.action.trim(),
        refID: self.refID && self.refID.trim(),
        operatorName: self.operatorName && self.operatorName.trim(),
        paging: {
          index: this.paging.index - 1,
          size: this.paging.size,
        },
      }
      if (this.times && this.times.length == 2) {
        param.timeRange = {
          start: moment(this.times[0]).format('YYYY-MM-DD 00:00:00'),
          end: moment(this.times[1]).format('YYYY-MM-DD 23:59:59'),
        }
      }
      let res = await getBzlogs(param)
      res.data.list.forEach(log => {
        var project = this.projects.find(x => x.id == log.projectID)
        if (project) {
          log.projectName = project.name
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
      let res = await getBzlogDetail(log.id)
      this.selectedLog = log
      this.dialogVisible = true
      this.activeName = 'compareres'
      this.logStr = ''
      this.currentTabTitle = ''
      this.prevTabTitle = ''
      let { currentLog, prevLog } = res.data
      this.currentLog = currentLog
      this.prevLog = prevLog
      if (currentLog) this.currentTabTitle = '(新)' + currentLog.createTime
      if (prevLog) this.prevTabTitle = '(旧)' + prevLog.createTime
      this.comparelog()
    },

    comparelog() {
      let currentLogStr = this.currentLog && this.currentLog.entityJson && JSON.stringify(JSON.parse(this.currentLog.entityJson), null, 2)
      let prevLogStr = this.prevLog && this.prevLog.entityJson && JSON.stringify(JSON.parse(this.prevLog.entityJson), null, 2)
      if (!currentLogStr && !prevLogStr) {
        let timer = setInterval(function() {
          let element = document.getElementById('compareLog')
          if (element) {
            element.textContent = '暂无数据'
            clearInterval(timer)
          }
        }, 100)
        return
      }
      const diff = Diff.diffLines(currentLogStr || '', prevLogStr || '')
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

    handleClick: function(tab) {
      this.activeName = tab.name
      if (this.activeName == 'current') {
        if (this.currentLog && this.currentLog.entityJson) {
          this.logStr = JSON.stringify(JSON.parse(this.currentLog.entityJson), null, 2)
        } else {
          this.logStr = '暂无数据'
        }
      } else if (this.activeName == 'prev') {
        if (this.prevLog && this.prevLog.entityJson) {
          this.logStr = JSON.stringify(JSON.parse(this.prevLog.entityJson), null, 2)
        } else {
          this.logStr = '暂无数据'
        }
      } else {
        this.comparelog()
      }
    },
  },
}
</script>
<style>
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
.bzlogdialog {
  .container {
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
