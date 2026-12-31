<template>
  <div class="home">
    <div class="home-top dis_flex" style=" width:100%">
      <h2>创建分群</h2>
      <div class="btns dis_flex">
        <!--有 新建 或者 编辑 权限 -->
        <el-button v-if="$commonJs._point('BI_F1001') || $commonJs._point('BI_F1002')" type="primary" size="small" slot="reference" @click="save">
          保存
        </el-button>
      </div>
    </div>
    <div class="search-main">
      <div ref="segsearchref">
        <search
          v-if="metadata && isCompleted"
          ref="segmentref"
          :parameter="bookmarkRes"
          :basicinfors.sync="basicinfors"
          @onNameChanged="onNameChanged"
        ></search>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import BI_config from '@/utils/config'
import search from './search'
import chartbox from '@/components/chartBox'
import saveCard from '@/components/saveCard'

import { getSegmentMetadata } from '@/api/bi'
import { getCdpSegmentDetail, putCdpSegment, postCdpSegment } from '@/api/cdpapi'

export default {
  name: 'segment',
  components: { search, chartbox, saveCard },
  data() {
    return {
      isInit: false,
      metadata: null,
      cardinfo: {
        cardname: '创建分群',
        category: 'segment',
      },
      id: null,
      bookmarkRes: null,
      isCompleted: false,
      segmentParam: {
        content: '',
      },

      chartHeight: 0,
      uniqueID: '',
      basicinfors: {
        nameCN: '',
        content: '',
      },
      canAutoScroll: true,

      save: _.debounce(
        () => {
          this.onSave()
        },
        300,
        {
          trailing: true,
        }
      ),
    }
  },

  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      closeLeft: state => state.closeLeft,
      segmentMeta: state => state.segmentMeta,
      weathers: state => state.weathers,
      festivals: state => state.festivals,
      projectMalls: state => state.projectMalls,
      system: state => state.system,
    }),
  },
  async created() {
    this.$trackView({
      system: 'BI',
      module: '分析模型',
      pageName: this.$route.meta.name,
      path: this.$route.path,
    })
    this.init()
    if (!this.segmentMeta) {
      let metadata = await getSegmentMetadata()
      this.$store.commit('setsegmentMeta', metadata.data)
      this.metadata = metadata.data
    } else {
      this.metadata = this.segmentMeta
    }
  },
  methods: {
    async init() {
      this.id = this.$route.params.bookmarkId
      let hash = this.$route.hash
      this.canAutoScroll = !this.id && !hash

      if (this.id) {
        let response = await getCdpSegmentDetail(this.id)
        this.bookmarkRes = response.data
        this.basicinfors.nameCN = response.data.name
        this.basicinfors.content = response.data.content
      }

      this.isCompleted = true
    },
    onNameChanged() {},
    redirectToIndex() {
      setTimeout(() => {
        let customPage = this.$router.resolve({
          path: `${BI_config.analysisProxy}/segmentManage/list/${this.$route.params.projectID}?projectID=${this.$route.params.projectID}`,
        })
        location.href = customPage.href
      }, 500)
    },
    async onSave() {
      this.segmentParam.name = this.basicinfors.nameCN
      this.segmentParam.content = this.basicinfors.content
      if (!this.segmentParam.name) {
        this.$message.warning('请填写分群名称')
        return
      }

      let nameValidation = this.$commonJs.containsSpecialCharacters(this.segmentParam.name)
      if (!nameValidation.isValid) {
        this.$message.warning(`分群名称不能包含${nameValidation.pattern}等特殊符号`)
        return
      }

      let { segment, triggerRule } = this.$refs.segmentref.getSegment() || {}
      if (!segment) {
        this.$message.warning('配置规则不完整')
        return
      }
      this.segmentParam.actor = segment.category
      this.segmentParam.definition = segment
      this.segmentParam.source = 'Rule'
      this.segmentParam.triggerRule = triggerRule
      if (this.id) {
        this.segmentParam.id = this.id
      }

      if (this.segmentParam.id) {
        putCdpSegment(this.segmentParam).then(v => {
          this.$message.success('保存成功')
          this.redirectToIndex()
        })
      } else {
        postCdpSegment(this.segmentParam).then(v => {
          this.$message.success('保存成功')
          this.segmentParam.id = v.data
          this.redirectToIndex()
        })
      }
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.home {
  width: 100%;
  .search-main {
    border-radius: 10px;
    width: 100%;
    padding: 66px 20px 0 20px;
  }
  h2 {
    flex: 1;
  }
  .btns {
    span {
      cursor: pointer;
      color: #7b829e;
    }
    .el-button {
      margin-left: 15px;
      border-radius: 20px;
    }
  }
}
</style>
