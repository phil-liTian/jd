<template>
  <div class="card-ai" ref="airef">
    <el-popover trigger="click" :offset="40" :popper-class="'ai-popover'" width="400" placement="right-start" v-model="showAIPop" :close-on-click-modal="false">
      <div class="search-title">
        <img :src="aiImg" alt="" />
        <h3>智能分析</h3>
        <i class="iconfont iconguanbi" @click="showAIPop = false"></i>
      </div>
      <div class="assist-ai-temp" v-show="showAI">
        <aiTemp v-show="showAIPop" ref="aiTempRef" :showAIPop="showAIPop" :pageitem="pageitem" />
      </div>
      <el-button v-if="!initRowLens" slot="reference" size="mini" class="assist-ai-btn" @click.stop.native>
        <img :src="aiImg" alt="" /> <span>智能分析</span>
      </el-button>
    </el-popover>
    <el-tooltip v-if="initRowLens" effect="dark" content="当前卡片数据超过1000条，暂不支持AI智能分析" placement="top-start">
      <el-button size="mini" disabled class="assist-ai-btn assist-ai-btn-disabled">
        <i class="iconfont iconshezhi1" style="margin-right: 3px;font-size: 12px;"></i> <span>智能分析</span>
      </el-button>
    </el-tooltip>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import aiTemp from './aiTemp.vue'
/**
 * 查询
 */

export default {
  props: ['pageitem'],
  data() {
    this.aiImg = require('@/assets/images/ai/AIicon.png')
    return {
      showAI: true,
      showAIPop: false,
      step: 'step1',
    }
  },
  components: { aiTemp },
  computed: {
    initRowLens: function() {
      const chartList = this.pageitem.elements.filter(x => x.elementType == 'Chart')
      let lens = 0
      chartList.forEach(c => {
        if (c.chartdata && c.chartdata.searchCode == 'combination') {
          c.chartdata.reqObj.cardlist.forEach(x => {
            if (x.cardtype != 'word' && x.data && x.data.rows) {
              lens += x.data.rows.length
            }
          })
        } else {
          if (c.chartdata && c.chartdata.rawdata && c.chartdata.rawdata.rows) {
            lens += c.chartdata.rawdata.rows.length
          }
        }
      })
      return lens > 1000
    },
  },
  async created() {},
  methods: {
    init() {},
    switchAI() {
      this.showAI = !this.showAI
    },
  },
  mounted() {},
}
</script>

<style lang="scss">
@import '@/components2/AI/ai.scss';
</style>
<style lang="scss" scoped>
.card-ai {
  ::v-deep .assist-ai-btn {
    padding: 5px 7px;
    background: none;
    border-radius: 4px;
    > span {
      height: 100%;
      display: flex;
      align-items: center;
      img {
        width: 16px;
        height: 16px;
        margin-right: 2px;
      }
    }
  }
  ::v-deep .assist-ai-btn-disabled.is-disabled {
    > span {
      color: #adb5bd !important;
    }
  }
}
</style>
