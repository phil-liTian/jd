<template>
  <VoucherForm
    mode="view"
    :voucher-type="voucherType"
    :voucher-code="voucherCode"
    @cancel="goList"
  />
</template>

<script setup lang="ts">
  import VoucherForm from './VoucherForm.vue';
  import type { VoucherType } from './types';
  import { pickTenantQuery } from '@/utils/routeQuery';

  defineOptions({ name: 'VoucherDetail' });

  definePage({
    name: 'VoucherDetail',
    meta: { title: '券模板详情', permission: ['mpv_CV_RuleView'] },
  });

  const route = useRoute();
  const router = useRouter();

  const goList = () =>
    router.push({ name: 'CouponTemplateList', query: pickTenantQuery(route.query) });

  const voucherType = Number(route.query.type) as VoucherType;
  const voucherCode = route.query.ruleNo as string;

  if (!voucherCode) {
    ElMessage.error('缺少模板编码参数 ruleNo');
  }
  if (![1, 2, 3, 4, 5, 7].includes(voucherType)) {
    ElMessage.error('缺少券类型参数 type，请从列表页进入');
  }
</script>
