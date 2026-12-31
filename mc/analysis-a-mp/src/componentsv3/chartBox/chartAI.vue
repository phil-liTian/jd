<template>
  <!--  AI  -->
  <div class="chart-ai" ref="airef">
    <div class="search-title">
      <h3>
        AI 报表搭建
        <div class="tips">
          <img src="@/assets/images/ai/beta.png" alt />
          <span v-if="deadline">
            免费体验至<i>{{ deadline }}</i>
          </span>
        </div>
      </h3>
      <span @click="switchAI">
        {{ showAI ? '收起会话' : '展开会话' }}
        <i :class="showAI ? 'el-icon-arrow-down' : 'el-icon-arrow-right'" />
      </span>
    </div>
    <el-collapse-transition>
      <div class="chart-ai-temp" v-show="showAI">
        <aitemp :eventIDs="eventIDList" :chartTypes="chartTypes" :setting="setting" @changeStatus="changeStatus" @emitratelimit="emitratelimit" />
      </div>
    </el-collapse-transition>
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
  props: ['charttypedata', 'setting'],
  data() {
    return {
      showAI: true,
      chartTypes: [],
      eventIDList: [],
      deadline: '',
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

<style lang="scss" scoped>
.chart-ai {
  width: 100%;
  background: #fafafb;
  padding: 10px;
  .search-title {
    display: flex;
    h3 {
      font-size: 16px;
      color: #333;
      font-weight: 500;
      flex: 1;
      display: flex;
    }
    .tips {
      display: flex;
      align-items: center;
      font-size: 12px;
      color: #979797;
      margin-left: 2px;
      img {
        width: 31px;
        margin-right: 3px;
      }
      span {
        display: flex;
        align-items: flex-end;
        transform: scale(0.9);
      }
      i {
        margin-left: 5px;
        font-size: 12px;
        @include high_color1($highcolor-cheng);
      }
    }
    span {
      cursor: pointer;
      font-size: 14ox;
      color: #979797;
    }
  }
}
</style>
