<template>
  <!-- 数据集 字段-->
  <div class="searchItem search-event" :class="{ 'empty-search-item': !(conditionTemp && conditionTemp.length) }">
    <div class="search-title">
      <h3>数据集</h3>
      <el-dropdown trigger="click" @command="categoryChange">
        <span class="el-dropdown-link">
          <el-tooltip popper-class="light-tooltip-simple" content="添加实体" :disabled="!conditionTemp.length" placement="bottom-start" effect="light">
            <i v-if="conditionTemp.length != 1" class="highcolor1 curpointer el-icon-plus" style="position: relative">
              <div v-if="!conditionTemp.length" class="custom-tooltip-dashed">
                点击 + 添加实体
                <div class="custom-toolip-arrow"></div>
              </div>
            </i>
          </el-tooltip>
        </span>
        <el-dropdown-menu slot="dropdown">
          <el-dropdown-item v-for="item in conditionData" :key="item.code" :command="item.code">{{ item.name }}</el-dropdown-item>
        </el-dropdown-menu>
      </el-dropdown>
    </div>
    <div class="event-list">
      <div class="item" v-for="(item, index) in conditionTemp" :key="index">
        <div class="name">
          <span>{{ item && item.name }}</span>
          <i v-if="!disabledEvent" class="highcolor1 curpointer el-icon-close" @click="del(index)" />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import searchJs from './searchjs'
/**
 * 查询
 */

export default {
  props: ['propevents', 'analysistype', 'disabledEvent'],
  data() {
    return {
      popVisible: false,
      conditionData: [], //事件指标 总数据
      conditionTemp: [], //事件指标 展示数据
    }
  },
  components: {},
  watch: {},
  computed: {
    ...mapState({
      attributeMeta: state => state.attributeMeta,
    }),
  },
  async created() {
    this.conditionData = [...this.attributeMeta]
    this.init()
  },
  destroyed() {},
  methods: {
    async init() {
      if (this.propevents) {
        this.conditionTemp = [await searchJs.addAttributeEvent(this.conditionData, this.propevents.category, this.analysistype)]
        setTimeout(() => {
          this.$emit('eventchange', { item: this.conditionTemp, isinit: true })
          this.Event.$emit('event-change', this.conditionTemp)
        }, 20)
      }
    },
    async categoryChange(item) {
      const curitem = await searchJs.addAttributeEvent(this.conditionData, item, this.analysistype)
      this.conditionTemp = [curitem]
      this.emitEvent()
    },
    del(idx) {
      this.conditionTemp.splice(idx, 1)
      if (this.$route.query.actor) {
        this.$router.replace({
          path: this.$route.path + this.$route.hash,
          query: { ...this.$route.query, actor: '' },
        })
      }
      this.emitEvent()
    },
    eventClear() {
      this.conditionTemp = []
      this.emitEvent()
    },
    emitEvent() {
      this.$emit('eventchange', { item: this.conditionTemp, isinit: false })
      this.Event.$emit('event-change', this.conditionTemp)
      // const eventIDList = this.conditionTemp.map(x => {
      //   return {
      //     id: x.id,
      //     nameCN: x.name,
      //   }
      // })
      // this.Event.$emit('event-change-ai', eventIDList)
    },

    exportParam() {},
  },
  mounted() {
    // 有code 且无hash
    if (this.$route.query.actor && !this.$route.hash) {
      setTimeout(() => {
        this.categoryChange(this.$route.query.actor)
      }, 100)
    }

    // 监听 ai clear_history 事件
    this.Event.$on('ai-clear-history', () => {
      this.eventClear()
    })
  },
}
</script>

<style lang="scss" scoped></style>
