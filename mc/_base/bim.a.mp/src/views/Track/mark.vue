<template>
  <div v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="page-title">
      <h2>埋点列表</h2>
    </div>
    <div class="page-main">
      <el-tabs v-model="trackType" @tab-click="marktypeChange">
        <el-tab-pane label="页面埋点" name="Page" />
        <el-tab-pane label="动作埋点" name="Action" />
      </el-tabs>
      <div class="page-main">
        <div class="page-search">
          <div class="page-btn">
            <el-button type="primary" class="addbtn" v-if="$commJs._point('后台_埋点管理_埋点列表_新增')" @click="addmark" size="small">+新增埋点</el-button>
          </div>
          <div class="search-r">
            <el-cascader
              :options="options"
              @change="onSearch"
              v-model="searchParam.filterModules"
              filterable
              :props="{ checkStrictly: true }"
              size="small"
              placeholder="功能模块"
              clearable
            ></el-cascader>
            <el-select v-model="searchParam.scope" clearable size="small" :placeholder="trackType == 'Page' ? '页面类型' : '动作类型'" @change="onSearch">
              <el-option key="COMMON" label="标准" value="COMMON" />
              <el-option key="CUSTOMIZED" label="定制" value="CUSTOMIZED" />
            </el-select>
            <el-select
              v-if="searchParam.scope == 'CUSTOMIZED'"
              v-model="searchParam.projectID"
              filterable
              clearable
              size="small"
              placeholder="请输入项目名称或ID"
              @change="onSearch"
            >
              <el-option v-for="item in projects" :key="item.id" :value="item.id" :label="item.name" />
            </el-select>
            <el-input v-model="searchParam.keyword" size="small" clearable prefix-icon="el-icon-search" @input="onSearch" placeholder="请输入关键字" />
          </div>
        </div>
        <div class="toopltip" v-if="trackType == 'Page'">
          <span><i>1)</i>"页面名称"不能含有项目名称、品牌名称以及店铺名称；</span>
          <span><i>2)</i>所属功能一级模块、二级模块若不存在，请联系数据产品经理。</span>
        </div>
        <div class="toopltip" v-if="trackType == 'Action'">
          <span><i>1)</i>"点击事件"名称不能含有项目名称、品牌名称以及店铺名称；</span>
          <span><i>2)</i>所属功能一级模块、二级模块若不存在，请联系数据产品经理。</span>
        </div>
        <el-table :key="tablekey" :data="tableData" border style="width: 100%">
          <el-table-column :label="trackType == 'Page' ? '页面类型' : '动作类型'" width="90" prop="scope">
            <template slot-scope="scope">
              {{ scope.row.scope == 'COMMON' ? '标准' : '定制' }}
            </template>
          </el-table-column>
          <el-table-column :label="trackType == 'Page' ? '页面标识' : '动作标识'" prop="mark" />
          <el-table-column :label="trackType == 'Page' ? '页面名称' : '点击事件'" prop="name" />

          <el-table-column label="所属一级功能模块" width="145" prop="firstModuleName" />
          <el-table-column label="所属二级功能模块" width="145" prop="secondModuleName" />
          <el-table-column prop="projects" label="适用项目" width="120">
            <template #default="scope">
              <span v-if="scope.row.projects.length == 0">全部项目</span>
              <span v-else>
                <span>指定项目</span>
                <el-popover placement="top-start" trigger="click" @show="() => showProjectlist(scope.row.projects)" :width="450">
                  <ul style="max-height: 300px;overflow-y: scroll;" v-infinite-scroll="() => load(scope.row.projects)">
                    <li style="line-height: 25px;" v-for="(item, index) in showlist" :key="index">{{ projectJson[item] }}</li>
                  </ul>
                  <i slot="reference" class="iconfont iconchakan"></i>
                </el-popover>
              </span>
            </template>
          </el-table-column>
          <el-table-column label="更新人" width="150" prop="updater" />
          <el-table-column label="创建时间" width="175" prop="createTime" />
          <el-table-column label="更新时间" width="175" prop="updateTime" />
          <el-table-column
            align="center"
            v-if="$commJs._point('后台_埋点管理_埋点列表_编辑') || $commJs._point('后台_埋点管理_埋点列表_删除')"
            fixed="right"
            label="操作"
            width="120"
          >
            <template slot-scope="scope">
              <el-button type="text" style="cursor: pointer;" v-if="$commJs._point('后台_埋点管理_埋点列表_编辑')" @click="editmark(scope.row)">编辑</el-button>
              <el-button type="text" style="cursor: pointer;" v-if="$commJs._point('后台_埋点管理_埋点列表_删除')" @click="deletemark(scope.row)"
                >删除</el-button
              >
            </template>
          </el-table-column>
        </el-table>

        <el-pagination
          :key="pagekey"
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
    <el-dialog
      custom-class="custom_header"
      :close-on-click-modal="false"
      v-if="frommodel.visible"
      title="编辑"
      :visible.sync="frommodel.visible"
      :before-close="handleClose"
      width="40%"
      class="el-dialog-mini"
    >
      <el-form ref="mark" :model="frommodel" :rules="fromrules" label-width="150px">
        <el-form-item label="埋点类型" prop="trackType">
          <span>{{ frommodel.trackType }}</span>
        </el-form-item>
        <el-form-item :label="trackType == 'Page' ? '页面类型' : '动作类型'" prop="scope">
          <el-radio-group v-model="frommodel.scope" @input="changeScope">
            <el-radio label="COMMON">标准</el-radio>
            <el-radio label="CUSTOMIZED">定制</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item :label="trackType == 'Page' ? '页面标识' : '动作标识'" prop="mark">
          <el-input v-model="frommodel.mark" style="width: 86%;" size="small" disabled placeholder="系统自动生成" clearable autocomplete="off" />
        </el-form-item>
        <el-form-item :label="trackType == 'Page' ? '页面名称' : '点击事件'" prop="name">
          <el-input
            v-model="frommodel.name"
            size="small"
            style="width: 86%;"
            :placeholder="trackType == 'Page' ? 'C端页面名称+页，如：团购列表页' : '如：团购详情页-立即购买按钮-点击'"
            clearable
            autocomplete="off"
          />
        </el-form-item>
        <el-form-item label="所属一级功能模块" prop="firstModule">
          <el-select v-model="frommodel.firstModule" style="width: 86%;" @change="e => firstModuleChange(e)" size="small" filterable placeholder="请选择">
            <el-option v-for="item in showfirstModuleOptions" :key="item.id" :label="item.name" :value="item.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="所属二级功能模块" prop="secondModule">
          <el-select v-model="frommodel.secondModule" style="width: 86%;" size="small" filterable clearable placeholder="请选择">
            <el-option v-for="item in secondModuleOptions" :key="item.id" :label="item.name" :value="item.id" />
          </el-select>
        </el-form-item>
        <el-form-item v-show="frommodel.scope == 'CUSTOMIZED'" label="适用项目" prop="projects">
          <div style="max-height: 250px;overflow-y: scroll;">
            <addProjects :projectids="frommodel.projects" :projects="projects" :projectJson="projectJson" @addProject="addProject" @delProject="delProject" />
          </div>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button size="small" @click="handleClose">取 消</el-button>
        <el-button type="primary" size="small" @click="submit('mark')">保 存</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import { getTrackMarks, getModuleoptions, updatetrackmark, deletetrackmark, getModuleCascaderOptions } from './../../api/trackApi'
