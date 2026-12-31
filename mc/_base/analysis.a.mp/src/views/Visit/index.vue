<template>
  <div class="log-box" v-loading.fullscreen.lock="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-tit-bar">
      <h1>访问日志</h1>
    </div>
    <div class="mg-con-box">
      <div class="mg-search-box">
        <el-form ref="form" label-width="130px" size="large">
          <el-row :gutter="24">
            <!-- <el-col :span="8">
              <el-form-item label="业务/站点">
                <el-select v-model="param.system" filterable size="large" @change="onSystemChange">
                  <el-option v-for="item in systems" :key="item.label" :value="item.value" :label="item.label" />
                </el-select>
              </el-form-item>
            </el-col> -->
            <el-col :span="8">
              <el-form-item label="功能模块">
                <el-select v-model="param.module" filterable clearable placeholder="全部" size="large" @change="onModuleChange">
                  <el-option v-for="item in modules" :key="item.label" :value="item.value" :label="item.label" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="页面名称">
                <el-input v-model.trim="param.pageName" clearable size="large" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="访问用户">
                <el-input v-model.trim="param.visitor" clearable size="large" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="访问时间">
                <el-date-picker
                  v-model="times"
                  type="datetimerange"
                  size="large"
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
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" disabledround @click="searchClick" icon="el-icon-search">查询</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-result-box">
        <el-table :data="visitlogs" border style="width: 100%">
          <el-table-column label="业务/站点" prop="system" />
          <el-table-column label="功能模块" prop="moduleName" />
          <el-table-column label="页面名称" prop="pageName" />
          <el-table-column label="访问用户" prop="visitor" />
          <el-table-column label="访问时间" prop="visitTime" />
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
    <el-dialog class="visitlog thmemBottomMenu" title="日志详情" :close-on-click-modal="false" :visible.sync="dialogVisible" size="tiny" width="50%">
      <div class="container">
        <pre>{{ selectedLog }}</pre>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import { mapState } from 'vuex'
import { getVisitLogs } from '@/api/bi'
export default {
  name: 'VisitLog',
  data() {
    return {
      relations: [
        {
          label: 'BI',
          value: 'BI',
          modules: [
            { label: '数据看板', value: '数据面板' },
            // { label: '数据报告', value: '数据报告' },
            { label: '分析模型', value: '分析模型' },
            { label: '标签管理', value: '标签管理' },
            { label: '用户画像', value: '用户画像' },
          ],
        },
        // { label: 'ME', value: 'ME', modules: [{ label: '数据面板', value: '数据面板' }] },
        // { label: '会员统计', value: 'CRM', modules: [{ label: '数据面板', value: '数据面板' }] },
        // { label: '商家销售', value: 'SALE', modules: [{ label: '数据面板', value: '数据面板' }] },
      ],
      param: {
        system: 'BI',
        module: '',
        pageName: '',
        visitor: '',
        timeRange: null,
      },
      times: [],
      selectedLog: null,
      loading: false,
      dialogVisible: false,
      visitlogs: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
    }
  },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
    }),
    systems() {
      return this.relations.map(x => ({ label: x.label, value: x.value }))
    },
    modules() {
      if (!this.param.system) return []
      return this.relations.find(x => x.value == this.param.system).modules
    },
    allModules() {
      return this.relations.flatMap(x => x.modules)
    },
  },
  async created() {
    this.paging.size = this.paging.sizes[0]
    this.param.system = this.systems[0].value

    var startTime = this.moment().add(-2, 'd')
    var endTime = this.moment()
    this.times.push(startTime)
    this.times.push(endTime)
    this.param.timeRange = {
      start: startTime,
      end: endTime,
    }
    this.onSearch()
  },
  methods: {
    onSystemChange() {
      this.param.module = null
    },

    onModuleChange() {},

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
      this.onSearch()
    },

    async onSearch() {
      let self = this
      if (self.param.timeRange == null || self.param.timeRange.length < 2) {
        self.$message.warning('请选择访问时间')
        return
      }
      self.loading = true
      let param = {
        system: self.param.system,
        module: self.param.module,
        pageName: self.param.pageName,
        visitor: self.param.visitor,
        timeRange: self.param.timeRange,
        paging: {
          index: this.paging.index - 1,
          size: this.paging.size,
        },
      }
      let res = await getVisitLogs(param)
      res.data.list.forEach(item => {
        let matched = this.allModules.find(x => x.value == item.module)
        item.moduleName = matched != null ? matched.label : item.module
      })
      self.visitlogs = res.data.list
      self.paging.total = res.data.paging.availCnt
      self.loading = false
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.onSearch()
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.onSearch()
    },

    async onDetail(row) {
      let dict = { system: '业务/站点', moduleName: '功能模块', pageName: '页面名称', visitor: '访问用户', visitTime: '访问时间', pageUrl: '访问url' }
      let item = {}
      Object.keys(dict).forEach(key => {
        item[dict[key]] = row[key]
      })
      this.selectedLog = JSON.stringify(item, null, 2)
      this.dialogVisible = true
    },
  },
}
</script>

<style lang="scss" scoped>
.log-box {
  width: calc(100% - 30px) !important;
  min-width: 800px;
  margin: 0 15px;
  height: 100%;
}
.home {
  width: 100%;
  .body {
    background: #fff;
    margin-bottom: 20px;
    padding: 60px 20px 20px;
    z-index: 222;
    border-top: 1px solid #e8ecf6;
    .visitlogs {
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
  }
}
.visitlog {
  .container {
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
    pre {
      padding: 15px;
      background: #f5f5f5;
      max-height: 400px;
      overflow-y: scroll;
      margin-top: -21px;
    }
  }
}
</style>
