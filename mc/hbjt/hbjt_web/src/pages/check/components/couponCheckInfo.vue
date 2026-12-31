/**
* @author: houmouren
* @description: 优惠券详情
* @date: 2023-08-01 20:21:56
*/

<template>
  <div>
    <lz-dialog style="width: 700px;padding-right: 30px" v-model="changeShow" title="审核详情" @close="show = false">
      <el-form label-width="280" v-loading="infoLodaing">
        <el-form-item label="优惠券批次ID">
          <div>
            {{couponInfo.id}}
          </div>
        </el-form-item>
        <el-form-item label="优惠方式">
          <div>
            {{ { 0: '满减券', 1: '折扣券' }[couponInfo.couponType]}}
          </div>
        </el-form-item>
        <el-form-item label="优惠券名称">
          <div>
            {{couponInfo.couponName}}
          </div>
        </el-form-item>
        <el-form-item label="领券时间" v-if="couponInfo.sendType === 0">
          <div>
            {{couponInfo.getStartTime + '  ~  ' + couponInfo.getEndTime}}
          </div>
        </el-form-item>
        <el-form-item label="可用业态">
          <div>
            {{ { 1: '自营便利店', 2: '能源加油站', 101: '能源便利店' }[couponInfo.businessType]}}
          </div>
        </el-form-item>
        <el-form-item label="可用商户" v-loading="shopListPop">
          <div>
            {{shopObj[chooseIds[0]]}}
            <el-icon class="ml20" v-if="chooseIds.length > 1" @click="ifAllTreeList = true"><More /></el-icon>
          </div>
        </el-form-item>
        <el-form-item label="消费门槛">
          <div>
            满{{couponInfo.min}}元
          </div>
        </el-form-item>
        <!-- description: 满减折扣 -->
        <el-form-item label="满减面值" v-if="couponInfo.couponType === 0">
          <div>
            {{couponInfo.discount}}元
          </div>
        </el-form-item>
        <el-form-item label="优惠券折扣" v-if="couponInfo.couponType === 1">
          <div>
            {{Number(couponInfo.onSale * 10).toFixed(1)}}折
          </div>
        </el-form-item>
        <!-- description: -->

        <!-- description: 发放方式 -->
        <el-form-item label="发放方式">
          <div>
            {{ { 0: '全部人群', 1: '指定人群' }[couponInfo.sendType]}}
          </div>
          <el-button v-if="couponInfo.sendType === 1" class="ml20" type="text" @click="crowdProp = true">{{listQuery.total}}</el-button>
        </el-form-item>
        <!-- description: -->

        <el-form-item label="发行张数">
          <div>
            {{couponInfo.total === 0 ? '无限量' : couponInfo.total }}
          </div>
        </el-form-item>
        <el-form-item label="券有效期">
          <div>
            <template v-if="couponInfo.useType === 1">
              {{couponInfo.useStartTime + '  ~  ' + couponInfo.useEndTime}}
            </template>
            <template v-else>
              {{couponInfo.useDays}} 天
            </template>
          </div>
        </el-form-item>
        <el-form-item label="使用限制范围">
          <div>
            {{ {
              0: '无限制', 1: '品类', 2: '品牌', 3: '指定商品',
            }[couponInfo.goodsUseType]}}
          </div>
          <el-button class="ml20" @click="astrictProp = true" type="text" v-if="couponInfo.goodsUseType !== 0">
            {{couponInfo.goodsUseType === 3 ? goodsRangeListAll.length : otherRangeList.length}}
          </el-button>
        </el-form-item>
        <el-form-item label="单一批次每个用户最多可领取" v-if="couponInfo.businessType === 2">
          <div>
            {{couponInfo.maxGetLimit === 0 ? '不限制' : couponInfo.maxGetLimit }}
          </div>
        </el-form-item>

        <el-form-item label="成本分摊比例" v-if="couponInfo.businessType === 1">
          <div>
            {{couponInfo.costType === 1 ? '不分摊' : '分摊' }}
            <sapn class="ml20">{{costOption[couponInfo.costId1]}}</sapn>
            <span class="ml20">{{couponInfo.costId1Ratio * 100}}%</span>
            <template v-if="couponInfo.costType === 2">
              <sapn class="ml20">{{costOption[couponInfo.costId2]}}</sapn>
              <span class="ml20">{{couponInfo.costId2Ratio * 100}}%</span>
            </template>

          </div>
        </el-form-item>

        <el-form-item label="核销方式" v-if="couponInfo.businessType === 1">
          <div>
            {{ { 1: '线上', 2: '线下' }[couponInfo.checkType]}}
          </div>
        </el-form-item>

        <el-form-item label="成本归属" v-if="couponInfo.businessType === 2">
          能源
        </el-form-item>

        <el-form-item label="优惠券使用说明">
          <div>
            {{couponInfo.instructions || '--'}}
          </div>
        </el-form-item>

      </el-form>

      <!-- description: 操作按钮-->
      <div class="center-all btns">
        <template v-if="props.operation === '1'">
          <el-button
            type="primary"
            v-debounce
            size="small"
            v-permission="['POST /admin/auditCenter/updateCouponStatus']"
            @click="updateToStatus(1)"
          >
            通过
          </el-button>
          <el-button
            size="small"
            type="primary"
            v-permission="['POST /admin/auditCenter/updateCouponStatus']"
            @click="backOperation"
          >
            退回
          </el-button>
        </template>
        <el-button
          size="small"
          @click="show = false">
          取消
        </el-button>
      </div>

      <!-- description: 审核记录-->
      <div style="margin-top: 20px">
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

    </lz-dialog>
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

    <!-- description: 可用商户-->
    <lz-dialog title="可用商户" style="width: 400px" v-model="ifAllTreeList" draggable>
      <div style="height: 500px;display: flex" v-loading="shopListPop">
        <el-card style="flex: 1">
          <el-scrollbar max-height="450px">
            <el-tree
              ref="shopTrees"
              :data="allShopList"
              :props="{ label: 'name', children: 'childNode' }"
              :expand-on-click-node="true"
              node-key="id"
            />
          </el-scrollbar>
        </el-card>
      </div>
      <div
        class="dialog-footer"
        style="margin-top: 20px">
        <el-button @click="ifAllTreeList = false">取消</el-button>
        <el-button type="primary" @click="configShopList">确定</el-button>
      </div>

    </lz-dialog>

    <!-- description: 发放方式-->
    <lz-dialog title="指定人群" style="width: 700px" v-model="crowdProp" draggable>
      <div style="height: 500px">
        <div class="head-top">
          <div>共<el-button type="text">{{listQuery.total}}</el-button>个手机号</div>
        </div>
        <el-table :data="listAllShow" element-loading-text="正在查询中。。。" border fit highlight-current-row>
          <el-table-column align="center" label="手机号" prop="phoneNumber" />
        </el-table>
        <pagination
          :total="listQuery.total"
          v-model:current-page="listQuery.pageNo"
          v-model:page-size="listQuery.pageSize"
          @pagination="getPageList()" />

      </div>
    </lz-dialog>

    <!-- description: 使用限制范围-->
    <lz-dialog title="使用限制范围" style="width: 900px" v-model="astrictProp" draggable>
      <div>
        <!-- description: 商品列表-->
        <div v-if="couponInfo.goodsUseType === 3">
          <div class="head-top">
            <div>共<el-button type="text">{{goodsRangeList.length}}</el-button>个商品</div>
          </div>
          <div class="card-goods">
            <el-card class="goods-detail" v-for="item in goodsRangeList" :body-style="{ padding: '10px' }" shadow="always">
              <img class="goods-img" :src="item.goodsImg" alt="" />
              <div class="card-tittle">{{item.goodsTitle}}</div>
              <div class="card-num">￥{{item.goodsPrice}}</div>
              <div class="card-code">编码：{{item.goodsCode}}</div>
            </el-card>
          </div>
          <pagination
            :total="listQueryGoods.total"
            v-model:current-page="listQueryGoods.pageNo"
            v-model:page-size="listQueryGoods.pageSize"
            @pagination="getPageListGoods" />
        </div>

        <!-- description: 品类/品牌-->
        <div v-if="couponInfo.goodsUseType !== 3">
          <div class="head-top">
            <div>共<el-button type="text">{{otherRangeList.length}}</el-button>个{{couponInfo.goodsUseType === 1 ? '品类' : '品牌'}}</div>
          </div>
          <div v-if="couponInfo.goodsUseType === 1">
            {{otherRangeList.map(item => item.categoryName).join(', ')}}
          </div>
          <div v-if="couponInfo.goodsUseType === 2">
            {{otherRangeList.map(item => item.brandName).join(', ')}}
          </div>
        </div>
      </div>
    </lz-dialog>
  </div>
