<template>
  <div class="track-rule">
    <el-form ref="ruleForm" :model="dialogForm" :rules="rules" status-icon>
      <el-form-item v-if="propdata.category == 'page'" class="mb10" label="圈选事件">
        <span>页面浏览</span>
      </el-form-item>
      <el-form-item label="第三方应用" v-if="thirdPartyAppID && thirdPartyAppsList.find(x => x.id == thirdPartyAppID)">
        <span>{{ thirdPartyAppsList.find(x => x.id == thirdPartyAppID).appName }}</span>
      </el-form-item>
      <el-form-item prop="name" label="页面名称">
        <el-input v-model="dialogForm.name" size="small" autocomplete="off" placeholder="如：团购详情"></el-input>
        <el-popover popper-class="wenhao-pop" placement="bottom-end" title="" width="550" trigger="hover">
          <template v-if="propdata.category == 'page'">
            <p>页面名称：即用访问C端页面的 “ 页面名称 ”</p>
            <p>
              命名规则：“ C端页面名称 " ，如：团购详情，商户列表
            </p>
            <p>
              若 " 页面名称 " 在C端不可见，则需要业务产品根据页面属性定义页面名称
            </p>
          </template>
          <template v-if="propdata.category == 'event'">
            <p>点击事件：即用户点击页面元素的动作名称</p>
            <p>
              命名规则： 页面（浮层 、弹框）名称-动作触发对象-点击 如：收银台弹窗-立即抢购按钮-点击
            </p>
          </template>
          <i slot="reference" class="wenhao iconfont iconwenhao4" />
        </el-popover>
      </el-form-item>
      <el-form-item prop="firstModule" label="一级功能模块">
        <el-select v-model="dialogForm.firstModule" @change="e => firstModuleChange(e)" size="small" filterable placeholder="请选择">
          <el-option v-for="item in firstModuleOptions" :key="item.id" :label="item.name" :value="item.id" />
        </el-select>
        <el-popover popper-class="wenhao-pop" placement="bottom-end" title="" width="550" trigger="hover">
          <p>一级功能模块：即页面所属功能模块，如团购、电商、车场等，必填；</p>
          <p>
            若页面所属功能模块需要新增、变更或删除，请在 “ 埋点管理_页面功能模块 ” 维护。
          </p>
          <i slot="reference" class="wenhao iconfont iconwenhao4" />
        </el-popover>
      </el-form-item>
      <el-form-item class="mb10" label="二级功能模块">
        <el-select v-model="dialogForm.secondModule" size="small" filterable clearable placeholder="请选择">
          <el-option v-for="item in secondModuleOptions" :key="item.id" :label="item.name" :value="item.id" />
        </el-select>
        <el-popover popper-class="wenhao-pop" placement="bottom-end" title="" width="550" trigger="hover">
          <p>二级功能模块：适用于存在更多细分业务的功能模块，方便埋点数据统计，非必填；</p>
          <p>
            若页面所属功能模块需要新增、变更或删除，请在 “ 埋点管理_页面功能模块 ” 维护。
          </p>
          <i slot="reference" class="wenhao iconfont iconwenhao4" />
        </el-popover>
      </el-form-item>
      <el-form-item class="mb10" :label="trackUsrInfo.dataSource == 'web' ? '域名' : 'APP ID'">
        <span> {{ dialogForm.pageSelectionRule.domain }}</span>
      </el-form-item>
      <el-form-item class="mb10" label="路径">
        <span> {{ pathName }}</span>
      </el-form-item>
      <el-form-item prop="pageSelectionRule" label="页面标识定义">
        <div class="match-box">
          <div class="match-list">
            <div class="match-item" v-for="(m, midx) in dialogForm.pageSelectionRule.path" :key="midx">
              <span class="match-name">{{ m.segment }}</span>
              <el-select v-model="m.matchMode" size="small">
                <el-option label="精准匹配" value="Accurate"></el-option>
                <el-option label="模糊匹配" value="Fuzzy"></el-option>
              </el-select>
            </div>
          </div>
          <div class="else-btn" v-if="(querysList && querysList.length) || hashVal">
            <el-checkbox v-model="elseBtnChecked" @change="changeElseBtn">其它限定条件</el-checkbox>
          </div>
          <div class="check-list" v-if="elseBtnChecked">
            <template v-if="querysList && querysList.length">
              <h3>查询参数（query）</h3>
              <el-checkbox-group v-model="dialogForm.pageSelectionRule.query">
                <el-checkbox v-for="(m, midx) in querysList" :label="m" :value="m" :key="midx"> </el-checkbox>
              </el-checkbox-group>
            </template>
            <template v-if="hashVal">
              <h3>片段（fragment）</h3>
              <el-checkbox v-model="hashChecked" :label="hashVal" :value="hashVal"> </el-checkbox>
            </template>
          </div>
        </div>
      </el-form-item>
    </el-form>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import { getModuleoptions } from '@/api/trackApi'

