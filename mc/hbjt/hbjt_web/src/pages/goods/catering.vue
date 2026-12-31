/**
* @author: houmouren
* @description: 商品管理-餐饮
* @date: 2023-07-28 10:24:42
*/
<template>
  <div class="goods-catering lz-pane pos-rlt">
    <!-- description:筛选栏 -->
    <div class="screen-out center-horizontally">
      <div class="center-horizontally mr20">
        <div class="mr10">商品ID</div>
        <div>
          <el-input v-model="pageParams.id" />
        </div>
      </div>
      <div class="center-horizontally mr20">
        <div class="mr10">商品名称</div>
        <div>
          <el-input v-model="pageParams.goodsTitle" />
        </div>
      </div>
      <div class="center-horizontally mr20">
        <div class="mr10">商品状态</div>
        <div>
          <el-select v-model="pageParams.status" placeholder="请选择商品状态" clearable>
            <el-option
              v-for="item in gooosStateList"
              :key="item.id"
              :value="item.id"
              :label="item.name"
            />
          </el-select>
        </div>
      </div>
      <div class="screen-out-btns pos-abs">
        <el-button type="primary" @click="getTableData">查询</el-button>
        <el-button @click="reset">重置</el-button>
      </div>
    </div>

    <div class="mt20">
      <el-button type="primary" @click="createGoods" v-permission="['POST /admin/goodsManage/saveRepastGoods']">添加商品</el-button>
    </div>
    <!-- description:列表 -->
    <div class="tab-data">
      <el-table
        v-loading="tableLoading"
        :data="tableData"
        element-loading-text="正在查询中。。。"
        border
        fit
        highlight-current-row>

        <el-table-column align="center" label="商品ID" prop="id" />

        <el-table-column align="center" label="商品名称" prop="goodsTitle" />

        <el-table-column align="center" label="商品售价" prop="goodsPrice" />

        <el-table-column align="center" label="商品划线价" prop="goodsSalesAmt">
          <template v-slot="scope">
            {{scope.row.goodsSalesAmt ? scope.row.goodsSalesAmt : '--'}}
          </template>
        </el-table-column>

        <el-table-column align="center" label="售卖服务区" prop="serviceName" />

        <el-table-column align="center" label="售卖门店" prop="shopName" />

        <!--        <el-table-column align="center" label="商品库存" prop="inventory">-->
        <!--          <template v-slot="scope">-->
        <!--            <div class="center-all">-->
        <!--              <span class="mr5">{{scope.row.inventory}}</span>-->
        <!--              <el-icon @click="updateInventory(scope.row)" size="15px">-->
        <!--                <EditPen />-->
        <!--              </el-icon>-->
        <!--            </div>-->
        <!--          </template>-->
        <!--        </el-table-column>-->

        <el-table-column align="center" label="商品状态">
          <template v-slot="scope">
            {{goodsStateObj[scope.row.status]}}
          </template>
        </el-table-column>

        <el-table-column align="center" label="操作" width="250">
          <template v-slot="scope">
            <el-button
              type="warning"
              size="small"
              class="mt5"
              @click="comeReview(scope.row)"
              v-if="scope.row.status === 1"
            >提交审核
            </el-button>
            <el-button
              type="primary"
              size="small"
              class="mt5"
              v-if="scope.row.status === 3 || scope.row.status === 1"
              @click="updateInfo(scope.row)">
              编辑
            </el-button>
            <el-button
              type="primary"
              size="small"
              class="mt5"
              v-if="scope.row.status === 1"
              @click="getReviewList(scope.row)">
              审核记录
            </el-button>
            <el-button
              type="primary"
              size="small"
              class="mt5"
              v-if="scope.row.status !== 1"
              @click="showDetail(scope.row)">
              详情
            </el-button>
            <el-button
              size="small"
              class="mt5"
              v-if="scope.row.status === 4"
              @click="racking(scope.row, 1)">
              上架
            </el-button>
            <el-button
              size="small"
              class="mt5"
              v-if="scope.row.status === 3"
              @click="racking(scope.row, 2)">
              下架
            </el-button>
          </template>
        </el-table-column>
      </el-table>
      <pagination
        v-show="total > 0"
        :total="total"
        v-model:current-page="pageParams.pageNum"
        v-model:page-size="pageParams.pageSize"
        @pagination="getTableData" />
    </div>

    <!-- description:创建修改 -->
    <div>
      <lz-dialog style="width: 800px" :title="operation === 0 ? '创建商品' : '修改商品'" v-model="operationGoodsProp">
        <operationCatering v-if="operationGoodsProp" @saveOver="saveOver" :operation="operation" :goodsId="goodsId" />
      </lz-dialog>
    </div>

    <!-- description:审核记录 -->
    <div>
      <div class="tab-data">
        <lz-dialog style="width: 800px" title="审核记录" v-model="recordProp">
          <el-table
            v-loading="tableLoading"
            :data="recordList"
            element-loading-text="正在查询中。。。"
            border
            fit
            highlight-current-row>

            <el-table-column align="center" label="审核人" prop="handler">
              <template v-slot="scope">
                {{scope.row.handler ? scope.row.handler : '--'}}
              </template>
            </el-table-column>

            <el-table-column align="center" label="审核时间" prop="processingTime">
              <template v-slot="scope">
                {{scope.row.processingTime ? scope.row.processingTime : '--'}}
              </template>
            </el-table-column>

            <el-table-column align="center" label="审核结果" prop="treatmentState">
              <template v-slot="scope">
                {{scope.row.treatmentState === 1 ? '通过' : scope.row.treatmentState === 2 ? '驳回' : '--'}}
              </template>
            </el-table-column>

            <el-table-column align="center" label="备注" prop="remark">
              <template v-slot="scope">
                {{scope.row.remark ? scope.row.remark : '--'}}
              </template>
            </el-table-column>

          </el-table>
          <pagination
            v-show="recordPage.total > 0"
            :total="recordPage.total"
            v-model:current-page="recordPage.pageNo"
            v-model:page-size="recordPage.pageSize"
            @pagination="getTableData" />
          <div class="center-all mt20">
            <el-button size="default" @click="recordProp = false">取消</el-button>
          </div>
        </lz-dialog>
      </div>
    </div>

    <!-- description:创建修改 -->
    <div>
      <lz-dialog style="width: 800px" :title="''" v-model="cateringProp">
        <cateringInfo v-if="cateringProp" :cateringId="cateringId" />
        <div class="center-all mt20">
          <el-button size="default" @click="recordProp = false">取消</el-button>
        </div>
      </lz-dialog>
    </div>

    <!-- description:修改库存 -->
    <div>
      <lz-dialog style="width: 600px" :title="''" v-loading="loading" v-model="inventoryProp">
        <div>
          <el-form
            ref="inventoryRef"
            :rules="inventoryRules"
            :model="inventoryForm"
            label-position="right"
            style="padding-left: 50px"
            :label-width="100"
          >
            <el-form-item label="库存：" prop="inventory">
              <el-input-number
                v-clearEmoij
                :min="0"
                :controls="false"
                :max="99999"
                v-model.trim="inventoryForm.inventory"
                class="w300"
                clearable
                placeholder="请输入库存数量"
                maxlength="20"
                show-word-limit />
            </el-form-item>
          </el-form>
        </div>
        <div class="center-all mt40">
          <el-button size="default" type="primary" @click="chagneInventory">确认</el-button>
          <el-button size="default" @click="inventoryProp = false">取消</el-button>
        </div>
      </lz-dialog>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { reactive, ref } from 'vue';
