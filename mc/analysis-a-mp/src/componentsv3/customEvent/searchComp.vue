<template>
  <div class="cus_propper" @click.stop>
    <div class="cus_search">
      <el-input placeholder="请输入关键字" suffix-icon="el-icon-search" v-model="values" @input="filterHandle"></el-input>
    </div>
    <div class="cus_list">
      <div class="cus_row_lsft" ref="scrollMenuRef">
        <div class="cus_t" :class="{ cur: index === currentMenu }" v-for="(item, index) in oriList" :key="index" @click="selectMenu(index)">
          {{ item.groupName }}
        </div>
      </div>
      <div class="cus_row_right" ref="scrollListRef">
        <div class="cr_inner" v-for="(item, index) in oriList" :key="index" :id="`cr_inner_${eIndex}_${index}`">
          <div class="cr_title">{{ item.groupName }}</div>
          <div class="cr_content">
            <div class="cr_ci" v-for="(e, i) in item.events" :key="i">
              <div class="_p">
                <span class="_span" :class="{ act: activeEvent == e.id }" @click="selectEvent(i, index)">{{ e.name }}</span>
                <el-tooltip
                  placement="bottom-start"
                  popper-class="cr_popclass"
                  effect="light"
                  :content="e.description"
                  :manual="true"
                  :ref="`pop_${index}_${i}`"
                >
                  <i
                    class="wenhao iconfont iconwenhao4 wehhaoicon _i"
                    v-if="!!e.description"
                    @click="setTipHandle(index, i, true)"
                    @mouseleave="setTipHandle(index, i, false)"
                  ></i>
                </el-tooltip>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import metadataJs from '@/script/metadataModules/index.js'
export default {
  props: ['behaviorMeta', 'activeEvent', 'eIndex'],
  data() {
    return {
      searchType: 1,
      values: '',
      currentMenu: 0,
      oriList: [],
      actives: '',
    }
  },
  watch: {
    behaviorMeta: {
      handler(val) {
        if (val?.length) {
          this.oriList = val.map(f => {
            if (f.events?.length) {
              f.events.forEach(i => {
                i.visibleTip = false
              })
            }
            return f
          })
        }
      },
      immediate: true,
    },
  },
  mounted() {
    this.$refs['scrollListRef'].addEventListener('scroll', this.scrollHandle)
  },
  beforeDestroy() {
    this.$refs['scrollListRef'].removeEventListener('scroll', this.scrollHandle)
  },
  methods: {
    filterHandle(val) {
      const l = this.behaviorMeta.map(f => {
        return {
          ...f,
          events: f.events.filter(e => e.name.toLowerCase().includes(val.toLowerCase())),
        }
      })
      this.oriList = l.filter(f => f.events.length)
    },
    selectMenu(index) {
      this.currentMenu = index
      const top = document.getElementById(`cr_inner_${this.eIndex}_${index}`).offsetTop
      this.$refs['scrollListRef'].scrollTop = top
    },
    scrollHandle(val) {
      const {
        target: { scrollTop },
      } = val
      const index = this.oriList.findIndex((f, i) => {
        const top = document.getElementById(`cr_inner_${this.eIndex}_${i}`).offsetTop
        if (i + 1 === this.oriList.length) return scrollTop >= top
        const top2 = document.getElementById(`cr_inner_${this.eIndex}_${i + 1}`).offsetTop
        return scrollTop >= top && scrollTop < top2
      })
      this.currentMenu = index
    },
    setTipHandle(index, i, state) {
      this.$refs[`pop_${index}_${i}`][0].showPopper = state
    },
    async selectEvent(i, index) {
      let event = this.oriList[index].events[i]
      event = await metadataJs.ensureHasDetail(event, { source: 'behavior' })
      const { fixedMeasures, propertyGroups, targetMeasures, id, name } = event

      const measures = []
      if (fixedMeasures?.length) {
        measures.push({
          name: '固定指标',
          list: fixedMeasures.filter(x => x.usages.includes('Measure')),
        })
      }
      if (targetMeasures?.length) {
        measures.push({
          name: '经营目标值',
          list: [...targetMeasures],
        })
      }
      if (propertyGroups?.length) {
        propertyGroups.forEach(f => {
          if (f.groupCode === 'event') {
            measures.push({
              name: '事件指标',
              list: f.properties.filter(x => x.usages.includes('Measure') && x.dataType != 'EVENT'),
            })
          }
          if (f.groupCode === 'entity') {
            measures.push({
              name: '属性指标',
              list: f.properties.filter(x => x.usages.includes('Measure') && x.dataType != 'EVENT'),
            })
          }
        })
      }
      // this.$emit('getMeasures', measures)
      this.$emit('getEvent', {
        id,
        name,
      })
      if (this.activeEvent) return
      const { code: measureCode, name: measureName } = measures[0].list[0]
      this.$emit('getFirstCustom', {
        eventId: id,
        eventName: name,
        measureCode,
        measureName,
      })
    },
  },
}
</script>

<style lang="scss">
.cus_propper {
  .cus_search {
    padding: 13px;
  }

  .cus_list {
    display: flex;
  }

  .cus_row_lsft {
    background-color: #f4f4f4;
    width: 120px;
    height: 450px;
    padding-bottom: 10px;

    .cus_t {
      line-height: 36px;
      padding: 0 20px;
      cursor: pointer;
      position: relative;
      color: #244159;

      &.cur {
        background-color: #fff;
        color: #5f99ff;

        &::before {
          content: '';
          display: inline-block;
          position: absolute;
          left: 0;
          top: 10px;
          height: 16px;
          width: 4px;
          background-color: #5f99ff;
          border-radius: 4px;
        }
      }
    }
  }

  .cus_row_right {
    flex: 1;
    padding: 0 13px 10px 20px;
    height: 450px;
    overflow-y: scroll;
    position: relative;

    .cr_title {
      color: #244159;
      line-height: 36px;
      padding-left: 10px;
      border-bottom: 1px solid #e8ecf6;
    }

    .cr_content {
      padding-top: 10px;

      .cr_ci {
        color: #7b829e;
        display: inline-block;
        width: 33.33%;
        line-height: 28px;
        cursor: pointer;
        padding-left: 10px;
        padding-right: 10px;

        &:hover {
          color: #5f99ff;
        }

        &.act {
          background-color: #f1f3f6;
        }

        ._p {
          display: flex;
          align-items: center;
        }

        ._span {
          overflow: hidden;
          text-overflow: ellipsis;
          white-space: nowrap;
          &.act {
            color: #5f99ff;
          }
        }

        ._i {
          font-size: 14px;
          margin-right: 0px;
        }
      }
    }
  }
}
.cr_popclass {
  width: 300px;
  padding: 5px;
}
</style>