</template>

<script lang="ts" setup>
import { createFileStorage } from '@/api/storage';
import { computed, reactive, ref } from 'vue';
import { shopTree } from '@/api/coupon';
import { getCouponDetail, updateStatus, getCouponReviewRecord } from '@/api/couponCheck';
import { ElMessageBox } from 'element-plus';

const costOption = reactive({
  1: '交投实业',
  2: '交投商业',
  3: '能源公司',
});
const props:any = defineProps({
  show: {
    type: Boolean,
    default: false,
  },
  id: {
    type: String,
    default: '',
  },
  operation: {
    type: String,
    default: '0',
  },
});

const emit = defineEmits(['update:show']);

// ------------------------------------------>起始处 description：变量
// 添加的优惠券对象
const couponInfo = reactive<any>({
  couponType: null, // 优惠券类型，0是满减券，1是折扣券B
  couponName: '', // 优惠券名称
  getStartTime: '', // 领券开始时间
  getEndTime: '', // 领券截至时间
  businessType: '', //  可用业态 1：自营便利店 2：能源便利店3：能源加油站
  shopId: '', // 可用商户 门店 的shopid
  min: 0, // 最少消费金额才能使用优惠券-消费门槛
  discount: 0, // 满减面值
  onSale: '', // 折扣值
  sendType: '', // 0：全部人群， 除了0就存指定人群的id
  total: '', // 优惠券发放张数，如果是0，则是无限量
  limit: '', // 用户领券限制数量，如果是0，则是不限制；默认是1，限领一张.
  useType: 0, // 有效时间限制，如果是0，则基于领取时间的有效天数days；如果是1，则start_time和end_time是优惠券有效期；
  useDays: '', // 基于领取时间的有效天数days。
  useStartTime: '', // 可用开始时间
  useEndTime: '', // 可用结束时间
  couponStatus: '', // 优惠券状态，如果是0则是正常可用；如果是1则是过期; 如果是2则是下架。
  goodsType: 0, // 商品限制类型，如果0则全商品，如果是1则是类目限制，如果是2则是商品限制。
  everydayGetLimit: 0, // 每个用户单日最多可领取数量 0不限制
  maxGetLimit: '', // 单一批次每个用户最多领取 0不限制
  costType: 1, // 成本归属 1：不分摊 2：分摊
  costId1: '', // 分摊的id1
  costId2: '', // 分摊的id2
  costId1Ratio: '', // 分摊的id1的比率
  costId2Ratio: '', // 分摊的id2的比率
  checkType: 1, // 核销方式 1：线上 2：线下
  explain: '', // 说明

  minSelected: false, // 后端不需要
  timeType: 0,
  crowdMode: 1, //  指定人群时选择输入手机号的方式
  phoneCount: 0,
  phoneNumberStr: '',
});

