<template>
  <div class="click-rule">
    <div class="right-item">
      <commonTrackRule
        v-if="isok"
        ref="commonTrackRuleRef"
        :isproplist="isproplist"
        :propdata="propdata"
        :firstModuleOptions="firstModuleOptions"
        :propForm="dialogForm"
        :thirdPartyAppsList="thirdPartyAppsList"
      />
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import { getModuleoptions, getTrack } from '@/api/trackApi'
import commonTrackRule from './commonTrackRule.vue'

export default {
  name: 'pageRule',
  props: ['isproplist', 'propdata', 'firstModuleOptions', 'thirdPartyAppsList'],
  data() {
    return {
      secondModuleOptions: [],
      dialogForm: {},
      isok: false,
    }
  },
  computed: {
    ...mapState({
      trackUsrInfo: state => state.trackUsrInfo,
    }),
  },
  components: { commonTrackRule },
  async created() {
    // 如果有 rule, 为元素点击的埋点数据
    // if (this.propdata.isConfigured && this.propdata.rule) {
    //   this.dialogForm = this.propdata.rule
    // }
    if (this.isproplist) {
      this.dialogForm = this.propdata
    }
    // 新增的圈选，如果只有id 没有 rule 则请求接口获取
    if (this.propdata.pageRuleID || this.propdata.rule) {
      getTrack({ id: this.propdata.pageRuleID || this.propdata.rule.id }).then(v => {
        this.dialogForm = v.data
        this.isok = true
      })
    } else {
      this.isok = true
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
    async exportParam() {
      let item = await this.$refs['commonTrackRuleRef'].submitForm()
      item.thirdPartyAppID = this.propdata?.origin?.properties?.app_id
      if (!item) return
      this.dialogForm = item
      return item
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.click-rule {
  height: calc(100% - 80px);
  .right-item {
    display: flex;
    margin-bottom: 10px;
    line-height: 32px;
    height: calc(100% - 10px);
    label {
      display: inline-block;
      flex-shrink: 0;
      width: 100px;
      text-align: right;
      margin-right: 10px;
      line-height: 32px;
      font-weight: bold;
      .red-icon {
        color: red;
        margin-right: 3px;
      }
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
  }
}
</style>