export default {
  name: 'rightcircle',
  props: ['isproplist', 'propdata', 'firstModuleOptions', 'propForm', 'thirdPartyAppsList'],
  data() {
    return {
      secondModuleOptions: [],
      dialogForm: {},
      querysList: [],
      hashChecked: false,
      hashVal: '',
      pathName: '',
      elseBtnChecked: false,
      thirdPartyAppID: '',

      rules: {
        name: [{ required: true, message: '页面名称不能为空', trigger: 'blur' }],
        firstModule: [{ required: true, message: '一级功能模块不能为空', trigger: 'blur' }],
        pageSelectionRule: [{ required: true, trigger: 'blur' }],
      },
    }
  },
  computed: {
    ...mapState({
      trackUsrInfo: state => state.trackUsrInfo,
    }),
  },
  components: {},
  async created() {
    this.thirdPartyAppID = this.propdata?.thirdPartyAppID || this.propdata?.origin?.properties?.app_id
    this.initFrom()
  },
  methods: {
    initFrom() {
      const pageSelectionRule = this.isproplist
        ? this.propForm.pageSelectionRule
        : this.propdata.defaultSelectionRule.pageSelectionRule || this.propForm.pageSelectionRule

      const defaultpath = pageSelectionRule.path
      this.pathName = '/' + defaultpath.map(x => x.segment).join('/')
      const hostname = pageSelectionRule.domain
      const pathRule = pageSelectionRule.path

      this.querysList = pageSelectionRule.query || []
      this.hashVal = pageSelectionRule.hash

      this.dialogForm = {
        id: this.propForm?.id || '',
        name: this.propForm?.name || '',
        firstModule: this.propForm?.firstModule || '',
        secondModule: this.propForm?.secondModule || '',
        trackType: this.propForm?.trackType || this.propdata.category,
        pageSelectionRule: _.cloneDeep(this.propForm?.pageSelectionRule) || {
          domain: hostname, //域名
          path: pathRule || [],
          query: [], //路径部分
          hash: '', //hash
          exampleUrl: this.propdata.mark, //exampleUrl
        },
      }

      if (this.dialogForm.firstModule) {
        this.firstModuleChange(this.dialogForm.firstModule)
      }
      if (this.dialogForm.pageSelectionRule.query.length) {
        this.elseBtnChecked = true
      }
      if (this.dialogForm.pageSelectionRule.hash) {
        this.hashChecked = true
      }
    },
    changeElseBtn() {
      if (!this.elseBtnChecked) {
        this.dialogForm.pageSelectionRule.query = []
        this.hashChecked = false
      } else {
        this.dialogForm.pageSelectionRule.query = _.cloneDeep(this.querysList)
        this.hashChecked = true
      }
    },
    async firstModuleChange(parentId) {
      let res = await getModuleoptions(parentId)
      this.secondModuleOptions = res.data
    },
    cancel() {
      this.$emit('cancel')
    },
    async submitForm() {
      const _this = this
      let form = ''
      if (this.hashChecked) {
        _this.dialogForm.pageSelectionRule.hash = this.hashVal
      }
      if (this.thirdPartyAppID) {
        _this.dialogForm.thirdPartyAppID = this.thirdPartyAppID
      }
      await this.$refs['ruleForm'].validate(valid => {
        if (valid) {
          form = _this.dialogForm
          return _this.dialogForm
        } else {
          console.log('error submit!!')
          return false
        }
      })
      return form
    },
    async save() {},
  },
  mounted() {},
}
</script>

<style lang="scss">
.track-rule {
  height: 100%;
  .el-form {
    max-height: 100%;
    overflow: auto;
  }
  .el-form-item {
    display: flex;
    margin-bottom: 20px;
    line-height: 32px;
    &.mb10 {
      margin-bottom: 10px;
      span {
        color: #7b829e;
      }
    }
    > label {
      display: inline-block;
      flex-shrink: 0;
      width: 120px;
      text-align: right;
      line-height: 32px;
    }
    .el-form-item__content {
      flex: 1;
      display: flex;
      i {
        margin-left: 10px;
        color: #999;
        cursor: pointer;
      }
      .el-select {
        flex: 1;
      }
      h3 {
        font-weight: normal;
      }
    }
  }
  .match-list {
    .match-item {
      display: flex;
      margin-bottom: 10px;
      > .el-input {
        width: 160px;
        margin-right: 10px;
      }
      .match-name {
        width: 180px;
        height: 32px;
        margin-right: 10px;
        text-align: left;
        padding-left: 10px;
        border-radius: 4px !important;
        border: 1px solid rgb(220, 223, 230) !important;
        color: #333 !important;
        background: #f2f2f2;
      }
      .el-select {
        width: 140px;
      }
    }
  }
  .else-btn {
    .el-checkbox {
      margin-right: 8px;
    }
  }
  .check-list {
    margin-left: 15px;
    .el-checkbox {
      display: block;
      .el-checkbox__input {
        vertical-align: top;
        margin-top: 10px;
      }
      .el-checkbox__label {
        max-width: 300px;
        padding-left: 8px;
        white-space: normal;
        word-wrap: break-word;
      }
    }
  }
  .dis-name {
    width: 100%;
    height: 32px;
    margin-right: 10px;
    text-align: left;
    padding-left: 10px;
    border-radius: 4px !important;
    border: 1px solid rgb(220, 223, 230) !important;
    color: #333 !important;
    background: #f2f2f2;
  }
}
</style>
