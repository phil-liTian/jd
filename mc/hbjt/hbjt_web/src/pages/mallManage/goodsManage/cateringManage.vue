<template>
  <div>
    <el-form
      class="lz-query-criteria"
      :label-width="105"
      status-icon
      ref="listQuery"
      :model="listQuery">

      <el-form-item label="商品ID" prop="goodsId">
        <el-input v-clearEmoij v-model.trim="listQuery.goodsId" placeholder="请输入商品ID" maxlength="30" clearable />
      </el-form-item>

      <el-form-item label="商品名称" prop="goodsTitle">
        <el-input v-clearEmoij v-model.trim="listQuery.goodsTitle" placeholder="请输入商品名称" maxlength="30" clearable />
      </el-form-item>

      <!--      <el-form-item label="商品状态" prop="status">-->
      <!--        <el-select v-model="listQuery.status" placeholder="请选择" clearable>-->
      <!--          <el-option-->
      <!--            v-for="item in statusOptions"-->
      <!--            :key="item.value"-->
      <!--            :label="item.label"-->
      <!--            :value="item.value"/>-->
      <!--        </el-select>-->
      <!--      </el-form-item>-->

      <el-form-item label="所属类目" prop="goodsCategoryId">
        <el-select v-model="listQuery.goodsCategoryId" placeholder="请选择" clearable>
          <el-option
            v-for="item in categoryOptions"
            :key="item.id"
            :label="item.name"
            :value="item.id" />
        </el-select>
      </el-form-item>

      <el-form-item label="售卖服务区" prop="serviceIdList">
        <el-select v-model="listQuery.serviceIdList" filterable multiple collapse-tags collapse-tags-tooltip placeholder="请输入售卖服务区（可多选）" clearable>
          <el-option
            v-for="item in serviceOptions"
            :key="item.id"
            :label="item.serviceAreaName"
            :value="item.id"
          />
        </el-select>
      </el-form-item>

      <el-form-item label="售卖门店" prop="shopIdList">
        <el-select v-model="listQuery.shopIdList" filterable multiple collapse-tags collapse-tags-tooltip placeholder="请输入售卖门店（可多选）" clearable>
          <el-option
            v-for="item in otherShopOptions"
            :key="item.id"
            :label="item.name"
            :value="item.id"
          />
        </el-select>
      </el-form-item>
      <div style="display: flex; margin-left: 20px">
        <el-button type="primary" @click="getTableData">查询</el-button>
        <el-button @click="reset">重置</el-button>
      </div>

    </el-form>

    <el-table v-loading="tableLoading" :data="tableData" element-loading-text="正在查询中。。。" border fit highlight-current-row>
      <el-table-column align="center" min-width="80" label="商品ID" prop="id" />
      <el-table-column align="center" label="商品名称" prop="goodsTitle" />
      <el-table-column align="center" label="所属类目" prop="goodsCategoryId">
        <template v-slot="scope">
          <sapn v-for="item in categoryOptions" :key="item.id">
            <span v-if="scope.row.goodsCategoryId == item.id">{{ item.name }}</span>
          </sapn>
        </template>
      </el-table-column>
      <el-table-column align="center" label="商品售价" prop="goodsPrice" />
      <el-table-column align="center" label="商品划线价" prop="goodsSalesAmt" />
      <el-table-column align="center" label="售卖服务区" prop="serviceName" />
      <el-table-column align="center" label="售卖门店" prop="shopName" />
      <el-table-column align="center" label="商品状态" prop="status">
        <template v-slot="scope">
          <sapn v-for="item in statusOptions" :key="item.value">
            <span v-if="scope.row.status == item.value">{{ item.label }}</span>
          </sapn>
        </template>
      </el-table-column>

      <el-table-column align="center" label="操作">
        <template v-slot="scope">
          <el-button size="small" v-permission="['GET /admin/goodsManage/getThirdPartyDetail']" type="primary" @click="detail(scope.row)">详情</el-button>
        </template>
      </el-table-column>
    </el-table>

    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="listQuery.pageNo"
      v-model:page-size="listQuery.pageSize"
      @pagination="getTableData" />

    <lz-dialog style="width: 900px" title="商品详情" v-model="dialogFormVisible">
      <div v-loading="loading" element-loading-text="正在获取信息。。。">
        <h2>商品基础信息</h2>
        <el-descriptions :column="2" border element-loading-text="正在查询中。。。">
          <el-descriptions-item min-width="140px" label="商品ID">{{ infoData.id ? infoData.id : '--' }}</el-descriptions-item>
          <el-descriptions-item min-width="140px" label="商品名称">{{ infoData.goodsTitle ? infoData.goodsTitle : '--' }}</el-descriptions-item>
          <el-descriptions-item label="商品类目">
            <sapn v-for="item in categoryOptions" :key="item.id">
              <span v-if="infoData.goodsCategoryId == item.id">{{ item.name }}</span>
            </sapn>
          </el-descriptions-item>
          <el-descriptions-item label="商品售价">{{ infoData.goodsPrice }}</el-descriptions-item>
          <el-descriptions-item label="商品划线价">{{ infoData.goodsSalesAmt ? infoData.goodsSalesAmt : '--' }}</el-descriptions-item>
          <el-descriptions-item label="售卖单位">{{ infoData.sellingUnit ? infoData.sellingUnit : '--' }}</el-descriptions-item>
          <!--          <el-descriptions-item label="商品库存">{{ infoData.inventory ? infoData.inventory : '&#45;&#45;' }}</el-descriptions-item>-->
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
          <el-descriptions-item label="售卖服务区">{{ infoData.serviceName }}</el-descriptions-item>
          <el-descriptions-item label="售卖门店">{{ shopNameMap[infoData.shopId] }}</el-descriptions-item>
          <el-descriptions-item label="商品销项税率">{{ infoData.taxRate ? (infoData.taxRate * 100).toFixed(2) + '%' : '--' }}</el-descriptions-item>
          <el-descriptions-item label="最后一次更新时间">{{ infoData.updateTime ? infoData.updateTime : '--' }}</el-descriptions-item>
          <el-descriptions-item label="商品简介">{{ infoData.goodsIntroduce ? infoData.goodsIntroduce : '--' }}</el-descriptions-item>
        </el-descriptions>

        <div class="center-all btns">
          <el-button
            @click="dialogFormVisible = false">
            关闭
          </el-button>
        </div>
      </div>

    </lz-dialog>

  </div>
