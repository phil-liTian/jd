<template>
  <div class="lz-pane">
    <el-form
      class="lz-query-criteria"
      :label-width="90"
      :inline="true"
      @submit.prevent>
      <div style="width: 100%; display: flex; flex-wrap: wrap">
        <el-form-item label="商品SKUID" prop="goodsSkuId">
          <el-input oninput="value=value.replace(/[\W]/g,'')" v-model.trim="listQuery.goodsSkuId" placeholder="请输入商品SKUID" maxlength="20" clearable />
        </el-form-item>

        <el-form-item label="商品名称" prop="goodsTitle">
          <el-input v-clearEmoij v-model.trim="listQuery.goodsTitle" placeholder="请输入商品名称" maxlength="30" clearable />
        </el-form-item>

        <el-form-item label="所属类目" prop="goodsCategoryId">
          <el-select filterable placeholder="请选择所属类目" v-model.trim="listQuery.goodsCategoryId">
            <el-option
              v-for="item in categoryOptions"
              :key="item.id"
              :label="item.name"
              :value="item.id"
            />
          </el-select>
        </el-form-item>

        <el-form-item label="商品状态" prop="status">
          <el-select placeholder="请选择商品状态" v-model.trim="listQuery.status">
            <el-option
              v-for="item in statusOptions"
              :key="item.value"
              :label="item.label"
              :value="item.value"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="品牌名称" prop="goodsBrand">
          <el-input v-clearEmoij v-model.trim="listQuery.goodsBrand" placeholder="请输入品牌名称" maxlength="30" clearable />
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
          <el-button type="primary" @click="search">查询</el-button>
          <el-button @click="reset">重置</el-button>
          <el-button v-permission="['POST /admin/goodsManage/getParamGoodsList']" type="primary" @click="picManage">管理商品图片</el-button>
        </div>

      </div>

    </el-form>
    <!-- 查询结果 -->
    <el-table v-loading="tableLoading" style="margin-top: 10px" :data="tableData" element-loading-text="正在查询中。。。" border fit highlight-current-row>

      <el-table-column align="center" width="80px" label="商品ID" prop="id" />

      <el-table-column align="center" show-overflow-tooltip="" label="商品名称" prop="goodsTitle" />

      <el-table-column align="center" label="商品编码" prop="goodsCode" />

      <el-table-column align="center" label="商品图片" prop="goodsImg">
        <template v-slot="scope">
          <el-image :src="scope.row.goodsImg" style="width: 60px; height: 60px;" fit="cover">
            <template #error>
              <div style="line-height: 60px">--</div>
            </template>
          </el-image>
        </template>
      </el-table-column>

      <el-table-column align="center" label="商品售价" prop="goodsPrice" />

      <el-table-column align="center" label="商品划线价" prop="goodsSalesAmt" />

      <el-table-column align="center" label="品牌名称" prop="goodsBrand" />

      <el-table-column align="center" label="所属类目" prop="goodsCategory" />

      <el-table-column align="center" label="售卖服务区" prop="serviceName" />

      <el-table-column align="center" label="售卖门店" prop="shopName" />

      <el-table-column align="center" width="130" label="商品状态" prop="status">
        <template v-slot="scope">
          <span v-if="scope.row.status === 3">
            已上架
          </span>
          <span v-if="scope.row.status === 4">
            已下架
          </span>
        </template>
      </el-table-column>

      <el-table-column align="center" label="操作" class-name="small-padding fixed-width">
        <template v-slot="scope">
          <el-button
            size="small"
            type="primary"
            v-debounce
            v-permission="['GET /admin/goodsManage/getBaiGoodsById']"
            @click="getDetail(scope.row)"> 详情
          </el-button>
        </template>
      </el-table-column>

    </el-table>

    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="listQuery.pageNo"
      v-model:page-size="listQuery.pageSize"
      @pagination="getList" />
  </div>

  <!-- 弹出框 详情 -->
  <lz-dialog style="width: 900px" title="商品详情" v-model="dialogFormVisible">
    <div v-loading="loading">
      <h2>商品基础信息</h2>
      <el-descriptions :column="2" border element-loading-text="正在查询中。。。">
        <el-descriptions-item min-width="140px" label="商品ID">{{ formatValue(detail.goodsInfo.id) }}</el-descriptions-item>
        <el-descriptions-item min-width="140px" label="商品名称">{{ formatValue(detail.goodsInfo.goodsTitle) }}</el-descriptions-item>
        <el-descriptions-item label="商品编码">{{ formatValue(detail.goodsInfo.goodsCode) }}</el-descriptions-item>
        <el-descriptions-item label="商品类目">{{ formatValue(detail.goodsInfo.goodsCategoryAll) }}</el-descriptions-item>
        <el-descriptions-item label="商品售价">{{ formatValue(detail.goodsInfo.goodsPrice) }}</el-descriptions-item>
        <el-descriptions-item label="商品划线价">{{ formatValue(detail.goodsInfo.goodsSalesAmt) }}</el-descriptions-item>
        <el-descriptions-item label="售卖服务区">{{ formatValue(detail.goodsInfo.serviceName) }}</el-descriptions-item>
        <el-descriptions-item label="售卖门店">{{ formatValue(detail.goodsInfo.shopName) }}</el-descriptions-item>
        <!--        <el-descriptions-item label="商品库存">{{ formatValue(detail.goodsInfo.inventory) }}</el-descriptions-item>-->
        <el-descriptions-item label="品牌名称">{{ formatValue(detail.goodsInfo.goodsBrand) }}</el-descriptions-item>
        <el-descriptions-item label="售卖单位">{{ formatValue(detail.goodsInfo.sellingUnit) }}</el-descriptions-item>
        <el-descriptions-item label="商品状态">{{ formatStatusValue(detail.goodsInfo.status) }}</el-descriptions-item>
        <el-descriptions-item label="商品销项税率">{{ formatTaxRate(detail.goodsInfo.taxRate) }}</el-descriptions-item>
        <el-descriptions-item label="商品规格">{{ formatValue(detail.goodsInfo.specification) }}</el-descriptions-item>
        <el-descriptions-item label="最后一次更新时间">{{ formatValue(detail.goodsInfo.updateTime) }}</el-descriptions-item>
      </el-descriptions>
      <h2>商品图片</h2>
      <el-descriptions :column="1" border element-loading-text="正在查询中。。。">
        <el-descriptions-item label="商品主图">
          <div class="demo-image__preview">
            <el-image
              v-if="detail.goodsImg"
              style="width: 100px; height: 100px"
              :src="detail.goodsImg"
              :preview-src-list="[detail.goodsImg]"
              :zoom-rate="1.2"
              :initial-index="4"
              fit="cover"
            />
            <span v-else>暂无图片</span>
          </div>
        </el-descriptions-item>
        <el-descriptions-item label="商品宣传图">
          <template #label>
            <div style="width: 90px;">商品宣传图</div>
          </template>
          <div class="demo-image__preview">
            <el-image
              v-for="(item, index) in detail.publicityImgList"
              style="width: 100px; height: 100px;margin-right: 10px"
              :src="item"
              :key="index"
              :preview-src-list="detail.publicityImgList"
              :zoom-rate="1.2"
              :initial-index="index"
              fit="cover"
              v-if="detail.publicityImgList"
            />
            <span v-else>暂无图片</span>
          </div>
        </el-descriptions-item>
        <el-descriptions-item label="商品图片简介">
          <el-image
            v-for="(item, index) in detail.goodsIntroduceImg"
            style="width: 100px; height: 100px;margin-right: 10px;"
            :src="item"
            :key="index"
            :preview-src-list="detail.goodsIntroduceImg"
            :zoom-rate="1.2"
            :initial-index="index"
            fit="cover"
            v-if="detail.goodsIntroduceImg"
          />
          <span v-else>暂无图片</span>
        </el-descriptions-item>
      </el-descriptions>
    </div>
    <template #footer>
      <span style="margin-top: 10px; display: flex; justify-content: center">
        <el-button @click="dialogFormVisible = false">关闭</el-button>
      </span>
    </template>
  </lz-dialog>

