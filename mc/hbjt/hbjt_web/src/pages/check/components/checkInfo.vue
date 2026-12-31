<template>
  <div v-loading="loading">
    <h2>商品基础信息</h2>
    <el-descriptions :column="2" border element-loading-text="正在查询中。。。">
      <el-descriptions-item min-width="140px" label="商品ID">{{ info.data.id ? info.data.id : '--' }}</el-descriptions-item>
      <el-descriptions-item min-width="140px" label="商品名称">{{ info.data.goodsTitle ? info.data.goodsTitle : '--' }}</el-descriptions-item>
      <el-descriptions-item label="商品类目">{{ goodsCategoryMap[info.data.goodsCategoryId]}}</el-descriptions-item>
      <el-descriptions-item label="商品售价">{{ info.data.goodsPrice}}</el-descriptions-item>
      <el-descriptions-item label="商品划线价">{{ info.data.goodsSalesAmt ? info.data.goodsSalesAmt : '--' }}</el-descriptions-item>
      <el-descriptions-item label="售卖单位">{{ info.data.sellingUnit ? info.data.sellingUnit : '--' }}</el-descriptions-item>
      <!--      <el-descriptions-item label="商品库存">{{ info.data.inventory ? info.data.inventory : '&#45;&#45;' }}</el-descriptions-item>-->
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
      <el-descriptions-item label="售卖门店">{{ shopNameMap[info.data.shopId]}}</el-descriptions-item>
      <el-descriptions-item label="商品销项税率">{{ info.data.taxRate ? (info.data.taxRate * 100).toFixed(2) + '%' : '--' }}</el-descriptions-item>
      <el-descriptions-item label="最后一次更新时间">{{ info.data.updateTime ? info.data.updateTime : '--' }}</el-descriptions-item>
      <el-descriptions-item label="商品简介">{{ info.data.goodsIntroduce ? info.data.goodsIntroduce : '--' }}</el-descriptions-item>
    </el-descriptions>

    <!-- description: 操作按钮-->
    <div class="center-all btns">
      <template v-if="props.operation === '1'">
        <el-button
          type="primary"
          v-debounce
          size="small"
          v-permission="['POST /admin/auditCenter/updateStatus']"
          @click="updateToStatus(1)"
        >
          通过
        </el-button>
        <el-button
          size="small"
          type="primary"
          v-permission="['POST /admin/auditCenter/updateStatus']"
          @click="backOperation"
        >
          退回
        </el-button>
      </template>
      <el-button
        size="small"
        @click="changeShow = false;">
        取消
      </el-button>
    </div>

    <!-- description: 审核记录-->
    <div>
      <el-table
        v-loading="listLoading"
        :data="recordList"
        element-loading-text="正在查询中。。。"
        border
        fit
        highlight-current-row>
        <el-table-column align="center" label="审核人" prop="handler" />
        <el-table-column align="center" label="审核时间" prop="submitTime" />
        <el-table-column align="center" label="审核结果" prop="treatmentState">
          <template v-slot="scope">
            {{scope.row.treatmentState === 1 ? '通过' : '驳回'}}
          </template>
        </el-table-column>
        <el-table-column align="center" label="备注" prop="remark">
          <template v-slot="scope">
            {{scope.row.remark || '--'}}
          </template>
        </el-table-column>
      </el-table>
      <pagination
        v-if="recordList.length > 0"
        :total="pageParams.total"
        v-model:current-page="pageParams.pageNum"
        v-model:page-size="pageParams.pageSize"
        @pagination="getReviewRecordList()" />
    </div>

    <!-- description: 退回弹窗-->
    <lz-dialog style="width: 500px" title="退回" v-model="backPopup">
      <el-form>
        <el-form-item label="备注">
          <div style="width: 100%">
            <el-input
              type="textarea"
              maxlength="50"
              show-word-limit
              style="height: 50px"
              v-model="remark"
            />
          </div>
        </el-form-item>
      </el-form>
      <div class="center-all btns">
        <el-button v-debounce @click="updateToStatus(2)" type="primary">确定</el-button>
        <el-button @click="backPopup = false">取消</el-button>
      </div>
    </lz-dialog>
  </div>
