<template>
  <div class="app-homecontainer">
    <div class="app-homeleft">
      <div class="app-box">
        <topBartit :page-data="{ tit: '客户数据概览', index: 3 }" @choose-date="handleDateChange"></topBartit>
        <div class="app-box-con app-sumary-con">
          <Sumary>
            <sumary-item v-model="sumaryItemData1"></sumary-item>
            <sumary-item v-model="sumaryItemData2"></sumary-item>
            <sumary-item v-model="sumaryItemData3"></sumary-item>
          </Sumary>
          <Sumary>
            <sumary-item v-model="sumaryItemData4"></sumary-item>
            <sumary-item v-model="sumaryItemData5"></sumary-item>
            <sumary-item v-model="sumaryItemData6"></sumary-item>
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
  { type: 1, name: '企微客户总数' },
  { type: 2, name: '企微客户新增' },
  { type: 3, name: '企微客户流失' },
  { type: 4, name: '客户净增长' },
  { type: 5, name: '注册用户开通企微用户数' },
  { type: 6, name: '付费会员数' },
])

const sumaryItemData1 = reactive({ type: 1, date: [] })
const sumaryItemData2 = reactive({ type: 2, date: [] })
const sumaryItemData3 = reactive({ type: 3, date: [] })
const sumaryItemData4 = reactive({ type: 4, date: [] })
const sumaryItemData5 = reactive({ type: 5, date: [] })
const sumaryItemData6 = reactive({ type: 6, date: [] })

function handleDateChange(value: any) {
  sumaryItemData1.date = value
  sumaryItemData2.date = value
  sumaryItemData3.date = value
  sumaryItemData4.date = value
  sumaryItemData5.date = value
  sumaryItemData6.date = value
}
</script>
<style lang="scss" scoped>
@import '@/styles/statistics.scss';

.app-rank-box {
  display: flex;
}
</style>
