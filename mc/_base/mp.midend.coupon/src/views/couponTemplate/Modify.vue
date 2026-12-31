<template>
  <VoucherForm
    mode="edit"
    :voucher-type="voucherType"
    :voucher-code="voucherCode"
    @submitted="onSubmitted"
    @cancel="goList"
  />
</template>

<script setup lang="ts">
  import VoucherForm from './VoucherForm.vue';
  import type { VoucherType } from './types';
  import { pickTenantQuery } from '@/utils/routeQuery';

  defineOptions({ name: 'VoucherModify' });

  definePage({
    name: 'VoucherModify',
    meta: { title: '编辑券模板', permission: ['mpv_CV_RuleEdit'] },
  });

  const route = useRoute();
  const router = useRouter();

  const goList = () =>
    router.push({ name: 'CouponTemplateList', query: pickTenantQuery(route.query) });
  const onSubmitted = () => {
    // ElMessage.success('提交成功');
    setTimeout(goList, 2000);
  };

  const voucherType = Number(route.query.type) as VoucherType;
  const voucherCode = route.query.ruleNo as string;

  if (!voucherCode) {
    ElMessage.error('缺少模板编码参数 ruleNo');
  }
  if (![1, 2, 3, 4, 5, 7].includes(voucherType)) {
    ElMessage.error('缺少券类型参数 type，请从列表页进入');
  }
</script>
