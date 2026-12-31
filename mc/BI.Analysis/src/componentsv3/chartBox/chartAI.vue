<template>
  <!--  AI  -->
  <div class="chart-ai" ref="airef">
    <el-popover trigger="manual" :offset="0" placement="top-start" :popper-class="showCopyLinkIcon ? 'chart-popover arrow-right-17' : 'chart-popover'" width="400" v-model="showAIPop">
      <div class="search-title">
        <img :src="aiImg" alt="">
        <h3>
          AI 图表搭建
          <!-- <div class="tips">
            <img src="@/assets/images/ai/beta.png" alt />
            <span v-if="deadline">
              免费体验至<i>{{ deadline }}</i>
            </span>
          </div> -->
        </h3>
        <i class="iconfont iconguanbi" @click="showAIPop = false"></i>
        <!-- <span @click="switchAI">
          {{ showAI ? '收起会话' : '展开会话' }}
          <i :class="showAI ? 'el-icon-arrow-down' : 'el-icon-arrow-right'" />
        </span> -->
      </div>
      <el-collapse-transition>
        <div class="chart-ai-temp" v-show="showAI">
          <aitemp :eventIDs="eventIDList" ref="aiRef" :chartTypes="chartTypes" :setting="setting" @changeStatus="changeStatus" @emitratelimit="emitratelimit" />
        </div>
      </el-collapse-transition>
      <span class="chart-ai-tip">内容由 AI 生成，仅供参考</span>

      <template slot="reference">
        <div :style="{ display: 'flex', alignItems: 'center', marginRight: '8px' }">
          <el-button @click="changeAIPopVisible" ref="buildBtn" size="mini" class="chart-ai-btn"> <img :src="aiImg" alt /> AI图表搭建</el-button>
          <el-button size="small" ref="rebuildBtn" class="chart-ai-btn" @click="handleReset"> 重新搭建 </el-button>
        </div>
      </template>

    </el-popover>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import aitemp from '@/components/ai/index.vue'
/**
 * 查询
 */

export default {
  props: ['charttypedata', 'setting', 'showCopyLinkIcon'],
  data() {
    this.aiImg = require('@/assets/images/ai/AIicon.png');
    return {
      showAI: true,
      chartTypes: [],
      eventIDList: [],
      deadline: '',
      showAIPop: false
    }
  },
  components: { aitemp },
  watch: {
    showAI(newValue, oldValue) {
      // 在这里处理组件高度变化的逻辑
      setTimeout(() => {
        this.componentHeight = this.$refs.airef.clientHeight
        this.$emit('resize-change')
      }, 500)
    },
  },
  computed: {
    ...mapState({}),
  },
  async created() {},
  methods: {
    init() {},
    switchAI() {
      this.showAI = !this.showAI
    },
    changeStatus(item) {
      // eventIDs/数据集， type2/定义，title/图表名称， chartFormat/图表类型
      if (item.name == 'eventIDs') {
        // 数据集信息
      } else if (item.name == 'type2') {
        // 获取图表定义后。页面直接按照定义回显并查询
        this.Event.$emit('change-AIparam', item.data)
      } else if (item.name == 'title') {
        // 获取图表建议名称后，通知页面
        // 去重
        const filterTitle = [...new Set(item.data)]
        setTimeout(() => {
          this.Event.$emit('change-AIname', filterTitle)
        }, 1000)
      } else if (item.name == 'chartFormat') {
        // 图标类型修改，通过触发外部页面的图标类型切换事件
        this.$emit('change-AIset', item.data)
      }
    },
    emitratelimit(item) {
      if (item && item.deadline) {
        this.deadline = item.deadline
      }
    },
    handleReset() {
      this.$refs.rebuildBtn.$el?.blur()
      this.$refs.aiRef.cleardata()
    },
    changeAIPopVisible() {
      this.showAIPop = !this.showAIPop
      this.$refs.buildBtn.$el?.blur()
    }
  },
  mounted() {
    // 初始化 获取可选图表方法
    this.Event.$on('support-chart', () => {
      this.chartTypes = this.charttypedata.chartTypes
        .filter(x => x.disabled)
        .map(x => {
          return { type: x.type, iconindex: x.iconindex }
        })
    })
    // 初始化 事件修改后
    this.Event.$on('event-change-ai', item => {
      this.eventIDList = item
    })
  },
  destroyed() {
    this.Event.$off('support-chart')
    this.Event.$off('event-change-ai')
  },
}
</script>

<style lang="scss">
.chart-ai {
  // width: 100%;
  // background: #fafafb;
  // padding: 10px;

  .chart-ai-btn {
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

.chart-popover {
  padding: 0;
  border-radius: 16px;
  border-width: 0;
  margin-right: 12px;
  min-height: 400px;
  padding-bottom: 10px;
  &.el-popper {
    margin-top: 9px;
  }
  &.arrow-right-17 {
    .popper__arrow {
      left: 17% !important;
    }
  }
  .popper__arrow {
    left: 40% !important;
  }
  .search-title {
    display: flex;
    border-bottom: 1px solid #F0F0F0;
    padding: 12px 20px;
    img {
      width: 24px;
      height: 24px;
      margin-right: 8px;
    }
    h3 {
      font-size: 16px;
      color: #333;
      font-weight: 500;
      flex: 1;
      display: flex;
    }
    .iconguanbi {
      cursor: pointer;
    }

    // .tips {
    //   display: flex;
    //   align-items: center;
    //   font-size: 12px;
    //   color: #979797;
    //   margin-left: 2px;
    //   img {
    //     width: 31px;
    //     margin-right: 3px;
    //   }
    //   span {
    //     display: flex;
    //     align-items: flex-end;
    //     transform: scale(0.9);
    //   }
    //   i {
    //     margin-left: 5px;
    //     font-size: 12px;
    //     @include high_color1($highcolor-cheng);
    //   }
    // }
    span {
      cursor: pointer;
      font-size: 14ox;
      color: #979797;
    }
  }

  .chart-ai-tip {
    display: inline-flex;
    justify-content: center;
    width: 100%;
    color: #C0C4CC;
    font-size: 12px;
  }
}
</style>
