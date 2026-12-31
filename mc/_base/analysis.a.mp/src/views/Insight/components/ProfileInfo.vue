<template>
  <div class="portrait">
    <div class="portrait-head">
      <h3>画像信息</h3>
      <div class="head-r" v-if="!isEmpty">
        <el-checkbox v-model="enableTGI" @change="changeTGL"></el-checkbox>
        <span>
          查看TGL
          <el-popover popper-class="wenhao-pop" placement="top-start" title="" width="550" trigger="hover">
            <div style="font-size: 12px;">TGI：Target Group Index（目标群体指数）</div>
            <div style="font-size: 12px;">
              TGI=[「目标用户群」中某一特征的总用户数在「目标用户群」总用户数的占比
              /「全量用户」中具有该特征的总用户数在「全量用户」总用户数的占比]*标准数100（四舍五入取整）
            </div>
            <div style="font-size: 12px;">
              TGI指数大于100，则说明该特征用户倾向较强（和平均相比）；小于100，则说明该类用户相关倾向较弱（和平均相比）；而等于100则表示在平均水平
            </div>
            <i class="wenhao iconfont iconwenhao4" style="margin-left: 5px;" slot="reference"></i>
          </el-popover>
        </span>
        <el-button class="contrastbtn" @click="addAontrast" size="small" round>添加卡片</el-button>
        <el-button class="contrastbtn" @click="dialogSwitchTemplate = true" size="small" round>切换模板</el-button>
      </div>
    </div>
    <div class="portrait-main" v-show="isEmpty && isInitOk">
      <SwitchList
        ref="SwitchTemplateRef"
        templateType="empty"
        :templateList="templateList"
        @changeTemplate="item => changeTemplate(item, 'template')"
        @changeCard="item => changeCard(item, 'addcard')"
      />
    </div>
    <div class="portrait-main" v-show="!isEmpty">
      <portraitAnalysis ::key="portraitAnalysisKey" ref="portraitAnalysisRef" :selectionDetail="detail" />
    </div>

    <!-- 切换模板 -->
    <el-dialog class="thmemBottomMenu" title="切换模板" :visible.sync="dialogSwitchTemplate" width="60%">
      <SwitchList :templateList="templateList" @changeTemplate="item => changeTemplate(item, 'template')" />
    </el-dialog>
    <!-- 添加卡片 -->
    <addProfileInfo
      v-if="dialogProfileInfo"
      :propDialogVisible="dialogProfileInfo"
      @changeCard="item => changeCard(item, 'addcard')"
      @close="dialogProfileInfo = false"
    />
  </div>
</template>
<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import Scheduler from '@/script/global/Scheduler.js'
import SwitchList from './switch/SwitchList.vue'
import addProfileInfo from './switch/addProfileInfo.vue'
import portraitAnalysis from './portraitAnalysis.vue'
import { getCdpInsightTemplate } from '@/api/cdpapi'

// 每次添加卡片或者选择模板 changeTemplate 新的卡片得到定义 => 请求数据 => 拼装chartData => 渲染。

export default {
  props: ['detail'],
  data() {
    return {
      enableTGI: false,
      dialogSwitchTemplate: false,
      dialogProfileInfo: false,
      isEmpty: true,
      isInitOk: false,
      portraitAnalysisKey: 0,
      templateList: [],
    }
  },
  components: { SwitchList, addProfileInfo, portraitAnalysis },
  watch: {
    'detail.targets.length': function(newLen, oldLen) {
      // if ((newLen > oldLen && newLen == 2) || (newLen == 1 && oldLen == 2) || newLen > 2) {
      const bookmarks =
        this.$refs['portraitAnalysisRef'] &&
        this.$refs['portraitAnalysisRef'].cardList.map(x => {
          return {
            id: x.id,
            name: x.name || x.nameCN,
            category: x.category,
            definition: JSON.stringify(x.definition),
          }
        })
      this.detail.bookmarks = _.cloneDeep(bookmarks)
      this.portraitAnalysisKey++
      this.$refs['portraitAnalysisRef'].clearCard()
      this.startInitCard()
      // }
    },
  },
  computed: {
    ...mapState({}),
  },
  async created() {
    this.enableTGI = (this.detail && this.detail.enableTGI) || false

    this.startInitCard()
    const res = await getCdpInsightTemplate()
    this.templateList = res.data || []

    this.isInitTemplate()
  },
  methods: {
    startInitCard() {
      if (this.detail && this.detail.bookmarks && this.detail.bookmarks.length) {
        this.isEmpty = false
        this.detail.bookmarks.forEach(x => {
          if (typeof x.definition !== 'object') {
            x.definition = JSON.parse(x.definition)
          }
          this.changeCard(x, 'addcard')
        })
      }
    },
    isInitTemplate() {
      // 人数跳转过来的 初始默认渲染第一个模板
      if (this.detail && !this.detail.bookmarks.length && this.detail.targets && this.detail.targets.length == 1 && !this.detail.targets[0].name) {
        this.$refs['SwitchTemplateRef'].save(this.templateList[0])
      } else {
        this.isInitOk = true
      }
    },
    addAontrast() {
      this.dialogProfileInfo = true
    },
    changeTemplate(bookmarks) {
      this.isEmpty = false
      this.dialogSwitchTemplate = false
      bookmarks.forEach(x => {
        const definition = JSON.parse(x.definition)
        const newItem = {
          actor: 'user',
          category: x.category,
          content: x.content,
          nameCN: x.name,
          definition,
        }
        this.$refs['portraitAnalysisRef'].addCard({ item: newItem, type: 'addcard' })
      })
    },
    changeCard(item, type) {
      this.isEmpty = false
      this.dialogSwitchTemplate = false
      setTimeout(() => {
        this.$refs['portraitAnalysisRef'].addCard({ item, type })
      }, 100)
    },
    changeTGL() {
      this.$refs['portraitAnalysisRef'].changeTGL(this.enableTGI)
    },

    exportParams() {
      // const bookmarks = this.detail.bookmarks.map(x => {
      //   return {
      //     name: x.name,
      //     category: x.category,
      //     position: x.position,
      //     definition: JSON.stringify(x.definition),
      //   }
      // })
      const bookmarks = this.$refs['portraitAnalysisRef'] && this.$refs['portraitAnalysisRef'].getCardBookmark()
      if (!bookmarks) {
        this.$message.error('画像信息不能为空')
        return
      }
      return { bookmarks, enableTGI: this.enableTGI }
    },
  },
  mounted() {
    const _this = this
    _this.Event.$on('clear-card-list', () => {
      _this.$refs['portraitAnalysisRef'].clearCard()
      _this.portraitAnalysisKey++
    })
  },
  destroyed() {
    this.Event.$off('clear-card-list')
  },
}
</script>

<style lang="scss" scoped>
.portrait-main {
  display: flex;
  .item {
    min-width: 200px;
    min-height: 200px;
    margin: 8px;
    padding: 10px;
    border: 1px solid #ecf0f9;
    border-radius: 6px;
    display: flex;
    justify-content: space-between;
  }
}
</style>
