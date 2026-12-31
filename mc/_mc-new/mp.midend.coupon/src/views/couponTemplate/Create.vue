<template>
  <VoucherForm
    mode="create"
    :voucher-type="voucherType"
    @submitted="onSubmitted"
    @cancel="goList"
  />
</template>

<script setup lang="ts">
  import VoucherForm from './VoucherForm.vue';
  import type { VoucherType } from './types';
  import { pickTenantQuery } from '@/utils/routeQuery';

  defineOptions({ name: 'VoucherCreate' });

  definePage({
    name: 'VoucherCreate',
    meta: { title: '新增券模板', permission: ['mpv_CV_RuleEdit'] },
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
  if (![1, 2, 3, 4, 5, 7].includes(voucherType)) {
    ElMessage.error('缺少券类型参数 type，请从列表页进入');
  }
</script>
