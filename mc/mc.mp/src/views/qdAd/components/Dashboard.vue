<template>
  <div class="dashboard-container" v-if="checkViewPermission">
    <customTable ref="customTab" v-model="searchForm" :SearchFun="fetchData" :ResetFun="handleReset">
      <template #SearchContent>
        <el-form ref="searchForm" :model="searchForm" label-width="120px" size="large">
          <el-row :gutter="20">
            <el-col :span="8">
              <el-form-item label="日期范围">
                <date-range-picker ref="dateRangePicker" v-model="searchForm.dateRange" :show-quick-select="true"
                  default-type="week" @change="handleDateRangeChange" />
              </el-form-item>
            </el-col>
            <el-col :span="8" v-if="mode === 'admin'">
              <el-form-item label="项目">
                <select-project v-model="searchForm.project" @change-complete="handleProjectChange" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="小程序名称">
                <el-input v-model="searchForm.miniProgramName" placeholder="请输入小程序名称" clearable />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="小程序APPID">
                <el-input v-model="searchForm.appId" placeholder="请输入小程序APPID" clearable />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="广告类型">
                <el-select v-model="searchForm.adType" placeholder="请选择广告类型" clearable style="width: 100%">
                  <el-option v-for="item in adTypeOptions" :key="item.code" :label="item.name" :value="item.code" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="广告位code">
                <el-input v-model="searchForm.adCode" placeholder="请输入广告位code" clearable />
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
      </template>

      <template #ActionBtn>
        <el-button type="primary" icon="el-icon-download" @click="handleExport"
          v-if="checkExportPermission">导出</el-button>
      </template>

      <template #TableContent>
        <el-table-column prop="sharingDate" label="日期" width="120" />
        <el-table-column prop="MallID" label="项目ID" width="80" v-if="mode === 'admin'" />
        <el-table-column prop="mallName" label="项目名称" width="120" v-if="mode === 'admin'" />
        <el-table-column prop="miniProgramName" label="小程序名称" width="120" />
        <el-table-column prop="miniProgramAppId" label="小程序APPID" width="150" />
        <el-table-column prop="exposurePv" label="曝光PV" width="100" />
        <el-table-column prop="exposureUv" label="曝光UV" width="100" />
        <el-table-column prop="clickPv" label="点击PV" width="100" />
        <el-table-column v-if="mode === 'admin'" prop="projectSharingRatio" label="项目分成比例" width="120">
          <template slot-scope="scope">
            {{ scope.row.projectSharingRatio }}%
          </template>
        </el-table-column>
        <el-table-column prop="projectIncome" label="项目收益(元)" width="120" />
        <el-table-column prop="mallcooIncome"  v-if="mode === 'admin'" label="猫酷收益(元)" width="120" />
        <el-table-column prop="clickRate" label="点击率" width="100">
          <template slot-scope="scope">
            {{ scope.row.clickRate && (+scope.row.clickRate).toFixed(2) }}%
          </template>
        </el-table-column>
        <el-table-column prop="projectEcpm" label="项目eCPM" width="100" />
        <el-table-column prop="mallcooEcpm" v-if="mode === 'admin'" label="猫酷eCPM" width="100" />
        <el-table-column prop="type" label="广告类型" width="100">
          <template slot-scope="scope">
            {{ getAdTypeLabel(scope.row.type) }}
          </template>
        </el-table-column>
        <el-table-column prop="mediumName" label="媒体名称" width="120" />
        <el-table-column prop="advertName" label="广告名称" width="120" />
        <el-table-column prop="advertiseCode" label="广告位code" width="120" />
      </template>
    </customTable>
  </div>
</template>

