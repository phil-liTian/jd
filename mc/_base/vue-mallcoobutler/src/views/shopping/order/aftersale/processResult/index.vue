<template>
  <div class="warp">
    <van-cell-group inset class="list">
      <van-cell title="处理结果" center>
        <template #right-icon>
          <van-button type="danger" plain>驳回申请</van-button>
        </template>
      </van-cell>
      <van-field v-model="message" rows="8" autosize type="textarea" placeholder="请填写驳回理由" show-word-limit />
    </van-cell-group>
    <div class="fixb_btn">
      <div :class="['button btn2', { disabled: message?.length < 1 }]" @click="handlebtmBtns">提交</div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { showToast, showDialog } from '@nutui/nutui'
const use_Router = useRouter()
const route = useRoute()
const message = ref('')
onMounted(() => {})
const handlebtmBtns = async () => {
  if (message.value?.length < 1) {
    showToast.fail('请填写驳回理由')
    return
  }
  const res: any = await shoppingReturnOrderRejectAPI({ id: route.query.orderId, reason: message.value })
  if (res.Code === 1) {
    const url = `${config.local}/m/butler/shopping/order/orderManager`
    openNewPage(url)
  } else {
    showToast.fail(res?.Message || '操作失败')
  }
}
</script>
<style lang="scss" scoped>
.warp {
  height: 100%;
  .list {
    margin: 12px;
    border-radius: 6px;
    background: #fff;
    .sale-price {
      color: #e6a23b;
      font-size: 16px;
    }
  }
}
</style>
