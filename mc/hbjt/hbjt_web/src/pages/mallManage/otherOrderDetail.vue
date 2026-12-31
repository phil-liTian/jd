<template>
  <div v-loading="loading" class="lz-pane">
    <div>
      <el-descriptions title="基础信息" :column="2" border>
        <el-descriptions-item label="订单ID" align="center">{{ info.id || '--' }}</el-descriptions-item>
        <el-descriptions-item label="订单来源" align="center">{{ orderSourceMap[info.orderSource] || '--' }}</el-descriptions-item>
        <el-descriptions-item label="合作商" align="center">{{ info.cooperator || '--' }}</el-descriptions-item>
        <el-descriptions-item label="服务区" align="center">{{ info.serviceAreaName || '--' }}</el-descriptions-item>
        <el-descriptions-item label="门店" align="center">{{ info.shopName || '--' }}</el-descriptions-item>
        <el-descriptions-item label="订单金额" align="center">{{ info.orderAmt || '--' }}</el-descriptions-item>
        <el-descriptions-item label="优惠金额" align="center">{{ info.discountAmt || '--' }}</el-descriptions-item>
        <el-descriptions-item label="实付金额" align="center">{{ info.payAmt || '--' }}</el-descriptions-item>
        <el-descriptions-item label="支付时间" align="center">{{ info.payTime || '--' }}</el-descriptions-item>
        <el-descriptions-item label="处理时间" align="center">{{ info.pickingTime || '--' }}</el-descriptions-item>
        <el-descriptions-item label="完成时间" align="center">{{ info.completeTime || '--' }}</el-descriptions-item>
        <el-descriptions-item label="退款时间" align="center">{{ info.refundCompleteTime || '--' }}</el-descriptions-item>
        <el-descriptions-item label="支付渠道" align="center">{{ payChannelMap[info.payChannel] || '--' }}</el-descriptions-item>
        <el-descriptions-item label="订单状态" align="center">{{ statusMap[info.status] || '--' }}</el-descriptions-item>
        <el-descriptions-item />
      </el-descriptions>
      <el-descriptions title="下单用户" :column="2" border class="mt40">
        <el-descriptions-item label="用户ID" align="center">{{ info.userId || '--' }}</el-descriptions-item>
        <el-descriptions-item label="用户手机号" align="center">{{ info.mobile || '--' }}</el-descriptions-item>
      </el-descriptions>
      <h3 class="mt40">订单商品</h3>
      <el-table :data="goodsList" element-loading-text="正在查询中。。。" border fit highlight-current-row>
        <el-table-column align="center" label="商品ID" prop="goodsId" />
        <el-table-column align="center" label="商品名称" prop="goodsTitle" />
        <el-table-column align="center" label="应付单价" prop="goodsPrice" />
        <el-table-column align="center" label="商品数量" prop="goodsCount" />
        <el-table-column align="center" label="商品销售额" prop="goodsSalesAmt" />
        <el-table-column align="center" label="商品优惠额" prop="goodsDiscountAmt" />
        <el-table-column align="center" label="商品实付额" prop="goodsPayAmt" />
        <el-table-column align="center" label="实付单价" prop="goodsPayPrice" />
      </el-table>
    </div>
  </div>
</template>

<script setup lang="ts">
import { getDetail } from '@/api/otherOrder';
import { getManySelectInfo } from '@/api/memberCenterManage';

const statusOperating = {
  0: '停止营业',
  1: '正常营业',
  2: '部分营业',
};

const statusMap = {
  0: '待支付',
  1: '已关闭',
  2: '已付款',
  3: '待使用',
  4: '已完成',
  5: '待退款',
  6: '已退款',
  7: '已拒绝退款',
};

const orderSourceMap = {
  0: '楚道驿小程序',
  1: '线下优惠券核销',
};

const payChannelMap: any = {};

const goodsList = ref([]);

const loading = ref(false);

const info = ref<any>({
  id: null,
  orderSource: null,
  cooperator: '',
  businessType: null,
  userId: null,
  orderAmt: null,
  discountAmt: null,
  payAmt: null,
  payTime: null,
  completeTime: null,
  pickingTime: null,
  refundCompleteTime: null,
  payChannel: null,
  status: null,
  serviceAreaName: '',
  shopName: '',
});
const route = useRoute();

const getOrderDetail = () => {
  const param = { orderId: route.query.id };
  loading.value = true;
  getDetail(param)
    .then((res) => {
      if (res.data.errno === 0) {
        info.value = res.data.data;
        goodsList.value = res.data.data.goodsList;
      }
    })
    .finally(() => {
      loading.value = false;
    });
};

const getChannel = async () => {
  loading.value = true;
  await getManySelectInfo(['pay_channel'])
    .then((response) => {
      response.data.data.pay_channel.forEach((item: any) => {
        payChannelMap[item.dictValue] = item.dictLable;
      });
    });
};

onMounted(async () => {
  await getChannel();
  getOrderDetail();
});
</script>

<style lang="scss" scoped>

:deep(.el-descriptions__label) {
  width: 120px;
}

.mt40 {
  margin-top: 40px;
}

</style>