import { getMpMalls } from './../../api/api'
import addProjects from './addProjects.vue'
import BI_config from '@/utils/config'
export default {
  name: 'TrackMarks',
  components: {
    addProjects,
  },
  data() {
    let vm = this
    return {
      trackType: 'Page',
      loading: false,
      loadingText: '',
      tableData: [],
      projects: [],
      projectJson: {},
      searchParam: {
        keyword: '',
        scope: '',
        projectID: '',
        filterModules: [],
      },
      options: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      pagekey: 1,
      tablekey: Symbol(),
      firstModuleOptions: [],
      showfirstModuleOptions: [],
      secondModuleOptions: [],
      frommodel: {
        id: '',
        visible: false,
        trackType: '',
        mark: '',
        name: '',
        firstModule: '',
        secondModule: '',
        scope: 'COMMON',
        projects: [],
      },
      fromrules: {
        name: [
          {
            validator: (rule, value, callback) => {
              if (!value || value.trim().length == 0) {
                let msg = vm.trackType == 'Page' ? '请输入页面名称' : '请输入点击事件'
                callback(msg)
                return
              }
              callback()
            },
            required: true,
            trigger: 'change',
          },
        ],
        firstModule: [{ required: true, message: '请选择所属一级功能模块', trigger: 'change' }],
        scope: [{ required: true, message: '请选择页面类型', trigger: 'change' }],
        projects: [{ required: false, message: '请选择适用项目', trigger: 'change' }],
      },
      loadpage: 1,
      showlist: [],
    }
  },
  async created() {
    this.paging.size = this.paging.sizes[0]
    await this.getProjects()
    this.getFirstModuleoptions()
    this.getModuleCascaderOptions()
    this.loadData()
  },
  methods: {
    onSearch() {
      this.paging.index = 1
      this.loadData()
    },
    load(list) {
      this.loadpage++
      this.showlist = list.slice(0, this.loadpage * 100)
    },
    showProjectlist(list) {
      this.loadpage = 1
      this.showlist = list.slice(0, this.loadpage * 100)
    },
    async getProjects() {
      let res = await getMpMalls()
      res.data.forEach(x => {
        x.pname = x.name
        x.name = `${x.name}(${x.id})`
        this.projectJson[x.id] = x.name
      })
      this.projects = res.data
    },
    addProject(list) {
      this.frommodel.projects.splice(0)
      this.frommodel.projects.push(...list)
      this.$refs['mark'].validate('projects')
    },
    delProject(i) {
      this.frommodel.projects.splice(i, 1)
      this.$refs['mark'].validate('projects')
    },
    async getModuleCascaderOptions() {
      let res = await getModuleCascaderOptions()
      this.options = res.data
    },

    async getFirstModuleoptions() {
      let res = await getModuleoptions(0)
      this.firstModuleOptions = res.data
    },

    async getSecondModuleoptions(parentId) {
      let res = await getModuleoptions(parentId)
      this.secondModuleOptions = res.data
    },

    async firstModuleChange(parentId) {
      this.frommodel.secondModule = null
      await this.getSecondModuleoptions(parentId)
    },

    async loadData() {
      let self = this
      self.loading = true
      let param = {
        keyword: this.searchParam.keyword && this.searchParam.keyword.trim(),
        trackType: this.trackType,
        scope: this.searchParam.scope || null,
        projectID: this.searchParam.projectID,
        paging: {
          index: self.paging.index - 1,
          size: self.paging.size,
        },
      }
      if (this.searchParam.filterModules) {
        let modules = [...this.searchParam.filterModules]
        modules.push('')
        modules.push('')
        param.firstModule = modules[0]
        param.secondModule = modules[1]
      }
      let res = await getTrackMarks(param)
      self.tableData = res.data.list
      self.paging.total = res.data.paging.availCnt
      self.loading = false
      self.pagekey++
      self.tablekey = Symbol()
    },

    marktypeChange(tab, event) {
      this.trackType = tab.name
      this.tablekey = Symbol()
      this.onSearch()
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.loadData()
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.loadData()
    },

    async editmark(row) {
      this.frommodel.id = row.id
      this.frommodel = Object.assign(this.frommodel, row)
      this.frommodel.projects = [...row.projects]
      this.frommodel.trackType = row.trackType == 'Page' ? '页面埋点' : '动作埋点'
      this.frommodel.firstModule = this.frommodel.firstModule || null
      if (row.firstModule) {
        await this.getSecondModuleoptions(row.firstModule)
      }
      this.changeScope()
      this.frommodel.visible = true
    },

    async deletemark(row) {
      this.$confirm(`删除该埋点，将会影响埋点数据统计，是否继续？`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        showClose: false,
        closeOnClickModal: false,
        type: 'warning',
      })
        .then(async () => {
          await deletetrackmark(row.id)
          this.onSearch()
        })
        .catch(() => {})
    },

    addmark() {
      window.open(`${BI_config.manageProxy}/manage/track/marks/add/${this.trackType}`)
    },

    handleClose() {
      this.frommodel = {
        id: '',
        visible: false,
        trackType: '',
        mark: '',
        name: '',
        firstModule: '',
        secondModule: '',
        scope: 'COMMON',
        projects: [],
      }
      this.secondModuleOptions = []
    },

    async submit(formName) {
      let self = this
      self.$refs[formName].validate(async valid => {
        if (valid) {
          let trackmark = {
            id: self.frommodel.id,
            mark: self.frommodel.mark.trim(),
            name: self.frommodel.name.trim(),
            firstModule: self.frommodel.firstModule,
            secondModule: self.frommodel.secondModule,
            trackType: self.trackType,
            scope: self.frommodel.scope,
            projects: self.frommodel.projects || [],
          }
          if (trackmark.scope == 'COMMON') {
            trackmark.projects = []
          }
          this.$confirm(`修改该埋点配置，将会影响埋点数据统计，是否继续？`, '提示', {
            confirmButtonText: '确定',
            cancelButtonText: '取消',
            showClose: false,
            closeOnClickModal: false,
            type: 'warning',
          })
            .then(async () => {
              await updatetrackmark(trackmark)
              self.$message.success('保存成功！')
              self.handleClose()
              await self.onSearch()
            })
            .catch(() => {})
        } else {
          console.log('error submit!!')
          return false
        }
      })
    },
    changeScope() {
      if (this.frommodel.scope == 'COMMON') {
        this.showfirstModuleOptions = [...this.firstModuleOptions.filter(x => x.scope == 'COMMON')]
      } else {
        this.showfirstModuleOptions = [...this.firstModuleOptions]
      }
      if (this.frommodel.firstModule) {
        if (!this.showfirstModuleOptions.some(x => x.id == this.frommodel.firstModule)) {
          this.frommodel.firstModule = ''
          this.frommodel.secondModule = ''
        }
      }
      this.fromrules['projects'][0].required = this.frommodel.scope == 'CUSTOMIZED'
      this.$refs && this.$refs.mark && this.$refs['mark'].validate()
    },
  },
}
</script>
<style lang="scss" scoped>
.search-r {
  .el-cascader {
    margin-right: 20px;
  }
}
.custom_header {
  .el-form-item {
    margin-bottom: 22px;
  }
}
.toopltip {
  span {
    display: block;
    color: red;
    margin-bottom: 5px;
    i {
      margin-right: 5px;
    }
    &:last-child {
      margin-bottom: 20px;
    }
  }
}
.iconchakan {
  cursor: pointer;
  color: #409eff;
  margin-left: 5px;
}
</style>
