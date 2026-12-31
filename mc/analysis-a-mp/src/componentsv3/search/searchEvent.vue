<template>
  <!-- 数据集 字段-->
  <div class="searchItem search-event" :class="{ 'empty-search-item': !(conditionTemp && conditionTemp.length) }">
    <div class="search-title">
      <h3>数据集</h3>
      <el-popover popper-class="eventpopover" placement="bottom-start" width="880" trigger="click" v-model="popVisible">
        <PanelIndicator v-if="popVisible" :rowindex="0" :conditiondata="conditionData" :conditionTemp="conditionTemp" @add-eventName="addEventName" />

        <div slot="reference">
          <el-tooltip popper-class="light-tooltip-simple" content="添加事件" :disabled="!conditionTemp.length" placement="bottom-start" effect="light">
            <i class="highcolor1 curpointer el-icon-plus" style="position: relative">
              <div v-if="!conditionTemp.length" class="custom-tooltip-dashed">
                点击 + 添加事件
                <div class="custom-toolip-arrow"></div>
              </div>
            </i>
          </el-tooltip>
        </div>
      </el-popover>
    </div>
    <div class="event-list">
      <div class="item" v-for="(item, index) in conditionTemp" :key="item.id">
        <div class="name">
          <span>{{ item.name }}</span>
          <i class="highcolor1 curpointer el-icon-close" @click="del(index)" />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import PanelIndicator from '@/componentsv3/search/PanelIndicator'
import searchJs from './searchjs'
/**
 * 查询
 */

export default {
  props: ['propevents'],
  data() {
    return {
      popVisible: false,
      conditionData: [], //事件指标 总数据
      conditionTemp: [], //事件指标 展示数据
    }
  },
  components: { PanelIndicator },
  watch: {},
  computed: {
    ...mapState({
      behaviorMeta: state => state.behaviorMeta,
    }),
  },
  async created() {
    this.conditionData = [...this.behaviorMeta]
    this.init()
  },
  destroyed() {},
  methods: {
    async init() {
      if (this.propevents) {
        const eventPromises = this.propevents
          .filter(x => x.id)
          .map(async x => {
            const newlist = await searchJs.addEvent(this.conditionData, x.id, 'behavior')
            return newlist
          })
        this.conditionTemp = await Promise.all(eventPromises)
        setTimeout(() => {
          this.$emit('eventchange', { item: this.conditionTemp, isinit: true })
          this.Event.$emit('event-change', this.conditionTemp)
        }, 20)
      }
    },
    // 选定事件回调
    addEventName(item) {
      this.conditionTemp = item
      this.popVisible = false
      this.emitEvent()

      // this.updataGroup()
      // this.$emit('namechangeporp', this.conditionTemp)
      // this.$emit('changeporp', this.conditionTemp)
      // this.getQuery()
    },
    del(idx) {
      this.conditionTemp.splice(idx, 1)
      this.emitEvent()
    },
    eventClear() {
      this.conditionTemp = []
      this.emitEvent()
    },
    emitEvent() {
      this.$emit('eventchange', { item: this.conditionTemp, isinit: false })
      this.Event.$emit('event-change', this.conditionTemp)
      const eventIDList = this.conditionTemp.map(x => {
        return {
          id: x.id,
          nameCN: x.name,
        }
      })
      this.Event.$emit('event-change-ai', eventIDList)
    },

    exportParam() {},
  },
  mounted() {
    // 监听 ai clear_history 事件
    this.Event.$on('ai-clear-history', () => {
      this.eventClear()
    })
  },
}
</script>

<style lang="scss" scoped></style>
