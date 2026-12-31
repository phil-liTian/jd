<template>
  <div class="lz-pane">
    <el-form
      class="lz-query-criteria"
      :label-width="95"
      status-icon
      ref="listQuery"
      :model="listQuery">
      <el-form-item label="优惠券名称" prop="couponName">
        <el-input v-clearEmoij v-model.trim="listQuery.couponName" placeholder="请输入优惠券名称" maxlength="10" clearable />
      </el-form-item>
      <el-form-item label="优惠方式" prop="couponType">
        <el-select
          v-model="listQuery.couponType"
          clearable
        >
          <el-option
            v-for="item in preferentialModeOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="优惠券状态" prop="couponStatus">
        <el-select
          v-model="listQuery.couponStatus"
          clearable
        >
          <el-option
            v-for="item in couponStatusOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="发放方式" prop="sendType">
        <el-select
          v-model="listQuery.sendType"
          clearable
        >
          <el-option
            v-for="item in grantModeOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="可用业态" prop="businessType">
        <el-select
          v-model="listQuery.businessType"
          clearable
        >
          <el-option
            v-for="item in businessTypeOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="使用范围" prop="goodsUseType">
        <el-select
          v-model="listQuery.goodsUseType"
          clearable
        >
          <el-option
            v-for="item in usableRangeOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>
      <!--      <el-form-item label="有效期期">-->
      <!--        <el-date-picker-->
      <!--          v-model="prizeTime"-->
      <!--          type="datetimerange"-->
      <!--          range-separator="~"-->
      <!--          start-placeholder="开始日期"-->
      <!--          clearable-->
      <!--          @change="selectTime"-->
      <!--          end-placeholder="结束日期" />-->
      <!--      </el-form-item>-->
      <!--      <el-form-item>-->

      <div style="display: flex; margin-left: 20px">
        <el-button type="primary" @click="getCouponList()">查询</el-button>
        <el-button @click="reset()">重置</el-button>
        <el-button
          v-permission="['POST /admin/coupon/saveCoupon']"
          type="primary"
          @click="createCoupons">创建优惠券
        </el-button>
      </div>

    </el-form>
    <div style="margin-top: 10px; margin-bottom: 10px; color: red;font-size: 12px">说明：优惠券上架，可以在小程序端显示，用户可领取，优惠券下架，在小程序端隐藏，用户不可领取，其中，如果优惠券发放方式为指定人群，则上架优惠券，小程序端不会展示，仅作为手动发放优惠券操作</div>

    <el-table v-loading="listLoading" :data="list" element-loading-text="正在查询中。。。" border fit highlight-current-row>
      <el-table-column align="center" label="优惠券名称" min-width="150" prop="couponName" />
      <el-table-column align="center" label="优惠券批次" prop="id" />
      <el-table-column align="center" label="优惠方式" prop="sendType">
        <template v-slot="scope">
          {{ scope.row.couponType === 0 ? '满减券' : '满折券' }}
        </template>
      </el-table-column>
      <el-table-column align="center" label="可用业态" prop="businessType">
        <template v-slot="scope">
          <!-- {{ scope.row.businessType === 1 ? '自营便利店' : '能源加油站' }} -->
          {{ businessTypeOptions.find(item => item.value === scope.row.businessType)?.label ?? '--'}}
        </template>
      </el-table-column>
      <el-table-column align="center" label="优惠券门槛" prop="min" />
      <el-table-column align="center" label="优惠券面额/折扣" prop="updateTime">
        <template v-slot="scope">
          {{
            scope.row.couponType === 0 ? scope.row.discount : Number(scope.row.onSale * 10)
              .toFixed(1) + '折'
          }}
        </template>
      </el-table-column>
      <el-table-column align="center" label="优惠券发放方式" prop="sendType">
        <template v-slot="scope">
          {{ scope.row.sendType === 0 ? '全部人群' : '指定人群' }}
        </template>
      </el-table-column>

      <el-table-column align="center" label="可用商户" min-width="100">
        <template v-slot="scope">
          <template v-if="!scope.row.shopIds || scope.row.shopIds.length < 1">
            <span>--</span>
          </template>
          <template v-else>
            <span style="display: flex;align-items: center">
              {{ shopObj[scope.row.shopIds[0]] }}
              <el-icon
                v-if="scope.row.shopIds.length > 1"
                @click="getShopListByIds(scope.row.shopIds)"
                style="margin-left: 5px;cursor: pointer"><MoreFilled /></el-icon>
            </span>

          </template>
        </template>
      </el-table-column>

      <el-table-column align="center" label="使用范围">
        <template v-slot="scope">
          {{
            {
              0: '无限制',
              1: '品类',
              2: '品牌',
              3: '指定商品',
            }[scope.row.goodsUseType]
          }}
        </template>
      </el-table-column>
      <el-table-column align="center" label="发行数量">
        <template v-slot="scope">
          {{ scope.row.total === 0 ? '无限量' : scope.row.total }}
        </template>
      </el-table-column>
      <el-table-column align="center" label="余量">
        <template v-slot="scope">
          <template v-if="scope.row.total === 0"> 无限制</template>
          <template v-else>
            <div :class="scope.row.remainingQuantity==0?'tip-red':''">{{ scope.row.remainingQuantity }}</div>
          </template>
        </template>
      </el-table-column>
      <el-table-column align="center" label="领券有效期" min-width="150">
        <template v-slot="scope">
          <div v-if="scope.row.sendType === 0">
            <div :class="Date.parse(scope.row.getEndTime) < new Date()?'tip-red':''">{{ scope.row.getStartTime }}</div>
            <div :class="Date.parse(scope.row.getEndTime) < new Date()?'tip-red':''">{{ scope.row.getEndTime }}</div>
          </div>
          <div v-else>
            --
          </div>
        </template>
      </el-table-column>

      <el-table-column align="center" label="优惠券批次状态">
        <template v-slot="scope">
          {{
            {
              1: '待提交',
              2: '待审核',
              3: '待发放',
              4: '已上架',
              5: scope.row.sendType === 0 ? '已下架' : '已发放',
            }[scope.row.couponStatus]
          }}
        </template>
      </el-table-column>

      <el-table-column align="center" label="操作" width="350" class-name="small-padding fixed-width">
        <template v-slot="scope">
          <el-button
            type="primary"
            size="small"
            v-if="scope.row.couponStatus === 1"
            v-permission="['GET /admin/coupon/comeReview']"
            @click="comeForReview(scope.row.id)">提交审核
          </el-button>
          <el-button
            type="primary"
            size="small"
            v-permission="['GET /admin/coupon/getCouponDetail']"
            @click="showInfo(scope.row.id)">详情
          </el-button>
          <el-button
            type="primary"
            size="small"
            v-permission="['POST /admin/coupon/redactCoupon']"
            v-if="scope.row.couponStatus === 1 || scope.row.couponStatus === 3"
            @click="updateCouponInfo(scope.row.id)">编辑
          </el-button>
          <el-button
            type="primary"
            size="small"
            v-if="scope.row.couponStatus === 1"
            v-permission="['GET /admin/coupon/getReviewRecord']"
            @click="clickButton(scope.row.id)"> 审核记录
          </el-button>
          <el-button
            type="primary"
            size="small"
            v-if="scope.row.couponStatus === 3"
            v-permission="['GET /admin/coupon/updateStatus']"
            @click="updateToStatus(scope.row.id, 3)"> 发放
          </el-button>
          <el-button
            type="primary"
            size="small"
            v-permission="['GET /admin/coupon/updateStatus']"
            v-if="scope.row.couponStatus === 5 && scope.row.sendType === 0"
            @click="updateToStatus(scope.row.id, 4)"> 上架
          </el-button>
          <el-button
            size="small"
            type="warning"
            v-permission="['GET /admin/coupon/updateStatus']"
            v-if="scope.row.couponStatus === 4 && scope.row.sendType === 0"
            @click="updateToStatus(scope.row.id, 5)"> 下架
          </el-button>

          <el-button
            type="primary"
            size="small"
            v-permission="['POST /admin/coupon/userCouponRecord']"
            v-if="scope.row.couponStatus === 4 || scope.row.couponStatus === 5"
            @click="goListPage(scope.row.id)"> 领取/核销记录
          </el-button>

        </template>
      </el-table-column>
    </el-table>
    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="listQuery.pageNo"
      v-model:page-size="listQuery.pageSize"
      @pagination="getCouponList()" />
    <template v-if="createCoupon">
      <createCouPon v-model:show="createCoupon" @refresh="getCouponList" />
    </template>
    <template v-if="updateCoupon">
      <updateCouPop v-model:show="updateCoupon" :id="updateId" @refresh="getCouponList" />
    </template>
    <template v-if="couponInfoShow">
      <couponInfo v-model:show="couponInfoShow" :id="infoId" />
    </template>
  </div>
  <!-- description: 领取核销记录-->
  <lz-dialog style="width: 1000px" v-model="changeShow" destroy-on-close title="审核记录" @close="changeShow = false">
    <el-table
      v-loading="tableLoading"
      :data="tableData"
      element-loading-text="正在查询中。。。"
      border
      fit
      highlight-current-row>

      <el-table-column align="center" label="审核人" prop="handler">
        <template v-slot="scope">
          {{ scope.row.handler ? scope.row.handler : '--' }}
        </template>
      </el-table-column>

      <el-table-column align="center" label="审核时间" prop="processingTime">
        <template v-slot="scope">
          {{ scope.row.processingTime ? scope.row.processingTime : '--' }}
        </template>
      </el-table-column>

      <el-table-column align="center" label="审核结果" prop="treatmentState">
        <template v-slot="scope">
          {{ scope.row.treatmentState === 1 ? '通过' : scope.row.treatmentState === 2 ? '驳回' : '--' }}
        </template>
      </el-table-column>

      <el-table-column align="center" label="备注" prop="remark">
        <template v-slot="scope">
          {{ scope.row.remark ? scope.row.remark : '--' }}
        </template>
      </el-table-column>

    </el-table>
    <pagination
      v-show="pageParams.total > 0"
      :total="pageParams.total"
      v-model:current-page="pageParams.pageNum"
      v-model:page-size="pageParams.pageSize"
      @pagination="getTableData" />
    <div style="margin: 20px;display: flex;justify-content: center">
      <el-button @click="changeShow = false">关闭</el-button>
    </div>
  </lz-dialog>

  <lz-dialog style="width: 500px" v-model="shopTreeShow" destroy-on-close title="可用商户" @close="shopTreeShow = false">
    <div>
      <el-tree
        ref="shopTrees"
        :data="allShopList"
        :props="{ label: 'name', children: 'childNode' }"
        :expand-on-click-node="true"
        :filter-node-method="shopTreesNodes"
        node-key="id"
      />
    </div>
  </lz-dialog>

