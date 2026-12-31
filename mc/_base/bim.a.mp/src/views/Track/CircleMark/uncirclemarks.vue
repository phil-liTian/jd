<template>
  <div class="app-main" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>未圈选列表</h1>
      </div>
      <div class="page-main ">
        <div class="page-search">
          <div class="search-r">
            <el-date-picker
              v-model="date"
              style="margin-right: 6px;"
              size="large"
              @change="onSearch"
              :clearable="false"
              value-format="yyyy-MM-dd"
              type="date"
              placeholder="选择日期"
            >
            </el-date-picker>
            <el-select v-model="trackType" style="margin-right: 6px;" size="large" @change="onSearch" clearable placeholder="埋点事件">
              <el-option key="Page" label="页面浏览" value="Page"> </el-option>
              <el-option key="Action" label="元素点击" value="Action"> </el-option>
            </el-select>
            <el-select v-model="trackMarkStatus" style="margin-right: 16px;" @change="onSearch" placeholder="配置状态" clearable size="large">
              <el-option key="Abnormal" label="标识未配置" value="Abnormal"> </el-option>
              <el-option key="Amended" label="标识已配置" value="Amended"> </el-option>
              <el-option key="Excluded" label="已排除" value="Excluded"> </el-option>
            </el-select>
            <el-input v-model="keyword" class="input_round" clearable size="large" prefix-icon="el-icon-search" @change="onSearch" placeholder="请输入关键字" />
          </div>
        </div>
        <el-table :data="tableData" border style="width: 100%">
          <!-- <el-table-column label="埋点来源" prop="dataSource">
            <template slot-scope="scope"> {{ scope.row.dataSource == 'web' ? 'Web页面' : scope.row.dataSource == 'mini' ? '微信小程序' : 'APP应用' }}</template>
          </el-table-column> -->
          <el-table-column :label="'第三方应用'" prop="thirdPartyAppID">
            <template slot-scope="scope">
              <span v-if="scope.row.thirdPartyAppID">{{ thirdPartyAppsList.find(x => x.id == scope.row.thirdPartyAppID)?.appName }}</span>
            </template>
          </el-table-column>
          <el-table-column label="页面路径" prop="path" min-width="200" />
          <!-- <el-table-column label="埋点标识" prop="mark" min-width="200" /> -->
          <el-table-column label="埋点事件" prop="trackType">
            <template slot-scope="scope"> {{ scope.row.trackType == 'Page' ? '页面浏览' : '元素点击' }} </template>
          </el-table-column>
          <el-table-column label="用户浏览/点击次数" prop="count" />
          <el-table-column label="配置状态" prop="markStatus">
            <template slot-scope="scope">
              <span v-if="scope.row.markStatus == 'Abnormal'">标识未配置</span>
              <span v-if="scope.row.markStatus == 'Excluded'">已排除</span>
              <span v-if="scope.row.markStatus == 'Amended'">标识已配置</span>
            </template>
          </el-table-column>
          <el-table-column label="采集日期" prop="date" />
          <el-table-column fixed="right" label="操作">
            <template slot-scope="scope">
              <div class="operation">
                <!-- <el-button type="text" v-if="scope.row.markStatus == 'Abnormal'" @click="onExclud(scope.row)">详情</el-button> -->
                <el-button type="text" v-if="scope.row.markStatus == 'Abnormal'" @click="onExclud(scope.row)">排除</el-button>
                <el-button type="text" v-if="scope.row.markStatus == 'Excluded'" @click="onRestore(scope.row)">还原</el-button>
                <el-button type="text" v-if="canUpdateStaticMark(scope.row)" @click="onAddMark(scope.row)">配置标识</el-button>
                <el-button type="text" v-if="scope.row.markStatus == 'Abnormal' && scope.row.markType == 'Dynamic'" @click="amendMark(scope.row)">
                  更新
                </el-button>
              </div>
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
      <el-dialog
        custom-class="custom_header"
        :close-on-click-modal="false"
        v-if="markModel.visible"
        :title="markModel.title"
        :visible.sync="markModel.visible"
        :before-close="handleClose"
        width="35%"
        class="el-dialog-mini"
      >
        <el-form ref="mark" :model="markModel" :rules="markRules" label-width="150px" status-icon>
          <el-form-item label="埋点类型：" prop="trackType">
            <span class="form-span">{{ markModel.trackType == 'Page' ? '页面浏览' : '元素点击' }}</span>
          </el-form-item>
          <el-form-item label="第三方应用" v-if="markModel && markModel.thirdPartyAppID && thirdPartyAppsList.find(x => x.id == markModel.thirdPartyAppID)">
            <span>{{ thirdPartyAppsList.find(x => x.id == markModel.thirdPartyAppID).appName }}</span>
          </el-form-item>
          <el-form-item v-if="markModel.trackType == 'Page'" label="页面标识：" prop="mark">
            <el-input disabled v-model="markModel.mark" size="small" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item v-if="markModel.trackType == 'Action'" label="动作标识：" prop="mark">
            <el-input disabled v-model="markModel.mark" size="small" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item v-if="markModel.trackType == 'Page'" label="页面名称：" prop="name">
            <el-input v-model="markModel.name" size="small" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item v-if="markModel.trackType == 'Action'" label="点击事件：" prop="name">
            <el-input v-model="markModel.name" size="small" clearable autocomplete="off" />
          </el-form-item>
          <el-form-item label="所属一级功能模块：" prop="firstModule">
            <el-select v-model="markModel.firstModule" style="width: 100%;" @change="e => firstModuleChange(e)" size="small" filterable placeholder="请选择">
              <el-option v-for="item in firstModuleOptions" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="所属二级功能模块：" prop="secondModule">
            <el-select v-model="markModel.secondModule" style="width: 100%;" size="small" filterable clearable placeholder="请选择">
              <el-option v-for="item in secondModuleOptions" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
          </el-form-item>
        </el-form>
        <div slot="footer" class="dialog-footer">
          <el-button size="small" round @click="handleClose">取 消</el-button>
          <el-button type="primary" size="small" round @click="submit()">保 存</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import moment from 'moment'
