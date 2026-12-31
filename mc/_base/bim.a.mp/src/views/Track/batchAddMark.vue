<template>
  <div class="batchadd" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="page-title">
      <h2>新增埋点</h2>
    </div>
    <div class="page-main" :style="{ height: page_height ? page_height + 'px' : '' }">
      <el-table :data="tableData" border ref="tableref" :max-height="table_height" style="width: 100%">
        <el-table-column type="index">
          <template slot-scope="scope">
            <div v-if="scope.row.addbtn">
              <el-button type="text" @click="addrow"><i class="el-icon-plus"></i></el-button>
            </div>
            <span v-else>{{ scope.$index + 1 }}</span>
          </template>
        </el-table-column>
        <el-table-column label="埋点类型" width="120" prop="scope">
          <template slot-scope="scope">
            <div v-if="!scope.row.addbtn">
              {{ trackType == 'page' ? '页面埋点' : '动作埋点' }}
            </div>
          </template>
        </el-table-column>
        <el-table-column :label="trackType == 'page' ? '页面类型' : '动作类型'" min-width="160" prop="scope">
          <template slot-scope="scope">
            <el-radio-group v-if="!scope.row.addbtn" v-model="scope.row.scope" @input="changeScope(scope.$index)">
              <el-radio label="COMMON">标准</el-radio>
              <el-radio label="CUSTOMIZED">定制</el-radio>
            </el-radio-group>
          </template>
        </el-table-column>
        <el-table-column :label="trackType == 'page' ? '页面标识' : '动作标识'" min-width="150">
          <template slot-scope="scope">
            <span v-if="!scope.row.addbtn" class="name_color">系统自动生成</span>
          </template>
        </el-table-column>
        <el-table-column prop="name" min-width="170">
          <template slot="header" slot-scope="scope">
            <span class="column_required">*</span><span>{{ trackType == 'page' ? '页面名称' : '点击事件' }}</span>
          </template>
          <template slot-scope="scope">
            <el-input
              size="small"
              v-if="!scope.row.addbtn"
              v-model="scope.row.name"
              :placeholder="trackType == 'page' ? 'C端页面名称+页，如：团购列表页' : '如：团购详情页-立即购买按钮-点击'"
            ></el-input>
          </template>
        </el-table-column>
        <el-table-column prop="firstModule" min-width="170">
          <template slot="header" slot-scope="scope"> <span class="column_required">*</span><span>所属一级功能模块</span> </template>
          <template slot-scope="scope">
            <el-select
              v-if="!scope.row.addbtn"
              v-model="scope.row.firstModule"
              @change="e => firstModuleChange(e, scope.$index)"
              style="width: 86%;"
              size="small"
              filterable
              placeholder="请选择"
            >
              <el-option v-for="item in scope.row.firstModuleOptions" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
          </template>
        </el-table-column>
        <el-table-column label="所属二级功能模块" prop="secondModule" min-width="170">
          <template slot-scope="scope">
            <el-select v-if="!scope.row.addbtn" v-model="scope.row.secondModule" style="width: 86%;" size="small" filterable clearable placeholder="请选择">
              <el-option v-for="item in scope.row.secondModuleOptions" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
          </template>
        </el-table-column>
        <el-table-column align="center" fixed="right" label="操作" width="100">
          <template slot-scope="scope">
            <el-button v-if="!scope.row.addbtn" type="text" style="cursor: pointer;" @click="delrow(scope.$index)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
      <div class="projects" v-if="ishowprojectBox">
        <div class="c_lable">
          <span class="column_required">*</span>适用项目：
          <span v-if="trackType == 'page'">批量添加的埋点，页面类型若存在 定制，则需要添加定制页面的适用项目 (标准页面默认适用所有项目)</span>
          <span v-if="trackType != 'page'">批量添加的埋点，动作类型若存在 定制，则需要添加定制动作的适用项目 (标准动作默认适用所有项目)</span>
        </div>
        <div class="c_project" :style="{ '--project_height': project_height }">
          <addProjects :projectids="selectedProjects" :projects="projects" :projectJson="projectJson" @addProject="addProject" @delProject="delProject" />
        </div>
      </div>
    </div>
    <div class="footerbtn">
      <el-button size="small" @click="back">取 消</el-button>
      <el-button type="primary" size="small" @click="save">保 存</el-button>
    </div>
  </div>
