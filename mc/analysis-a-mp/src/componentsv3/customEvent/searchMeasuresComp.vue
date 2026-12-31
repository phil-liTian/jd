<template>
  <div class="cus_propper" @click.stop="clearLastIndex">
    <div class="cus_search">
      <el-input placeholder="请输入关键字" suffix-icon="el-icon-search" v-model="values" @input="filterHandle"></el-input>
    </div>
    <div class="cus_list">
      <div class="cus_row_lsft" ref="scrollMenuRef">
        <div class="cus_t" :class="{ cur: index === currentMenu }" v-for="(item, index) in oriList" :key="index" @click="selectMenu(index)">
          {{ item.name }}
        </div>
      </div>
      <div class="cus_row_right" ref="scrollListRef">
        <div class="cr_inner" v-for="(item, index) in oriList" :key="index" :id="`ce_inner_${eIndex}_${index}`">
          <div class="cr_title">{{ item.name }}</div>
          <div class="cr_content">
            <div class="cr_ci" v-for="(e, i) in item.list" :key="i">
              <div class="_p" @click.stop="selectItem(e, i, index)">
                <span class="_span" :class="{ act: e.code === activeMeasureCode1, unclick: e.isDetailData }">{{ e.name }}</span>
                <el-popover placement="right" popper-class="ce_popclass" effect="light" trigger="manual" :ref="`pop_${index}_${i}`" v-model="e.visibleAgg">
                  <div class="agg_list">
                    <div
                      class="agg_i"
                      :class="{ act: a.code === activeMeasureCode2 }"
                      v-for="(a, ai) in e.aggregations"
                      :key="ai"
                      @click.stop="selectItemAgg(a, i, index)"
                    >
                      {{ a.name }}
                    </div>
                  </div>
                  <i class="el-icon-arrow-right" :class="{ unclick: e.isDetailData }" slot="reference" v-if="e.aggregations"></i>
                </el-popover>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  props: ['measures', 'activeMeasure', 'eIndex'],
  data() {
    return {
      searchType: 1,
      values: '',
      currentMenu: 0,
      lastIndex: [],
      oriList: [],
      activeMeasureCode1: '',
      activeMeasureCode2: '',
    }
  },
  watch: {
    measures: {
      handler(val) {
        if (val?.length) {
          this.oriList = val
        }
      },
      immediate: true,
    },
    activeMeasure: {
      handler(val) {
        if (val) {
          const [m1, m2] = val.split('$').filter(f => !!f)
          this.activeMeasureCode1 = m1
          this.activeMeasureCode2 = m2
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
      const l = this.measures.map(f => {
        return {
          ...f,
          list: f.list.filter(e => e.name.toLowerCase().includes(val.toLowerCase())),
        }
      })
      this.oriList = l.filter(f => f.list.length)
    },
    selectMenu(index) {
      this.clearLastIndex()
      this.currentMenu = index
      const top = document.getElementById(`ce_inner_${this.eIndex}_${index}`).offsetTop
      this.$refs['scrollListRef'].scrollTop = top
    },
    scrollHandle(val) {
      this.clearLastIndex()
      const {
        target: { scrollTop },
      } = val
      const index = this.oriList.findIndex((f, i) => {
        const top = document.getElementById(`ce_inner_${this.eIndex}_${i}`).offsetTop
        if (i + 1 === this.oriList.length) {
          return scrollTop >= top
        } else {
          const top2 = document.getElementById(`ce_inner_${this.eIndex}_${i + 1}`).offsetTop
          return scrollTop >= top && scrollTop < top2
        }
      })
      this.currentMenu = index
    },
    setTipHandle(index, i, state) {
      this.$refs[`pop_${index}_${i}`][0].showPopper = state
    },
    selectItem(e, i, index) {
      if (e.isDetailData) return
      this.clearLastIndex()
      const { visibleAgg, aggregations, code, name } = this.oriList[index].list[i]
      if (aggregations?.length) {
        this.oriList[index].list[i].visibleAgg = !visibleAgg
        this.lastIndex = [i, index]
        return
      }
      this.$emit('getMeasurData', {
        code: `$${code}`,
        name,
      })
    },
    selectItemAgg(a, i, index) {
      this.clearLastIndex()
      const { code: pCode, name: pName } = this.oriList[index].list[i]
      const { code, name } = a
      this.$emit('getMeasurData', {
        code: `$${pCode}$${code}`,
        name: `${pName} ${name}`,
      })
    },
    clearLastIndex() {
      if (this.lastIndex.length) {
        const [i, index] = this.lastIndex
        this.oriList[index].list[i].visibleAgg = false
        this.lastIndex = []
      }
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
          &.unclick {
            color: #c5c5c5 !important;
            cursor: no-drop;
          }
        }

        ._i {
          font-size: 14px;
          margin-right: 0px;
        }
      }
    }
  }

  .unclick {
    color: #c5c5c5 !important;
  }
}
.ce_popclass {
  width: 84px;
  padding: 5px 0;
}
.agg_list {
  .agg_i {
    color: #999;
    line-height: 36px;
    padding: 0 20px;
    font-size: 14px;
    cursor: pointer;
    &:hover,
    &.act {
      background-color: #f4f4f4;
      color: #5f99ff;
    }
  }
}
</style>
