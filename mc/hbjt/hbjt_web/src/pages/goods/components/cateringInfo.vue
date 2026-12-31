<template>
  <div v-loading="loading">
    <h2>商品基础信息</h2>
    <el-descriptions :column="2" border element-loading-text="正在查询中。。。">
      <el-descriptions-item min-width="140px" label="商品ID">{{ info.data.id ? info.data.id : '--' }}</el-descriptions-item>
      <el-descriptions-item min-width="140px" label="商品名称">{{ info.data.goodsTitle ? info.data.goodsTitle : '--' }}</el-descriptions-item>
      <el-descriptions-item label="商品类目">{{ info.data.goodsCategoryId}}</el-descriptions-item>
      <el-descriptions-item label="商品售价">{{ info.data.goodsPrice}}</el-descriptions-item>
      <el-descriptions-item label="商品划线价">{{ info.data.goodsSalesAmt ? info.data.goodsSalesAmt : '--' }}</el-descriptions-item>
      <el-descriptions-item label="售卖单位">{{ info.data.sellingUnit ? info.data.sellingUnit : '--' }}</el-descriptions-item>
      <el-descriptions-item label="商品库存">{{ info.data.inventory ? info.data.inventory : '--' }}</el-descriptions-item>
      <el-descriptions-item label="商品规格">{{ info.data.specification ? info.data.specification : '--' }}</el-descriptions-item>
    </el-descriptions>
    <h2>商品图片</h2>
    <el-descriptions :column="1" border element-loading-text="正在查询中。。。">
      <el-descriptions-item label="商品主图">
        <div class="demo-image__preview">
          <el-image
            v-if="info.data.goodsImg"
            style="width: 100px; height: 100px"
            :src="info.data.goodsImg"
            :preview-src-list="[info.data.goodsImg]"
            :zoom-rate="1.2"
            :initial-index="4"
            fit="cover"
          />
          <span v-else>暂无图片</span>
        </div>
      </el-descriptions-item>
      <el-descriptions-item label="商品宣传图">
        <div class="demo-image__preview">
          <el-image
            v-for="(item, index) in info.data.publicityImgList"
            style="width: 100px; height: 100px;margin-right: 10px"
            :src="item"
            :key="index"
            :preview-src-list="info.data.publicityImgList"
            :zoom-rate="1.2"
            :initial-index="index"
            fit="cover"
            v-if="info.data.publicityImgList.length > 0"
          />
          <span v-else>暂无图片</span>

        </div>
      </el-descriptions-item>
    </el-descriptions>
    <h2>其他信息</h2>
    <el-descriptions :column="2" border element-loading-text="正在查询中。。。">
      <el-descriptions-item label="售卖服务区">{{info.data.serviceName}}</el-descriptions-item>
      <el-descriptions-item label="售卖门店">{{ info.data.shopId}}</el-descriptions-item>
      <el-descriptions-item label="商品销项税率">{{ info.data.taxRate ? info.data.taxRate : '--' }}</el-descriptions-item>
      <el-descriptions-item label="最后一次更新时间">{{ info.data.updateTime ? info.data.updateTime : '--' }}</el-descriptions-item>
      <el-descriptions-item label="商品简介">{{ info.data.goodsIntroduce ? info.data.goodsIntroduce : '--' }}</el-descriptions-item>
    </el-descriptions>

  </div>
</template>

<script lang="ts" setup>
import { defineProps, reactive } from 'vue';
import { getInfoById } from '@/api/goods';

const props = defineProps({
  cateringId: {
    type: String,
    default: '',
  },
});

const loading = ref(false);

const info = reactive<any>({
  data: {
    id: undefined, // 商品id
    goodsTitle: undefined, // 商品名称
    goodsCategoryId: undefined, // 商品类目id
    goodsPrice: undefined, // 商品售价
    goodsSalesAmt: null, // 商品划线价
    sellingUnit: undefined, // 售卖单位
    inventory: undefined, // 商品库存
    specification: undefined, // 商品规格
    goodsImg: undefined, // 主图
    publicityImgList: [], // 宣传图
    shopId: undefined, // 门店id
    serviceId: undefined, // 服务区id
    serviceName: undefined, // 服务区の名称
    taxRate: undefined, // 税率
    updateTime: undefined, // 最后更新时间
    packageCode: undefined, // 图片包code 编辑时候要回传
    goodsIntroduce: undefined,
  },
});

/**
 * @description: 获取详细信息
 * @date: 2023-07-29 15:29:38
 * @params:
 */
function getInfo() {
  loading.value = true;
  getInfoById({
    id: props.cateringId,
  }).then((res) => {
    if (res.data.errno === 0) {
      info.data = { ...res.data.data };
    }
  }).finally(() => {
    loading.value = false;
  });
}

onMounted(() => {
  getInfo();
});
</script>

<style lang="scss" scoped>

</style>
