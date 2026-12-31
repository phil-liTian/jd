<template>
  <div class="app-main" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>已圈选列表</h1>
      </div>
      <div class="page-main">
        <el-tabs v-model="trackType" @tab-click="marktypeChange">
          <el-tab-pane label="页面浏览" name="Page" />
          <el-tab-pane label="元素点击" name="Action" />
        </el-tabs>
        <div>
          <div class="page-search">
            <div class="search-r">
              <el-select v-model="searchParam.thirdPartyAppID" @change="onSearch">
                <el-option v-for="item in thirdPartyAppsList" :label="item.appName" :value="item.id"> </el-option>
              </el-select>
              <el-cascader
                :options="options"
                @change="onSearch"
                v-model="searchParam.filterModules"
                filterable
                :props="{ checkStrictly: true }"
                size="large"
                placeholder="功能模块"
                clearable
              ></el-cascader>
              <el-input
                class="input_round"
                v-model="searchParam.keyword"
                size="large"
                clearable
                prefix-icon="el-icon-search"
                @input="onSearch"
                placeholder="请输入关键字"
              />
            </div>
          </div>

          <el-table :key="tablekey" :data="tableData" border style="width: 100%" :max-height="maxHeight">
            <el-table-column :label="'第三方应用'" prop="thirdPartyAppID">
              <template slot-scope="scope">
                <span v-if="scope.row.thirdPartyAppID">{{ thirdPartyAppsList.find(x => x.id == scope.row.thirdPartyAppID)?.appName }}</span>
              </template>
            </el-table-column>
            <el-table-column :label="trackType == 'Page' ? '页面标识' : '动作标识'" prop="mark" />
            <el-table-column :label="trackType == 'Page' ? '页面名称' : '点击事件'" prop="name" />

            <el-table-column label="所属一级功能模块" width="145" prop="firstModuleName" />
            <el-table-column label="所属二级功能模块" width="145" prop="secondModuleName" />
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
                <el-button type="text" style="cursor: pointer;" v-if="$commJs._point('后台_埋点管理_埋点列表_编辑')" @click="editmark(scope.row)"
                  >编辑</el-button
                >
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
        <pageRule
          ref="pageruleRef"
          v-if="trackType == 'Page'"
          trackType="Page"
          :isproplist="true"
          :propdata="editInfo"
          :firstModuleOptions="firstModuleOptions"
          :thirdPartyAppsList="thirdPartyAppsList"
        />
        <eventRule
          ref="eventruleRef"
          v-if="trackType == 'Action'"
          trackType="Action"
          :isproplist="true"
          :propdata="editInfo"
          :firstModuleOptions="firstModuleOptions"
          :thirdPartyAppsList="thirdPartyAppsList"
        />
        <div slot="footer" class="dialog-footer">
          <el-button size="small" @click="handleClose">取 消</el-button>
          <el-button type="primary" size="small" @click="submit">保 存</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import { getTrackMarks, getModuleoptions, putPageTrackMark, putEventTrackMark, deletetrackmark, getModuleCascaderOptions } from '@/api/trackApi'
import eventRule from '../CircleSelect/eventRule.vue'
import pageRule from '../CircleSelect/pageRule.vue'
import { getThirdPartyApps } from '@/api/thirdPartyApi'

export default {
  name: 'TrackMarks',
  components: {
    // addProjects,
    eventRule,
    pageRule,
  },
  data() {
    let vm = this
    return {
      trackType: 'Page',
      loading: false,
      loadingText: '',
      tableData: [],
      projectJson: {},
      searchParam: {
        keyword: '',
        thirdPartyAppID: '',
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
      editInfo: '',
      frommodel: {
        id: '',
        visible: false,
        trackType: '',
        mark: '',
        name: '',
        firstModule: '',
        secondModule: '',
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
      },
      loadpage: 1,
      showlist: [],
      thirdPartyAppsList: [],

      maxHeight: 0,
    }
  },
  async created() {
    this.loadUserIdentityTypes()
    this.paging.size = this.paging.sizes[0]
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
      if (this.searchParam.thirdPartyAppID) {
        param.thirdPartyAppID = this.searchParam.thirdPartyAppID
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
      this.editInfo = row
      this.frommodel.id = row.id
      this.frommodel = Object.assign(this.frommodel, row)
      this.frommodel.trackType = row.trackType == 'Page' ? '页面埋点' : '动作埋点'
      this.frommodel.firstModule = this.frommodel.firstModule || null
      if (row.firstModule) {
        await this.getSecondModuleoptions(row.firstModule)
      }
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

    handleClose() {
      this.frommodel = {
        id: '',
        visible: false,
        mark: '',
        name: '',
        firstModule: '',
        secondModule: '',
      }
      this.secondModuleOptions = []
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
      let pageItem = ''
      if (this.trackType == 'Page') {
        pageItem = await this.$refs['pageruleRef'].exportParam()
      } else {
        pageItem = await this.$refs['eventruleRef'].exportParam()
      }
      let trackmark = {
        id: self.frommodel.id,
        name: pageItem.name.trim(),
        firstModule: pageItem.firstModule,
        secondModule: pageItem.secondModule,
        pageSelectionRule: pageItem.pageSelectionRule,
        thirdPartyAppID: pageItem.thirdPartyAppID,
        //clickPosition 元素标识
      }
      //示例
      let example = {
        id: 'xx',
        name: 'xxxx',
        firstModule: 26,
        secondModule: 26001,
        pageSelectionRule: {
          domain: 'bi.mp-t.mallcoo.cn', //域名
          path: [
            {
              segment: 'analysis', //path部分
              matchMode: 'Accurate', //精准匹配
            },
            {
              segment: 'v3',
              matchMode: 'Accurate',
            },
            {
              segment: 'behavior',
              matchMode: 'Accurate',
            },
            {
              segment: '19',
              matchMode: 'Fuzzy', //模糊匹配
            },
          ],
          query: ['ptype=2', 'atype=1'], //路径部分
          hash: 'xxxxxxxxx', //hash
          example: 'https://bi.mp-t.mallcoo.cn/analysis/v3/behavior/19?ptype=2&atype=1#xxxxxxxxx $ xxxxxxxxx', //示例
        },
      }
      this.$confirm(`修改该埋点配置，将会影响埋点数据统计，是否继续？`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        showClose: false,
        closeOnClickModal: false,
        type: 'warning',
      })
        .then(async () => {
          if (self.trackType == 'Page') {
            await putPageTrackMark(trackmark)
          } else {
            await putEventTrackMark(trackmark)
          }
          self.$message.success('保存成功！')
          self.handleClose()
          await self.onSearch()
        })
        .catch(() => {
          console.log('error submit!!')
          return false
        })
    },
    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 320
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
.search-r {
  .el-cascader,
  .el-select {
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
