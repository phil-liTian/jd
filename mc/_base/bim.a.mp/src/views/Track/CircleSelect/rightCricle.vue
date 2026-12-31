<template>
  <div class="right-circle">
    <div v-if="propdata" class="right-main">
      <pageRule
        ref="pageruleRef"
        v-if="propdata.category == 'page'"
        :propdata="propdata"
        :firstModuleOptions="firstModuleOptions"
        :thirdPartyAppsList="thirdPartyAppsList"
      />
      <eventRule
        ref="eventruleRef"
        v-if="propdata.category == 'event'"
        :propdata="propdata"
        :firstModuleOptions="firstModuleOptions"
        :thirdPartyAppsList="thirdPartyAppsList"
        @submitPageTrack="submitPageTrack"
      />

      <div class="foot-btns">
        <el-button size="default" @click="cancel">取 消</el-button>
        <el-button size="default" type="primary" @click="save">保 存</el-button>
      </div>
    </div>
    <div v-if="!propdata" class="empty">
      <img src="@/assets/images/empty.png" alt="" />
      <span>选择圈选事件进行定义</span>
    </div>
  </div>
</template>
<script>
import { mapState } from 'vuex'
import { getModuleoptions, postPageTrackMark, postEventTrackMark, putPageTrackMark, putEventTrackMark } from '@/api/trackApi'
import eventRule from './eventRule.vue'
import pageRule from './pageRule.vue'

export default {
  name: 'rightcircle',
  props: ['propdata', 'firstModuleOptions', 'thirdPartyAppsList'],
  data() {
    return {
      categoryTypes: {
        page: '页面浏览',
        event: '元素点击',
      },
      secondModuleOptions: [],
      formData: {},
    }
  },
  computed: {
    ...mapState({
      trackUsrInfo: state => state.trackUsrInfo,
    }),
  },
  components: { eventRule, pageRule },
  async created() {},
  methods: {
    async firstModuleChange(parentId) {
      let res = await getModuleoptions(parentId)
      this.secondModuleOptions = res.data
    },
    cancel() {
      this.$emit('cancel')
    },
    submitPageTrack({ trackid, rule }) {
      this.$emit('submitPageTrack', { trackid, pageRule: rule })
    },
    async save() {
      if (this.propdata.category == 'page') {
        const pageItem = await this.$refs['pageruleRef'].exportParam()
        if (!pageItem) return
        let trackid = ''
        if (pageItem.id) {
          trackid = pageItem.data
          await putPageTrackMark(pageItem).then(() => {
            this.$message.success('保存成功！')
            this.$emit('submit', { trackid, rule: { ...pageItem, id: trackid } })
          })
        } else {
          await postPageTrackMark(pageItem).then(v => {
            trackid = v.data
            this.$message.success('保存成功！')
            this.$emit('submit', { trackid, rule: { ...pageItem, id: trackid } })
          })
        }
        this.$emit('submit', trackid)
      } else {
        const eventItem = await this.$refs['eventruleRef'].exportParam()
        if (!eventItem) return
        let trackid = ''
        if (eventItem.id) {
          trackid = eventItem.data
          await putEventTrackMark(eventItem).then(() => {
            this.$message.success('保存成功！')
            this.$emit('submit', { trackid, rule: { ...eventItem, id: trackid } })
          })
        } else {
          await postEventTrackMark(eventItem).then(v => {
            trackid = v.data
            this.$message.success('保存成功！')
            this.$emit('submit', { trackid, rule: { ...eventItem, id: trackid } })
          })
        }
        this.$emit('submit', trackid)
      }
    },
  },
  mounted() {},
}
</script>
<style lang="scss" scoped>
.right-circle {
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  .right-main {
    width: 100%;
    height: 100%;
    position: relative;
    .right-item {
      display: flex;
      margin-bottom: 10px;
      line-height: 32px;
      label {
        display: inline-block;
        flex-shrink: 0;
        width: 120px;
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
    .foot-btns {
      position: absolute;
      right: 0;
      bottom: 30px;
    }
  }
  .empty {
    text-align: center;
    img {
      width: 200px;
      margin: 0 auto;
    }
    span {
      color: #999;
    }
  }
}
</style>