const list = reactive([]);
const crowdProp = ref(false);
const astrictProp = ref(false);
const ifAllTreeList = ref(false);
const filterText = ref('');
const shopName = ref('');
const phoneListParam = reactive({
  total: 0,
  pageNum: 1,
  pageSize: 10,
});

// ------>起始处 description:商品选择
const checkedNodes = reactive([]);
// ======>结束处 description:商品选择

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
// ==========================================>结束处 description：变量

// ------------------------------------------>起始处 description:商铺弹窗展示
const allShopList: any = reactive([]);
const tempList: any = reactive([]);
const chooseIds: any = reactive([]);
const shopTrees = ref<InstanceType<typeof ElTree>>();
const shopListPop = ref(false);
const shopObj: any = reactive({});
/**
 * @description: 获取门店下拉列
 * @date: 2023-08-03 15:43:00
 * @params:
 */
function getShopList() {
  const arr:any[] = [];
  shopListPop.value = true;
  shopTree(null).then((res:any) => {
    res.data.data.forEach((item:any) => { // 为了显示速度提了出来，正常可以放在下边循环中
      if (item.childNode && item.childNode.length > 0) {
        item.childNode.forEach((it:any) => {
          shopObj[it.id] = it.name;
        });
      }
    });
    Object.assign(tempList, res.data.data);
    tempList.forEach((item:any) => {
      if (item.childNode && item.childNode.length > 0) {
        item.childNode.forEach((it:any) => {
          if (chooseIds.some((its:any) => its === it.id)) {
            item.childNode = item.childNode.filter((c:any) => chooseIds.includes(c.id));
            arr.push(item);
          }
        });
      }
    });
    allShopList.push(...new Set(arr));
    shopListPop.value = false;
  }).catch(() => {
    shopListPop.value = false;
  });
}

// ==========================================>结束处 description:商铺弹窗展示

// ------------------------------------------>起始处 description:手机号
const listAll:any[] = reactive([]);// 源数据
const listAllShow:any[] = reactive([]);// 展示数据
const listQuery:any = reactive({
  total: 0,
  pageNo: 1,
  pageSize: 10,
});
function getPageList() {
  listAllShow.length = 0;
  listAllShow.push(...listAll.filter((item, index) => (listQuery.pageNo - 1) * listQuery.pageSize <= index && index < listQuery.pageNo * listQuery.pageSize));
}
// ==========================================>结束处 description:手机号

