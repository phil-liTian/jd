/**
* @author: houmouren
* @description: 优惠券审核
* @date: 2023-08-03 11:00:08
*/
<template>
  <div class="goods-catering lz-pane pos-rlt">
    <el-tabs v-model="activeName" class="demo-tabs" @tab-click="handleClick">
      <el-tab-pane label="待审核" name="1" />
      <el-tab-pane label="已审核" name="2" />
    </el-tabs>
    <!-- description:筛选栏 -->
    <div class="screen-out center-horizontally pos-rlt" v-if="activeName === '2'">

      <div class="center-horizontally mr20 mt10">
        <div class="mr10">优惠券名称</div>
        <div>
          <el-input placeholder="请输入优惠券名称" v-clearEmoij v-model.trim="pageParams.couponName" />
        </div>
      </div>
      <div class="center-horizontally mr20 mt10">
        <div class="mr10">审核状态</div>
        <div>
          <el-select v-model="pageParams.treatmentState">
            <el-option v-for="item in gooosStateList" :label="item.name" :value="item.id" />
          </el-select>
        </div>
      </div>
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
        <el-table-column align="center" label="优惠券名称" width="150" prop="couponName" />
        <el-table-column align="center" label="优惠券批次" width="100" prop="couponId" />
        <el-table-column align="center" label="优惠方式" width="80" prop="sendType">
          <template v-slot="scope">
            {{scope.row.couponType === 0 ? '满减券' : '折扣券'}}
          </template>
        </el-table-column>
        <el-table-column align="center" label="优惠券门槛" width="100" prop="min" />
        <el-table-column align="center" label="优惠券面额/折扣" width="150">
          <template v-slot="scope">
            {{
              scope.row.couponType === 0 ? scope.row.discount : Number(scope.row.onSale * 10)
                .toFixed(1) + '折'
            }}
          </template>
        </el-table-column>
        <el-table-column align="center" label="优惠券发放数量" width="150">
          <template v-slot="scope">
            {{scope.row.total === 0 ? '无限量' : scope.row.total}}
          </template>
        </el-table-column>
        <el-table-column align="center" label="优惠券发放方式" width="150" v-if="activeName === '1'">
          <template v-slot="scope">
            {{ { 0: '全部人群', 1: '指定人群' }[scope.row.sendType]}}
          </template>
        </el-table-column>
        <el-table-column align="center" label="提交人" prop="submitter" />
        <el-table-column align="center" label="提交时间" prop="submitTime" />

        <template v-if="activeName === '2'">
          <el-table-column align="center" label="状态" prop="treatmentState">
            <template v-slot="scope">
              {{scope.row.treatmentState === 1 ? '通过' : '驳回'}}
            </template>
          </el-table-column>

          <el-table-column align="center" label="审核日期" prop="processingTime" />
        </template>
        <el-table-column align="center" label="操作" width="250">
          <template v-slot="scope">
            <el-button
              type="primary"
              class="mt5"
              size="small"
              @click="comeReview(scope.row)"
              v-if="activeName === '2'"
              v-permission="['GET /admin/auditCenter/getCouponDetail']"
            >详情
            </el-button>
            <el-button
              type="primary"
              class="mt5"
              size="small"
              @click="comeReview(scope.row)"
              v-if="activeName === '1'"
              v-permission="['GET /admin/auditCenter/getCouponDetail']"
            >审核
            </el-button>

          </template>
        </el-table-column>
      </el-table>
      <pagination
        v-show="total > 0"
        :total="total"
        v-model:current-page="pageParams.pageNo"
        v-model:page-size="pageParams.pageSize"
        @pagination="getTableData" />
    </div>

    <!-- description:创建修改 -->
    <div>
      <template v-if="checkInfoPop">
        <coupon-check-info
          v-model:show="checkInfoPop"
          :id="couponId"
          @refresh="refresh"
          :operation="activeName"
        />
      </template>
    </div>

  </div>