</template>

<style lang="scss" scoped>
.addNew_btn {
  display: flex;
  margin: 10px 20px 20px 10px;
}

</style>

<script>
import { getAllCategories, getSupermarketDetail } from '@/api/supermarketManage';
import { ElMessage } from 'element-plus';
import { otherShopOptions, serviceOptions } from '@/api/otherGoodsManage';
import { getList, getZbGoodsDetail } from '@/api/zbGoodsManage';

export default {
  name: 'zbGoodsManage',
  data() {
    return {
      listQuery: {
        pageNo: 1,
        pageSize: 20,
        goodsSkuId: '',
        goodsCategoryId: null,
        goodsTitle: '',
        status: null,
        goodsBrand: '',
        serviceIdList: [],
        shopIdList: [],
      },
      categoryOptions: [],
      statusOptions: [
        {
          value: null,
          label: '全部',
        }, {
          value: 3,
          label: '已上架',
        }, {
          value: 4,
          label: '已下架',
        }],
      serviceOptions: [],
      otherShopOptions: [],

      tableData: [],
      total: 0,
      tableLoading: false,

      dialogFormVisible: false,
      loading: false,
      detail: {
        goodsInfo: {},
        goodsImg: '',
        goodsIntroduceImg: [],
        publicityImgList: [],
      },

    };
  },
  created() {
    this.category();
    this.getServiceOptions();
    this.getOtherShopOptions();
    this.getList();
  },
  methods: {
    category() {
      getAllCategories({ goodsType: 2 })
        .then((response) => {
          this.categoryOptions = response.data.data;
          this.categoryOptions.unshift({
            id: null,
            name: '全部',
          });
        })
        .catch(() => {
          this.categoryOptions = [];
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
      otherShopOptions({ isThird: 2 })
        .then((response) => {
          this.otherShopOptions = response.data.data;
        })
        .catch(() => {
          console.log('----请求失败----');
        });
    },
    getList() {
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
    search() {
      this.listQuery.pageNo = 1;
      this.getList();
    },
    reset() {
      this.listQuery.goodsSkuId = '';
      this.listQuery.goodsTitle = '';
      this.listQuery.goodsCategoryId = null;
      this.listQuery.status = null;
      this.listQuery.goodsBrand = '';
      this.listQuery.serviceIdList = [];
      this.listQuery.shopIdList = [];
      this.getList();
    },
    getDetail(row) {
      this.dialogFormVisible = true;
      getZbGoodsDetail({ id: row.id })
        .then((res) => {
          this.detail = res.data.data;
          this.detail.goodsInfo.goodsCategory = row.goodsCategory;
        })
        .catch((res) => {
          ElMessage.error({
            title: '失败',
            message: '操作失败',
          });
        });
    },
    formatValue(val) {
      return !val ? '--' : val;
    },
    formatStatusValue(val) {
      if (val === 3) {
        return '已上架';
      }
      return '已下架';
    },
    formatTaxRate(val) {
      if (val === null || val === '') {
        return '--';
      }
      return `${(val * 100).toFixed(2)}%`;
    },

    picManage() {
      this.$router.push({ path: '/mallManage/goodsImages' });
    },

  },
};

</script>
