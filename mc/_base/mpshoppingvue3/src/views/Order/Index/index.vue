<template>
  <el-card >
    <h3>订单列表</h3>
      <el-divider />
    <el-form ref="formRef" :model="searchForm" label-width="130px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="商品名称">
            <el-input v-model="searchForm.ProductName" placeholder="输入商品名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商品价格">
            <div style="display: flex; align-items: center">
              <el-input-number v-model="searchForm.ProductLPrice" :min="0" placeholder="最低价格" style="width: 48%" />
              <span style="margin: 0 8px">-</span>
              <el-input-number v-model="searchForm.ProductHPrice" :min="0" placeholder="最高价格" style="width: 48%" />
            </div>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="下单时间">
            <el-date-picker v-model="orderTime" type="daterange" range-separator="-" start-placeholder="开始时间"
              end-placeholder="结束时间" value-format="YYYY-MM-DD" style="width: 100%" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="支付时间">
            <el-date-picker v-model="payTime" type="daterange" range-separator="-" start-placeholder="开始时间"
              end-placeholder="结束时间" value-format="YYYY-MM-DD" style="width: 100%" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="用户期望送达时间">
            <el-date-picker v-model="sbdTime" type="datetimerange" range-separator="-" start-placeholder="开始时间"
              end-placeholder="结束时间" value-format="YYYY-MM-DD HH:mm:ss" style="width: 100%" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="确认收货时间">
            <el-date-picker v-model="receiptTime" type="daterange" range-separator="-" start-placeholder="开始时间"
              end-placeholder="结束时间" value-format="YYYY-MM-DD" style="width: 100%" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8" v-if="ispcl">
          <el-form-item label="商场">
            <el-select v-model="searchForm.MallID" placeholder="全部" clearable filterable style="width: 100%">
              <el-option label="全部" :value="0" />
              <el-option v-for="mall in mallOptions" :key="mall.MallID" :label="mall.MallName" :value="mall.MallID" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8" v-if="ispcl && groupId === 0">
          <el-form-item label="商户">
            <el-select v-model="searchForm.ShopIDs" placeholder="全部" clearable filterable style="width: 100%">
              <el-option label="全部" :value="0" />
              <el-option v-for="shop in shopOptions" :key="shop.ID" :label="shop.Name" :value="shop.ID" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="订单状态">
            <el-select v-model="searchForm.Status" placeholder="全部" clearable style="width: 100%">
              <el-option label="全部" :value="0" />
              <el-option label="未支付" :value="1" />
              <el-option label="已支付" :value="2" />
              <el-option label="已受理" :value="3" />
              <el-option label="已发货" :value="4" />
              <el-option label="成功交易订单" :value="8" />
              <el-option label="交易关闭" :value="10" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="退款状态">
            <el-select v-model="searchForm.ReturnStatus" placeholder="全部" clearable style="width: 100%">
              <el-option label="全部" :value="0" />
              <el-option label="退款中" :value="1" />
              <el-option label="已退款" :value="2" />
              <el-option label="已退款(部分)" :value="5" />
              <el-option label="非退款" :value="3" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="拼单状态">
            <el-select v-model="searchForm.GroupOrderStatus" placeholder="全部" clearable style="width: 100%">
              <el-option label="全部" :value="0" />
              <el-option label="未开团" :value="1" />
              <el-option label="拼团中" :value="2" />
              <el-option label="拼团成功" :value="3" />
              <el-option label="拼团失败" :value="4" />
              <el-option label="系统关闭" :value="5" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="支付方式">
            <el-select v-model="searchForm.OwnPayType" placeholder="全部" clearable style="width: 100%">
              <el-option label="全部" :value="0" />
              <el-option v-for="item in payTypeOptions" :key="item.Value" :label="item.Label" :value="item.Value" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="订单编号">
            <el-input v-model="searchForm.OrderNo" placeholder="请输入订单编号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="支付流水号">
            <el-input v-model="searchForm.OrderTradeNo" placeholder="请输入支付流水号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8" v-if="ispcl">
          <el-form-item label="所属渠道">
            <el-select v-model="searchForm.ChannelID" placeholder="全部" clearable style="width: 100%">
              <el-option label="全部" :value="0" />
              <el-option v-for="channel in productChannels" :key="channel.ID" :label="channel.Name"
                :value="channel.ID" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="关键字">
            <el-input v-model="searchForm.Keyword" placeholder="收货人昵称、手机号,下单人ID、手机号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8" v-if="!ispcl">
          <el-form-item label="核销状态">
            <el-select v-model="searchForm.UseStatus" placeholder="全部" clearable style="width: 100%">
              <el-option label="全部" :value="0" />
              <el-option label="未核销" :value="1" />
              <el-option label="已核销" :value="2" />
            </el-select>
          </el-form-item>
        </el-col>
        <!-- <el-col :span="8" v-if="groupId === 0">
          <el-form-item label="订单类型">
            <el-select v-model="searchForm.OrderLevel" placeholder="全部" clearable style="width: 100%">
              <el-option label="全部" :value="0" />
              <el-option label="公共库商品订单" :value="1" />
              <el-option label="商场自建商品订单" :value="2" />
            </el-select>
          </el-form-item>
        </el-col> -->
        <!-- <el-col :span="8" v-if="groupId > 0">
          <el-form-item label="订单类型">
            <el-select v-model="searchForm.OrderLevel" placeholder="全部" clearable style="width: 100%">
              <el-option label="全部" :value="0" />
              <el-option label="集团自建商品订单" :value="1" />
              <el-option label="商场同步商品订单" :value="2" />
            </el-select>
          </el-form-item>
        </el-col> -->
        <el-col :span="8">
          <el-form-item label="参与营销活动">
            <el-select v-model="searchForm.PromotionType" placeholder="全部" clearable style="width: 100%">
              <el-option label="全部" :value="null" />
              <el-option label="秒杀" :value="100" />
              <el-option label="优惠券" :value="200" />
              <el-option label="满减" :value="300" />
              <el-option label="拼团" :value="500" />
              <el-option label="勋章" :value="600" />
              <el-option label="积分抵现" :value="900" />
              <el-option label="会员权益优惠" :value="2010" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider />
      <el-form-item label-width="0">
        <el-button v-if="canShopSendBatch" type="primary" :icon="Upload" @click="handleBatchDelivery">批量发货</el-button>
        <el-button type="primary" :icon="Operation" @click="handleGroupOrder">拼团订单</el-button>
        <el-button v-if="canOrderExport" type="primary" :icon="Download"
          @click="handleExportOrder">导出Excel订单</el-button>
        <el-button v-if="canOrderExport" type="primary" :icon="Download"
          @click="handleExportAccount">导出Excel对账单</el-button>
        <el-button type="primary" :icon="Refresh" @click="handleRefresh">刷新</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table ref="tableRef" :data="flatOrderList" border style="width: 100%" v-loading="loading" :span-method="tableSpanMethod"
          @selection-change="handleSelectionChange">
          <el-table-column type="selection" width="55" align="center" :selectable="isSelectable"> </el-table-column>
          <el-table-column prop="orderNo" label="订单编号/支付流水号" width="240" align="center">
            <template #default="{ row }">
              <div style="white-space: pre-line">
                <a @click="handleView(row)" style="cursor: pointer; color: #409eff">{{ row.orderNo }}</a>
                <el-button v-if="row.orderNo" link type="primary" :icon="CopyDocument" @click="handleCopyOrderNo(row)" />
                <br v-if="row.orderTradeNo" />
                {{ row.orderTradeNo }}
              </div>
            </template>
          </el-table-column>
          <el-table-column prop="createTime" label="生成时间" width="200" align="center" />
          <el-table-column prop="payTime" label="支付时间" width="200" align="center" />
          <el-table-column prop="receiptTime" label="用户确认收货时间" width="160" align="center" />
          <el-table-column prop="productName" label="商品名称" width="150" align="center" />
          <el-table-column prop="propertyValueNames" label="商品规格" width="120" align="center" />
          <el-table-column v-if="ispcl" prop="mallName" label="商场名称" width="120" align="center" />
          <el-table-column v-if="ispcl" prop="shopName" label="商铺名称" width="120" align="center" />
          <el-table-column v-if="ispcl" prop="channelName" label="所属渠道" width="120" align="center" />
          <el-table-column prop="price" label="价格" width="180" align="center" />
          <el-table-column prop="quantity" label="数量" width="160" align="center" />
          <el-table-column prop="payTypeDesc" label="支付方式" width="200" align="center" />
          <el-table-column prop="userInfo" label="下单人ID/名字/手机" width="170" align="center">
            <template #default="{ row }">
              <div style="white-space: pre-line">{{ row.userInfo }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="couponStatus" label="发券状态" width="180" align="center">
            <template #default="{ row }">
              <div style="white-space: normal">
                {{ row.couponStatus }}
                <br v-if="row.showCouponDetailBtn" />
                <el-button v-if="row.showCouponDetailBtn" type="primary" icon="View" plain size="small"
                  @click="handleCouponDetail(row)"> 券明细 </el-button>
                <el-button icon="Refresh" v-if="row.showRetrySendCoupon" type="primary" plain size="small"
                  @click="handleRetrySendCoupon(row)"> 重试 </el-button>
                <el-button icon="RefreshLeft" v-if="row.showForceRefund" type="danger" plain size="small" @click="handleForceRefund(row)">
                  强制退款 </el-button>
              </div>
            </template>
          </el-table-column>
          <el-table-column prop="groupOrderStatus" label="拼单状态" width="150" align="center">
            <template #default="{ row }">
              <div style="white-space: normal">
                {{ row.groupOrderStatus }}
                <br v-if="row.groupOrderNo" />
                <el-button plain size="small" type="primary" icon="View" v-if="row.groupOrderNo" @click="handleGroupOrderDetail(row)"
                  >详情</el-button>
              </div>
            </template>
          </el-table-column>
          <el-table-column prop="invoice" label="是否需要发票" width="170" align="center">
            <template #default="{ row }">
              <el-col>{{ row.invoice }}</el-col>
              <el-col><el-button icon="View" v-if="row.showInvoiceDetail" type="primary" plain size="small"
                  @click="handleInvoiceDetail(row)" style="margin-top: 4px">
                  详情
                </el-button>
              </el-col>
            </template>
          </el-table-column>
          <el-table-column prop="thirdOrderStatus" label="第三方订单状态" width="200" align="center">
            <template #default="{ row }">
              <div style="white-space: normal">{{ row.thirdOrderStatus }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="clientRemark" label="用户留言" width="170" align="center">
            <template #default="{ row }">
              <div style="white-space: normal; word-break: break-all">{{ row.clientRemark }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="sbdTime" label="用户期望配送时段" width="260" align="center" />
          <el-table-column prop="shopPickUpTime" label="商家预约提货时间" width="260" align="center" />
          <el-table-column prop="userPickUpTime" label="用户预约提货时间" width="260" align="center" />
          <el-table-column prop="pickUpAddr" label="提货地点" width="300" align="center" />
          <el-table-column prop="returnStatus" label="退款状态" width="100" align="center" />
          <el-table-column prop="returnQuantity" label="退款数量" width="100" align="center" />
          <el-table-column prop="returnAmount" label="退款金额" width="200" align="center" />
          <el-table-column prop="orderTotal" label="订单小计" width="260" align="center" />
          <!-- 动态促销类型列 -->
          <el-table-column v-for="promotionType in promotionTypeColumns" :key="promotionType.key"
            :label="promotionType.label" width="120" align="center">
            <template #default="{ row }">
              <div style="white-space: normal">{{ row[promotionType.key] }}</div>
            </template>
          </el-table-column>
          <!-- 积分抵现消耗积分列 -->
          <el-table-column v-if="showPointsCashColumn" label="积分抵现消耗积分" width="140" align="center">
            <template #default="{ row }">
              {{ row.pointsCashUsed }}
            </template>
          </el-table-column>
          <el-table-column prop="orderTotalPrice" label="订单总价格" width="200" align="center">
            <template #default="{ row }">
              <div style="white-space: normal">
                {{ row.orderTotalPrice }}
                <div v-if="row.expressNumber" style="font-size: 12px">物流单号: {{ row.expressNumber }}</div>
                <div v-if="row.postFee > 0" style="font-size: 12px; color: #666">(含快递费：{{ row.postFee > 0 ? row.postFee
                  : 0 }} 元)</div>
                <div v-if="row.deliveryTypeDesc" style="font-size: 12px">{{ row.deliveryTypeDesc }}</div>
                <div v-if="row.expressNumber">
                  <el-button icon="View" type="primary" @click="handleGotoPage('express', row)" plain size="small">查看物流详情</el-button>
                </div>
              </div>
            </template>
          </el-table-column>
          <el-table-column prop="receiveInfo" label="收货信息" width="300" align="center">
            <template #default="{ row }">
              <div style="white-space: pre-line">{{ row.receiveInfo }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="evaluation" label="评价" width="100" align="center" />
          <el-table-column prop="verifyStatus" label="核销状态" width="100" align="center">
            <template #default="{ row }">
              <div style="white-space: normal">{{ row.verifyStatus }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="identityName" label="姓名" width="100" align="center" />
          <el-table-column prop="identityNo" label="身份证" width="150" align="center" />
          <el-table-column prop="note" label="备注" width="150" align="center">
            <template #default="{ row }">
              <div v-if="row.note" style="white-space: normal; word-break: break-all">{{ row.note }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="orderStatus" label="订单状态" width="220" align="center" fixed="right">
            <template #default="{ row }">
              <el-col style="white-space: pre-line">{{ row.orderStatus }}</el-col>
              <el-col>
                <el-button icon="View" v-if="canOrderDetail" type="primary" plain size="small"
                  @click="handleGotoPage('orderstatus', row)">详情</el-button>
                <!-- 受理 / 备货按钮 -->
                <el-button icon="Check" v-if="row.showAcceptBtn && row.showBtn" type="primary"  plain size="small"
                  @click="handleAccept(row)">{{ row.acceptBtnText }}</el-button>
                <!-- 普通发货按钮 -->
                <el-button icon="Promotion" v-if="row.showSendBtn && row.showBtn" type="primary" plain size="small"
                  @click="handleSend(row)">发货</el-button>
                <!-- 京东速配按钮 -->
                <el-button v-if="row.showJDSendBtn && row.showBtn" type="primary" plain size="small"
                  @click="handleJDSend(row)">京东速配</el-button>
                <!-- 重置受理 -->
                <el-button v-if="row.showResetAcceptBtn && row.showBtn" type="warning" icon="RefreshLeft" plain size="small"
                  @click="handleResetAccept(row)">重置受理</el-button>
                <!-- JD 速配单状态下的操作 -->
                <!-- JDSendStatus: None=0,Graped=1,PickUpFailed=2,TimeOut=3,PickUped=4,OnShop=5,Refused=6,Completed=7,Created=8,CreateFail=9,Canceled=10 -->
                <template v-if="row.showJDSendActions && row.showBtn">
                  <!-- 取消京东速配单：None=0,Created=8,Graped=1,(TimeOut=3&&retry>=3),OnShop=5,PickUpFailed=2 -->
                  <el-button v-if="[0,8,1,5,2].includes(row.jdSendStatus) || (row.jdSendStatus === 3 && row.jdSendRetryCount >= 3)" type="warning" link size="small"
                    @click="handleCancelJDSend(row)">取消京东速配单</el-button>
                  <!-- 重试下单/通知用户退款/转普通物流：CreateFail=9,PickUpFailed=2,(TimeOut=3&&retry>=3) -->
                  <template v-if="row.jdSendStatus === 9 || row.jdSendStatus === 2 || (row.jdSendStatus === 3 && row.jdSendRetryCount >= 3)">
                    <el-button icon="Refresh" type="primary" plain size="small" @click="handleJDSend(row)">重试下单</el-button>
                    <el-button icon="RefreshLeft" type="danger" plain size="small" @click="handleInformUserReturn(row)">通知用户退款</el-button>
                    <el-button v-if="ispcl" type="primary" plain size="small" @click="handleJDSendToOrdinary(row)">转普通物流</el-button>
                  </template>
                  <!-- 确认收货：Refused=6 -->
                  <el-button v-if="row.jdSendStatus === 6" type="primary" icon="Check" plain size="small"
                    @click="handleJDInbound(row)">确认收货</el-button>
                </template>
                <!-- 在线配送状态 -->
                <template v-if="row.showOnlineDelivery && row.showBtn">
                  <br />
                  <span style="color: #079be2; font-size: 12px">{{ row.onlineDeliveryStatusDesc }}</span>
                  <el-button icon="Refresh" v-if="canOrderSend && row.onlineDeliveryCanDelivery" type="primary" plain size="small"
                    @click="handleSend(row)">重试</el-button>
                  <el-button v-if="canOrderSend && row.onlineDeliveryCanCancel" type="warning" link size="small"
                    @click="handleOnlineDeliveryCancel(row)">取消</el-button>
                  <br v-if="row.onlineDeliveryWaybillID" />
                  <span v-if="row.onlineDeliveryWaybillID" style="font-size: 12px">{{ row.onlineDeliveryWaybillID }}</span>
                </template>
                <!-- 山高强制退款 -->
                <el-button v-if="row.showShanGaoForceRefundBtn" icon="RefreshLeft" type="danger" plain size="small"
                  @click="handleShanGaoForceRefund(row)">强制退款</el-button>
              </el-col>
            </template>
          </el-table-column>
          <!-- <el-table-column label="操作" width="300" align="center" fixed="right">
            <template #default="{ row }">
              <el-space wrap style="margin:12px 0;">
              <el-space>
                <el-button v-if="canOrderDetail" plain size="small" :icon="View" @click="handleView(row)">查看</el-button>
                <el-button v-if="canOrderComment" plain size="small" :icon="ChatLineSquare"
                  @click="handleComment(row)">评价</el-button>
                <el-button v-if="canOrderExpress" plain size="small" :icon="Position"
                  @click="handleExpress(row)">物流</el-button>
                <el-button v-if="canOrderSend && canSend(row)" plain size="small" :icon="Promotion"
                  @click="handleCouponDetail(row)">发券</el-button>
                <el-button v-if="canOrderSend && canSend(row)" plain size="small" :icon="Van"
                  @click="handleSend(row)">发货</el-button>
              </el-space>
              </el-space>
              <el-space wrap style="margin:12px 0;">
              <el-space>
                <el-button v-if="canOrderDetail" plain size="small" :icon="View" @click="handleView(row)">查看</el-button>
                <el-button v-if="canOrderComment" plain size="small" :icon="ChatLineSquare"
                  @click="handleComment(row)">评价</el-button>
                <el-button v-if="canOrderExpress" plain size="small" :icon="Position"
                  @click="handleExpress(row)">物流</el-button>
                <el-button v-if="canOrderSend && canSend(row)" plain size="small" :icon="Promotion"
                  @click="handleCouponDetail(row)">发券</el-button>
                <el-button v-if="canOrderSend && canSend(row)" plain size="small" :icon="Van"
                  @click="handleSend(row)">发货</el-button>
              </el-space>
              </el-space>
            </template>
          </el-table-column> -->
        </el-table>
        <div style="margin-top: 10px; display: flex; align-items: center">
          <el-checkbox v-model="selectAll" @change="handleSelectAll">全选</el-checkbox>
          <template v-if="!ispcl || groupId > 0">
            <el-button type="primary" link style="margin-left: 10px" @click="handleBatchAccept">批量受理</el-button>
            <el-button v-if="canOrderAcceptAll" type="primary" link style="margin-left: 10px"
              @click="handleAcceptAll">一键受理</el-button>
          </template>
          <el-button v-if="groupId > 0" type="primary" link style="margin-left: 10px"
            @click="handleBatchAccept">批量受理</el-button>
        </div>
      </el-form-item>
      <el-form-item label-width="0">
        <el-pagination v-model:current-page="pagination.page" v-model:page-size="pagination.size"
          :total="pagination.total" :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next, jumper"
          @size-change="handleSizeChange" @current-change="handleCurrentChange" />
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 弹窗组件 -->
  <DeliveryDialog v-model:visible="deliveryDialogVisible" :order-id="selectedOrderId" :mall-id="mallId"
    :shop-id="shopId" @refresh="handleRefresh" />
  <JDDeliveryDialog v-model:visible="jdDeliveryDialogVisible" :order-id="selectedOrderId" :mall-id="mallId"
    @refresh="handleRefresh" />
  <OrderNoteDialog v-model:visible="orderNoteDialogVisible" :order-id="selectedOrderId" :mall-id="mallId" />
  <VerifyDialog v-model:visible="verifyDialogVisible" :order-id="selectedOrderId" :coupon-text="couponText"
    @verify="handleVerifyResult" />
  <CouponDetailDialog v-model:visible="couponDetailDialogVisible" :order-id="selectedOrderId" :mall-id="mallId" />
  <JDTransformDialog v-model:visible="jdTransformDialogVisible" :order-id="selectedOrderId" :mall-id="mallId"
    :shop-id="shopId" @refresh="handleRefresh" />

  <!-- 发票详情弹框 -->
  <el-dialog v-model="invoiceDialogVisible" title="发票详情" width="500px" :close-on-click-modal="false">
    <el-form v-if="invoiceDetail" label-width="120px">
      <el-form-item><el-text>可根据自身情况为用户邮寄电子发票或纸质发票</el-text></el-form-item>
      <el-form-item label="发票类型：">
        <span>{{ Number(invoiceDetail.InvoiceType) === 2 ? '增值税发票' : Number(invoiceDetail.TitleType) === 1 ? '普通发票(个人)'
          :
          '普通发票(企业)' }}</span>
      </el-form-item>
      <el-form-item label="发票抬头：">
        <span>{{ invoiceDetail.Title || '' }}</span>
      </el-form-item>
      <el-form-item label="税号：">
        <span>{{ invoiceDetail.TaxNO || '' }}</span>
      </el-form-item>
      <el-form-item label="Email：">
        <span>{{ invoiceDetail.Email || '' }}</span>
      </el-form-item>
      <el-form-item label="企业地址：">
        <span>{{ invoiceDetail.CompanyAddress || '' }}</span>
      </el-form-item>
      <el-form-item label="电话号码：">
        <span>{{ invoiceDetail.CompanyMobile || '' }}</span>
      </el-form-item>
      <el-form-item label="开户银行：">
        <span>{{ invoiceDetail.CompanyBank || '' }}</span>
      </el-form-item>
      <el-form-item label="银行账户：">
        <span>{{ invoiceDetail.BackAccount || '' }}</span>
      </el-form-item>
      <el-form-item label="邮寄地址：">
        <el-col :span="24">{{ invoiceDetail.Receiver || '' }} {{ invoiceDetail.ReceiverTel || '' }}</el-col>
        <el-col :span="24">{{ invoiceDetail.Address || '' }} </el-col>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="invoiceDialogVisible = false">关闭</el-button>
    </template>
  </el-dialog>
  <!-- 商场协议弹框 -->
  <AgreementDialog ref="agreementDialogRef" :mall-id="mallId" :shop-id="shopId" />

  <!-- 山高强制退款弹窗 -->
  <el-dialog v-model="shanGaoRefundDialogVisible" title="强制退款" width="420px" :close-on-click-modal="false">
    <el-form label-width="80px">
      <el-form-item label="退款原因">
        <el-input v-model="shanGaoRefundReason" type="textarea" :rows="3" placeholder="请输入退款原因" maxlength="200" show-word-limit />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="shanGaoRefundDialogVisible = false">取消</el-button>
      <el-button type="danger" @click="handleShanGaoRefundConfirm">确认退款</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
defineOptions({
  name: 'OrderIndex',
})

import { ref, reactive, onMounted, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { Search, RefreshLeft, Upload, Download, Refresh, Edit, View, ChatLineSquare, Position, Promotion, Van, Operation, CopyDocument } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import dayjs from 'dayjs'
import store from '@/store'
import checkPermission from '@/utils/permission'
import clipboard3 from 'vue-clipboard3'
import * as api from '../api'
import type { SearchForm, ShopOption, MallOption, ProductChannel, PayTypeOption, OrderItem, OrderRoot } from '../etypes'
import { OrderStatusDict } from '../etypes'
import DeliveryDialog from './components/DeliveryDialog.vue'
import JDDeliveryDialog from './components/JDDeliveryDialog.vue'
import OrderNoteDialog from './components/OrderNoteDialog.vue'
import VerifyDialog from './components/VerifyDialog.vue'
import CouponDetailDialog from './components/CouponDetailDialog.vue'
import JDTransformDialog from './components/JDTransformDialog.vue'
import AgreementDialog from './components/AgreementDialog.vue'

const router = useRouter()
const route = useRoute()
const { toClipboard } = clipboard3()
const formRef = ref()
const tableRef = ref()
const agreementDialogRef = ref()

const mallId = computed(() => store.getters.mallId ||0)
const groupId = computed(() => store.getters.groupId || 0)
const shopId = computed(() => Number(store.getters.shopId || store.getters.userInfo?.ShopID || 0))
const ispcl = computed(() => route.query.ispcl === '1')

// 权限控制
const canOrderExport = computed(() => {
  if (groupId.value > 0) return checkPermission('GroupOrder')
  return ispcl.value ? checkPermission('PCL_OrderList') : checkPermission('OrderExport')
})
const canShopSendBatch = computed(() => checkPermission('ShopSendBatch'))
const canOrderDetail = computed(() => (ispcl.value ? checkPermission('PCL_OrderList') : checkPermission('OrderDetail')))
const canOrderAccept = computed(() => (ispcl.value ? checkPermission('PCL_OperateTool') : checkPermission('OrderAccept')))
const canOrderAcceptAll = computed(() => checkPermission('OrderAcceptAll'))
const canOrderComment = computed(() => (ispcl.value ? checkPermission('PCL_OperateTool') : checkPermission('OrderComment')))
const canOrderExpress = computed(() => (ispcl.value ? checkPermission('PCL_OrderList') : checkPermission('OrderExpress')))
const canOrderSend = computed(() => checkPermission('OrderSend'))
const canGroupOrder = computed(() => groupId.value === 0)
const canForceRefundShanGao = computed(() => checkPermission('OrderForceRefundForSD'))

const searchForm = reactive<SearchForm>({
  MallID: mallId.value,
  ShopID: store.getters.shopId || 0,
  ProductName: '',
  ProductLPrice: undefined,
  ProductHPrice: undefined,
  StartTime: '',
  EndTime: '',
  PayStartTime: '',
  PayEndTime: '',
  SBDTimeStart: '',
  SBDTimeEnd: '',
  ReceiptTimeStart: '',
  ReceiptTimeEnd: '',
  Status: 0,
  ReturnStatus: 0,
  GroupOrderStatus: 0,
  OwnPayType: 0,
  OrderNo: '',
  OrderTradeNo: '',
  Keyword: '',
  ChannelID: 0,
  UseStatus: 0,
  PromotionType: null,
  OrderLevel: 0,
  PageIndex: 1,
  PageSize: 20,
  MallIDs: 0,
  ShopIDs: 0,
})

const orderTime = ref<string[]>([dayjs().subtract(1, 'month').format('YYYY-MM-DD'), dayjs().format('YYYY-MM-DD')])
const payTime = ref<string[]>([])
const sbdTime = ref<string[]>([])
const receiptTime = ref<string[]>([])

const pagination = reactive({ page: 1, size: 20, total: 0 })

const orderList = ref<OrderItem[]>([])
const orderShops = ref<any[]>([])
const orderDetailChannelMap = ref<Record<string, string>>({})
const orderPickUpTimesMap = ref<Record<string, any>>({})
const orderMallConfigs = ref<any[]>([])
const orderInvoices = ref<any[]>([])
const shopOptions = ref<ShopOption[]>([])
const mallOptions = ref<MallOption[]>([])
const productChannels = ref<ProductChannel[]>([])
const payTypeOptions = ref<PayTypeOption[]>([])
const loading = ref(false)

const deliveryDialogVisible = ref(false)
const jdDeliveryDialogVisible = ref(false)
const orderNoteDialogVisible = ref(false)
const verifyDialogVisible = ref(false)
const couponDetailDialogVisible = ref(false)
const jdTransformDialogVisible = ref(false)

const selectedOrderId = ref(0)
const selectedShopId = ref(0)
const selectedNote = ref('')
const couponText = ref('')

// 发票详情弹框
const invoiceDialogVisible = ref(false)
const invoiceDetail = ref<any>(null)

// 山高强制退款弹窗
const shanGaoRefundDialogVisible = ref(false)
const shanGaoRefundReason = ref('')
const shanGaoRefundRow = ref<any>(null)

// 选择相关
const selectAll = ref(false)
const selectedRows = ref<any[]>([])

// 促销类型列定义（按旧版 Orders.cshtml：跳过 901、2010）
const promotionTypeColumns = ref([
  { key: 'promotion1', label: '会员权益优惠' },
  { key: 'promotion100', label: '秒杀优惠' },
  { key: 'promotion200', label: '优惠券优惠' },
  { key: 'promotion300', label: '满减优惠' },
  { key: 'promotion500', label: '拼团优惠' },
  { key: 'promotion600', label: '勋章优惠' },
  { key: 'promotion700', label: '推广优惠' },
  { key: 'promotion900', label: '积分抵现优惠' },
  { key: 'promotion2000', label: '抖音活动优惠' },
])

// 是否显示积分抵现消耗积分列
const showPointsCashColumn = ref(true)

// 扁平化的订单列表（用于表格显示）
const flatOrderList = computed(() => {
  const result: any[] = []
  const promotionCategoryList = [1, 100, 200, 300, 500, 600, 700, 900, 2000]

  const getMatchedReturnOrder = (returnOrders: any[], orderDetail: any) => {
    if (!Array.isArray(returnOrders) || returnOrders.length === 0) return null

    const byDetail = returnOrders
      .filter((x: any) => Number(x.OrderID) === Number(orderDetail.OrderID) && Number(x.OrderDetailID) === Number(orderDetail.ID))
      .sort((a: any, b: any) => Number(b.ID || 0) - Number(a.ID || 0))[0]
    if (byDetail) return byDetail

    return (
      returnOrders
        .filter((x: any) => Number(x.OrderID) === Number(orderDetail.OrderID) && Number(x.OrderDetailID) === 0)
        .sort((a: any, b: any) => Number(b.ID || 0) - Number(a.ID || 0))[0] || null
    )
  }

  // 解析 TimeSpan 字符串（格式如 "09:00:00" 或 "1.09:00:00"），返回 "HH:mm"
  const parseTimeSpan = (timeSpan: string) => {
    if (!timeSpan) return ''
    // TimeSpan 序列化格式: [d.]hh:mm:ss[.fffffff]
    const parts = String(timeSpan).split(':')
    if (parts.length >= 2) {
      // 处理可能包含天数的情况 "1.09:00:00"
      let hourPart = parts[0]
      if (hourPart.includes('.')) {
        hourPart = hourPart.split('.').pop() || '0'
      }
      const hour = parseInt(hourPart, 10)
      const minute = parseInt(parts[1], 10)
      return `${hour}:${minute.toString().padStart(2, '0')}`
    }
    return timeSpan
  }

  const formatPickUpPeriod = (prePickUpDate: string, prePickUpStart: string, prePickUpEnd: string) => {
    const date = dayjs(prePickUpDate)
    const weekDay = ['日', '一', '二', '三', '四', '五', '六'][date.day()]
    const startStr = parseTimeSpan(prePickUpStart)
    const endStr = parseTimeSpan(prePickUpEnd)
    return `${date.format('MM月DD日')}周${weekDay} ${startStr}-${endStr}`
  }

  const mergedShops = orderShops.value
  const mergedOrderDetailChannel = orderDetailChannelMap.value
  const mergedOrderPickUpTimes = orderPickUpTimesMap.value

  orderList.value.forEach((orderRoot: OrderRoot) => {
    const order = orderRoot.Order
    const orderTrade = orderRoot.OrderTrade
    const orderDetails = orderRoot.OrderDetails || []
    const count = orderDetails.length
    if (count === 0) return

    const shops = mergedShops.length ? mergedShops : (orderRoot as any).Shops || []
    const shop = shops.find((s: any) => Number(s.ShopID) === Number(order.ShopID) && Number(s.MallID) === Number(order.MallID))
    const mallName = shop ? shop.MallName : ''
    const shopName = shop ? shop.ShopName : ''

    const orderDetailChannel = Object.keys(mergedOrderDetailChannel).length ? mergedOrderDetailChannel : (orderRoot as any).OrderDetailChannel || {}
    const orderPickUpTimes = Object.keys(mergedOrderPickUpTimes).length ? mergedOrderPickUpTimes : (orderRoot as any).OrderPickUpTimes || {}

    const orderPickUpDict = orderRoot.orderPickUpDict || {}
    const pickUps = orderRoot.orderDetailPickUps || []
    const firstDetailPickUp = pickUps.find((x: any) => Number(x.OrderDetailID) === Number(orderDetails[0]?.ID))

    const pickupStartTime = orderPickUpTimes[order.ID] ? formatTime(orderPickUpTimes[order.ID]) : ''
    const orderTotalPrice = Number(order.TotalPrice || 0) + Number(order.PostFee || 0) - Number(order.BackTotalPrice || 0)

    let groupOrderStatusDec = ''
    let groupOrderNo = ''
    if ((orderRoot as any).GroupOrder) {
      groupOrderStatusDec = getGroupStatusText((orderRoot as any).GroupOrder.GroupOrderStatus)
      groupOrderNo = (orderRoot as any).GroupOrder.GroupOrderNo
    }

    let deliveryTypeDesc = ''
    if (Number(order.DeliverType) !== 2) {  // 非物流(Logistics=2)时显示自提类型
      if (Number(order.OrderType) === 3 && firstDetailPickUp) {
        const timeType = Number(firstDetailPickUp.TimeType)
        if (timeType === 8) {
          deliveryTypeDesc = '堂食'
        } else if (timeType === 4 || timeType === 5) {
          deliveryTypeDesc = '及时送'
        } else if (timeType === 6 || timeType === 7) {
          deliveryTypeDesc = '到店自提'
        } else {
          deliveryTypeDesc = '自提'
        }
      } else {
        deliveryTypeDesc = '自提'
      }
    }

    orderDetails.forEach((orderDetail: any, index: number) => {
      let promotionDetail: any = null
      if (Array.isArray(orderRoot.OrderPromotionDetails)) {
        promotionDetail = orderRoot.OrderPromotionDetails.find(
          (pd: any) => Number(pd.OrderDetailId) === Number(orderDetail.ID) && Number(pd.OrderID) === Number(orderDetail.OrderID),
        )
      }

      // PromotionType -> PromotionCatetory 映射（与后端 ProductHelper.GetPromotionType 完全一致）
      const promotionTypeToCategory = (type: number): number => {
        switch (type) {
          case 1: return 1      // Member -> Member
          case 2: case 3: return 200  // Vouchers/DiscountCoupon -> Promotion
          case 4: return 100    // Seckill -> Seckill
          case 20: case 21: return 300 // FullMoney/FullQuantity -> MoneyOff
          case 30: return 500   // Group -> Group
          case 40: return 600   // Medal -> Medal
          case 50: case 51: return 700 // ProductBonus/ServiceBonus -> Distribution(推广)
          case 80: return 2000  // TiktokAcitvityDiscount -> TiktokAcitvity
          case 90: return 900   // PointsCash -> PointsCash
          case 100: return 2010 // MemberPromotion -> MemberPromoton
          default: return 0
        }
      }

      const promotionMap = new Map<number, { category: number; price: number; points: number; scAmount: number }>()
      if (promotionDetail && Array.isArray(promotionDetail.PromotionItems)) {
        promotionDetail.PromotionItems.forEach((item: any) => {
          // 后端字段名为 Type（PromotionType 枚举），需转换为 PromotionCatetory
          const rawType = Number(item.Type ?? item.PromotionCatetory ?? item.PromotionCategory ?? item.category ?? 0)
          const category = promotionTypeToCategory(rawType)
          if (!category) return
          const current = promotionMap.get(category) || { category, price: 0, points: 0, scAmount: 0 }
          // 后端字段名为 SubPromotionPrice / SubPromotionPoints
          current.price += Number(item.SubPromotionPrice ?? item.DiscountMoney ?? 0)
          current.points += Number(item.SubPromotionPoints ?? item.DiscountPoints ?? 0)
          current.scAmount += Number(item.SubSCAmount ?? 0)
          promotionMap.set(category, current)
        })
      }
      // 兜底：若无 PromotionItems，降级使用 DiscountPrice/DiscountPoints（旧版 GetPromotion 兼容逻辑）
      if (promotionMap.size === 0 && (Number(orderDetail.DiscountPrice || 0) !== 0 || Number(orderDetail.DiscountPoints || 0) !== 0)) {
        const qty = Number(orderDetail.Quantity || 0) - Number(orderDetail.BackQuantity || 0)
        promotionMap.set(1, { category: 1, price: Number(orderDetail.DiscountPrice || 0) * qty, points: Number(orderDetail.DiscountPoints || 0) * qty, scAmount: 0 })
      }
      const promotionList = Array.from(promotionMap.values())

      // 订单小计 = SubTotalPrice2 + 各促销项金额之和（与旧版 cshtml 逻辑一致）
      const detailTotalPriceAndDiscount = Number(orderDetail.SubTotalPrice2 || 0) + promotionList.reduce((sum: number, p: any) => sum + Number(p.price || 0), 0)
      let detailTotalPointsAndDiscount = Number(orderDetail.SubTotalPoints2 || 0) + promotionList.reduce((sum: number, p: any) => sum + Number(p.points || 0), 0)

      if (Number(order.OrderType) === 2) {
        detailTotalPointsAndDiscount = 0
      }

      const orderPickUp = pickUps.find((x: any) => Number(x.OrderDetailID) === Number(orderDetail.ID))
      let pickUpAddr = ''
      let userPickUpPeriod = ''
      if (orderPickUp && [4, 5, 6, 7].includes(Number(orderPickUp.TimeType))) {
        pickUpAddr = orderPickUpDict[orderDetail.ID] || ''
        if (orderPickUp.PrePickUpDate && orderPickUp.PrePickUpStart && orderPickUp.PrePickUpEnd) {
          userPickUpPeriod = formatPickUpPeriod(orderPickUp.PrePickUpDate, orderPickUp.PrePickUpStart, orderPickUp.PrePickUpEnd)
        }
      }

      const promotionDisplay: Record<string, string> = {}
      let pointsCashUsed = 0

      promotionCategoryList.forEach((category) => {
        let info = promotionList.find((p: any) => Number(p.category) === category)
        // 会员权益（category=1）如果没有数据，则查找 category=2010（MemberPromoton）
        if (category === 1 && !info) {
          info = promotionList.find((p: any) => Number(p.category) === 2010)
        }

        if (info) {
          let pPrice = Number(info.price || 0)
          let pPoint = Number(info.points || 0)

          // 拼团（500）和秒杀（100）需要将积分转为金额
          if (category === 500 || category === 100) {
            const ppointValue = getPromotionPriceByPoint(promotionDetail?.ProductMoney, promotionDetail?.ProductBonus, pPoint)
            pPrice += ppointValue
            pPoint = 0
          } else if (category === 900) {
            // 积分抵现只显示金额，不显示积分
            pPoint = 0
          }

          promotionDisplay[`promotion${category}`] = formatPrice(pPrice, pPoint)
          if (category === 1 && (pPrice !== 0 || pPoint > 0)) {
            promotionDisplay[`promotion${category}`] += '\n(会员折扣)'
          }
          if (category === 900) {
            pointsCashUsed = Math.abs(Number(info.points || 0))
          }
        } else {
          promotionDisplay[`promotion${category}`] = ''
        }
      })

      const matchedReturnOrder = getMatchedReturnOrder(orderRoot.ReturnOrders || [], orderDetail)
      const isOldData = !!(
        matchedReturnOrder &&
        Number(matchedReturnOrder.OrderDetailID) === 0 &&
        Number(matchedReturnOrder.OrderID) === Number(orderDetail.OrderID)
      )
      const showReturnInfo = !!(matchedReturnOrder && Number(matchedReturnOrder.ReturnOrderStatus) !== 2 && Number(matchedReturnOrder.ReturnOrderStatus) !== 8)

      const backQuantity = showReturnInfo ? (isOldData ? orderDetail.Quantity : orderDetail.BackQuantity) : 0
      const backPrice = showReturnInfo ? (isOldData ? orderDetail.SubTotalPrice : matchedReturnOrder.ReturnAmount) : 0
      const backPoints = showReturnInfo ? (isOldData ? orderDetail.SubTotalPoints : matchedReturnOrder.ReturnBonus) : 0

      const detailChannelName = orderDetailChannel[orderDetail.ID] || '自建'
      const tradeRebateNo = String((order as any).TradeRebateNo || '')
      const firstTradeNo = orderTrade && !tradeRebateNo.trim() ? orderTrade.OrderTradeNo : tradeRebateNo

      result.push({
        rowIndex: index,
        rowCount: count,
        orderNo: index === 0 ? order.OrderNo : '',
        orderTradeNo: index === 0 ? firstTradeNo || '' : '',
        createTime: index === 0 ? formatTime(order.CreateTime) : '',
        payTime: index === 0 ? (order.PayTime ? formatTime(order.PayTime) : '') : '',
        receiptTime: index === 0 ? (order.ReceiptTime ? formatTime(order.ReceiptTime) : '') : '',

        productName: orderDetail.ProductName,
        propertyValueNames: orderDetail.PropertyValueNames,

        mallName,
        shopName,
        channelName: detailChannelName,

        price: formatPrice(Number(orderDetail.SalePrice || 0), Number(orderDetail.Points || 0)),
        quantity: orderDetail.Quantity,

        payType: index === 0 ? getPayTypeDesc(order.PayType, order.OrderPayStatus, (order as any).MemberPay) : '',
        payTypeDesc:index === 0 ? order.PayTypeDesc : '',
        userInfo: index === 0 ? `${order.UID}\n${order.UserName}\n${order.Mobile}` : '',
        orderStatus: index === 0 ? getOrderStatusDesc(order.OrderStatus, order, orderRoot) : '',

        couponStatus: index === 0 ? getCouponStatusDesc(orderRoot) : '',
        showCouponDetailBtn: index === 0 ? shouldShowCouponDetailBtn(orderRoot) : false,
        showRetrySendCoupon: index === 0 ? shouldShowRetrySendCoupon(orderRoot) : false,
        showForceRefund: index === 0 ? shouldShowForceRefund(orderRoot) : false,
        showInvoiceDetail: index === 0 ? shouldShowInvoiceDetail(orderRoot) : false,
        showShanGaoForceRefundBtn: index === 0 ? (canForceRefundShanGao.value && orderRoot?.IsForceRefund) : false,

        groupOrderStatus: index === 0 ? groupOrderStatusDec : '',
        groupOrderNo: index === 0 ? groupOrderNo : '',

        invoice: index === 0 ? getInvoiceDesc(orderRoot) : '',
        thirdOrderStatus: index === 0 ? getThirdPartyStatusDesc(order.ThirdPartyOrderStatus, order.ThirdPartyOrderStatusMsg, order.ProductSource3TP) : '',
        thirdPartyOrderNo: index === 0 ? (orderRoot as any).ThirdPartyOrderNo || '' : '',

        clientRemark: index === 0 ? order.ClientRemark || '' : '',
        sbdTime: index === 0 ? formatSBDTime(order.SBDTimeStart, order.SBDTimeEnd) : '',

        shopPickUpTime: index === 0 ? pickupStartTime : '',
        userPickUpTime: userPickUpPeriod,
        pickUpAddr,

        returnStatus: showReturnInfo ? getReturnStatusText(Number(matchedReturnOrder.ReturnOrderStatus)) : '',
        returnQuantity: showReturnInfo ? backQuantity : '',
        returnAmount: showReturnInfo ? formatPrice(Number(backPrice || 0), Number(backPoints || 0)) : '',

        orderTotal: formatPrice(detailTotalPriceAndDiscount, detailTotalPointsAndDiscount),

        ...promotionDisplay,
        pointsCashUsed,

        orderTotalPrice: index === 0 ? formatPrice(orderTotalPrice, Number(order.TotalPoints3 || 0)) : '',
        postFee: index === 0 ? Number(order.PostFee || 0) : 0,
        deliveryTypeDesc: index === 0 ? deliveryTypeDesc : '',

        receiveInfo: index === 0 ? formatReceiveInfo(order) : '',
        evaluation: index === 0 ? (order.IsComment ? '已评价' : '') : '',
        verifyStatus: index === 0 ? getVerifyStatusDesc(orderRoot) : '',

        identityName: index === 0 ? order.IdentityName || '' : '',
        identityNo: index === 0 ? order.IdentityNo || '' : '',
        note: index === 0 ? (order as any).Note || '' : '',

        expressCompanyName: index === 0 ? (order as any).ExpressCompanyName : '',
        expressNumber: index === 0 ? (order as any).ExpressNumber : '',

        ID: order.ID,
        OrderId: order.ID,
        ShopID: order.ShopID,

        // ===== 订单状态列按钮显示逻辑（对标 Orders.cshtml）=====
        // showBtn: 当前用户有权限操作该订单（对标 Orders.cshtml 第311行）
        // groupID==0 时：订单的 ShopID 或 SourceShopID 等于当前登录商户ID
        // groupID>0 时：订单属于集团且 SourceShopID==0（非外部商户来源）
        showBtn: index === 0 ? (() => {
          const _shopId = shopId.value
          const _groupId = groupId.value
          // PCL/超管没有具体shopId时，shopId为0，此时非集团模式应始终允许操作
          if (_groupId === 0) {
            if (_shopId === 0) return true  // shopId为0表示平台级管理员，可以操作所有订单
            return Number(order.ShopID) === _shopId || Number((order as any).SourceShopID) === _shopId
          }
          return Number((order as any).GroupID) > 0 && Number((order as any).SourceShopID) === 0
        })() : false,

        // 受理/备货按钮
        // ProductSource3TP: AllinPay=9, XKCUN=5, JD=2, JDCPT=3, JDWorldwide=8, JDVOP=6, JDInternational=7
        // DeliverType: StorePickup=1, Logistics=2
        // JDSendStatus: None=0, Canceled=10
        showAcceptBtn: index === 0 ? (() => {
          const src3tp = Number(order.ProductSource3TP || 0)
          // 排除：AllinPay=9, XKCUN=5, JD=2, JDCPT=3, JDWorldwide=8, JDVOP=6, JDInternational=7
          const excludedSrc = [9, 5, 2, 3, 8, 6, 7]
          if (excludedSrc.includes(src3tp)) return false
          if (Number(order.OrderStatus) !== 2) return false  // Payed=2
          const jdSendStatus = Number((order as any).JDSendStatus || 0)
          if (jdSendStatus !== 0 && jdSendStatus !== 10) return false  // None=0, Canceled=10
          if (!canOrderAccept.value) return false
          if ((order as any).IsRefunding) return false
          if ((order as any).IsAllRefund) return false
          // DeliverType: Logistics=2 → 受理; StorePickup=1 且 IsOpenStockUp → 备货
          const deliverType = Number(order.DeliverType || 0)
          if (deliverType === 2) return true
          if (deliverType === 1 && (order as any).IsOpenStockUp) return true
          return false
        })() : false,

        // 受理按钮文字（备货 or 受理）
        // DeliverType.Logistics=2 → 受理; StorePickup=1 → 备货
        acceptBtnText: index === 0 ? (Number(order.DeliverType) === 1 ? '备货' : '受理') : '',

        // 发货按钮（普通发货）
        // DeliverType: StorePickup=1, Logistics=2（HasExpress = Logistics=2）
        // TransportFormType: JDSend=4
        // ProductSource3TP: ChengQuan=12, AllinPay=9, XKCUN=5, JDInternational=7, JDWorldwide=8, JDVOP=6, JDCPT=3
        showSendBtn: index === 0 ? (() => {
          const src3tp = Number(order.ProductSource3TP || 0)
          // 外层条件：排除 ChengQuan=12, AllinPay=9
          if (src3tp === 12 || src3tp === 9) return false
          if ((orderRoot as any).IsCouponOrder) return false
          if (Number(order.OrderStatus) !== 3) return false  // Accepted=3
          if (Number(order.DeliverType) !== 2) return false  // HasExpress = Logistics=2
          if (!canOrderSend.value) return false
          if ((order as any).IsRefunding) return false
          if ((order as any).IsAllRefund) return false
          // 内层条件：排除 XKCUN=5, JDInternational=7, JDWorldwide=8
          if (src3tp === 5 || src3tp === 7 || src3tp === 8) return false
          // TransportFormType: JDSend=4
          const transportFormType = Number((order as any).TransportFormType || 0)
          const isVirtulShop = Number(order.ShopID) === (typeof VirtulShopID !== 'undefined' ? VirtulShopID : -1)
          // 非京东速配(JDSend=4) 或 虚拟商铺 → 走普通发货逻辑
          if (transportFormType !== 4 || isVirtulShop) {
            // 排除 JDVOP=6, JDCPT=3
            if (src3tp === 6 || src3tp === 3) return false
            // DeliveryMethod: Normal=0
            if (Number((order as any).DeliveryMethod || 0) === 0) return true
          }
          return false
        })() : false,

        // 京东速配按钮
        // TransportFormType==JDSend(4) 且非虚拟商铺
        showJDSendBtn: index === 0 ? (() => {
          const src3tp = Number(order.ProductSource3TP || 0)
          if (src3tp === 12 || src3tp === 9) return false  // ChengQuan=12, AllinPay=9
          if ((orderRoot as any).IsCouponOrder) return false
          if (Number(order.OrderStatus) !== 3) return false
          if (Number(order.DeliverType) !== 2) return false  // Logistics=2
          if (!canOrderSend.value) return false
          if ((order as any).IsRefunding) return false
          if ((order as any).IsAllRefund) return false
          if (src3tp === 5 || src3tp === 7 || src3tp === 8) return false  // XKCUN=5, JDInternational=7, JDWorldwide=8
          const transportFormType = Number((order as any).TransportFormType || 0)
          const isVirtulShop = Number(order.ShopID) === (typeof VirtulShopID !== 'undefined' ? VirtulShopID : -1)
          // TransportFormType==JDSend(4) 且非虚拟商铺 → 京东速配
          if (transportFormType === 4 && !isVirtulShop) return true
          return false
        })() : false,

        // 重置受理按钮
        // 与发货外层相同条件，额外排除 XKCUN/JDInternational/JDWorldwide
        showResetAcceptBtn: index === 0 ? (() => {
          const src3tp = Number(order.ProductSource3TP || 0)
          if (src3tp === 12 || src3tp === 9) return false  // ChengQuan=12, AllinPay=9
          if ((orderRoot as any).IsCouponOrder) return false
          if (Number(order.OrderStatus) !== 3) return false
          if (Number(order.DeliverType) !== 2) return false  // Logistics=2
          if (!canOrderSend.value) return false
          if ((order as any).IsRefunding) return false
          if ((order as any).IsAllRefund) return false
          if (src3tp === 5 || src3tp === 7 || src3tp === 8) return false  // XKCUN=5, JDInternational=7, JDWorldwide=8
          return !!((orderRoot as any).CanOrderAcceptReset)
        })() : false,

        // JD 速配单状态操作（已发货状态下的京东速配操作）
        // TransportFormType.JDSend=4, OrderStatus.Send=4
        showJDSendActions: index === 0 ? (() => {
          if (Number(order.OrderStatus) !== 4) return false  // Send=4
          if (Number((order as any).TransportFormType || 0) !== 4) return false  // JDSend=4
          return true
        })() : false,

        // 在线配送状态
        // DeliveryMethodEnum.Online_WxMini=1
        showOnlineDelivery: index === 0 ? (() => {
          return Number((order as any).DeliveryMethod || 0) === 1  // Online_WxMini=1
        })() : false,
        onlineDeliveryStatusDesc: index === 0 ? ((orderRoot as any).OrderOnlineDelivery?.DeliveryStatusDesc || '') : '',
        onlineDeliveryCanDelivery: index === 0 ? !!((orderRoot as any).OrderOnlineDelivery?.CanDelivery) : false,
        onlineDeliveryCanCancel: index === 0 ? !!((orderRoot as any).OrderOnlineDelivery?.CanCancel) : false,
        onlineDeliveryWaybillID: index === 0 ? ((orderRoot as any).OrderOnlineDelivery?.WaybillID || '') : '',

        // JD 速配状态描述（在已发货且 TransportFormType=JDSend=4 时显示）
        jdSendStatus: index === 0 ? Number((order as any).JDSendStatus || 0) : 0,
        jdSendRetryCount: index === 0 ? Number((order as any).JDSendRetryCount || 0) : 0,
        jdSendMark: index === 0 ? ((order as any).JDSendMark || '') : '',

        orderRoot,
        orderDetail,
        order,
        orderTrade,
      })
    })
  })

  return result
})

// 表格rowspan方法（按旧版：订单级字段合并，明细级字段不合并）
const tableSpanMethod = ({ row, column, rowIndex }: any) => {
  // 选择列：只在每组的第一个订单行显示
  if (column.type === 'selection') {
    if (row.rowIndex === 0) {
      return {
        rowspan: row.rowCount,
        colspan: 1,
      }
    }
    return {
      rowspan: 0,
      colspan: 0,
    }
  }

  const mergeProps = new Set([
    'orderNo',
    'createTime',
    'payTime',
    'receiptTime',
    'payTypeDesc',
    'userInfo',
    'orderStatus',
    'couponStatus',
    'groupOrderStatus',
    'invoice',
    'thirdOrderStatus',
    'clientRemark',
    'sbdTime',
    'shopPickUpTime',
    'orderTotalPrice',
    'receiveInfo',
    'evaluation',
    'verifyStatus',
    'identityName',
    'identityNo',
    'note',
  ])

  if (mergeProps.has(column.property)) {
    if (row.rowIndex === 0) {
      return {
        rowspan: row.rowCount,
        colspan: 1,
      }
    }
    return {
      rowspan: 0,
      colspan: 0,
    }
  }

  return {
    rowspan: 1,
    colspan: 1,
  }
}

// 格式化时间
const formatTime = (time: string | null) => {
  if (!time) return ''
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 格式化价格（与旧版 ProductHelper.GetPriceDesc 口径一致）
const formatPrice = (price: number, points: number) => {
  const p = Number(Number(price || 0).toFixed(2))
  const pt = Math.ceil(Number(points || 0))

  let priceDesc = ''
  if (p !== 0) {
    priceDesc += `${p}元`
  }
  if (p !== 0 && pt > 0) {
    priceDesc += '+'
  }
  if (pt > 0) {
    priceDesc += `${pt}积分`
  }
  return priceDesc || '0'
}

// 格式化期望送达时间（与旧版 OrderHelper.GetSBDTimeDesc 口径一致）
const formatSBDTime = (start: string | null, end: string | null) => {
  if (!start && !end) return ''
  const startStr = start ? dayjs(start).format('YYYY-MM-DD HH:mm') : ''
  const endStr = end ? dayjs(end).format('HH:mm') : ''
  if (startStr && endStr) return `${startStr}-${endStr}`
  return startStr || endStr
}

// 获取订单列表
const fetchOrderList = async () => {
  try {
    loading.value = true
    const params: Record<string, any> = { ...searchForm }
    if (orderTime.value && orderTime.value.length === 2) {
      params.StartTime = orderTime.value[0]
      params.EndTime = orderTime.value[1]
    }
    if (payTime.value && payTime.value.length === 2) {
      params.PayStartTime = payTime.value[0]
      params.PayEndTime = payTime.value[1]
    }
    if (sbdTime.value && sbdTime.value.length === 2) {
      params.SBDTimeStart = sbdTime.value[0]
      params.SBDTimeEnd = sbdTime.value[1]
    }
    if (receiptTime.value && receiptTime.value.length === 2) {
      params.ReceiptTimeStart = receiptTime.value[0]
      params.ReceiptTimeEnd = receiptTime.value[1]
    }
    params.PageIndex = pagination.page
    params.PageSize = pagination.size

    const res: any = await api.OrderOrdersForShopAPI(params)
    if (res.Code === 1) {
      if (res.Data?.OrderRoots && Array.isArray(res.Data.OrderRoots)) {
        orderList.value = res.Data.OrderRoots as OrderRoot[]
      } else if (res.Data?.list && Array.isArray(res.Data.list)) {
        orderList.value = res.Data.list
      } else {
        orderList.value = []
      }

      orderShops.value = Array.isArray(res.Data?.Shops) ? res.Data.Shops : []
      orderDetailChannelMap.value = res.Data?.OrderDetailChannel || {}
      orderPickUpTimesMap.value = res.Data?.OrderPickUpTimes || {}
      orderMallConfigs.value = Array.isArray(res.Data?.MallConfigs) ? res.Data.MallConfigs : []
      orderInvoices.value = Array.isArray(res.Data?.Invoices) ? res.Data.Invoices : []

      pagination.total = res.Data?.OrderCount || res.Data?.Count || 0
    } else {
      ElMessage.error(res.Message || '获取订单列表失败')
    }
  } catch (error) {
    ElMessage.error('获取订单列表失败')
  } finally {
    loading.value = false
  }
}

// 获取支付方式描述（按旧版 OrderHelper.GetPayDesc 口径）
const getPayTypeDesc = (payType: number, orderPayStatus?: number, memberPay?: boolean) => {
  const payTypeMap: Record<number, string> = {
    1: '支付宝',
    2: '微信',
    3: '银联全渠道',
    4: '平安付',
    5: '会员积分',
    6: '钱+积分混合',
    7: '微信电商收付通',
    8: '星河提货卡',
    9: '抖音支付',
    10: '卓悦汇小程序钱包支付',
  }

  if (Number(orderPayStatus) === 1) {
    return ''
  }

  const payDesc = payTypeMap[Number(payType)] || ''
  if (payDesc && memberPay) {
    return `${payDesc}+会员积分`
  }

  return payDesc
}

// 是否显示券明细按钮
const shouldShowCouponDetailBtn = (orderRoot: OrderRoot) => {
  const order = orderRoot.Order
  const isPayed = Number(order.OrderPayStatus) === 2

  if (orderRoot.SendCouponTask) {
    return true
  }
  if (Number(order.OrderType) === 4 && isPayed) {
    return true
  }
  if (Number(order.ProductSource3TP) === 5 && Number(order.OrderStatus) === 8) {
    return true
  }
  return false
}

// 是否显示重试发券按钮
const shouldShowRetrySendCoupon = (orderRoot: OrderRoot) => {
  return !!(orderRoot.SendCouponTask && orderRoot.SendCouponTask.IsSuccess === false && Number(orderRoot.SendCouponTask.ExcuteCount) >= 2)
}

// 是否显示强制退款按钮（按旧版按钮出现条件）
const shouldShowForceRefund = (orderRoot: OrderRoot) => {
  const order = orderRoot.Order
  const details = orderRoot.CouponOrderDetails || []
  if (!Array.isArray(details) || details.length === 0) return false
  // DataSource == 4 表示抖音小程序
  if (Number(order.DataSource) !== 4) return false

  if (orderRoot.SendCouponTask) {
    // 发券任务存在时，查找 CancelSyncStatus == 1 且 CODetailStatus == 1 (已发送) 的项
    return details.some((x: any) => Number(x.CancelSyncStatus) === 1 && Number(x.CODetailStatus) === 1)
  }

  if (Number(order.OrderType) === 4 && Number(order.OrderPayStatus) === 2) {
    // 抖音码订单已支付时，查找 CancelSyncStatus == 1 且 CODetailStatus == 2 (已使用) 的项
    return details.some((x: any) => Number(x.CancelSyncStatus) === 1 && Number(x.CODetailStatus) === 2)
  }

  return false
}

// 是否显示发票详情按钮
const shouldShowInvoiceDetail = (orderRoot: OrderRoot) => {
  const order = orderRoot.Order
  const invoices = (orderRoot as any).Invoices || orderInvoices.value || []
  const invoice = invoices.find((x: any) => Number(x.OrderTradeID) === Number(order.OrderTradeID))
  return !!invoice
}

// 处理券明细点击
const handleCouponDetail = (row: any) => {
  selectedOrderId.value = Number(row?.OrderId || row?.order?.ID || row?.orderRoot?.Order?.ID || 0)
  if (!selectedOrderId.value) {
    ElMessage.error('订单信息异常')
    return
  }
  couponDetailDialogVisible.value = true
}

// 处理重试发券
const handleRetrySendCoupon = async (row: any) => {
  const orderId = Number(row?.OrderId || row?.order?.ID || row?.orderRoot?.Order?.ID || 0)
  if (!orderId) {
    ElMessage.error('订单信息异常')
    return
  }

  try {
    await ElMessageBox.confirm('确定重试发券吗？', '提示', { type: 'warning' })
    const res: any = await api.OrderRetrySendCouponAPI({ orderId })
    if (res?.Code === 1) {
      ElMessage.success(res.Message || '重试发券成功')
      fetchOrderList()
    } else {
      ElMessage.error(res?.Message || '重试发券失败')
    }
  } catch (error: any) {
    if (error !== 'cancel' && error !== 'close') {
      ElMessage.error('重试发券失败')
    }
  }
}

// 处理强制退款
const handleForceRefund = async (row: any) => {
  const orderId = Number(row?.OrderId || row?.order?.ID || row?.orderRoot?.Order?.ID || 0)
  const currentMallId = Number(row?.order?.MallID || row?.orderRoot?.Order?.MallID || mallId.value)
  if (!orderId || !currentMallId) {
    ElMessage.error('订单信息异常')
    return
  }

  try {
    await ElMessageBox.confirm(
      "<h4>确定为用户进行退款处理？</h4><br/><span style='color:red'>涉及退货处理时请确保已收到用户的退货，否则可能产生损失。当前退款处理仅针对超时撤销核销的订单生效</span>",
      '提示',
      { type: 'warning', dangerouslyUseHTMLString: true },
    )
    const res: any = await api.OrderRefundByForceAPI({ orderId, mallID: currentMallId })
    if (res?.Code === 1) {
      ElMessage.success(res.Message || '强制退款成功')
      fetchOrderList()
    } else {
      ElMessage.error(res?.Message || '强制退款失败')
    }
  } catch (error: any) {
    if (error !== 'cancel' && error !== 'close') {
      ElMessage.error('强制退款失败')
    }
  }
}

// 处理发票详情点击
const handleInvoiceDetail = async (row: any) => {
  const order = row?.orderRoot?.Order || row?.order
  const invoices = row?.orderRoot?.Invoices || orderInvoices.value || []
  const invoice = invoices.find((x: any) => Number(x.OrderTradeID) === Number(order?.OrderTradeID))
  if (!invoice) {
    ElMessage.info('暂无发票信息')
    return
  }

  invoiceDetail.value = invoice
  invoiceDialogVisible.value = true
}

// 拼团详情
const handleGroupOrderDetail = (row: any) => {
  const order = row?.order || row?.orderRoot?.Order
  const groupOrderNo = row?.groupOrderNo
  if (!order || !groupOrderNo) return
  let name = 'GroupOrder-Index'
  let query: any = { mallID: order.MallID, shopID: order.ShopID, groupOrderNo: groupOrderNo }
  //let url = `/GroupOrder?shopID=${order.ShopID}&groupOrderNo=${encodeURIComponent(groupOrderNo)}&mallID=${order.MallID}`
  if (ispcl.value) {
    if (groupId.value > 0) {
      query = { groupOrderNo: encodeURIComponent(groupOrderNo), mgroupId: order.GroupID }
      // url = `/PCL/GroupOrder/GroupIndex?groupOrderNo=${encodeURIComponent(groupOrderNo)}&mgroupId=${order.GroupID}`
    } else {
      query = { shopID: order.ShopID, groupOrderNo: encodeURIComponent(groupOrderNo), mallID: order.MallID,ispcl:1 }
      // url = `/PCL/GroupOrder/PCLIndex?shopID=${order.ShopID}&groupOrderNo=${encodeURIComponent(groupOrderNo)}&mallID=${order.MallID}`
    }
  }
  router.push({
    name,
    query,
  })
}

// 获取发券状态描述
const getCouponStatusDesc = (orderRoot: OrderRoot) => {
  const order = orderRoot.Order
  if (orderRoot.SendCouponTask) {
    if (orderRoot.SendCouponTask.IsSuccess === false) {
      if (Number(orderRoot.SendCouponTask.ExcuteCount) >= 2) {
        return '发券失败'
      }
      return '发券中'
    }
    return '发券成功'
  }

  // 抖音码订单 (OrderType == 4) 且已支付时显示发券状态
  if (Number(order.OrderType) === 4 && Number(order.OrderPayStatus) === 2) {
    return '发券中'
  }

  // 积分券订单 (ProductSource3TP == 5)
  if (Number(order.ProductSource3TP) === 5) {
    if (Number(order.OrderStatus) === 8) return '发券成功'
    if (Number(order.OrderStatus) === 2) return '发券中'
  }

  return ''
}

// 获取发票描述
const getInvoiceDesc = (orderRoot: OrderRoot) => {
  const order = orderRoot.Order
  const configs = (orderRoot as any).MallConfigs || orderMallConfigs.value || []
  const invoices = (orderRoot as any).Invoices || orderInvoices.value || []

  const config = configs.find((x: any) => Number(x.MallID) === Number(order.MallID)) || {}
  const invoice = invoices.find((x: any) => Number(x.OrderTradeID) === Number(order.OrderTradeID))

  if (invoice) return '是'
  if (!config.IsSupportInvoice) return '--'
  return '否'
}

// 获取订单状态描述
const getOrderStatusDesc = (orderStatus: number, order?: any, orderRoot?: OrderRoot) => {
  // 京东速配订单：配送方式为京东速配(TransportFormType == 4)且订单状态为已发货(4)
  if (order && Number(order.TransportFormType) === 4 && Number(orderStatus) === 4) {
    // 如果是下单失败状态
    if (Number(order.JDSendStatus) === 9) {
      return `${getJDSendStatusDesc(Number(order.JDSendStatus))}${order.JDSendMark ? ` (${order.JDSendMark})` : ''}`
    }
    return getJDSendStatusDesc(Number(order.JDSendStatus))
  }

  // 通联支付订单：第三方来源为通联支付(ProductSource3TP == 9)
  if (order && Number(order.ProductSource3TP) === 9) {
    return getAllinPayOrderStatusDesc(Number(orderStatus))
  }

  // 非券订单、非京东速配配送方式、且订单状态为已受理(3)时，显示"已备货"
  if (orderRoot && !orderRoot.IsCouponOrder && order && Number(order.TransportFormType) === 0 && Number(orderStatus) === 3) {
    return '已备货'
  }

  const statusMap: Record<number, string> = {
    1: '未支付',
    2: '已支付',
    3: '已受理',
    4: '已发货',
    8: '成功交易订单',
    10: '交易关闭',
    12: '交易关闭',
  }
  return statusMap[Number(orderStatus)] || ''
}

// 获取京东速配状态描述
const getJDSendStatusDesc = (status: number) => {
  const statusMap: Record<number, string> = {
    0: '未创建京东速配单',
    1: '抢单成功',
    2: '取货失败',
    3: '超时未抢单',
    4: '配送员收货',
    5: '骑士到店',
    6: '拒收',
    7: '妥投',
    8: '已创建京东速配单',
    9: '京东速配下单失败',
    10: '京东速配已取消',
  }
  return statusMap[status] || ''
}

// 获取通联支付订单状态描述
const getAllinPayOrderStatusDesc = (status: number) => {
  const statusMap: Record<number, string> = {
    1: '未支付',
    2: '待充值',
    3: '待充值',
    4: '已充值',
    8: '已充值',
    10: '交易关闭',
    12: '交易关闭',
  }
  return statusMap[status] || ''
}

// 获取第三方订单状态描述
const getThirdPartyStatusDesc = (status: number, msg?: string, productSource3TP?: number) => {
  const mapDefault: Record<number, string> = {
    0: '',
    1: '未创建',
    2: '未支付',
    3: '已支付',
    4: '创建订单失败',
    5: '支付订单失败',
    20: '已支付待清关',
    21: '清关申请中',
    22: '完成',
    23: '清关失败',
  }
  const mapAllinPay: Record<number, string> = {
    0: '',
    1: '待充值',
    2: '待充值',
    3: '已充值',
    4: '充值失败',
    5: '充值失败',
    20: '已支付待清关',
    21: '清关申请中',
    22: '完成',
    23: '清关失败',
  }

  const useAllin = Number(productSource3TP) === 9
  const desc = (useAllin ? mapAllinPay : mapDefault)[Number(status)] ?? ''
  if (Number(status) !== 0 && msg) {
    return `${desc}（${msg}）`
  }
  return desc
}

// 获取核销状态描述
const getVerifyStatusDesc = (orderRoot: OrderRoot) => {
  const order = orderRoot.Order
  const deliveryCoupon = (orderRoot as any).DeliveryCoupon
  const pickUps = orderRoot.orderDetailPickUps || []

  // IsCouponOrder 分支：CODetailStatus.Used = 5
  if (orderRoot.IsCouponOrder) {
    const details = orderRoot.CouponOrderDetails || []
    const couponOrderDetailCount = details.length
    if (couponOrderDetailCount > 0) {
      const usedCount = details.filter((x: any) => Number(x.CODetailStatus) === 5).length
      if (couponOrderDetailCount === usedCount) return '已核销'
      if (couponOrderDetailCount === details.filter((x: any) => Number(x.CODetailStatus) !== 5).length) return '未核销'
      return '部分核销'
    }
    return ''
  }

  if (Number(order.DeliverType) === 2) {
    return '--'
  }

  let statusStr = deliveryCoupon && Number(deliveryCoupon.UseStatus) === 2 ? '已核销' : '未核销'
  if (pickUps.length === 0) {
    return statusStr
  }

  const totalQuantity = pickUps.reduce((sum: number, x: any) => sum + Number(x.Quantity || 0), 0)
  if (totalQuantity === 0) {
    return '未核销'
  }

  const usedQuantity = pickUps
    .filter((x: any) => [4, 9, 3].includes(Number(x.PickUpStatus)))
    .reduce((sum: number, x: any) => sum + Number(x.PickUpQuantity || 0), 0)

  if (totalQuantity === usedQuantity) {
    return '已核销'
  }

  if (pickUps.filter((x: any) => [10, 8].includes(Number(x.PickUpStatus))).length > 0) {
    return '部分核销'
  }

  if (
    pickUps.filter((x: any) => Number(x.PickUpStatus) === 4).length > 0 &&
    pickUps.filter((x: any) => [10, 8].includes(Number(x.PickUpStatus))).length === 0
  ) {
    return '部分核销'
  }

  if (pickUps.length === pickUps.filter((x: any) => [1, 7, 9, 3].includes(Number(x.PickUpStatus))).length) {
    return '未核销'
  }

  return statusStr
}

// 格式化收货信息
const formatReceiveInfo = (order: any) => {
  const parts: string[] = []
  if (order.Receiver) parts.push(order.Receiver)
  if (order.ReceiverPhone) parts.push(order.ReceiverPhone)
  const addrParts: string[] = []
  if (order.Province) addrParts.push(order.Province)
  if (order.City) addrParts.push(order.City)
  if (order.District) addrParts.push(order.District)
  if (order.Town) addrParts.push(order.Town)
  if (order.ReceiveAddress) addrParts.push(order.ReceiveAddress)
  const fullAddress = addrParts.join('')
  if (fullAddress) parts.push(fullAddress)
  return parts.join('\n')
}

// 获取促销价格按积分计算（与旧版口径一致：积分转金额）
// 与后端 ProductHelper.GetPriceByPoint 完全一致
const getPromotionPriceByPoint = (productMoney: number, productBonus: number, points: number) => {
  const money = Number(productMoney || 0)
  const bonus = Number(productBonus || 0)
  const point = Number(points || 0)
  if (point === 0) return 0
  if (!money || !bonus) return 0
  return Math.floor((point * money * 100) / bonus) / 100
}

// 获取退款状态文本（旧版 ReturnOrderStatusSumDict）
const getReturnStatusText = (status: number) => {
  const statusMap: Record<number, string> = {
    1: '退款中',
    2: '',
    3: '退款中',
    4: '退款成功',
    5: '退款失败',
    6: '退款中',
    7: '退货中',
    8: '',
  }
  return statusMap[status] || ''
}

// 获取拼团状态文本
const getGroupStatusText = (status: number) => {
  const statusMap: Record<number, string> = {
    1: '未开团',
    2: '拼团中',
    3: '拼团成功',
    4: '拼团失败',
    5: '系统关闭',
  }
  return statusMap[status] || ''
}

// 获取商户列表
const fetchShopOptions = async () => {
  try {
    const res: any = await api.OrderGetShopsAPI({ MallId: searchForm.MallIDs || mallId.value })
    if (res.Code === 1) {
      shopOptions.value = res.model || res.Data || []
    }
  } catch (error) {
    console.error('获取商户列表失败', error)
  }
}

// 获取商场列表
const fetchMallOptions = async () => {
  if (ispcl.value !== true) return
  try {
    const res: any = await api.OrderGetMallsAPI({})
    if (res.Code === 1) {
      mallOptions.value = res.Data || []
    }
  } catch (error) {
    console.error('获取商场列表失败', error)
  }
}

// 获取商品渠道
const fetchProductChannels = async () => {
  if (ispcl.value !== true) return
  try {
    const res: any = await api.OrderGetProductChannelsAPI({})
    if (res.Code === 1) {
      productChannels.value = res.Data.ProductChannels || []
    }
  } catch (error) {
    console.error('获取商品渠道失败', error)
  }
}

// 获取支付方式列表（根据商场ID静态生成）
const getPayTypeOptions = () => {
  const options: PayTypeOption[] = [
    { Value: 1, Label: '支付宝' },
    { Value: 2, Label: '微信' },
    { Value: 3, Label: '银联全渠道' },
    { Value: 4, Label: '平安付' },
    { Value: 5, Label: '会员积分' },
    { Value: 6, Label: '钱+积分混合' },
    { Value: 7, Label: '微信电商收付通' },
    { Value: 9, Label: '抖音支付' },
  ]
  // 应要求仅星河的商场展示该支付方式
  if (mallId.value === 10307 || mallId.value === 12706 || mallId.value === 12666 || mallId.value === 0) {
    options.push({ Value: 8, Label: '星河提货卡' })
  }
  if (mallId.value === 11958 || mallId.value === 10365 || mallId.value === 0) {
    options.push({ Value: 10, Label: '卓悦汇小程序钱包支付' })
  }
  payTypeOptions.value = options
}

// 商场变更处理
const handleMallChange = (mallId: number) => {
  searchForm.ShopIDs = 0
  shopOptions.value = []
  if (mallId > 0) fetchShopOptions()
}

const handleSearch = () => {
  pagination.page = 1
  searchForm.PageIndex = 1
  fetchOrderList()
}

const handleReset = () => {
  Object.assign(searchForm, {
    MallID: mallId.value,
    MallIDs: 0,
    ShopID: 0,
    ShopIDs: 0,
    ProductName: '',
    ProductLPrice: undefined,
    ProductHPrice: undefined,
    StartTime: '',
    EndTime: '',
    PayStartTime: '',
    PayEndTime: '',
    SBDTimeStart: '',
    SBDTimeEnd: '',
    ReceiptTimeStart: '',
    ReceiptTimeEnd: '',
    Status: 0,
    ReturnStatus: 0,
    GroupOrderStatus: 0,
    OwnPayType: 0,
    OrderNo: '',
    OrderTradeNo: '',
    Keyword: '',
    ChannelID: 0,
    UseStatus: 0,
    PromotionType: null,
    OrderLevel: 0,
    PageIndex: 1,
    PageSize: 20,
  })
  orderTime.value = []
  payTime.value = []
  sbdTime.value = []
  receiptTime.value = []
  handleSearch()
}

const handleRefresh = () => {
  fetchOrderList()
}

const handleSizeChange = (size: number) => {
  pagination.size = size
  fetchOrderList()
}

const handleCurrentChange = (page: number) => {
  pagination.page = page
  searchForm.PageIndex = page
  fetchOrderList()
}

// 查看订单详情
const handleView = (row: OrderItem) => {
  router.push({
    name: 'Order-History',
    query: { orderId: row.ID, mallId: row?.orderDetail?.MallID || store.getters.mallId,ispcl:ispcl.value?1:'',shopID:store.getters.shopId },
  })
}

const handleCopyOrderNo = async (row: any) => {
  try {
    await toClipboard(row.orderNo)
    ElMessage.success('订单编号已复制')
  } catch {
    ElMessage.error('复制失败')
  }
}

// 受理订单
const handleAccept = async (row: OrderItem) => {
  try {
    const res: any = await api.OrderAcceptAPI({ orderId: row.ID, mallID: mallId.value })
    if (res.Code === 1) {
      ElMessage.success(`${row.acceptBtnText}成功`)
      fetchOrderList()
    } else {
      ElMessage.error(res.Message || `${row.acceptBtnText}失败`)
    }
  } catch (error) {
    ElMessage.error(`${row.acceptBtnText}失败`)
  }
}

// 查看评价
const handleComment = (row: OrderItem) => {
  router.push({
    name: 'Order-OrderComment',
    query: { orderId: row.ID, mallId: mallId.value,ispcl:ispcl.value?1:'' },
  })
}

// 查看物流
const handleExpress = (row: OrderItem) => {
  router.push({
    name: 'Order-OrderExpress',
    query: { orderId: row.ID, mallId: mallId.value,ispcl:ispcl.value?1:'' },
  })
}

// 发货
const handleSend = (row: OrderItem) => {
  selectedOrderId.value = row.ID
  selectedShopId.value = row.ShopID || 0
  // 根据订单类型判断是否京东发货
  if (row.OrderLevel === 1) {
    jdDeliveryDialogVisible.value = true
  } else {
    deliveryDialogVisible.value = true
  }
}

// 批量发货
const handleBatchDelivery = () => {
  router.push({
    name: 'ImportExcel-Delivery',
    query: { mallId: mallId.value, shopID: store.getters.shopId,ispcl:ispcl.value?1:'' },
  })
}

// 拼团订单
const handleGroupOrder = () => {
  router.push({
    name: 'GroupOrder-Index',
    query: { mallId: mallId.value,shopId: store.getters.shopId,ispcl:ispcl.value?1:'' },
  })
}

// 导出订单
const handleExportOrder = async () => {
    const params: Record<string, any> = { ...searchForm }
    if (orderTime.value && orderTime.value.length === 2) {
      params.StartTime = orderTime.value[0]
      params.EndTime = orderTime.value[1]
    }
    if (payTime.value && payTime.value.length === 2) {
      params.PayStartTime = payTime.value[0]
      params.PayEndTime = payTime.value[1]
    }
  const res: any = await api.OrderExportAPI(params)
  handlerExportCommon(res)

}

// 判断是否可受理
const canAccept = (row: OrderItem) => {
  return row.OrderStatus === 2
}

// 判断是否可发货
const canSend = (row: OrderItem) => {
  return row.OrderStatus === 3
}

// 核销结果
const handleVerifyResult = () => {
  verifyDialogVisible.value = false
  fetchOrderList()
}

// 导出对账单
const handleExportAccount = async () => {
    const params: Record<string, any> = { ...searchForm }
    if (orderTime.value && orderTime.value.length === 2) {
      params.StartTime = orderTime.value[0]
      params.EndTime = orderTime.value[1]
    }
    if (payTime.value && payTime.value.length === 2) {
      params.PayStartTime = payTime.value[0]
      params.PayEndTime = payTime.value[1]
    }
  const res: any = await api.OrderExportAccountAPI(params)
  handlerExportCommon(res)

}

// 获取订单状态文本
const getOrderStatusText = (status: number) => {
  const statusMap: Record<number, string> = {
    1: '未支付',
    2: '已支付',
    3: '已受理',
    4: '已发货',
    8: '成功交易订单',
    10: '交易关闭',
  }
  return statusMap[status] || '未知'
}

onMounted(() => {
  // 如果是PCL模式，需要获取商场列表和渠道
  if (ispcl.value) {
    fetchMallOptions()
    fetchProductChannels()
  }
  fetchShopOptions()
  getPayTypeOptions()
  fetchOrderList()
  // 检查商场协议
  agreementDialogRef.value?.checkAgreement(shopId.value)
})
const handleGotoPage = (type: string, row: any) => {
  if (type === 'orderstatus') {
    //订单详情
    router.push({ name: 'Order-OrderDetail', query: { mallID: store.getters.mallId, orderID: row.OrderId,ispcl:ispcl.value?1:'',shopID:store.getters.shopId } })
  } else if (type === 'express') {
    router.push({ name: 'Order-OrderExpress', query: { orderID: row.OrderId, mallId: store.getters.mallId, shopID: store.getters.shopId,ispcl:ispcl.value?1:'' } })
  }
}

// 判断订单行是否可选择（根据参考文件逻辑）
const isSelectable = (row: any) => {
  const order = row.orderRoot?.Order
  if (!order) return false

  // 只有物流订单才能选择（DeliverType.Logistics=2）
  if (Number(order.DeliverType) !== 2) return false

  // 集团订单特殊处理
  if (groupId.value > 0 && Number(order.SourceMallID) > 0) {
    return false
  }

  // 订单状态为已支付且不是全额退款且不是退款中时可受理
  const isApplyOnSale = Number(order.OrderStatus) !== 2 || order.IsAllRefund || order.IsRefunding
  return !isApplyOnSale
}

// 处理选择变化
const handleSelectionChange = (selection: any[]) => {
  selectedRows.value = selection
  // 根据选择数量更新全选状态
  const selectableRows = flatOrderList.value.filter((row) => row.rowIndex === 0 && isSelectable(row))
  selectAll.value = selectableRows.length > 0 && selection.length === selectableRows.length
}

// 处理全选
const handleSelectAll = (val: boolean) => {
  if (val) {
    // 全选：逐行选中所有可选的订单
    const selectableRows = flatOrderList.value.filter((row) => row.rowIndex === 0 && isSelectable(row))
    tableRef.value?.clearSelection()
    selectableRows.forEach((row) => {
      tableRef.value?.toggleRowSelection(row, true)
    })
  } else {
    // 取消全选：清空选择
    tableRef.value?.clearSelection()
  }
}

// 批量受理
const handleBatchAccept = async () => {
  if (selectedRows.value.length === 0) {
    ElMessage.warning('请先选择要受理的订单')
    return
  }

  const orderIds = selectedRows.value.map((row) => row.OrderId || row.order?.ID || row.orderRoot?.Order?.ID).filter(Boolean)

  try {
    await ElMessageBox.confirm('确认批量受理所选订单吗？', '提示', { type: 'warning' })
    const res: any = await api.OrderAcceptBatchAPI({
      orderIds,
      mallID: mallId.value,
      shopID: shopId.value,
      groupId: groupId.value,
    })
    if (res?.Code === 1) {
      ElMessage.success(res.Message || '批量受理成功')
      selectedRows.value = []
      selectAll.value = false
      fetchOrderList()
    } else {
      ElMessage.error(res?.Message || '批量受理失败')
    }
  } catch (error: any) {
    if (error !== 'cancel' && error !== 'close') {
      ElMessage.error('批量受理失败')
    }
  }
}

// 京东速配
const handleJDSend = (row: any) => {
  selectedOrderId.value = row.OrderId || row.ID
  jdDeliveryDialogVisible.value = true
}

// 重置受理
const handleResetAccept = async (row: any) => {
  try {
    await ElMessageBox.confirm('确定重置订单状态为未受理状态吗', '提示', { type: 'warning' })
    const res: any = await api.OrderInformUserToReturnAPI({ orderId: row.OrderId || row.ID, msg: '确定重置订单状态为未受理状态吗' })
    if (res.Code === 1) {
      ElMessage.success('重置受理成功')
      handleRefresh()
    } else {
      ElMessage.error(res.Message || '重置受理失败')
    }
  } catch {
    // 取消操作
  }
}

// 取消京东速配单
const handleCancelJDSend = async (row: any) => {
  try {
    await ElMessageBox.confirm('取消京东速配，将重置订单为已受理未发货状态', '提示', { type: 'warning' })
    const res: any = await api.OrderCancelJDSendOrderAPI({ orderId: row.OrderId || row.ID })
    if (res.Code === 1) {
      ElMessage.success('取消成功')
      handleRefresh()
    } else {
      ElMessage.error(res.Message || '取消失败')
    }
  } catch {
    // 取消操作
  }
}

// 通知用户退款
const handleInformUserReturn = async (row: any) => {
  try {
    await ElMessageBox.confirm('系统多次尝试下单均失败，确定通知用户申请退款(含运费)吗？', '提示', { type: 'warning' })
    const res: any = await api.OrderInformUserToReturnAPI({ orderId: row.OrderId || row.ID, msg: '系统多次尝试下单均失败，通知用户申请退款' })
    if (res.Code === 1) {
      ElMessage.success('操作成功')
      handleRefresh()
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch {
    // 取消操作
  }
}

// JD 速配转普通物流
const handleJDSendToOrdinary = (row: any) => {
  selectedOrderId.value = row.OrderId || row.ID
  jdTransformDialogVisible.value = true
}

// JD 速配确认收货（骑手拒收后商家确认）
const handleJDInbound = async (row: any) => {
  try {
    await ElMessageBox.confirm('确认骑手已将货物退回门店，完成入库操作？', '提示', { type: 'warning' })
    const res: any = await api.OrderInboundOrderAPI({ orderId: row.OrderId || row.ID })
    if (res.Code === 1) {
      ElMessage.success('确认收货成功')
      handleRefresh()
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch {
    // 取消操作
  }
}

// 取消在线配送
const handleOnlineDeliveryCancel = async (row: any) => {
  try {
    await ElMessageBox.confirm('确定取消在线配送吗？', '提示', { type: 'warning' })
    const _mallId = Number(row.order?.MallID || mallId.value)
    const _shopId = Number(row.ShopID || shopId.value)
    const res: any = await api.OrderOnlineDeliveryCancelAPI({ mallId: _mallId, shopId: _shopId, orderId: row.OrderId || row.ID })
    if (res.Code === 1) {
      ElMessage.success('取消成功')
      handleRefresh()
    } else {
      ElMessage.error(res.Message || '取消失败')
    }
  } catch {
    // 取消操作
  }
}

// 一键受理
const handleAcceptAll = async () => {
  try {
    await ElMessageBox.confirm('确认一键受理已支付订单？仅针对当前筛选订单生效', '提示', { type: 'warning' })
    const params: Record<string, any> = { ...searchForm }
    if (orderTime.value && orderTime.value.length === 2) {
      params.StartTime = orderTime.value[0]
      params.EndTime = orderTime.value[1]
    }
    if (payTime.value && payTime.value.length === 2) {
      params.PayStartTime = payTime.value[0]
      params.PayEndTime = payTime.value[1]
    }
    if (sbdTime.value && sbdTime.value.length === 2) {
      params.SBDTimeStart = sbdTime.value[0]
      params.SBDTimeEnd = sbdTime.value[1]
    }
    if (receiptTime.value && receiptTime.value.length === 2) {
      params.ReceiptTimeStart = receiptTime.value[0]
      params.ReceiptTimeEnd = receiptTime.value[1]
    }
    const res: any = await api.OrderAcceptAllAPI(params)
    if (res?.Code === 1) {
      ElMessage.success(res.Message || '一键受理成功')
      selectedRows.value = []
      selectAll.value = false
      fetchOrderList()
    } else {
      ElMessage.error(res?.Message || '一键受理失败')
    }
  } catch (error: any) {
    if (error !== 'cancel' && error !== 'close') {
      ElMessage.error('一键受理失败')
    }
  }
}

// 山高强制退款 - 打开弹窗
const handleShanGaoForceRefund = (row: any) => {
  shanGaoRefundRow.value = row
  shanGaoRefundReason.value = ''
  shanGaoRefundDialogVisible.value = true
}

// 山高强制退款 - 确认提交
const handleShanGaoRefundConfirm = async () => {
  if (!shanGaoRefundReason.value.trim()) {
    ElMessage.warning('请输入退款原因')
    return
  }
  const row = shanGaoRefundRow.value
  if (!row) return

  const order = row.order || row.orderRoot?.Order
  const orderDetail = row.orderDetail
  const currentMallId = Number(order?.MallID || mallId.value)
  const orderNo = order?.OrderNo || ''
  const orderDetailId = Number(orderDetail?.ID || 0)
  const qty = Number(orderDetail?.Quantity || 0)

  if (!orderNo || !currentMallId) {
    ElMessage.error('订单信息异常')
    return
  }

  try {
    const res: any = await api.OrderForceRefundShanGaoAPI({
      MallId: currentMallId,
      OrderNo: orderNo,
      Reason: shanGaoRefundReason.value.trim(),
      OrderDetailId: orderDetailId,
      Qty: qty,
    })
    if (res?.Code === 1) {
      ElMessage.success(res.Message || '强制退款成功')
      shanGaoRefundDialogVisible.value = false
      fetchOrderList()
    } else {
      ElMessage.error(res?.Message || '强制退款失败')
    }
  } catch {
    ElMessage.error('强制退款失败')
  }
}
</script>

<style scoped lang="scss"></style>