// ------------------------------------------>起始处 description:其他品类品牌列表
const otherRangeList:any = reactive([]);

// ==========================================>结束处 description:

// ------------------------------------------>起始处 description:商品列表
const goodsRangeListAll:any[] = reactive([]);// 源数据
const goodsRangeList:any[] = reactive([]);// 展示数据
const listQueryGoods:any = reactive({
  total: 0,
  pageNo: 1,
  pageSize: 10,
});
function getPageListGoods() {
  goodsRangeList.length = 0;
  goodsRangeList.push(...goodsRangeListAll.filter((item, index) => (listQueryGoods.pageNo - 1) * listQueryGoods.pageSize <= index && index < listQueryGoods.pageNo * listQueryGoods.pageSize));
}
// ==========================================>结束处 description:商品列表

// ------------------------------------------>起始处 description：函数

/**
 * @description: 领券时间
 * @date: 2023-07-31 16:57:08
 * @params:
 */
const changeShow = computed({
  get() {
    return props.show;
  },
  set(val: number) {
    emit('update:show', val);
  },
});

/**
 * @description: 有效期限制时间
 * @date: 2023-08-01 09:26:45
 * @params:e
 */
function getTime(e:any) {
  if (e !== null) {
    couponInfo.useStartTime = e[0].toString();
    couponInfo.useEndTime = e[1].toString();
  } else {
    couponInfo.useStartTime = '';
    couponInfo.useEndTime = '';
  }
}
/**
 * @description: 获取详情
 * @date: 2023-08-08 16:57:54
 * @params:
 */
const infoLodaing = ref(false);
const pageParams = reactive({
  pageNo: 1,
  pageSize: 10,
  total: 0,
});
const shopIds:any = reactive([]);
function getInfo() {
  infoLodaing.value = true;
  getCouponDetail({
    couponId: props.id,
    ...pageParams,
  }).then((res) => {
    const request = res.data.data;
    Object.assign(couponInfo, request.couponInfo);
    chooseIds.push(...request.shopIds);
    getShopList();
    infoLodaing.value = false;
    if (request.phoneList && request.phoneList.length > 0) {
      listAll.push(...request.phoneList);
    }
    listQuery.total = listAll.length;
    listQuery.pageNo = 1;
    getPageList();
    if (couponInfo.goodsUseType === 3) { // 限制指定商品
      goodsRangeListAll.push(...request.goodsRangeList);
      listQueryGoods.total = goodsRangeListAll.length;
      listQueryGoods.pageNo = 1;
      getPageListGoods();
    } else {
      otherRangeList.push(...request.otherRangeList);
      console.log('otherRangeList', otherRangeList);
    }
  }).catch(() => {
    infoLodaing.value = false;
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
  getCouponReviewRecord({
    couponId: props.id,
    ...pageParams,
  }).then((res:any) => {
    pageParams.total = res.data.data.total;
    Object.assign(recordList, res.data.data.records);
  }).finally(() => {
    listLoading.value = false;
  });
}
const backPopup = ref(false);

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
const remark = ref('');
function updateToStatus(type:number) {
  ElMessageBox.confirm(`确定要${type === 2 ? '退回审核' : '通过审核'}吗?`, '警告', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
    confirmButtonClass: 'el-button--primary',
  }).then(() => {
    const param = {
      couponId: props.id, // 商品id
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
// ======>结束处 description:审核记录

// ==========================================>结束处 description：函数

onMounted(() => {
  getInfo();
  getReviewRecordList();
});
</script>

<style scoped lang="scss">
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
.ml20{
  margin-left: 20px;
}
.center-all{
  display: flex;
  align-items: center;
  justify-content: center;
}
.head-top{
  display: flex;
  width: 100%;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 20px;
}
.card-goods{
  display: flex;
  flex-wrap: wrap;
  .goods-detail{
    width: 140px;
    margin: 0 10px 20px;
    .goods-img{
      width: 120px;
      height: 120px;
      background: #00baba;
      border-radius: 5px;
    }
    .card-tittle{
      height: 40px;
      font-size: 14px;
      line-height: 20px;
      overflow: hidden;
      text-overflow: ellipsis;
      display: -webkit-box;
      word-break: break-all;
      -webkit-line-clamp:2;
      -webkit-box-orient: vertical;
    }
    .card-num{
      font-size: 14px;
      margin: 5px 0;
    }
  }
}
.share-bg{
  //width: 90%;
  //height: 100%;
  //background: black;
  //top: 0;
  //left: 20px;
  //z-index: 9999;
  //background: rgba(0,0,0,0);
}
</style>
