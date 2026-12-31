<template>
  <div class="mg_row_content">
    <div class="mg_row_head">订单信息</div>
    <div class="mr_list" v-if="listType === 'trial' || listType === 'given'">
      <div class="mr_item">订单类型：{{ orderTypeOptions[formData.orderType] }}</div>
      <div class="mr_item">合同订单编号：{{ formData.orderNo }}</div>
      <div class="mr_item">订单提交时间：{{ formData.applyTime }}</div>
      <div class="mr_item">订单提交人：{{ formData.applyName }}</div>
      <div class="mr_item">运营区域：{{ formData.optArea }}</div>
      <div class="mr_item" v-if="listType === 'given'">申请赠送周期：{{ formData.giveStart + '-' + formData.giveEnd }}</div>
      <div class="mr_item" v-if="listType === 'trial'">试用原因分类：{{ otherReasonIdOptions[formData.otherReasonId] }}</div>
      <div class="mr_item" v-if="listType === 'given'">赠送原因分类：{{ otherReasonIdOptions[formData.otherReasonId] }}</div>
      <div class="mr_item">备注：{{ formData.remark }}</div>
    </div>
    <div class="mr_list" v-else>
      <div class="mr_item">订单类型：{{ orderTypeOptions[formData.orderType] }}</div>
      <div class="mr_item">合同订单编号：{{ formData.orderNo }}</div>
      <div class="mr_item">订单提交时间：{{ formData.applyTime }}</div>
      <div class="mr_item">订单提交人：{{ formData.applyName }}</div>
      <div class="mr_item">订单总额：{{ formData.totalDecimal }}（元）</div>
      <div class="mr_item" v-show="formData.signType === 1 || listType === 'additional'">订单备注：{{ formData.remark }}</div>
      <div class="mr_item">签约方式：{{ signTypeOptions[formData.signType] }}</div>
      <div class="mr_item" v-show="formData.signType === 1 || listType === 'additional'">客户主责区域：{{ formData.signArea }}</div>
      <div class="mr_item">运营区域：{{ formData.optArea }}</div>

      <div class="mr_item" v-if="formData.signType === 2 && listType === 'approve' && pageType === 'approve'">无合同开通说明：{{ formData.noContractDesc }}</div>

      <template v-else>
        <template v-if="listType === 'maint'">
          <div class="mr_item" v-show="pageType !== 'approve'">最晚应签约时间：{{ formData.nextMaintTime }}</div>
          <div class="mr_item">实际签约时间：{{ formData.signTime }}</div>
          <div class="mr_item">计划维保周期：{{ formData.contractStart + '-' + formData.contractEnd }}</div>
        </template>
        <template v-else>
          <div class="mr_item">系统归档时间：{{ formData.signTime }}</div>
          <div class="mr_item">合同周期：{{ formData.contractStart + '-' + formData.contractEnd }}</div>
        </template>
        <div class="mr_item">合同类型：{{ contractTypeOptions[formData.contractType] }}</div>
      </template>

    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref, onMounted } from "vue"
import { GetBasicData } from "@/api/applys"

const orderTypeOptions: any = {
  1: '首签',
  2: '维保',
  3: '延期',
  4: '试用',
  5: '赠送',
}
const signTypeOptions: any = {
  1: '双签',
  2: '无合同',
}
const contractTypeOptions: any = {
  1: '集团合同',
  2: '项目合同',
}
const props = defineProps(['formData', 'pageType', 'listType'])

let otherReasonIdOptions: any = ref({})
const getBasicData = async () => {
  let code = 24
  if (props.listType === 'trial') code = 30
  if (props.listType === 'given') code = 31
  const res: any = await GetBasicData({ code })
  if (res.m === 1 && res.d) {
    const list = res.d?.data || []
    list.forEach((f: any) => {
      otherReasonIdOptions.value[f.code] = f.name
    })
  }
}

onMounted(() => {
  getBasicData()
})
</script>