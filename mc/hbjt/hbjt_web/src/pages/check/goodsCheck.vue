/**
* @author: houmouren
* @description: 商品审核
* @date: 2023-08-03 11:00:08
*/
<template>
  <div class="goods-catering lz-pane pos-rlt">
    <el-tabs v-model="activeName" class="demo-tabs" @tab-click="handleClick">
      <el-tab-pane label="待审核" name="1"/>
      <el-tab-pane label="已审核" name="2"/>
    </el-tabs>
    <!-- description:筛选栏 -->
    <div class="screen-out center-horizontally pos-rlt">
      <div class="center-horizontally mr20 mt10">
        <div class="mr10">商品ID</div>
        <div>
          <el-input v-clearEmoij v-model.trim="pageParams.id"/>
        </div>
      </div>
      <div class="center-horizontally mr20 mt10">
        <div class="mr10">商品名称</div>
        <div>
          <el-input v-clearEmoij v-model.trim="pageParams.goodsTitle"/>
        </div>
      </div>
      <template v-if="activeName === '1'">
        <div class="center-horizontally mr20 mt10">
          <div class="mr10">商品类型</div>
          <div>
            <el-select v-model="pageParams.goodsType" placeholder="请选择商品状态" clearable>
              <el-option
                v-for="item in gooosStateList"
                :key="item.id"
                :value="item.id"
                :label="item.name"
              />
            </el-select>
          </div>
        </div>
        <div class="center-horizontally mr20 mt10">
          <div class="mr10">售卖服务区</div>
          <div>
            <el-select v-model="pageParams.serviceIdList" filterable collapse-tags multiple placeholder="请选择售卖服务区" clearable>
              <el-option
                v-for="item in serviceAreaOption"
                :key="item.id"
                :value="item.id"
                :label="item.serviceAreaName"
              />
            </el-select>
          </div>
        </div>
        <div class="center-horizontally mr20 mt10">
          <div class="mr10">售卖门店</div>
          <div>
            <el-select v-model="pageParams.shopIdList" filterable collapse-tags multiple placeholder="请选择售卖门店" clearable>
              <el-option
                v-for="item in shopOptions"
                :key="item.id"
                :value="item.id"
                :label="item.name"
              />
            </el-select>
          </div>
        </div>
      </template>
      <template v-else>
        <div class="center-horizontally mr20 mt10">
          <div class="mr10">审核状态</div>
          <div>
            <el-select v-model="pageParams.treatmentState" placeholder="请选择审核状态" clearable>
              <el-option
                v-for="item in stateList"
                :key="item.id"
                :value="item.id"
                :label="item.name"
              />
            </el-select>
          </div>
        </div>
      </template>
      <div class="screen-out-btns pos-abs">
        <el-button type="primary" @click="getTableData">查询</el-button>
        <el-button @click="reset">重置</el-button>
      </div>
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

        <el-table-column align="center" label="商品ID" prop="id"/>

        <el-table-column align="center" label="商品名称" prop="goodsTitle"/>

        <el-table-column align="center" label="商品售价" prop="goodsPrice"/>

        <el-table-column align="center" label="商品划线价" prop="goodsSalesAmt">
          <template v-slot="scope">
            {{ scope.row.goodsSalesAmt ? scope.row.goodsSalesAmt : '--' }}
          </template>
        </el-table-column>

        <el-table-column align="center" label="售卖服务区" prop="serviceName">
          <template v-slot="scope">
            {{ serviceAreaObj[scope.row.serviceId] }}
          </template>
        </el-table-column>

        <el-table-column align="center" label="售卖门店" prop="shopName">
          <template v-slot="scope">
            {{ shopObj[scope.row.shopId] }}
          </template>
        </el-table-column>

        <el-table-column align="center" label="提交人" prop="submitter"/>

        <el-table-column align="center" label="提交时间" prop="submitTime"/>

        <template v-if="activeName === '2'">
          <el-table-column align="center" label="状态" prop="treatmentState">
            <template v-slot="scope">
              {{ scope.row.treatmentState === 1 ? '通过' : '驳回' }}
            </template>
          </el-table-column>

          <el-table-column align="center" label="审核日期" prop="processingTime"/>
        </template>

        <el-table-column align="center" label="操作" width="250">
          <template v-slot="scope">
            <el-button
              type="primary"
              class="mt5"
              size="small"
              @click="comeReview(scope.row)"
              v-if="activeName === '2'"
              v-permission="['GET /admin/auditCenter/getDetail']"
            >详情
            </el-button>
            <el-button
              v-permission="['GET /admin/auditCenter/getDetail']"
              type="primary"
              class="mt5"
              size="small"
              @click="comeReview(scope.row)"
              v-if="activeName === '1'"
            >审核
            </el-button>

          </template>
        </el-table-column>
      </el-table>
      <pagination
        v-show="total > 0"
        :total="total"
        v-model:current-page="pageParams.pageNum"
        v-model:page-size="pageParams.pageSize"
        @pagination="getTableData"/>
    </div>

    <!-- description:创建修改 -->
    <div>
      <lz-dialog style="width: 800px" destroy-on-close :title="activeName === '1' ? '审核' : '详情'" v-model="checkInfoPop">
        <checkInfo
          @refresh="refresh"
          @saveOver="saveOver"
          :operation="activeName"
          :cateringId="goodsId"
          :goodsCategoryObj="goodsCategoryObj"
          :shopObj="shopObj"
          v-model:checkInfoPop="checkInfoPop"/>
      </lz-dialog>
    </div>

  </div>
</template>

