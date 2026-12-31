<!--数据统计-->
<template>
  <div class="app-homecontainer">
    <div class="app-homeleft">
      <div class="app-box">
        <topBartit :page-data="{ tit: '数据统计', index: 3 }" @choose-date="handleDateChange"></topBartit>
        <div class="app-box-con app-sumary-con">
          <Sumary>
            <sumary-item v-model="sumaryItemData1"></sumary-item>
            <sumary-item v-model="sumaryItemData2"></sumary-item>
            <sumary-item v-model="sumaryItemData3"></sumary-item>
          </Sumary>
        </div>
      </div>
      <div class="app-box mar-top">
        <Anysic :tabs="anySicTabs"></Anysic>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { reactive } from 'vue'
import topBartit from '@/components/Statistics/topBartit.vue'
import Anysic from '@/components/Statistics/Anysic.vue'
import Sumary from '@/components/Statistics/Sumary.vue'
import SumaryItem from '@/components/Statistics/SumaryItem.vue'

const anySicTabs = reactive([
  { type: 1, name: '消息数' },
  { type: 2, name: '会话数' },
  { type: 3, name: '转人工率' },
  { type: 4, name: '人均提问数' },
])

let sumaryItemData1 = reactive({ type: 1, date: [] })
let sumaryItemData2 = reactive({ type: 2, date: [] })
let sumaryItemData3 = reactive({ type: 3, date: [] })
let sumaryItemData4 = reactive({ type: 4, date: [] })

function handleDateChange(value: any) {
  sumaryItemData1.date = value
  sumaryItemData2.date = value
  sumaryItemData3.date = value
  sumaryItemData4.date = value
}
</script>
<style lang="scss" scoped>
@import '@/styles/statistics.scss';

.app-rank-box {
  display: flex;
}
</style>
