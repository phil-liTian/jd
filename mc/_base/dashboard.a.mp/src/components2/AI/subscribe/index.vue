<template>
  <el-popover trigger="click" :offset="40" :popper-class="'ai-popover'" width="400" v-model="showAIPop">
    <div class="assist-ai" ref="airef">
      <div class="search-title">
        <img :src="aiImg" alt="" />
        <h3>智能分析</h3>
        <i class="iconfont iconguanbi" @click="showAIPop = false"></i>
      </div>
      <div class="assist-ai-temp" v-show="showAI">
        <aiTemp v-if="showAIPop" ref="aiTempRef" :dashboard="dashboard" :checkedCardIds="checkedCardIds" />
      </div>
    </div>
    <el-button slot="reference" size="mini" class="assist-ai-btn" type="text" round style="display: inline-block;padding: 7px;"> 预览</el-button>
  </el-popover>
</template>

<script>
import _ from 'lodash'
import aiTemp from './aiTemp.vue'
/**
 * 查询
 */

export default {
  props: ['dashboard', 'checkedCardIds'],
  data() {
    this.aiImg = require('@/assets/images/ai/AIicon.png')
    return {
      showAI: true,
      showAIPop: false,
    }
  },
  components: { aiTemp },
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
.assist-ai {
  ::v-deep .assist-ai-btn {
    border: 1px solid #e4e7ed;
    box-shadow: 0 0 32px 0 rgba(136, 152, 170, 0.15);
    border-radius: 16px;
    margin-right: 10px;
    > span {
      display: flex;
      align-items: center;
      img {
        width: 16px;
        height: 16px;
        margin-right: 4px;
      }
    }
  }
}
</style>