import operationCatering from './components/operationCatering.vue';
import cateringInfo from './components/cateringInfo.vue';
import { comeUpForReview, getRepastGoodsList, getReviewRecord, repastUpOrDown, updateRepastGoods, updateRepastInventory } from '@/api/goods';
import { ElMessageBox } from 'element-plus';
import AuthUtils from '@/utils/auth';

interface gooosStateObj {
  id?: number | undefined,
  name?: string,
}

// ------------------------------------------>起始处 description:变量

// ------>起始处 description:商品列表
const pageParams = reactive<any>({
  pageNum: 1,
  pageSize: 20,
  id: undefined,
  goodsTitle: undefined,
  goodsCategoryId: undefined,
  status: undefined,
});
const total = ref(3);
const tableData = reactive<any[]>([]);
const tableLoading = ref(false);
const operationGoodsProp = ref(false);
const operation = ref(0);// 0：创建，1：修改
const goodsTitle = ref('');
const gooosStateList = reactive<Array<gooosStateObj>>([
  {
    id: undefined,
    name: '全部',
  }, {
    id: 1,
    name: '待提交',
  }, {
    id: 2,
    name: '待审核',
  }, {
    id: 3,
    name: '已上架',
  }, {
    id: 4,
    name: '已下架',
  },
]);
const goodsStateObj = {
  1: '待提交',
  2: '待审核',
  3: '已上架',
  4: '已下架',
};
// ======>结束处 description:商品列表

// ------>起始处 description:审核记录
const recordProp = ref(false);
const recordPage = reactive({
  pageNo: 1,
  pageSize: 20,
  total: 0,
  id: '',
});
const recordList = reactive<any[]>([]);
const recordId = ref(0);
// ======>结束处 description:审核记录

// ------>起始处 description:商品详情
const cateringProp = ref(false);
const cateringId = ref('');
// ======>结束处 description:商品详情

// ------>起始处 description:修改
const goodsId = ref('');
// ======>结束处 description:修改

// ------>起始处 description:单独修改库存
const inventoryProp = ref(false);
const inventory = ref(0);
// ======>结束处 description:单独修改库存

const inventoryForm = reactive<any>({
  inventory: undefined,
});
const inventoryRules = reactive({
  inventory: [
    { required: true, message: '库存数量不可为空', trigger: ['blur', 'change'] },
  ],
});
const loading = ref(false);

