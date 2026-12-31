<template>
  <div class="lz-pane" v-loading="loading" element-loading-text="正在获取信息。。。">
    <h2>商品基础信息</h2>
    <el-descriptions :column="2" border element-loading-text="正在查询中。。。">
      <el-descriptions-item min-width="140px" label="商品ID">{{ infoData.id ? infoData.id : '--' }}</el-descriptions-item>
      <el-descriptions-item min-width="140px" label="商品名称">{{ infoData.goodsTitle ? infoData.goodsTitle : '--' }}</el-descriptions-item>
      <el-descriptions-item label="商品类目">
        <sapn v-for="item in categoryOptions" :key="item.id">
          <span v-if="infoData.goodsCategoryId == item.id">{{ item.name }}</span>
        </sapn>
      </el-descriptions-item>
      <el-descriptions-item label="商品售价">{{ infoData.goodsPrice}}</el-descriptions-item>
      <el-descriptions-item label="商品划线价">{{ infoData.goodsSalesAmt ? infoData.goodsSalesAmt : '--' }}</el-descriptions-item>
      <el-descriptions-item label="售卖单位">{{ infoData.sellingUnit ? infoData.sellingUnit : '--' }}</el-descriptions-item>
      <el-descriptions-item label="商品库存">{{ infoData.inventory ? infoData.inventory : '--' }}</el-descriptions-item>
      <el-descriptions-item label="商品规格">{{ infoData.specification ? infoData.specification : '--' }}</el-descriptions-item>
    </el-descriptions>

    <h2 style="margin-top: 60px">商品图片</h2>
    <el-descriptions :column="1" border element-loading-text="正在查询中。。。">
      <el-descriptions-item label="商品主图">
        <div class="demo-image__preview">
          <el-image
            v-if="infoData.goodsImg"
            style="width: 100px; height: 100px"
            :src="infoData.goodsImg"
            :preview-src-list="[infoData.goodsImg]"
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
            v-for="(item, index) in infoData.publicityImgList"
            style="width: 100px; height: 100px;margin-right: 10px"
            :src="item"
            :key="index"
            :preview-src-list="infoData.publicityImgList"
            :zoom-rate="1.2"
            :initial-index="index"
            fit="cover"
            v-if="infoData.publicityImgList.length > 0"
          />
          <span v-else>暂无图片</span>
        </div>
      </el-descriptions-item>
    </el-descriptions>

    <h2 style="margin-top: 60px">其他信息</h2>
    <el-descriptions :column="2" border element-loading-text="正在查询中。。。">
      <el-descriptions-item label="售卖服务区">{{infoData.serviceName}}</el-descriptions-item>
      <el-descriptions-item label="售卖门店">{{ infoData.shopId}}</el-descriptions-item>
      <el-descriptions-item label="商品销项税率">{{ infoData.taxRate ? (infoData.taxRate * 100).toFixed(2) : '--' }}%</el-descriptions-item>
      <el-descriptions-item label="最后一次更新时间">{{ infoData.updateTime ? infoData.updateTime : '--' }}</el-descriptions-item>
      <el-descriptions-item label="商品简介">{{ infoData.goodsIntroduce ? infoData.goodsIntroduce : '--' }}</el-descriptions-item>
    </el-descriptions>

    <div class="center-all btns">
      <el-button
        @click="handleClose">
        关闭
      </el-button>
    </div>

  </div>
</template>
<script>
import { closePage } from '@/components/tagNav';
import { getDetail, goodsCategoryOptions } from '@/api/otherGoodsManage';

export default {
  name: 'createInformation',
  data() {
    return {
      loading: false,
      infoData: {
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
      categoryOptions: [],
    };
  },

  created() {
    this.getDetail();
    this.goodsCategoryOptions();
  },

  methods: {
    getDetail() {
      this.loading = true;
      getDetail({ id: this.$route.query.id })
        .then((res) => {
          this.infoData = res.data.data;
          console.log(this.infoData, '--------------------');
        }).catch(() => {
          console.log('catch');
        }).finally(() => {
          this.loading = false;
        });
    },
    goodsCategoryOptions() {
      goodsCategoryOptions({ goodsType: 5 })
        .then((response) => {
          this.categoryOptions = response.data.data;
        })
        .catch(() => {
          console.log('----请求失败----');
        });
    },

    handleClose() {
      closePage(this.$router.push({ path: '/mallManage/otherGoodsManage', query: { _t: Date.now() } }));
    },
  },
};

</script>

<style lang="scss" scoped>
.pos-abs {
  position: absolute;
}
.pos-rlt {
  position: relative;
}
//水平居中
.center-horizontally {
  display: flex;
  align-items: center;
}
//垂直居中
.centre-horizontal {
  display: flex;
  flex-direction: column;
  align-items: center;
}
//水平垂直居中
.center-all {
  display: flex;
  align-items: center;
  justify-content: center;
}
//底部对齐
.bottom-align {
  display: flex;
  align-items: baseline;
}
.btns{
  margin: 20px;
}
</style>
