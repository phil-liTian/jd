<template>
  <div class="card-ai" ref="airef">
    <el-popover trigger="click" :offset="40" :popper-class="'ai-popover'" width="400" placement="right-start" v-model="showAIPop" :close-on-click-modal="false">
      <div class="search-title">
        <img :src="aiImg" alt="" />
        <h3>智能分析</h3>
        <i class="iconfont iconguanbi" @click="showAIPop = false"></i>
      </div>
      <div class="assist-ai-temp" v-show="showAI">
        <aiTemp v-if="showAIPop" ref="aiTempRef" :bookmark="bookmark" :chartd="chartd" />
      </div>
      <el-button v-if="!initRowLens" slot="reference" size="mini" class="assist-ai-btn"> <img :src="aiImg" alt="" /> <span>智能分析</span> </el-button>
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
  props: ['bookmark', 'chartd'],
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
      if (this.chartd && this.chartd.searchCode == 'combination') {
        let lens = 0
        this.chartd.reqObj.cardlist.forEach(x => {
          if (x.cardtype != 'word' && x.data) {
            lens += x.data.rows.length
          }
        })
        return lens > 1000
      } else {
        return this.chartd.data && this.chartd.data.rows.length > 1000
      }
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
    height: 24px;
    border: none !important;
    padding: 5px 6px;
    background: none;
    border-radius: 16px;
    margin-right: 5px;
    background: none;
    > span {
      height: 100%;
      display: flex;
      align-items: center;
      @include theme_color2($theme-light);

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