// ==========================================>结束处 description:变量

// ------------------------------------------>起始处 description:函数

/**
 * @description:
 * @date: 2023-07-28 11:39:49
 * @params:页码变化
 */
const getTableData = () => {
  tableLoading.value = true;
  const param = {
    ...pageParams,
  };
  getRepastGoodsList(param).then((res) => {
    if (res.data.errno === 0) {
      tableData.length = 0;
      tableData.push(...res.data.data.records);
    }
  }).catch(() => {
    tableData.length = 0;
  }).finally(() => {
    tableLoading.value = false;
  });
};

/**
 * @description:创建
 * @date: 2023-07-28 14:14:28
 * @params:
 */
const createGoods = () => {
  operationGoodsProp.value = true;
  operation.value = 0;
};

/**
 * @description: 创建完成
 * @date: 2023-07-28 17:48:01
 * @params:
 */
const saveOver = () => {
  operationGoodsProp.value = false;
  getTableData();
};

/**
 * @description: 重置按钮
 * @date: 2023-07-29 11:51:48
 * @params:
 */
function reset() {
  Object.keys(pageParams).forEach((key:string) => {
    if (key !== 'pageNum' && key !== 'pageSize') {
      pageParams[key] = undefined;
    }
  });
  pageParams.pageNum = 1;
  getTableData();
}

/**
 * @description: 提交审核
 * @date: 2023-07-29 13:44:22
 * @params:
 */
function comeReview(row:any) {
  ElMessageBox.confirm('确定要提交审核吗?', '警告', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(async () => {
    comeUpForReview({
      id: row.id,
    }).then((res) => {
      if (res.data.errno === 0) {
        ElMessage.success('提交成功');
        getTableData();
      }
    });
  });
}

// ------>起始处 description:审核记录
/**
 * @description: 获取审核记录
 * @date: 2023-07-29 14:15:57
 * @params:
 */
function getReviewList(row:any) {
  recordPage.id = row.id;
  getReviewRecord(recordPage).then((res) => {
    if (res.data.errno === 0) {
      recordList.length = 0;
      recordList.push(...res.data.data.records);
      recordProp.value = true;
      recordPage.total = res.data.data.total;
    }
  });
}

// ======>结束处 description:审核记录

/**
 * @description: 展示详细信息
 * @date: 2023-07-29 15:17:02
 * @params:
 */
function showDetail(row:any) {
  cateringId.value = row.id;
  cateringProp.value = true;
}

/**
 * @description: 上下架
 * @date: 2023-07-29 15:44:27
 * @params:
 */
function racking(row:any, type:number) {
  ElMessageBox.confirm(`确定要${type === 2 ? '下架' : '上架'}该商品吗?`, '警告', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(async () => {
    repastUpOrDown({
      id: row.id,
      status: type,
    }).then((res) => {
      if (res.data.errno === 0) {
        ElMessage.success('操作成功');
        getTableData();
      }
    });
  });
}

/**
 * @description: 修改
 * @date: 2023-07-29 16:06:22
 * @params:
 */
function updateInfo(row:any) {
  operation.value = 1;
  operationGoodsProp.value = true;
  goodsId.value = row.id;
}

/**
 * @description: 单独修改库存
 * @date: 2023-07-29 16:49:41
 * @params:
 */
function updateInventory(row:any) {
  inventoryProp.value = true;
  Object.assign(inventoryForm, row);
}

/**
 * @description: 单独修改库存入库
 * @date: 2023-07-31 09:17:22
 * @params:
 */
function chagneInventory() {
  ElMessageBox.confirm('确定要修改该库存吗?', '警告', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(async () => {
    loading.value = true;
    updateRepastInventory({
      id: inventoryForm.id,
      number: inventoryForm.inventory,
    }).then((res) => {
      if (res.data.errno === 0) {
        ElMessage.success('库存修改成功');
      }
      inventoryProp.value = false;
      getTableData();
    }).finally(() => {
      loading.value = false;
    });
  });
}

// ==========================================>结束处 description:函数

onMounted(() => {
  getTableData();
});
</script>

<style lang="scss" scoped>

.goods-catering {
  .pos-abs {
    position: absolute;
  }

  .pos-rlt {
    position: relative;
  }

  .mt20{
    margin-top: 20px;
  }

  .w300 {
    width: 300px;
  }
  .mt5{
    margin-bottom: 5px;
  }
  .mr5{
    margin-right: 5px;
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

  .mr20 {
    margin-right: 20px;
  }

  .mt40{
    margin-top: 40px;
  }

  .mr10 {
    margin-right: 10px;
  }

  .mt20 {
    margin-top: 20px;
  }

  .screen-out {
    display: flex;
    flex-wrap: wrap;
    padding-right: 200 rpx;

    .screen-out-btns {
      right: 20px;
    }
  }

  .tab-data {
    margin-top: 20px;
  }
}
</style>
