<template>
  <div class="click-rule">
    <div class="right-item">
      <label>圈选事件：</label>
      <span>元素点击</span>
    </div>
    <div class="right-item" v-if="thirdPartyAppID && thirdPartyAppsList.find(x => x.id == thirdPartyAppID)">
      <label><i class="red-icon">*</i>第三方应用：</label>
      <span>{{ thirdPartyAppsList.find(x => x.id == thirdPartyAppID).appName }}</span>
    </div>
    <div class="right-item">
      <label><i class="red-icon">*</i>点击事件：</label>
      <div class="label-r">
        <el-input size="small" v-model="formRuleData.name" placeholder="如：首页-头像-点击"></el-input>
        <el-popover popper-class="wenhao-pop" placement="bottom-end" title="" width="450" trigger="hover">
          <p>点击事件：即用户点击页面元素的动作名称</p>
          <p>
            命名规则： 页面（浮层 、弹框）名称-动作触发对象-点击 如：收银台弹窗-立即抢购按钮-点击
          </p>
          <i slot="reference" class="wenhao iconfont iconwenhao4" />
        </el-popover>
      </div>
    </div>
    <div class="right-item">
      <label><i class="red-icon">*</i>所在页面：</label>
      <div class="label-r">
        <template v-if="!dialogForm.name">
          <el-button type="text" @click="dialogVisible = true">+ 添加页面规则</el-button>
        </template>
        <template v-else>
          <span>{{ dialogForm.name }}</span>
          <i class="iconfont iconguanli iconshezhi" style="color: #409fff;" @click="edit"></i>
        </template>
      </div>
    </div>
    <div class="right-item">
      <label>元素标识：</label>
      <div class="label-r">
        <span class="dis-name">{{ clickPosition }}</span>
      </div>
    </div>

    <el-dialog title="圈选规则" :visible.sync="dialogVisible" :append-to-body="true" width="600px">
      <commonTrackRule
        v-if="dialogVisible"
        ref="commonTrackRuleRef"
        :isproplist="isproplist"
        :propdata="propdata"
        :firstModuleOptions="firstModuleOptions"
        :propForm="dialogForm"
        :thirdPartyAppsList="thirdPartyAppsList"
      />
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="submit">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import { getModuleoptions, getTrack, putPageTrackMark, postPageTrackMark } from '@/api/trackApi'
import commonTrackRule from './commonTrackRule.vue'

export default {
  name: 'eventRule',
  props: ['trackType', 'isproplist', 'propdata', 'firstModuleOptions', 'thirdPartyAppsList'],
  data() {
    return {
      secondModuleOptions: [],
      formRuleData: { name: '' },
      dialogVisible: false,
      dialogForm: {},
      clickPosition: '',
      thirdPartyAppID: '',
    }
  },
  computed: {
    ...mapState({
      trackUsrInfo: state => state.trackUsrInfo,
    }),
  },
  components: { commonTrackRule },
  async created() {
    this.thirdPartyAppID = this.propdata?.thirdPartyAppID || this.propdata?.origin?.properties?.app_id
    this.clickPosition = this.propdata.clickPosition || (this.propdata.defaultSelectionRule && this.propdata.defaultSelectionRule.clickPosition)
    // 如果有 rule, 为元素点击的埋点数据
    if (this.propdata.rule) {
      this.formRuleData = this.propdata.rule
    } else {
      this.$set(this.formRuleData, 'name', this.propdata.name || '')
    }

    // 如果有pageRuleID ,请求页面埋点
    if (this.isproplist && this.trackType == 'Page') {
      this.dialogForm = this.propdata
    } else if (this.propdata.pageRuleID) {
      getTrack({ id: this.propdata.pageRuleID }).then(v => {
        if (!this.trackType && v.data && v.data.name) {
          this.$set(this.formRuleData, 'name', v.data.name || '')
        }
        if (v.data && v.data.pageRuleID) {
          getTrack({ id: v.data.pageRuleID }).then(v2 => {
            this.dialogForm = v2.data
          })
        } else {
          this.dialogForm = v.data
        }
      })
    } else if (this.propdata.pageRule) {
      this.dialogForm = this.propdata.pageRule
    }
  },
  methods: {
    async firstModuleChange(parentId) {
      let res = await getModuleoptions(parentId)
      this.secondModuleOptions = res.data
    },
    cancel() {
      this.$emit('cancel')
    },
    edit() {
      this.dialogVisible = true
    },
    async submit() {
      const self = this
      let item = await this.$refs['commonTrackRuleRef'].submitForm()
      if (!item) return
      this.dialogForm = item
      this.dialogVisible = false

      item.thirdPartyAppID = this.thirdPartyAppID
      if (item.id) {
        await putPageTrackMark(item).then(v => {
          self.$message.success('保存成功！')
          this.$emit('submitPageTrack', { trackid: item.id, rule: { ...item, id: item.id } })
        })
      } else {
        await postPageTrackMark(item).then(v => {
          self.dialogForm.id = v.data
          self.$message.success('保存成功！')
          this.$emit('submitPageTrack', { trackid: v.data, rule: { ...item, id: v.data } })
        })
      }
    },
    async exportParam() {
      return {
        id: this.formRuleData.id,
        name: this.formRuleData.name,
        firstModule: this.dialogForm.firstModule,
        trackType: this.dialogForm.trackType || 'Page',
        clickPosition: this.clickPosition,
        pageRuleID: this.dialogForm.id,
        secondModule: this.dialogForm.secondModule,
        thirdPartyAppID: this.thirdPartyAppID,
      }
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.click-rule {
  .right-item {
    display: flex;
    margin-bottom: 10px;
    line-height: 32px;
    label {
      display: inline-block;
      flex-shrink: 0;
      width: 100px;
      text-align: right;
      margin-right: 10px;
      color: #244159;
      line-height: 32px;
      .red-icon {
        color: red;
        margin-right: 3px;
      }
    }
    span {
      color: #7b829e;
    }
    .label-r {
      flex: 1;
      display: flex;
      i {
        margin-left: 10px;
        color: #999;
        cursor: pointer;
      }
    }
    .el-select {
      flex: 1;
    }
    .dis-name {
      width: 100%;
      height: 32px;
      margin-right: 10px;
      text-align: left;
      padding-left: 10px;
      border-radius: 4px !important;
      border: 1px solid rgb(220, 223, 230) !important;
      color: #7b829e !important;
      background: #f2f2f2;
    }
  }
}
</style>