</template>

<script lang="ts" setup>
import { reactive, ref } from 'vue';
import { getCouponAuditedList, getCouponReviewList } from '@/api/couponCheck';
import { serviceAreaOptions } from '@/api/zbOrder';
import CouponCheckInfo from '@/pages/check/components/couponCheckInfo.vue';

interface gooosStateObj {
  id?: number | undefined,
  name?: string,
}

// ------------------------------------------>起始处 description:变量

// ------>起始处 description:商品列表
const pageParams = reactive<any>({
  pageNo: 1,
  pageSize: 20,
  couponName: '',
  treatmentState: undefined,
});
const total = ref(0);
const tableData = reactive<any[]>([]);
const tableLoading = ref(false);
const operationGoodsProp = ref(false);
const operation = ref(0);

const activeName = ref('1');

const goodsTitle = ref('');
const gooosStateList = reactive<Array<gooosStateObj>>([
  {
    id: undefined,
    name: '全部',
  }, {
    id: 1,
    name: '已通过',
  }, {
    id: 2,
    name: '已退回',
  },
]);
// ======>结束处 description:商品列表

// ------>起始处 description:商品详情
const cateringId = ref('');
// ======>结束处 description:商品详情

// ------>起始处 description:修改
const couponId = ref('');
// ======>结束处 description:修改

// ------>起始处 description:单独修改库存
const checkInfoPop = ref(false);
const inventory = ref(0);
// ======>结束处 description:单独修改库存

const loading = ref(false);

const shopOptions = reactive<any>([]);
const shopObj = reactive<any>({});
const serviceAreaOption:any = reactive([]);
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
    getCouponReviewList(param).then((res) => {
      if (res.data.errno === 0) {
        tableData.length = 0;
        total.value = res.data.data.total;
        tableData.push(...res.data.data.records);
      }
    }).catch(() => {
      tableData.length = 0;
    }).finally(() => {
      tableLoading.value = false;
    });
  } else { // 已审核列表
    getCouponAuditedList(param).then((res) => {
      if (res.data.errno === 0) {
        tableData.length = 0;
        total.value = res.data.data.total;
        tableData.push(...res.data.data.records);
      }
    }).catch(() => {
      tableData.length = 0;
    }).finally(() => {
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
function handleClick(e:any) {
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
  Object.keys(pageParams).forEach((key:string) => {
    if (key !== 'pageNo' && key !== 'pageSize') {
      pageParams[key] = undefined;
    }
  });
  pageParams.pageNo = 1;
  getTableData();
}

/**
 * @description: 提交审核
 * @date: 2023-07-29 13:44:22
 * @params:
 */
function comeReview(row:any) {
  couponId.value = row.couponId;
  checkInfoPop.value = true;
}

/**
 * @description: 获取门店下拉列
 * @date: 2023-08-03 15:43:00
 * @params:
 */

function getShopList() {
  // getList({}).then((res:any) => {
  //   shopOptions.push(...res.data.data);
  //   shopOptions.forEach((item:any) => {
  //     shopObj[item.id] = item.name;
  //   });
  // });
}

/**
 * @description: 获取全部服务区
 * @date: 2023-08-03 16:15:05
 * @params:
 */
function getAllServiceArea() {
  serviceAreaOptions()
    .then((res:any) => {
      serviceAreaOption.push(...res.data.data);
      serviceAreaOption.forEach((item:any) => {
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
  // getAllCategories(param).then((res) => {
  //   if (res.data.errno === 0) {
  //     res.data.data.forEach((item:any) => {
  //       goodsCategoryObj[item.id] = item.name;
  //     });
  //   }
  // });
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

  .mt10{
    margin-bottom: 10px;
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
    padding-right: 150px;

    .screen-out-btns {
      right: 20px;
      bottom: 10px;
    }
  }

  .tab-data {
    margin-top: 10px;
  }
}
</style>