</template>
<script>
import createCouPon from './components/createCoupon.vue';
import updateCouPop from './components/updateCoupon.vue';
import couponInfo from './components/couponInfo.vue';
import { getList, comeReview, getReviewRecord } from '@/api/coupon';
import { getList as shopAllList } from '@/api/check';
import { ElMessageBox } from 'element-plus';
import { shopTree, updateStatus } from '../../api/coupon';
import router from '@/router';

export default {
  name: 'couponManage',
  components: {
    createCouPon,
    updateCouPop,
    couponInfo,
  },
  data() {
    return {
      createCoupon: false,
      shopTreeShow: false,
      updateCoupon: false,
      listQuery: {
        couponName: '',
        couponStatus: null,
        couponType: null,
        businessType: null,
        sendType: null,
        goodsUseType: null,
        pageNo: 1,
        pageSize: 20,
      },
      couponInfoShow: false,
      preferentialModeOptions: [
        {
          value: null,
          label: '全部',
        }, {
          value: 0,
          label: '满减券',
        }, {
          value: 1,
          label: '满折券',
        }],
      total: 0,
      allShopList: [],
      tempShowTree: [],
      listLoading: false,
      usableRangeOptions: [
        {
          value: null,
          label: '全部',
        }, {
          value: 0,
          label: '无限制',
        }, {
          value: 1,
          label: '指定品类',
        }, {
          value: 2,
          label: '指定品牌',
        }, {
          value: 3,
          label: '指定商品',
        }],
      businessTypeOptions: [
        {
          value: null,
          label: '全部',
        }, {
          value: 1,
          label: '自营便利店',
        }, {
          value: 2,
          label: '能源加油站',
        }, {
        //   value: 3,
        //   label: '充电桩',
        // }, {
          value: 101,
          label: '能源便利店',
        }],
      couponStatusOptions: [
        {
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
          label: '待发放',
        }, {
          value: 4,
          label: '已上架',
        }, {
          value: 5,
          label: '已下架',
        }],
      grantModeOptions: [
        {
          value: null,
          label: '全部',
        }, {
          value: 0,
          label: '全部人群',
        }, {
          value: 1,
          label: '指定人群',
        }],
      list: [],
      shopOptions: [],
      shopObj: {},
      updateId: '',
      infoId: '',
      // ------>起始处 description:审核列表
      changeShow: false,
      tableLoading: false,
      listId: '',
      tableData: [],
      pageParams: {
        pageNo: 1,
        pageSize: 20,
        total: 0,
      },
      // ======>结束处 description:审核列表
    };
  },

  mounted() {
    this.getCouponList();
    this.getShopLists();
    this.getShopList();
  },

  methods: {
    createCoupons() {
      this.createCoupon = true;
    },
    updateCouponInfo(id) {
      this.updateId = id;
      this.updateCoupon = true;
    },
    showInfo(id) {
      this.infoId = id;
      this.couponInfoShow = true;
    },
    /**
     * @description: 获取列表
     * @date: 2023-08-07 09:37:01
     * @params:
     */
    getCouponList() {
      this.listLoading = true;
      const _this = this;
      getList({
        ...this.listQuery,
      })
        .then((res) => {
          if (res.data.errno === 0) {
            _this.total = res.data.data.total;
            _this.list = res.data.data.records;
          }
        })
        .finally(() => {
          _this.listLoading = false;
        });
    },
    /**
     * @description: 所有门店
     * @date: 2023-08-03 15:43:00
     * @params:
     */
    getShopLists() {
      const _this = this;
      shopAllList({})
        .then((res) => {
          _this.shopOptions = res.data.data;
          if (_this.shopOptions.length > 0) {
            _this.shopOptions.forEach((item) => {
              _this.shopObj[item.id] = item.name;
            });
          }
        });
    },
    /**
     * @description: 提交审核
     * @date: 2023-08-09 09:42:19
     * @params:
     */
    comeForReview(id) {
      const that = this;
      ElMessageBox.confirm('确定要提交审核吗?', '警告', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          comeReview({
            couponId: id,
          })
            .then((res) => {
              if (res.data.errno === 0) {
                ElMessage.success('操作成功！');
                that.getCouponList();
              }
            })
            .catch((res) => {
              ElMessage.error(res.data.errmsg);
            });
        });
    },
    /**
     * @description: 点击核销记录按钮
     * @date: 2023-08-09 10:01:44
     * @params:
     */
    clickButton(id) {
      this.listId = id;
      this.changeShow = true;
      this.getTableData();
    },
    /**
     * @description: 获取审核列表
     * @date: 2023-08-09 09:58:37
     * @params:
     */
    getTableData() {
      this.tableLoading = true;
      getReviewRecord({
        ...this.pageParams,
        couponId: this.listId,
      })
        .then((res) => {
          if (res.data.errno === 0) {
            this.pageParams.total = res.data.data.total;
            this.tableData = res.data.data.records;
          }
        })
        .finally(() => {
          this.tableLoading = false;
        });
    },
    /**
     * @description: 上下架
     * @date: 2023-08-09 10:49:21
     * @params:
     */
    updateToStatus(id, type) {
      const that = this;
      ElMessageBox.confirm(`${
        {
          3: '当前优惠券为指定人群发放，上架后，优惠券会自动发放指定人群，发放后不可取消发放，确认发放？',
          4: '确定要进行上架操作吗?',
          5: '确定要进行下架操作吗?',
        }[type]
      }`, '警告', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          updateStatus({
            couponId: id,
            status: type,
          })
            .then((res) => {
              if (res.data.errno === 0) {
                ElMessage.success('操作成功');
                that.getCouponList();
              } else {
                ElMessage.error(res.data.errmsg);
              }
            })
            .catch((res) => {
              ElMessage.error(res.data.errmsg);
            });
        });
    },
    /**
     * @description: 重置
     * @date: 2023-08-19 15:33:37
     * @params:
     */
    reset() {
      this.$refs.listQuery.resetFields();
      this.getCouponList();
    },
    goListPage(id) {
      router.push({
        path: '/marketingCenter/collectionRecord',
        query: { id },
      });
    },
    getShopList() {
      const _this = this;
      shopTree({
        shopType: '',
      })
        .then((res) => {
          _this.allShopList.push(...res.data.data);
        });
    },
    /**
     * @description: 获取可用商户
     * @date: 2023-08-20 12:20:44
     * @params:
     */
    getShopListByIds(ids) {
      this.tempShowTree = ids;
      this.shopTreeShow = true;
      this.$nextTick(() => {
        this.$refs.shopTrees.filter(ids);
      });
    },
    shopTreesNodes(value, data) {
      console.log('value.some((it) => data.id === it)', value);
      return value.some((it) => data.id === it);
    },
  },
};

</script>
<style scoped lang="scss">
.w300 {
  width: 300px;
}

.addNew_btn {
  display: flex;
  margin: 10px 20px 20px 10px;
}

:deep(input::-webkit-outer-spin-button),
:deep(input::-webkit-inner-spin-button) {
  -webkit-appearance: none !important;
  margin: 0;
}

.link {
  margin: -2px 0 0 30px;
}

.link_btn {
  margin-left: -20px;
  line-height: 20px;
}

.tip-red {
  background-color: #d9011c;
  color: #ffffff
}

</style>
