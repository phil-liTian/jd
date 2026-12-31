<template>
  <div class="circle-select app-main" v-loading.fullscreen.lock="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box circle-box">
      <div class="mg-tit-bar">
        <h1>模板管理</h1>
      </div>
      <div class="page-main">
        <div class="page-search">
          <div v-if="$commJs._point('BIM_F0023')" class="page-btn">
            <el-button type="primary" size="large" @click="addTemplate">+新建模板</el-button>
          </div>
          <div class="search-r">
            <el-input
              v-model="keyword"
              class="input_round"
              size="large"
              prefix-icon="el-icon-search"
              style="margin-right: 6px;"
              placeholder="请输入关键字"
              @input="keyWordsChange"
            />
            <el-select v-model="filterUsage" placeholder="请选择模板类型" size="large" style="margin-right: 6px;" clearable @change="usageChange">
              <el-option v-for="item in usages" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
            <el-select v-model="templateTypeValue" placeholder="请选择适用项目" style="margin-right: 6px;" size="large" @change="typeChange">
              <el-option v-for="item in templateTypes" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
            <el-select v-model="allStateValue" placeholder="全部状态" size="large" style="margin-right: 16px;" @change="stateChange">
              <el-option v-for="item in allStates" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
          </div>
        </div>
        <div class="page-main-table">
          <el-table v-if="maxHeight" :data="list" style="width: 100%" border :max-height="maxHeight">
            <el-table-column prop="id" label="模板ID" width="80">
              <template slot-scope="scope">
                <router-link v-if="$commJs._point('BIM_F0024')" :to="manageProxy + '/manage/template/addTemplate/' + scope.row.id">
                  <span style="color: #5F99FF;">{{ scope.row.id }}</span></router-link
                >
                <span class="link" v-else>{{ scope.row.id }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="code" label="模板Code" width="150" />
            <el-table-column prop="nameCN" label="中文名称" width="180" />
            <el-table-column prop="nameEN" label="英文名称" width="180" />
            <el-table-column prop="content" label="描述" />
            <el-table-column label="模板类型" width="100">
              <template slot-scope="scope">
                <span v-text="getUsage(scope.row.templateUsage)" />
              </template>
            </el-table-column>
            <el-table-column label="适用项目" width="100">
              <template slot-scope="scope">
                <span v-text="scope.row.templateType == 'Common' ? '所有项目' : '指定项目'" />
              </template>
            </el-table-column>
            <el-table-column prop="updateTime" label="更新时间" width="160" />
            <el-table-column prop="updater" label="更新人" width="120" />
            <el-table-column label="状态" width="80" fixed="right">
              <template slot-scope="scope">
                <span
                  :style="{ color: scope.row.templateState == 'Enabled' ? '#00BC8F' : '#DD4A3A' }"
                  v-text="scope.row.templateState == 'Enabled' ? '启用' : '禁用'"
                />
              </template>
            </el-table-column>
            <el-table-column label="操作" width="100" fixed="right">
              <template slot-scope="scope">
                <div class="operatbtns">
                  <el-button
                    v-if="scope.row.templateState == 'Disabled' && $commJs._point('BIM_F0026')"
                    type="text"
                    @click="enabelTemp(scope.row.id, scope.row.nameCN)"
                    >启用</el-button
                  >
                  <el-button
                    v-if="scope.row.templateState == 'Enabled' && $commJs._point('BIM_F0026')"
                    type="text"
                    @click="disableTemp(scope.row.id, scope.row.nameCN)"
                    >禁用</el-button
                  >
                  <el-button v-if="$commJs._point('BIM_F0025')" type="text" @click="deleteTemp(scope.row.id, scope.row.nameCN, scope.$index)">删除</el-button>
                </div>
              </template>
            </el-table-column>
          </el-table>
          <el-pagination
            v-if="paging"
            class="page-pagination"
            :current-page="paging.index + 1"
            :page-sizes="sizes"
            :page-size="paging.size"
            layout="total, sizes, prev, pager, next, jumper"
            :total="paging.availCnt"
            @size-change="onSizeChanged"
            @current-change="onPageChanged"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import BI_config from '@/utils/config'
import { postTemplateList, deleteTemplate, enableTemplate, disableTemplate } from '@/api/api'
import { templateUsages } from '../../datas/buildData'
export default {
  data() {
    return {
      keyword: '',
      filterUsage: '',
      usages: templateUsages,
      templateTypeValue: '',
      templateTypes: [
        {
          value: 0,
          label: '全部项目',
        },
        {
          value: 'Common',
          label: '所有项目',
        },
        {
          value: 'Custom',
          label: '指定项目',
        },
      ],
      allStateValue: '',
      allStates: [
        {
          value: 0,
          label: '全部状态',
        },
        {
          value: 'Enabled',
          label: '启用',
        },
        {
          value: 'Disabled',
          label: '禁用',
        },
      ],
      criteria: {
        keywords: '',
        templateType: 0,
        templateState: 0,
        paging: {},
        sorting: {},
      },
      list: null,
      paging: null,
      badges: null,
      sizes: [20, 50, 100],
      loading: false,
      manageProxy: BI_config.manageProxy,

      maxHeight: 0,
    }
  },
  async created() {
    this.loading = true
    this.criteria.paging = {
      size: this.sizes[0],
    }
    await this.getList()
    this.loading = false
  },
  methods: {
    async getList() {
      let result = await postTemplateList(this.criteria)
      this.list = result.data.list
      this.paging = result.data.paging
    },
    onSizeChanged(size) {
      this.criteria.paging.size = size
      this.getList()
    },
    onPageChanged(page) {
      this.criteria.paging.index = page - 1
      this.getList()
    },
    addTemplate() {
      this.$router.push({ path: `${BI_config.manageProxy}/manage/template/addTemplate`, query: {} })
    },
    handleSizeChange(val) {
      console.log(`每页 ${val} 条`)
    },
    handleCurrentChange(val) {
      console.log(`当前页: ${val}`)
    },
    enabelTemp(id) {
      enableTemplate(id).then(v => {
        let curList = this.list.filter(x => {
          return x.id == id
        })
        curList[0].templateState = 'Enabled'
      })
    },
    disableTemp(id, name) {
      this.$confirm(`即将禁用模板 ${name}, 是否继续?`, '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          this.$message({
            type: 'success',
            message: '禁用成功!',
          })
          disableTemplate(id).then(v => {
            let curList = this.list.filter(x => {
              return x.id == id
            })
            curList[0].templateState = 'Disabled'
          })
        })
        .catch(() => {})
    },
    deleteTemp(id, name, idx) {
      this.$confirm(`即将删除模板 ${name}, 删除后将会影响相应的数据卡片，是否继续?`, '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          this.$message({
            type: 'success',
            message: '删除成功!',
          })
          deleteTemplate(id)
          this.list.splice(idx, 1)
        })
        .catch(() => {})
    },
    keyWordsChange(val) {
      this.criteria.keywords = val
      this.getList()
    },
    typeChange(type) {
      this.criteria.templateType = type
      this.getList()
    },
    stateChange(state) {
      this.criteria.templateState = state
      this.getList()
    },
    getUsage(usage) {
      let name = ''
      switch (usage) {
        case 'Common':
          name = '定制'
          break
        case 'Path':
          name = '路径'
          break
        case 'Funnel':
          name = '漏斗'
          break
        case 'Scatter':
          name = '分布'
          break
        case 'Retention':
          name = '留存'
          break
        case 'Association':
          name = '关联'
          break
        case 'Offline':
          name = '异步数据'
          break
      }
      return name
    },
    usageChange(type) {
      this.criteria.templateUsage = type || 0
      this.getList()
    },

    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 265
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
.templateList {
  .page-main-table {
    .el-table {
      a {
        color: #3a8ee6;
      }
    }
  }
}
:deep(.el-button) {
  height: fit-content;
}
</style>
