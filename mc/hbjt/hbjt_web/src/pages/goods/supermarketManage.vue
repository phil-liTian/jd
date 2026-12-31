<template>
  <div class="lz-pane">
    <el-form
      class="lz-query-criteria"
      :label-width="100"
      :inline="true"
      @submit.prevent>
      <el-form-item style="width: 330px" label="商品SKUID" prop="goodsSkuId">
        <el-input v-clearEmoij v-model.trim="listQuery.goodsSkuId" placeholder="请输入商品SKUID" maxlength="20" clearable />
      </el-form-item>
      <el-form-item style="width: 330px" label="商品名称" prop="goodsTitle">
        <el-input v-clearEmoij v-model.trim="listQuery.goodsTitle" placeholder="请输入商品名称" maxlength="30" clearable />
      </el-form-item>
      <el-form-item style="width: 250px" label="所属类目" prop="goodsCategoryId">
        <el-select filterable placeholder="请选择所属类目" v-model.trim="listQuery.goodsCategoryId">
          <el-option
            v-for="item in categoryOptions"
            :key="item.id"
            :label="item.name"
            :value="item.id"
          />
        </el-select>
      </el-form-item>
      <el-form-item style="width: 250px" label="商品状态" prop="status">
        <el-select placeholder="请选择商品状态" v-model.trim="listQuery.status">
          <el-option
            v-for="item in statusOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item style="width: 330px" label="品牌名称" prop="goodsBrand">
        <el-input v-clearEmoij v-model.trim="listQuery.goodsBrand" placeholder="请输入品牌名称" maxlength="30" clearable />
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="search">查询</el-button>
        <el-button @click="reset">重置</el-button>
      </el-form-item>
    </el-form>
    <div class="addNew_btn">
      <el-button type="primary" @click="batchUpOrDownBefore(3)" v-permission="['POST /admin/goodsManage/batchUpOrDown']">批量上架</el-button>
      <el-button type="primary" @click="batchUpOrDownBefore(4)" v-permission="['POST /admin/goodsManage/batchUpOrDown']">批量下架</el-button>
    </div>
    <!-- 查询结果 -->
    <el-table @selection-change="handleSelectionChange" v-loading="listLoading" :data="list" element-loading-text="正在查询中。。。" border fit highlight-current-row>

      <el-table-column align="center" width="50" type="selection" />

      <el-table-column align="center" width="100px" label="商品ID" prop="id" />

      <el-table-column align="center" show-overflow-tooltip="" label="商品名称" prop="goodsTitle" />

      <el-table-column align="center" width="100px" label="商品编码" prop="goodsCode" />

      <el-table-column align="center" width="100" label="商品售价" prop="goodsPrice" />

      <el-table-column align="center" width="100px" label="商品划线价" prop="goodsSalesAmt" />

      <el-table-column align="center" width="130" label="品牌名称" prop="goodsBrand" />
      <el-table-column align="center" width="130" label="所属类目" prop="goodsCategory" />
      <el-table-column align="center" width="130" label="售卖服务区" prop="serviceName" />
      <el-table-column align="center" width="130" label="售卖门店" prop="shopName" />
      <el-table-column align="center" width="130" label="商品库存" prop="inventory" />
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

      <el-table-column align="center" label="操作" width="250" class-name="small-padding fixed-width">
        <template v-slot="scope">
          <el-button
            v-if="scope.row.status === 4"
            size="small"
            type="success"
            v-debounce
            @click="upOrDownBefore(scope.row.id, 3)"> 上架
          </el-button>
          <el-button
            v-if="scope.row.status === 3"
            type="danger"
            size="small"
            v-debounce
            @click="upOrDownBefore(scope.row.id, 4)"> 下架
          </el-button>
          <el-button
            size="small"
            type="primary"
            v-debounce
            @click="getDetail(scope.row.id)"> 详情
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
        <el-descriptions-item label="商品库存">{{ formatValue(detail.goodsInfo.inventory) }}</el-descriptions-item>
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
              v-if="detail.publicityImgList.length > 0"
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
            v-if="detail.goodsIntroduceImg.length > 0"
          />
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

<style scoped lang="scss">
.addNew_btn {
  display: flex;
  margin: 10px 20px 20px 10px;
}
</style>

<script>
import { getList, getAllCategories, batchUpOrDown, getSupermarketDetail } from '@/api/supermarketManage';
import { ElMessage } from 'element-plus';

export default {
  name: 'supermarketManage',
  data() {
    return {
      list: [],
      total: 0,
      listLoading: false,
      loading: false,
      listQuery: {
        pageNo: 1,
        pageSize: 20,
        goodsSkuId: '',
        goodsCategoryId: null,
        goodsTitle: '',
        status: null,
        goodsBrand: '',
        shopId: null,
      },
      detail: {
        goodsInfo: {},
        goodsImg: '',
        goodsIntroduceImg: [],
        publicityImgList: [],
      },
      dialogFormVisible: false,
      selectedList: [],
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
    };
  },
  created() {
    this.category();
    this.getList();
    this.shopInfo = localStorage.getItem('shopInfo');
    // if (JSON.stringify(this.shopInfo) === '{}' || this.shopInfo === null) {
    //   ElMessage.error({ message: '登录信息异常，请重新登录' });
    //   localStorage.removeItem('token');
    //   this.$router.push({ path: '/login' });
    // }
  },
  methods: {
    category() {
      getAllCategories({ goodsType: 2 })
        .then((response) => {
          this.categoryOptions = response.data.data;
          this.categoryOptions.unshift({ id: null, name: '全部' });
        })
        .catch(() => {
          this.categoryOptions = [];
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
    getList() {
      const tempShopInfo = localStorage.getItem('shopInfo');
      this.listQuery.shopId = tempShopInfo.id;
      this.listLoading = true;
      getList(this.listQuery)
        .then((response) => {
          this.list = response.data.data.records;
          this.total = response.data.data.total;
          this.listLoading = false;
        })
        .catch(() => {
          this.list = [];
          this.total = 0;
          this.listLoading = false;
        });
    },
    search() {
      this.listQuery.pageNo = 1;
      this.getList();
    },
    reset() {
      this.listQuery.goodsBrand = '';
      this.listQuery.status = null;
      this.listQuery.goodsCategoryId = null;
      this.listQuery.goodsSkuId = '';
      this.listQuery.goodsTitle = '';
      this.getList();
    },
    upOrDownBefore(id, type) {
      const param = { ids: [id], status: type };
      this.batchUpOrDown(param);
    },
    handleSelectionChange(val) {
      this.selectedList = val;
    },
    batchUpOrDownBefore(type) {
      if (this.selectedList.length <= 0) {
        ElMessage.error({ message: '请选择需要批量操作的商品' });
        return;
      }
      const ids = [];
      this.selectedList.forEach((item) => { ids.push(item.id); });
      const param = { ids, status: type };
      this.batchUpOrDown(param);
    },
    batchUpOrDown(param) {
      batchUpOrDown(param)
        .then((res) => {
          this.getList();
          ElMessage.success({
            title: '成功',
            message: '操作成功',
          });
          this.selectedList = [];
        }).catch((res) => {
          ElMessage.error({
            title: '失败',
            message: '操作失败',
          });
        });
    },
    getDetail(id) {
      this.dialogFormVisible = true;
      getSupermarketDetail({ id })
        .then((res) => {
          this.detail = res.data.data;
        }).catch((res) => {
          ElMessage.error({
            title: '失败',
            message: '操作失败',
          });
        });
    },
  },
};

</script>