import { getModuleoptions, addtrackmark, getAbnormalStatistics, excludeMark, restoreMark, amendMark } from '@/api/trackApi'
import { getThirdPartyApps } from '@/api/thirdPartyApi'
export default {
  name: 'TrackErrorStatistics',
  components: {},
  data() {
    let vm = this
    return {
      loadingText: '',
      loading: false,
      tableData: [],
      date: '',
      trackType: '',
      trackMarkStatus: '',
      keyword: '',
      firstModuleOptions: [],
      secondModuleOptions: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      markModel: { visible: false, title: '', trackType: '', mark: '', name: '', firstModule: '', secondModule: '' },
      markRules: {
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
            trigger: 'blur',
          },
        ],
        firstModule: [{ required: true, message: '请选择所属一级功能模块', trigger: 'change' }],
      },

      thirdPartyAppsList: [],
    }
  },

  mounted() {},
  async created() {
    this.loadUserIdentityTypes()
    this.date = moment()
      .add('d', -1)
      .format('YYYY-MM-DD')
    this.paging.size = this.paging.sizes[0]
    this.keyword = this.$route.query.mark?.trim()
    await this.getFirstModuleoptions()
    this.onSearch()
  },

  methods: {
    async loadData() {
      let self = this
      self.loading = true
      let param = {
        timeRange: { start: moment(this.date).format('YYYY-MM-DD 00:00:00'), end: moment(this.date).format('YYYY-MM-DD 23:59:59') },
        trackType: self.trackType,
        markStatus: self.trackMarkStatus,
        keyword: self.keyword && self.keyword.trim(),
        paging: {
          index: self.paging.index - 1,
          size: self.paging.size,
        },
      }
      let res = await getAbnormalStatistics(param)
      self.tableData = res.data.list
      self.paging.total = res.data.paging.availCnt
      self.loading = false
    },

    onSearch() {
      this.paging.index = 1
      this.loadData()
    },

    async onExclud(row) {
      await excludeMark({ mark: row.mark })
      this.loadData()
    },

    async onRestore(row) {
      await restoreMark({ mark: row.mark })
      this.loadData()
    },

    async amendMark(row) {
      await amendMark({ mark: row.mark })
      this.loadData()
    },

    onAddMark(row) {
      Object.assign(this.markModel, row)
      this.markModel.visible = true
      this.markModel.title = row.trackType == 'Page' ? '配置页面浏览' : '配置元素点击'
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
      this.markModel.secondModule = null
      await this.getSecondModuleoptions(parentId)
    },

    async loadUserIdentityTypes() {
      try {
        let param = {
          keyword: '',
          pageIndex: 1,
          pageSize: 10000,
        }
        const res = await getThirdPartyApps(param)
        this.thirdPartyAppsList = res.data.list || []
      } catch (error) {
        console.error('加载用户标识类型失败', error)
      }
    },

    async submit() {
      let self = this
      self.$refs['mark'].validate(async valid => {
        if (valid) {
          let trackmark = {
            mark: self.markModel.mark.trim(),
            name: self.markModel.name.trim(),
            firstModule: self.markModel.firstModule,
            secondModule: self.markModel.secondModule,
            trackType: self.markModel.trackType,
            thirdPartyAppID: self.pageItem.thirdPartyAppID,
          }
          await addtrackmark(trackmark)
          self.$message.success('保存成功！')
          self.handleClose()
          self.onSearch()
        } else {
          console.log('error submit!!')
          return false
        }
      })
    },

    async submitComponentForm() {
      let self = this
      self.$refs['pageComponent'].validate(async valid => {
        if (valid) {
        } else {
          console.log('error submit!!')
          return false
        }
      })
    },

    handleClose() {
      this.markModel = { visible: false, title: '', trackType: '', mark: '', name: '', firstModule: '', secondModule: '' }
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

    canUpdateStaticMark(row) {
      if (row.markType != 'Static') return false
      if (!this.$commJs._point('后台_埋点管理_埋点列表_新增')) return false
      if (row.markStatus != 'Abnormal') return false

      return /^[\dA-Za-z\._\|\/]+$/.test(row.mark)
    },
  },
}
</script>

<style lang="scss" scoped>
.custom_header {
  .el-form-item {
    margin-bottom: 22px;
  }
}
.form-span {
  color: #7b829e;
}
</style>
