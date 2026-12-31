<template>
  <div class="home customattributeedit">
    <div class="home-top dis_flex" :style="{ width: closeLeft ? 'calc(100% - 0px)' : 'calc(100% - 0px)' }">
      <h2>自定义属性</h2>
      <div class="btns dis_flex">
        <el-popover popper-class="save-popper" width="400" trigger="manual" placement="bottom-end" v-model="visible">
          <div class="popover-title">保存</div>
          <div class="popover-content">
            <el-input
              :rows="6"
              size="small"
              type="textarea"
              class="textarea"
              maxlength="100"
              placeholder="可输入备注信息，100字以内"
              v-model="content"
            ></el-input>
            <div class="popover-btns">
              <el-button size="mini" round @click="visible = false">取消</el-button>
              <el-button size="mini" round @click="onSave" type="primary">确定</el-button>
            </div>
          </div>
          <el-button type="primary" size="small" slot="reference" @click="visible = true">保存</el-button>
        </el-popover>
      </div>
    </div>
    <div class="page-body">
      <!-- 属性定义 -->
      <attribute ref="attributeref" v-if="metadata && isparam" :paramdata="paramdata" />
      <!-- 执行时间 -->
      <!-- <plan /> -->
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import _ from 'lodash'
import attribute from './components/attribute.vue'
import plan from './components/plan.vue'
import { getFeatureMetadata, postFeature, putFeature, getFeature } from '@/api/userport'

export default {
  name: 'customattributelist',
  data() {
    return {
      visible: false,
      content: '',
      metadata: null,
      paramdata: null,
      isparam: false,
    }
  },
  components: { attribute, plan },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
      featureMeta: state => state.featureMeta,
    }),
  },
  async created() {
    if (this.featureMeta) {
      this.metadata = this.featureMeta
    } else if (!this.featureMeta) {
      let metadata = await getFeatureMetadata()
      this.$store.commit('setfeatureMeta', metadata.data)
      this.metadata = metadata.data
    }

    const attributeID = this.$route.params.attributeID
    if (attributeID) {
      const res = await getFeature(attributeID)
      this.initparam(res.data)
      this.isparam = true
    } else {
      this.isparam = true
    }
  },
  methods: {
    initparam(item) {
      this.paramdata = item
      this.content = this.paramdata.content
    },
    async onSave() {
      if (this.paramdata && this.paramdata.id) {
        this.$confirm(`修改自定义属性定义，将会影响已经生成用户自定义属性， 是否继续?`, '确认', {
          dangerouslyUseHTMLString: true,
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        }).then(async () => {
          const definition = this.$refs['attributeref'].exportParam()
          if (!definition) return
          let param = {
            content: this.content,
            definition,
          }
          param.id = this.paramdata.id
          let res = await putFeature(param)
          this.$router.push({ path: `${BI_config.analysisProxy}/feature/list/${this.$route.params.projectID}` })
        })
      } else {
        const definition = this.$refs['attributeref'].exportParam()
        if (!definition) return
        let param = {
          content: this.content,
          definition,
        }
        const res = await postFeature(param)
        this.$router.push({ path: `${BI_config.analysisProxy}/feature/list/${this.$route.params.projectID}` })
      }
    },
  },
  mounted() {
    const _this = this
  },
}
</script>

<style lang="scss" scoped>
.home {
  background: #fff;
  border-radius: 10px;
  width: calc(100% - 40px) !important;
  position: relative;
  margin: 0 20px;
  .home-top {
    border-radius: 10px 10px 0 0;
  }
}
.customattributeedit {
  height: 100%;
  min-height: 100%;
}
.page-body {
  height: 100%;
  padding: 60px 0 20px;
  border-top: 1px solid #e8ecf6;
  border-bottom: 1px solid #e8ecf6;
}
</style>