<script>
import { dataBoardYyView, dataBoardProjectView, dataBoardYyExport, dataBoardProjectExport } from '@/api/qdAd'
import customTable from '@/components/customTableV2'
import DateRangePicker from '@/components/DateRangePicker'
import { getDateRangeParams } from '@/utils/dateRange'
import { mapGetters } from 'vuex'
import selectProject from '@/components/selectProject'
import { exportExcel } from '@/utils/excel'
export default {
  name: 'Dashboard',
  components: {
    customTable,
    selectProject,
    DateRangePicker
  },
  props: {
    mode: {
      type: String,
      default: 'admin', // 'admin' | 'project'
      validator: value => ['admin', 'project'].includes(value)
    },
    projectId: {
      type: [String, Number],
      default: null
    }
  },
  data() {
    return {
      loading: false,
      searchForm: {
        dateRange: [],
        project: '',
        mallName: '',
        mallId: '',
        miniProgramName: '',
        appId: '',
        adType: '',
        adCode: '',
        pageIndex: 1,
        pageSize: 10
      },

      adTypeMap: {} // 将从store获取的广告类型数据转换为map
    }
  },
  computed: {
    ...mapGetters('qdAd', ['adTypeOptions']),
    // 查看权限控制
    checkViewPermission() {
      if (this.mode === 'admin') {
        return this.checkPermission('AdvertiseYyDataBoardView')
      } else {
        return this.checkPermission('AdvertiseProjectDataBoardView')
      }
    },
    // 导出权限控制
    checkExportPermission() {
      if (this.mode === 'admin') {
        return this.checkPermission('AdvertiseYyDataBoardExport')
      } else {
        return this.checkPermission('AdvertiseProjectDataBoardExport')
      }
    }
  },

  async created() {
    await this.loadAdTypeOptions()
    this.initData()
  },
  methods: {

    handleProjectChange(data) {
      // 可以在这里进行额外的处理，比如更新查询参数
      this.searchForm.mallName = data.label
    },


    // 初始化数据
    initData() {
      // 时间范围由DateRangePicker组件自动初始化
    },

    // 处理时间范围变化
    handleDateRangeChange(dateRange) {
      // 时间范围变化已在组件内部处理，这里可以添加额外的逻辑
      console.log('时间范围已更新:', dateRange)
    },

    // 获取广告类型标签
    getAdTypeLabel(type) {
      return this.adTypeMap[type] || type
    },

    // 加载广告类型选项
    async loadAdTypeOptions() {
      try {
        // 从store获取广告类型数据
        const adTypeOptions = await this.$store.dispatch('qdAd/getAdTypeOptions')

        // 构建广告类型map用于标签显示
        this.adTypeMap = adTypeOptions.reduce((map, item) => {
          map[item.code] = item.name
          return map
        }, {})

        console.log('广告类型数据加载成功:', adTypeOptions)
      } catch (error) {
        console.error('加载广告类型数据失败:', error)
        // 如果加载失败，使用默认的硬编码数据
      }
    },

    // 统一构建查询参数
    buildSearchParams(searchData, includePagination = true) {
      // 统一处理时间参数
      const dateRangeParams = getDateRangeParams(searchData.dateRange, {
      })

      const params = {
        ...dateRangeParams, // 统一的时间参数
        mallName: this.mode === 'project' ? this.projectId : searchData.project,
        miniProgramName: searchData.miniProgramName,
        miniProgramAppId: searchData.appId,
        type: searchData.adType,
        advertiseCode: searchData.adCode
      }

      // 如果需要分页参数
      if (includePagination) {
        params.pageIndex = searchData.pageIndex || 1
        params.pageSize = searchData.pageSize || 10
      }

      // 移除空值参数
      Object.keys(params).forEach(key => {
        if (params[key] === '' || params[key] === null || params[key] === undefined) {
          delete params[key]
        }
      })

      return params
    },

    // 获取表格数据 - 适配customTableV2组件
    async fetchData(searchData) {
      const params = this.buildSearchParams(searchData, true)

      try {
        let response
        if (this.mode === 'admin') {
          response = await dataBoardYyView(params)
        } else {
          response = await dataBoardProjectView(params)
        }

        return response
      } catch (error) {
        this.$message.error('获取数据失败')
        return {
          m: 0,
          d: {
            data: [],
            totalCount: 0
          }
        }
      }
    },

    // 重置
    handleReset() {
      this.searchForm = {
        dateRange: [],
        project: '',
        miniProgramName: '',
        appId: '',
        adType: '',
        adCode: '',
        pageIndex: 1,
        pageSize: 10
      }
      // 重置时间范围选择器
      this.$refs.dateRangePicker && this.$refs.dateRangePicker.reset()
    },

    // 导出
    async handleExport() {
      try {
        const params = this.buildSearchParams(this.searchForm, false)

        let response
        if (this.mode === 'admin') {
          response = await dataBoardYyExport(params)
        } else {
          response = await dataBoardProjectExport(params)
        }

        // 处理文件流下载
        if (response && response instanceof Blob) {
          // 直接使用响应的Blob数据
          exportExcel(response, `广告数据导出_${new Date().getTime()}`)
          this.$message.success('导出成功')
        } else if (response && response.d) {
          // 如果后端返回的是标准响应格式
          if (response.d.bizCode === 1) {
            this.$message.success('导出成功，但没有数据')
          } else {
            this.$message.error(response.d.msg || '导出失败')
          }
        } else {
          this.$message.error('导出失败：无效的响应格式')
        }
      } catch (error) {
        this.$message.error('导出失败')
        console.error('导出失败:', error)
      }
    }
  }
}
</script>

<style lang="scss" scoped>
.dashboard-container {}

/* 修复浏览器缩放时 float 布局错位问题 */
.el-row{
  display: flex;
  flex-wrap: wrap;
}

/* 搜索表单容器样式 - 参考ReservationList.vue */
.filter-container {
  padding: 20px;
  border-radius: 4px;
  margin-bottom: 20px;

  .el-form-item__label {
    font-weight: 500;
    color: #606266;
  }
}

/* 操作按钮工具栏样式 */
.table-toolbar {
  margin-bottom: 20px;

  .el-button {
    margin-right: 10px;

    &:last-child {
      margin-right: 0;
    }
  }
}

/* 表格样式优化 - 参考ReservationList.vue */
.el-table {
  border: 1px solid #ebeef5;
  border-radius: 4px;

  th {
    background-color: #f5f7fa;
    color: #606266;
    font-weight: 600;
  }

  td {
    border-bottom: 1px solid #ebeef5;
  }
}

/* 响应式布局 */
@media screen and (max-width: 768px) {
  .el-col {
    margin-bottom: 10px;
  }
}
</style>