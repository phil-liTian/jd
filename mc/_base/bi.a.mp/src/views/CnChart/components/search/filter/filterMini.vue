<template>
  <!--  缩略筛选  -->
  <div class="filter-group-mini" v-if="showFilter">
    <div class="groupfilter">
      <div class="qiebox" style="display: none" v-show="showFilter.filters.length > 1">
        <div class="qieboxin">
          <span v-text="showFilter.operator == 'and' ? '且' : '或'"></span>
        </div>
      </div>
      <div
        class="filter-mini"
        v-for="(filterItem, groupidx) in showFilter.filters"
        :key="groupidx"
        :style="{ 'margin-left': showFilter.filters.length > 1 ? '' : '4px' }"
      >
        <div class="filterBox">
          <div class="qiebox" style="display: none" v-show="filterItem && filterItem.filterList.length > 1">
            <div class="qieboxin">
              <span v-text="filterItem.operator == 'and' ? '且' : '或'"></span>
            </div>
          </div>
          <div class="filtList" :style="{ 'margin-left': filterItem.filterList.length > 1 ? '' : '-24px' }">
            <div class="rowitem" v-show="filterItem.filterList.length > 0" v-for="(row, rowidx) in filterItem.filterList" :key="rowidx">
              <div class="data-type">
                <i class="iconfont" :class="dataTypeIconDicts[row.dataType] || 'iconAa'" />
              </div>
              <div>{{ row.showname }}</div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, watch } from 'vue'
import _ from 'lodash'
import datajs from '@/jsondatas/staticdata.js'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const behaviorMeta = globalStore.behaviorMeta
const dataTypeIconDicts = datajs.dataTypeIconDicts
/**
 * 筛选缩略展示
 **/

const props = defineProps<{
  propsfilter?: any
}>()
const emit = defineEmits(['eventchange'])

const showFilter = ref()
onMounted(() => {
  showFilter.value = props.propsfilter
})
</script>

<style lang="scss" scoped>
.filter-group-mini {
  .groupfilter {
    height: 100%;
    position: relative;
    margin-left: 50px;
    > .qiebox {
      width: 20px;
      height: 100%;
      position: absolute;
      box-sizing: border-box;
      top: 0;
      left: -40px;
      .qieboxin {
        width: 100%;
        height: 100%;
        border-left: 1px solid #e9ecef;
        span {
          width: 20px;
          height: 20px;
          background: #efefef;
          display: inline-block;
          text-align: center;
          line-height: 20px;
          font-size: 12px;
          position: absolute;
          top: 50%;
          left: -10px;
          margin-top: -10px;
          cursor: pointer;
        }
      }
    }
  }
  .filter-mini {
    margin-bottom: 5px;
    .filterBox {
      height: auto;
      width: auto;
      position: relative;
    }
    .qiebox {
      width: 20px;
      height: 100%;
      position: absolute;
      box-sizing: border-box;
      top: 0;
      left: -18px;
      .qieboxin {
        width: 100%;
        height: 100%;
        border-left: 1px solid #e9ecef;
        span {
          width: 20px;
          height: 20px;
          background: #efefef;
          display: inline-block;
          text-align: center;
          line-height: 20px;
          font-size: 12px;
          position: absolute;
          top: 50%;
          left: -10px;
          margin-top: -10px;
          cursor: pointer;
        }
      }
    }
    .filtList {
      .rowitem {
        line-height: 30px;
        display: flex;
      }
    }
  }
}
</style>