</template>

<script lang="ts" setup>
import { computed, defineProps, reactive, ref, defineEmits } from 'vue';
import { getDetail, updateStatus, getAllCategories, getReviewRecord, getShopNameList, goodsCategoryOptions } from '@/api/check';
import { ElMessageBox } from 'element-plus';

const props = defineProps({
  cateringId: {
    type: String,
    default: '',
  },
  checkInfoPop: {
    type: Boolean,
    default: false,
  },
  operation: {
    type: String,
    default: '1',
  },
  shopObj: {
    type: Object,
    default: null,
  },
  goodsCategoryObj: {
    type: Object,
    default: null,
  },
});
const emit = defineEmits(['update:checkInfoPop', 'refresh']);
const changeShow = computed<any>({
  get() {
    return props.checkInfoPop;
  },
  set(val: number) {
    emit('update:checkInfoPop', val);
  },
});
// ------------------------------------------>起始处 description:变量

const loading = ref(false);
const backPopup = ref(false);
// ------>起始处 description:审核记录
const recordProp = ref(false);
const recordPage = reactive({
  pageNo: 1,
  pageSize: 20,
  total: 0,
  id: '',
});
const shopNameMap = reactive({});
const goodsCategoryMap:any = reactive({});
const recordList = reactive<any[]>([]);
const recordId = ref(0);
// ======>结束处 description:审核记录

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

const remark = ref('');

const pageParams = reactive({
  pageNo: 1,
  pageSize: 20,
  total: 0,
});

// ==========================================>结束处 description:变量

// ------------------------------------------>起始处 description:函数

/**
 * @description: 获取详细信息 （包含审核记录）
 * @date: 2023-07-29 15:29:38
 * @params:
 */
function getInfo() {
  loading.value = true;
  getDetail({
    goodsId: props.cateringId,
    ...pageParams,
  }).then((res:any) => {
    if (res.data.errno === 0) {
      info.data = { ...res.data.data };
    }
  }).finally(() => {
    loading.value = false;
  });
}

const listLoading = ref(false);
/**
 * @description: 审核记录
 * @date: 2023-08-10 19:17:46
 * @params:
 */
function getReviewRecordList() {
  listLoading.value = true;
  getReviewRecord({
    id: props.cateringId,
    ...pageParams,
  }).then((res:any) => {
    pageParams.total = res.data.data.total;
    Object.assign(recordList, res.data.data.records);
  }).finally(() => {
    listLoading.value = false;
  });
}

/**
 * @description: 退回操作
 * @date: 2023-08-03 14:18:10
 * @params:
 */
function backOperation() {
  backPopup.value = true;
}
// ------>起始处 description:审核记录

/**
 * @description: 通过或退回审核
 * @date: 2023-08-03 17:54:17
 * @params: type 1：通过 2：驳回
 */

function updateToStatus(type:number) {
  ElMessageBox.confirm(`确定要${type === 2 ? '退回审核' : '通过审核'}吗?`, '警告', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
    confirmButtonClass: 'el-button--primary',
  }).then(() => {
    const param = {
      goodsId: props.cateringId, // 商品id
      remark: '',
      treatmentState: type, // 处理状态 1：通过 2：驳回
    };
    if (type === 2) {
      param.remark = remark.value;
    }
    updateStatus(param).then((res:any) => {
      if (res.data.errno === 0) {
        ElMessage.success('操作成功');
        backPopup.value = false;
        recordProp.value = false;
        changeShow.value = false;
        emit('refresh');
      }
    });
  });
}

const getShopName = () => {
  getShopNameList({ isThird: 5 }).then((res) => {
    res.data.data.forEach((item:any) => {
      shopNameMap[item.id] = item.name;
    });
  });
};

const goodsCategoryList = () => {
  goodsCategoryOptions({ goodsType: 5 }).then((res) => {
    res.data.data.forEach((item:any) => {
      goodsCategoryMap[item.id] = item.name;
    });
  });
};

// ======>结束处 description:审核记录

// ==========================================>结束处 description:函数

onMounted(() => {
  getInfo();
  getReviewRecordList();
  getShopName();
  goodsCategoryList();
});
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