</template>

<script>
import { getDetail, getList, goodsCategoryOptions, otherShopOptions, serviceOptions } from '@/api/otherGoodsManage';
import CheckInfo from '@/pages/check/components/checkInfo.vue';
import router from '@/router';

export default {
  name: 'cateringManage',
  components: { CheckInfo },
  data() {
    return {
      listQuery: {
        goodsId: null,
        goodsTitle: '',
        status: 3,
        goodsCategoryId: null,
        serviceIdList: [],
        shopIdList: [],
        pageNo: 1,
        pageSize: 20,
      },
      shopNameMap: {},
      statusOptions: [{
        value: null,
        label: '全部',
      }, {
        value: 1,
        label: '待提交',
      }, {
        value: 2,
        label: '待审核',
      }, {
        value: 3,
        label: '已上架',
      }, {
        value: 4,
        label: '已下架',
      }],
      categoryOptions: [],
      serviceOptions: [],
      otherShopOptions: [],
      tableLoading: false,
      tableData: [],
      total: 0,

      dialogFormVisible: false,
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

    };
  },
  created() {
    this.getTableData();
    this.goodsCategoryOptions();
    this.getServiceOptions();
    this.getOtherShopOptions();
  },
  methods: {
    goodsCategoryOptions() {
      goodsCategoryOptions({ goodsType: 5 })
        .then((response) => {
          this.categoryOptions = response.data.data;
        })
        .catch(() => {
          console.log('----请求失败----');
        });
    },
    getServiceOptions() {
      serviceOptions()
        .then((response) => {
          this.serviceOptions = response.data.data;
        })
        .catch(() => {
          console.log('----请求失败----');
        });
    },
    getOtherShopOptions() {
      otherShopOptions({ isThird: 5 })
        .then((response) => {
          this.otherShopOptions = response.data.data;
          response.data.data.forEach((item) => {
            this.shopNameMap[item.id] = item.name;
          });
        })
        .catch(() => {
          console.log('----请求失败----');
        });
    },
    getTableData() {
      this.tableLoading = true;
      getList(this.listQuery)
        .then((response) => {
          this.tableData = response.data.data.records;
          this.total = response.data.data.total;
          this.tableLoading = false;
        })
        .catch(() => {
          this.tableData = [];
          this.total = 0;
          this.tableLoading = false;
        });
    },
    reset() {
      this.listQuery.goodsId = null;
      this.listQuery.goodsTitle = '';
      this.listQuery.status = null;
      this.listQuery.goodsCategoryId = null;
      this.listQuery.serviceIdList = [];
      this.listQuery.shopIdList = [];
      this.getTableData();
    },

    detail(row) {
      this.dialogFormVisible = true;
      this.getDetail(row);
    },
    getDetail(row) {
      this.loading = true;
      getDetail({ id: row.id })
        .then((res) => {
          this.infoData = res.data.data;
          console.log(this.infoData, '--------------------');
        })
        .catch(() => {
          console.log('catch');
        })
        .finally(() => {
          this.loading = false;
        });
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

.btns {
  margin: 20px;
}
</style>