<script lang="ts" setup>
import { reactive, ref } from 'vue';
import { comeUpForReview, getRepastGoodsList, getReviewRecord, repastUpOrDown, updateRepastGoods, updateRepastInventory } from '@/api/goods';
import { ElMessageBox } from 'element-plus';
import checkInfo from './components/checkInfo.vue';
import { getAuditedList, getWaitForReviewList, getList, getAllCategories } from '@/api/check';
import { serviceAreaOptions } from '@/api/zbOrder';

interface gooosStateObj {
  id?: number | undefined,
  name?: string,
}

// ------------------------------------------>起始处 description:变量

// ------>起始处 description:商品列表
const pageParams = reactive<any>({
  pageNo: 1,
  pageSize: 20,
  id: undefined,
  goodsTitle: '',
  goodsCategoryId: '',
  treatmentState: undefined,
  goodsType: undefined,
  serviceIdList: [], // 售卖服务区list
  shopIdList: [], // 售卖门店list
});
const total = ref(0);
const tableData = reactive<any[]>([]);
const tableLoading = ref(false);
const operationGoodsProp = ref(false);
const operation = ref(0);

const activeName = ref('1');

const goodsTitle = ref('');
const stateList = reactive<any[]>([
  {
    id: undefined,
    name: '全部',
  }, {
    id: 2,
    name: '已退回',
  }, {
    id: 1,
    name: '已通过',
  },
]);
const gooosStateList = reactive<Array<gooosStateObj>>([
  {
    id: undefined,
    name: '全部',
  },
  {
    id: 3,
    name: '餐饮',
  },
]);
// ======>结束处 description:商品列表

// ------>起始处 description:商品详情
const cateringId = ref('');
// ======>结束处 description:商品详情

// ------>起始处 description:修改
const goodsId = ref('');
// ======>结束处 description:修改

// ------>起始处 description:单独修改库存
const checkInfoPop = ref(false);
const inventory = ref(0);
// ======>结束处 description:单独修改库存

const loading = ref(false);

const shopOptions = reactive<any>([]);
const shopObj = reactive<any>({});
const serviceAreaOption = reactive<any>([]);
const serviceAreaObj = reactive<any>({});
const goodsCategoryObj = reactive<any>({});

// ==========================================>结束处 description:变量

// ------------------------------------------>起始处 description:函数

/**
 * @description:获取待审核列表
 * @date: 2023-07-28 11:39:49
 * @params:页码变化
 */
function getTableData() {
  tableLoading.value = true;
  const param = {
    ...pageParams,
  };
  if (activeName.value === '1') { // 未审核列表
    getWaitForReviewList(param)
      .then((res) => {
        if (res.data.errno === 0) {
          tableData.length = 0;
          total.value = res.data.data.total;
          tableData.push(...res.data.data.records);
        }
      })
      .catch(() => {
        tableData.length = 0;
      })
      .finally(() => {
        tableLoading.value = false;
      });
  } else { // 已审核列表
    getAuditedList(param)
      .then((res) => {
        if (res.data.errno === 0) {
          tableData.length = 0;
          total.value = res.data.data.total;
          tableData.push(...res.data.data.records);
        }
      })
      .catch(() => {
        tableData.length = 0;
      })
      .finally(() => {
        tableLoading.value = false;
      });
  }
}

/**
 * @description: 刷新表格
 * @date: 2023-08-04 10:01:00
 * @params:
 */
function refresh() {
  getTableData();
}

/**
 * @description: 切换tabs
 * @date: 2023-08-03 15:19:20
 * @params:
 */
function handleClick(e: any) {
  pageParams.pageNo = 1;
  activeName.value = e.props.name;
  getTableData();
}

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
  Object.keys(pageParams)
    .forEach((key: string) => {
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
function comeReview(row: any) {
  goodsId.value = row.id;

  checkInfoPop.value = true;
}

/**
 * @description: 获取门店下拉列
 * @date: 2023-08-03 15:43:00
 * @params:
 */

function getShopList() {
  getList({ isThird: 5 })
    .then((res: any) => {
      shopOptions.push(...res.data.data);
      shopOptions.forEach((item: any) => {
        shopObj[item.id] = item.name;
      });
    });
}

/**
 * @description: 获取全部服务区
 * @date: 2023-08-03 16:15:05
 * @params:
 */
function getAllServiceArea() {
  serviceAreaOptions()
    .then((res: any) => {
      serviceAreaOption.push(...res.data.data);
      serviceAreaOption.forEach((item: any) => {
        serviceAreaObj[item.id] = item.serviceAreaName;
      });
    });
}

/**
 * @description: 获取品类
 * @date: 2023-07-29 10:46:17
 * @params:
 */
function getClassify() {
  const param = {
    pageNo: 1,
    pageSize: 10000,
    goodsType: 2,
  };
  getAllCategories(param)
    .then((res) => {
      if (res.data.errno === 0) {
        res.data.data.forEach((item: any) => {
          goodsCategoryObj[item.id] = item.name;
        });
      }
    });
}

// ==========================================>结束处 description:函数

onMounted(() => {
  getTableData();
  getShopList();
  getAllServiceArea();
  getClassify();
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

  .mt20 {
    margin-top: 20px;
  }

  .w300 {
    width: 300px;
  }

  .mt5 {
    margin-bottom: 5px;
  }

  .mr5 {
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

  .mt10 {
    margin-bottom: 10px;
  }

  .mt40 {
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
    padding-right: 150px;

    .screen-out-btns {
      right: 20px;
      bottom: 10px;
    }
  }

  .tab-data {
    margin-top: 20px;
  }
}
</style>