</template>
<script>
import BI_config from '@/utils/config'
import { getModuleoptions, getModuleCascaderOptions, batchaddtrackmark } from './../../api/trackApi'
import { getMpMalls } from './../../api/api'
import addProjects from './addProjects.vue'
export default {
  name: 'batch',
  components: {
    addProjects,
  },
  data() {
    return {
      trackType: 'Page',
      tableData: [],
      options: [],
      firstModuleOptions: [],
      secondModuleOptions: [],
      projectJson: {},
      selectedProjects: [],
      projects: [],
      project_height: '0px',
      page_height: 0,
      table_height: 500,
      loading: false,
      loadingText: '',
    }
  },
  computed: {
    ishowprojectBox: function() {
      return this.tableData.some(x => x.scope == 'CUSTOMIZED')
    },
  },
  watch: {
    ishowprojectBox: {
      handler(newV, oldV) {
        if (newV) {
          this.page_height = 0
          this.table_height = 500
        } else {
          this.page_height = window.innerHeight - 160
          this.table_height = window.innerHeight - 180
        }
        this.computedProjectBoxHeight()
      },
      deep: true,
      immediate: true,
    },
  },
  async created() {
    this.trackType = this.$route.params.trackType.toLowerCase()
    if (!['page', 'action'].includes(this.trackType)) {
      this.$router.push({ path: `${BI_config.manageProxy}/404` })
      return
    }
    this.loading = true
    await this.getProjects()
    await this.getFirstModuleoptions()
    await this.getModuleCascaderOptions()
    this.tableData.push({
      scope: 'COMMON',
      name: '',
      firstModule: '',
      secondModule: '',
      firstModuleOptions: [...this.firstModuleOptions],
      secondModuleOptions: [],
    })

    this.tableData.push({ addbtn: true })
    this.computedProjectBoxHeight()
    this.loading = false
  },
  methods: {
    back() {
      this.$router.push({ path: `${BI_config.manageProxy}/manage/track/marks` })
    },
    async save() {
      let list = this.tableData.filter(x => !x.addbtn)
      if (list.some(x => !x.name || x.name.trim().length == 0 || !x.firstModule)) {
        this.$message.error('保存失败! 埋点信息必填项未填写')
        return
      }
      if (this.ishowprojectBox) {
        if (this.selectedProjects.length == 0) {
          if (this.trackType == 'page') {
            this.$message.error('保存失败! 定制页面必须添加适用项目')
          } else {
            this.$message.error('保存失败! 定制动作必须添加适用项目')
          }
          return
        }
      }
      let data = {
        marks: list.map(x => ({ scope: x.scope, name: x.name, firstModule: x.firstModule, secondModule: x.secondModule, trackType: this.trackType })),
        projects: this.selectedProjects,
      }
      await batchaddtrackmark(data)
      console.log(data)
      this.back()
    },
    changeScope(index) {
      const item = this.tableData[index]
      item.firstModuleOptions.splice(0)
      if (item.scope == 'COMMON') {
        item.firstModuleOptions.push(...this.firstModuleOptions.filter(x => x.scope == 'COMMON'))
      } else {
        item.firstModuleOptions.push(...this.firstModuleOptions)
      }
      if (item.firstModule) {
        if (!item.firstModuleOptions.some(x => x.id == item.firstModule)) {
          item.firstModule = null
          item.secondModule = null
        }
      }
    },
    indexMethod(index) {
      return index + 1
    },
    async getModuleCascaderOptions() {
      let res = await getModuleCascaderOptions()
      this.options = res.data
    },

    async getFirstModuleoptions() {
      let res = await getModuleoptions(0)
      this.firstModuleOptions = res.data
    },

    async firstModuleChange(parentId, index) {
      const item = this.tableData[index]
      item.secondModule = null
      item.secondModuleOptions.splice(0)
      let res = await getModuleoptions(parentId)
      item.secondModuleOptions.push(...res.data)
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
      this.selectedProjects.splice(0)
      this.selectedProjects.push(...list)
    },
    delProject(i) {
      this.selectedProjects.splice(i, 1)
    },
    addrow() {
      let len = this.tableData.length
      if (len > 1) {
        let lastrow = this.tableData[len - 2]
        if (!lastrow.name || lastrow.name.trim().length == 0) {
          if (this.trackType == 'page') {
            this.$message.error('请输入页面名称！')
          } else {
            this.$message.error('请输入点击事件！')
          }
          return
        }
        let ismultName =
          this.tableData
            .filter(x => x.name)
            .map(x => x.name.trim())
            .filter(x => x == lastrow.name.trim()).length == 2
        if (ismultName) {
          if (this.trackType == 'page') {
            this.$message.error('页面名称重复输入！')
          } else {
            this.$message.error('点击事件重复输入！')
          }
          return
        }
        if (!lastrow.firstModule) {
          this.$message.error('请选择所属一级功能模块！')
          return
        }
      }

      this.tableData.splice(len - 1, 0, {
        scope: 'COMMON',
        name: '',
        firstModule: '',
        secondModule: '',
        firstModuleOptions: [...this.firstModuleOptions],
        secondModuleOptions: [],
      })
      this.computedProjectBoxHeight()
    },
    delrow(index) {
      this.tableData.splice(index, 1)
      this.computedProjectBoxHeight()
    },
    computedProjectBoxHeight() {
      let _this = this
      setTimeout(() => {
        const window_h = window.innerHeight
        const table_h = (_this.$refs && _this.$refs['tableref'] && _this.$refs['tableref'].$el && _this.$refs['tableref'].$el.clientHeight) || 0
        const height = window_h - table_h - 260
        _this.project_height = height > 100 ? height + 'px' : '100px'
      }, 1)
    },
  },
  mounted() {
    window.onresize = () => {
      this.computedProjectBoxHeight()
    }
  },
}
</script>
<style lang="scss" scoped>
.footerbtn {
  width: calc(100% - 280px);
  position: fixed;
  bottom: 0;
  z-index: 99;
  text-align: center;
  padding: 9px 5px;
  background-color: #fff;
  border-top: 1px solid rgba(170, 170, 170, 0.3);
  transition: bottom 0.3s ease 0s;
  box-shadow: 0 0 8px 0 rgb(136 152 170 / 15%);
}
.batchadd {
  .column_required {
    color: red;
    font-size: 15px;
    margin-right: 5px;
  }
  .name_color {
    color: #909399;
  }
  .projects {
    margin-top: 30px;
    .c_project {
      //height: 250px;
      height: var(--project_height);
      margin-top: 10px;
      border: 1px solid #ebeef5;
      padding: 12px 10px 0px 10px;
    }
  }
}
</style>
