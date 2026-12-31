<template>
  <div class="assist-ai" ref="airef">
    <el-popover trigger="click" :offset="40" :popper-class="'ai-popover'" width="400" v-model="showAIPop">
      <div class="search-title">
        <img :src="aiImg" alt="" />
        <h3>智能分析</h3>
        <i class="iconfont iconguanbi" @click="showAIPop = false"></i>
      </div>
      <div class="assist-ai-temp" v-show="showAI">
        <cardList
          v-if="dashboard.bookmarks && step == 'step1'"
          :checkedCardIds="checkedCardIds"
          :dashboard="dashboard"
          :showAIPop="showAIPop"
          @step-change="v => stepChange(v, 'step2')"
        />
        <aiTemp v-if="step == 'step2'" ref="aiTempRef" :dashboard="dashboard" :checkedCardIds="checkedCardIds" @step-change="v => stepChange(v, 'step1')" />
      </div>
      <el-button slot="reference" size="mini" class="assist-ai-btn"><img :src="aiImg" alt="" /> 智能分析</el-button>
    </el-popover>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import cardList from './cardList.vue'
import aiTemp from './aiTemp.vue'
/**
 * 查询
 */

export default {
  props: ['dashboard'],
  data() {
    this.aiImg = require('@/assets/images/ai/AIicon.png')
    return {
      showAI: true,
      showAIPop: false,
      step: 'step1',
      checkedCardIds: [],
    }
  },
  components: { cardList, aiTemp },
  async created() {},
  methods: {
    init() {},

    switchAI() {
      this.showAI = !this.showAI
    },
    stepChange(item, type) {
      if (type == 'step2') {
        this.checkedCardIds = item
      }
      this.step = type
    },
  },
  mounted() {},
}
</script>

<style lang="scss">
@import '@/components2/AI/ai.scss';
</style>
<style lang="scss" scoped>
.assist-ai {
  ::v-deep .assist-ai-btn {
    border: 1px solid #e4e7ed;
    box-shadow: 0 0 32px 0 rgba(136, 152, 170, 0.15);
    border-radius: 16px;
    margin-right: 10px;
    background: none;
    @include theme_border_color($theme-border-light);
    > span {
      display: flex;
      align-items: center;
      @include theme_color2($theme-light);
      img {
        width: 16px;
        height: 16px;
        margin-right: 4px;
      }
    }
  }
}
</style>
