<!--应用配置-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <div class="mg-result-box">
          <div class="mg-tit-bar portlet-title">
            <h1>新增礼品</h1>
          </div>
          <div class="formcontent" v-loading="isLoading">
            <el-form ref="formDataRef" :model="dataForm" label-width="200px" size="large" v-if="!isLoading">
              <el-form-item label="选择分类：" prop="GiftCategoryID">
                <el-select v-model="dataForm.GiftCategoryID" size="large" style="width: 500px" clearable>
                  <el-option v-for="item in categorys" :key="item.ID" :label="item.Name" :value="item.ID" />
                </el-select>
                <el-button type="primary" size="small" @click="addCategory" style="margin-left: 20px" v-if="checkPermission('GiftCateogryEdit')"
                  >创建分类</el-button
                >
              </el-form-item>
              <el-form-item label="库存来源：" prop="GiftType" style="width: 700px">
                <el-select v-model="dataForm.GiftType" placeholder="全部" size="large" :disabled="dataForm.ID > 0">
                  <el-option label="Mallcoo CRM礼品" :value="1" />
                  <el-option label="第三方CRM礼品" :value="2" v-if="dataForm.ExpressType == 0 && dataForm.PayType == 0" />
                  <el-option label="同步库存礼品" :value="3" v-if="dataForm.ExpressType == 0 && dataForm.PayType == 0" />
                </el-select>
              </el-form-item>
              <el-form-item
                label="选择礼品："
                prop="ItemNo"
                style="width: 700px"
                :rules="[{ required: true, message: '请从pos系统中选择礼品', trigger: 'change' }]"
                v-if="dataForm.GiftType == 2"
              >
                <el-select
                  label="选择礼品："
                  v-model="dataForm.ItemNo"
                  filterable
                  remote
                  reserve-keyword
                  remote-show-suffix
                  :remote-method="crmGiftRemoteMethod"
                  :loading="hasCrmloading"
                  style="width: 500px"
                  no-data-text="查无结果"
                  :disabled="dataForm.ID > 0"
                  @change="switchChange($event, 'CrmItemNo')"
                >
                  <el-option v-for="item in crmGifts" :key="item.ID" :label="item.Title" :value="item.ID" />
                </el-select>
              </el-form-item>
              <el-form-item label="礼品名称：" prop="Name" :rules="[{ required: true, message: '请填写礼品名称', trigger: 'blur' }]">
                <el-input v-model="dataForm.Name" style="width: 500px"></el-input>
                <!-- <div style="margin-left: 20px; display: inline-block" @click="showAIGC" v-if="giftConfig.IsShowAIHelpWrite && checkPermission('AIHelpWrite')">
                  <img src="https://i1.mallcoo.cn/sp_mall/7di7n9d8-ba96-4116-982d-cb139ab6aff2.png" width="16" style="vertical-align: middle" />
                  <span style="color: #409eff">AI帮写</span>
                </div> -->
              </el-form-item>
              <el-form-item label="链接地址：" prop="Title" style="width: 800px" v-if="dataForm.ID > 0">
                <el-input v-model="dataForm.PageUrl" style="width: 500px" disabled></el-input>
                <el-button type="primary" @click="copyPageUrl" size="small" style="margin-left: 20px">复制地址</el-button>
              </el-form-item>
              <el-form-item label="礼品编码：" prop="ItemNo" style="width: 700px">
                <el-input v-model="dataForm.ItemNo" :maxlength="27" :disabled="dataForm.GiftType == 2"></el-input>
              </el-form-item>
              <el-form-item label="库存：" prop="StockCount" :rules="[{ required: true, message: '请填写库存', trigger: 'blur' }]">
                <el-input-number v-model="dataForm.StockCount" :min="0" :precision="0" :disabled="dataForm.ID > 0"></el-input-number>&nbsp;&nbsp;&nbsp;&nbsp;
                <el-checkbox v-model="dataForm.IsNotShowSellStock"
                  >隐藏已售出字样 <span style="font-size: 13px; color: #737373">勾选后C端页面不显示已售出的礼品数量</span></el-checkbox
                >
              </el-form-item>
              <el-form-item label="第三方剩余库存：" prop="ThirdStockCount" v-if="dataForm.GiftType == 2">
                <el-input-number v-model="dataForm.ThirdStockCount" disabled></el-input-number>
              </el-form-item>
              <el-form-item label="是否开启库存限制：" prop="IsLimitStock" :style="dataForm.IsLimitStock ? 'width: 700px;margin-bottom: 0px' : 'width: 700px'">
                <el-switch
                  v-model="dataForm.IsLimitStock"
                  @change="switchChange($event, 'IsLimitStock')"
                  :disabled="dataForm.ID > 0 && dataForm.Status != 0"
                ></el-switch>
              </el-form-item>
              <el-form-item label="" prop="LimitStockType" v-if="dataForm.IsLimitStock">
                时间 :&nbsp;&nbsp;&nbsp;&nbsp;
                <el-select
                  v-model="dataForm.LimitStockType"
                  placeholder="全部"
                  size="large"
                  style="width: 200px"
                  :disabled="dataForm.ID > 0 && dataForm.Status != 0"
                >
                  <el-option label="每日" :value="1" />
                  <el-option label="每周" :value="2" />
                  <el-option label="每月" :value="3" /> </el-select
                >&nbsp;&nbsp;&nbsp;&nbsp; 库存 :&nbsp;&nbsp;&nbsp;&nbsp;<el-input-number
                  v-model="dataForm.LimitCount"
                  :min="0"
                  :precision="0"
                  :disabled="dataForm.ID > 0 && dataForm.Status != 0"
                ></el-input-number>
              </el-form-item>
              <template v-if="dataForm.GiftType == 1">
                <el-form-item label="支持退款：" prop="IsRefund" :style="dataForm.IsRefund ? 'width: 700px;margin-bottom: 0px' : 'width: 700px'">
                  <el-switch v-model="dataForm.IsRefund"></el-switch>
                  <!-- <span class="help-inline" style="color: red"> 该功能仅支持小程序（限2.5.63.1及以上版本） </span> -->
                </el-form-item>
                <el-form-item label="" prop="RefundInfo.IsAnyTimeRefund" v-if="dataForm.IsRefund">
                  <div style="width: 100%">
                    <el-checkbox v-model="dataForm.RefundInfo.IsAnyTimeRefund" v-if="dataForm.ExpressType == 1" disabled>随意退 </el-checkbox>
                    <el-checkbox v-model="dataForm.RefundInfo.IsAnyTimeRefund" v-else>随意退 </el-checkbox>
                    <el-checkbox v-model="dataForm.RefundInfo.IsExpireAutoRefund" v-if="dataForm.ExpressType != 1">过期自动退 </el-checkbox>
                  </div>
                  <span class="help-inline">第三方券只支持过期自动退款，并且请保证与猫酷券系统内过期时间一致,否则可能造成损失。 </span>
                </el-form-item>
                <el-form-item label="退款审核：" prop="RefundInfo.IsRefundAudit" v-if="dataForm.IsRefund">
                  <div style="width: 100%">
                    <el-switch v-model="dataForm.RefundInfo.IsRefundAudit" v-if="dataForm.ExpressType == 1" disabled></el-switch>
                    <el-switch v-model="dataForm.RefundInfo.IsRefundAudit" v-else></el-switch>
                  </div>
                  <span class="help-inline" v-if="dataForm.ExpressType == 1"
                    >针对随意退的场景，后台需审核通过后方可退款。如果物流方式选择快递，则默认开启
                  </span>
                </el-form-item>
                <el-form-item label="整单退：" prop="RefundInfo.IsWholeRefund" v-if="dataForm.IsRefund">
                  <div style="width: 100%">
                    <el-switch v-model="dataForm.RefundInfo.IsWholeRefund"></el-switch>
                  </div>
                  <span class="help-inline">单笔订单多个礼品，退款时需要全退，不支持拆单退款 </span>
                </el-form-item>
              </template>
              <el-form-item label="防刷验证：" prop="IsCaptcha" v-if="giftConfig.IsCaptcha">
                <el-switch v-model="dataForm.IsCaptcha"></el-switch>
                <span class="help-inline"> 开启后用户防刷险证通过后方参与下单 </span>
              </el-form-item>
              <el-form-item label="展示设置：" prop="IsNotShowInGiftList" style="width: 700px">
                <el-checkbox v-model="dataForm.IsNotShowInGiftList">不在礼品列表展示</el-checkbox>
              </el-form-item>
              <el-form-item label="是否支持分享：" prop="IsShare">
                <div style="width: 100%">
                  <el-switch v-model="dataForm.IsShare"></el-switch>
                </div>
                <span class="help-inline">关闭后，将不再支持C端用户转发好友或分享朋友圈 </span>
              </el-form-item>
              <el-form-item label="礼品图片：" prop="Photos" :rules="[{ required: true, message: '请选择图片', trigger: 'blur' }]">
                <div style="width: 100%">
                  <custom-batch-upload
                    v-model="dataForm"
                    :height="photoSize.Height"
                    :width="photoSize.Width"
                    :showStyWidth="200"
                    :showStyHeight="Math.round((photoSize.Height * 200) / photoSize.Width)"
                    fieldKey="Photos"
                  ></custom-batch-upload>
                </div>
                <div style="width: 100%" class="help-inline">你可以拖拽图片调整顺序，最多上传10张</div>
                <div class="label-tip">
                  <span class="label-danger">注意!</span>&nbsp;&nbsp;{{
                    `图片尺寸：${photoSize.Width}*${photoSize.Height}；图片格式支持：PNG、JPG、JPEG；最大支持4M`
                  }}
                </div>
              </el-form-item>
              <el-form-item label="支持头图轮播：" prop="IsWheelPlanting">
                <el-switch v-model="dataForm.IsWheelPlanting" @change="switchChange($event, 'IsWheelPlanting')"></el-switch>
                <div v-if="dataForm.IsWheelPlanting" style="margin-left: 50px">
                  轮播频率
                  <el-select v-model="dataForm.WheelPlantingRate" placeholder="全部" size="small" style="width: 80px">
                    <el-option label="1" :value="1" />
                    <el-option label="3" :value="3" />
                    <el-option label="5" :value="5" />
                    <el-option label="10" :value="10" /> </el-select
                  >&nbsp;&nbsp;秒
                </div>
              </el-form-item>
              <el-form-item label="上传列表图片：" prop="IsHaveThumbnail">
                <el-checkbox v-model="dataForm.IsHaveThumbnail">上传列表图片 </el-checkbox>
              </el-form-item>
              <el-form-item prop="Thumbnail" v-if="dataForm.IsHaveThumbnail">
                <custom-upload
                  :height="thumbnailSize.Height"
                  :width="thumbnailSize.Width"
                  :showStyWidth="200"
                  :showStyHeight="Math.round((thumbnailSize.Height * 200) / thumbnailSize.Width)"
                  fieldKey="Thumbnail"
                  v-model="dataForm"
                  tipwidth="375px"
                  :takeCare="`图片尺寸：${thumbnailSize.Width}*${thumbnailSize.Height}；图片格式支持：PNG、JPG、JPEG；最大支持4M`"
                ></custom-upload>
              </el-form-item>
              <el-form-item label="物流方式：" prop="ExpressType" v-if="dataForm.ExpressType == 1">
                <el-radio-group v-model="dataForm.ExpressType" disabled>
                  <el-radio :value="0">自提</el-radio>
                  <el-radio :value="1">快递</el-radio>
                </el-radio-group>
              </el-form-item>
              <el-form-item
                label="是否显示领取/兑换地点："
                prop="IsShowTakePlace"
                v-if="dataForm.ExpressType != 1"
                :rules="[{ required: true, message: '是否显示领取/兑换地点', trigger: 'change' }]"
              >
                <el-switch v-model="dataForm.IsShowTakePlace"></el-switch>
              </el-form-item>
              <el-form-item
                label="地址："
                prop="TakePlace"
                style="width: 700px"
                v-if="dataForm.IsShowTakePlace && dataForm.ExpressType != 1"
                :rules="[{ required: true, message: '请输入领取/兑换地点!', trigger: 'blur' }]"
              >
                <el-input v-model="dataForm.TakePlace"></el-input>
                <el-checkbox v-model="dataForm.IsNeedConfirmTakePlace">用户提交订单时确认地址 </el-checkbox>
              </el-form-item>
              <template v-if="dataForm.ExpressType != 1 && dataForm.CRMGiftNoCoupon != 1">
                <h3 class="form-section">
                  兑换券设置&nbsp;&nbsp;&nbsp;&nbsp;
                  <el-button type="primary" @click="showSelectCoupon" size="small" v-if="dataForm.ID <= 0"
                    ><el-icon><Plus /></el-icon>新增</el-button
                  >
                </h3>
                <el-form-item
                  label=""
                  prop="VoucherCoupons"
                  style="width: 100%"
                  label-width="0px"
                  v-if="dataForm.ExpressType != 1"
                  :rules="[{ required: true, message: '请选择券', trigger: 'blur' }]"
                >
                  <el-table :data="dataForm.VoucherCoupons" style="width: 100%" stripe>
                    <el-table-column label="种类" width="120" prop="TypeName"> </el-table-column>
                    <el-table-column label="券编号" prop="RuleNo" width="200"> </el-table-column>
                    <el-table-column label="券名称" prop="Name"> </el-table-column>
                    <el-table-column label="设置数量" prop="Count" width="200" align="center">
                      <template #header>
                        <span style="display: flex; align-items: center">
                          设置数量
                          <el-tooltip content="猫酷券单种券上限为20，总上限100。微信券默认只能添加1张。" placement="right"
                            ><el-icon><QuestionFilled /></el-icon
                          ></el-tooltip>
                        </span>
                      </template>
                      <template v-slot="scope">
                        <el-form-item
                          label=""
                          :prop="'VoucherCoupons[' + scope.$index + '].Count'"
                          style="width: 700px"
                          label-width="0px"
                          :rules="[
                            { required: true, message: '请设置数量', trigger: 'change' },
                            { validator: validateVoucherCouponsCount, trigger: 'change' },
                          ]"
                          v-if="dataForm.ID <= 0"
                        >
                          <el-input-number v-model="scope.row.Count" :min="1" :precision="0" :max="scope.row.PlatformType != 1 ? 1 : 20"></el-input-number>
                        </el-form-item>
                        <span v-else>{{ scope.row.Count }}</span>
                      </template>
                    </el-table-column>
                    <el-table-column label="锁定券库存" prop="LockCount" width="180" align="center">
                      <template #header>
                        <span style="display: flex; align-items: center">
                          锁定券库存
                          <el-tooltip content="礼品库存*券设置数量=锁定库存" placement="right"
                            ><el-icon><QuestionFilled /></el-icon
                          ></el-tooltip>
                        </span>
                      </template>
                      <template v-slot="scope">
                        <span v-if="dataForm.ID <= 0"> {{ scope.row.Count * dataForm.StockCount }}</span>
                        <span v-else>{{ scope.row.LockCount }}</span>
                      </template>
                    </el-table-column>
                    <el-table-column label="可用库存" prop="StoreOverCount" width="120" align="center">
                      <template v-slot="scope">
                        <span v-if="dataForm.ID <= 0">{{ scope.row.StoreOverCount }}</span>
                        <span v-else>{{ scope.row.Count * dataForm.StockCount }}</span>
                      </template>
                    </el-table-column>
                    <el-table-column label="核销方" prop="Verification" width="120">
                      <template v-slot="scope">
                        <template v-if="scope.row.Verification == '商家'">
                          <el-link type="primary" @click="showShop(scope.row.JoinShopStr)"
                            ><el-icon><Tickets /></el-icon>商家</el-link
                          >
                        </template>
                        <template v-else>
                          {{ scope.row.Verification }}
                        </template>
                      </template>
                    </el-table-column>
                    <el-table-column label="支持口令验证" prop="IsPwdForVerify" width="120"> </el-table-column>
                    <el-table-column label="有效期" prop="YXQ"> </el-table-column>
                    <el-table-column label="操作" prop="ID" fixed="right" width="100" v-if="dataForm.ID <= 0">
                      <template v-slot="scope">
                        <el-button link type="primary" size="small" @click="deleteCoupon(scope.$index)"
                          ><el-icon><Delete /></el-icon>&nbsp;&nbsp;删除</el-button
                        >
                      </template>
                    </el-table-column>
                  </el-table>
                </el-form-item>
              </template>
              <h3 class="form-section">兑换条件设置&nbsp;&nbsp;&nbsp;&nbsp;</h3>
              <el-row :gutter="24">
                <el-col :span="12">
                  <el-form-item label="上架时间：" prop="OnlineTime" :rules="[{ required: true, message: '请选择上架时间', trigger: 'blur' }]">
                    <el-date-picker v-model="dataForm.OnlineTime" type="datetime" placeholder="上架时间" value-format="YYYY-MM-DD HH:mm:ss" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item
                    label="下架时间："
                    prop="OfflineTime"
                    :rules="[
                      { required: true, message: '请选择下架时间', trigger: 'blur' },
                      { validator: validateOfflineTime, trigger: 'change' },
                    ]"
                  >
                    <el-date-picker v-model="dataForm.OfflineTime" type="datetime" placeholder="下架时间" value-format="YYYY-MM-DD HH:mm:ss" />
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row :gutter="24">
                <el-col :span="12">
                  <el-form-item label="兑换开始时间：" prop="ExchangeStartTime" :rules="[{ required: true, message: '请选择兑换开始时间', trigger: 'blur' }]">
                    <el-date-picker v-model="dataForm.ExchangeStartTime" type="datetime" placeholder="兑换开始时间" value-format="YYYY-MM-DD HH:mm:ss" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item
                    label="兑换结束时间："
                    prop="ExchangeEndTime"
                    :rules="[
                      { required: true, message: '请选择兑换结束时间', trigger: 'blur' },
                      { validator: validateExchangeEndTime, trigger: 'change' },
                    ]"
                  >
                    <el-date-picker v-model="dataForm.ExchangeEndTime" type="datetime" placeholder="兑换结束时间" value-format="YYYY-MM-DD HH:mm:ss" />
                  </el-form-item>
                </el-col>
              </el-row>
              <el-form-item
                label="限购设置："
                prop="MaxChangeCount"
                style="width: 700px"
                :rules="[{ required: true, message: '请填写限购数量', trigger: 'blur' }]"
              >
                <template #label>
                  <span style="display: flex; align-items: center"
                    >限购设置
                    <el-tooltip content="限制用户对此礼品的最大购买数，填写0即为无限购设置" placement="right"
                      ><el-icon><QuestionFilled /></el-icon
                    ></el-tooltip>
                    ：</span
                  >
                </template>
                <el-input-number v-model="dataForm.MaxChangeCount" :min="0" :precision="0"></el-input-number>
              </el-form-item>
              <el-form-item label="" prop="IsAdvancedRestriction">
                <div style="width: 100%">
                  <el-checkbox v-model="dataForm.IsAdvancedRestriction" :disabled="dataForm.ID > 0" @change="switchChange($event, 'IsAdvancedRestriction')"
                    >高级限购设置</el-checkbox
                  >
                </div>
                <el-form-item label="循环时间：" prop="AdvancedRestriction" label-width="90px" v-if="dataForm.IsAdvancedRestriction">
                  <el-select v-model="dataForm.AdvancedRestriction" size="large" style="width: 200px" :disabled="dataForm.ID > 0">
                    <el-option label="每日循环" :value="1" />
                    <el-option label="每周循环" :value="2" />
                    <el-option label="每月循环" :value="3" />
                  </el-select>
                  &nbsp; &nbsp; &nbsp; &nbsp;
                  <el-select
                    v-model="dataForm.WeekRestriction"
                    size="large"
                    style="width: 200px"
                    :disabled="dataForm.ID > 0"
                    v-if="dataForm.AdvancedRestriction == 2"
                  >
                    <el-option label="不限制" :value="0" />
                    <el-option label="周一" :value="1" />
                    <el-option label="周二" :value="2" />
                    <el-option label="周三" :value="3" />
                    <el-option label="周四" :value="4" />
                    <el-option label="周五" :value="5" />
                    <el-option label="周六" :value="6" />
                    <el-option label="周日" :value="7" />
                  </el-select>
                </el-form-item>
              </el-form-item>
              <el-form-item label="用户单次可兑最大值：" prop="SingleExCount" style="width: 700px">
                {{ dataForm.SingleExCount }} <el-link type="primary" @click="gotoSingleExCountConfig">&nbsp;&nbsp;&nbsp;&nbsp;去配置</el-link>
              </el-form-item>
              <el-form-item
                label="兑换权益限制："
                prop="DiscountCoreConfigInfoID"
                style="width: 700px"
                v-if="dataForm.ID <= 0 || dataForm.DiscountCoreId || dataForm.Status == 0"
              >
                <div style="width: 100%">
                  <el-button type="primary" size="small" @click="showdiscountCore">配置权益</el-button>
                  <span class="help-inline">权益配置请在礼品详情中进行详细说明 </span>
                </div>
                <span class="help-inline" v-if="dataForm.DiscountCoreConfigInfoID"
                  >已配置权益，可点击按钮查看<span v-if="dataForm.IsDiscountUpdate == 1" style="color: red">(礼品配置保存后生效)</span>
                </span>
              </el-form-item>
              <el-form-item label="会员专享：" prop="IsNeedCard">
                <el-switch
                  v-model="dataForm.IsNeedCard"
                  @change="switchChange($event, 'IsNeedCard')"
                  :disabled="dataForm.ID > 0 && dataForm.Status != 0"
                ></el-switch>
                <span class="help-inline">开启后仅限勾选的等级卡会员购买</span>
              </el-form-item>
              <el-form-item label="" prop="MallCardTypeIDList" v-if="dataForm.IsNeedCard">
                <el-checkbox-group
                  v-model="dataForm.MallCardTypeIDList"
                  @change="switchChange($event, 'MallCardTypeIDList')"
                  :disabled="dataForm.ID > 0 && dataForm.Status != 0"
                >
                  <el-checkbox :label="item.Title" :value="item.ID + '-' + (item.IsVipCard ? 1 : 0)" v-for="(item, index) in memberCards" :key="index" />
                </el-checkbox-group>
              </el-form-item>
              <el-form-item label="新人专享：" prop="IsNewPeopleGift" :style="dataForm.IsNewPeopleGift ? 'margin-bottom: 0px' : ''">
                <el-switch v-model="dataForm.IsNewPeopleGift" @change="switchChange($event, 'IsNewPeopleGift')" :disabled="dataForm.ID > 0"></el-switch>
                <span class="help-inline">开启后仅限以下时段限制开卡的用户购买</span>
              </el-form-item>
              <el-form-item prop="NewPeopleGiftRule.NewPeopleGiftType" v-if="dataForm.IsNewPeopleGift">
                <el-radio-group v-model="dataForm.NewPeopleGiftRule.NewPeopleGiftType" class="el-custom-radio-group">
                  <el-radio :value="1"
                    >按固定时段
                    <el-form-item
                      style="display: inline-block; margin-left: 10px"
                      prop="NewPeopleGiftRule.CreateStartTime"
                      :rules="[{ validator: validateNewPeopleGiftRuleCreateStartTime, trigger: 'change' }]"
                    >
                      <el-date-picker v-model="dataForm.NewPeopleGiftRule.CreateStartTime" type="date" placeholder="开始时间" size="small"/>
                    </el-form-item>
                    <el-form-item
                      style="display: inline-block; margin-left: 10px"
                      prop="NewPeopleGiftRule.CreateStartTime"
                      :rules="[{ validator: validateNewPeopleGiftRuleCreateEndTime, trigger: 'change' }]"
                    >
                      <el-date-picker v-model="dataForm.NewPeopleGiftRule.CreateEndTime" type="date" placeholder="结束时间" size="small"/>
                    </el-form-item>
                  </el-radio>
                  <el-radio :value="2"
                    >按
                    <el-form-item
                      style="display: inline-block; margin: 0 10px"
                      prop="NewPeopleGiftRule.Day"
                      :rules="[{ validator: validateNewPeopleGiftRuleDay, trigger: 'change' }]"
                    >
                      <el-input-number v-model="dataForm.NewPeopleGiftRule.Day" size="small" :precision="0"></el-input-number>
                    </el-form-item>
                    天以内
                  </el-radio>
                </el-radio-group>
              </el-form-item>
              <el-form-item label="支付方式：" prop="PayType" :rules="[{ required: true, message: '请选择支付方式', trigger: 'blur' }]">
                <el-radio-group v-model="dataForm.PayType" disabled>
                  <el-radio :value="0">全积分支付</el-radio>
                  <el-radio :value="1">混合支付</el-radio>
                </el-radio-group>
              </el-form-item>
              <el-form-item label="需支付金额：" prop="PayMoney" style="width: 700px" v-if="dataForm.PayType == 1">
                <el-input-number v-model="dataForm.PayMoney" :precision="2" :min="0.01" :disabled="dataForm.ID > 0 && dataForm.Status != 0"></el-input-number>
              </el-form-item>
              <el-form-item prop="MarketPrice" style="width: 700px">
                <template #label>
                  <span style="display: flex; align-items: center"
                    >市场价
                    <el-tooltip content="非必填项，为空则在客户端礼品列表和礼品详情页不显示" placement="right"
                      ><el-icon><QuestionFilled /></el-icon
                    ></el-tooltip>
                    ：</span
                  >
                </template>
                <el-input-number v-model="dataForm.MarketPrice" :min="0" :precision="2"></el-input-number>
              </el-form-item>
              <el-form-item label="积分：" prop="Bonus" style="width: 700px" :rules="[{ required: true, message: '请填写积分', trigger: 'blur' }]">
                <el-input-number
                  v-model="dataForm.Bonus"
                  :min="0"
                  :disabled="(dataForm.ID > 0 && dataForm.Status != 0) || dataForm.GiftType == 2"
                  :precision="0"
                ></el-input-number>
              </el-form-item>
              <el-form-item label="会员优惠价：" prop="IsOpenDiscount" style="width: 700px">
                <el-switch
                  v-model="dataForm.IsOpenDiscount"
                  @change="switchChange($event, 'IsOpenDiscount')"
                  :disabled="dataForm.ID > 0 && dataForm.Status != 0"
                ></el-switch>
                <span class="help-inline" style="color: red">该功能仅支持小程序</span>
              </el-form-item>
              <template v-if="dataForm.IsOpenDiscount">
                <el-form-item :label="item.Name + '：'" v-for="(item, index) in dataForm.DiscountPrices" :key="index" label-width="400px">
                  <el-form-item :prop="'DiscountPrices[' + index + '].Price'" v-if="dataForm.PayType == 1">
                    <el-input-number
                      v-model="item.Price"
                      style="margin: 0px 5px"
                      size="small"
                      :min="0.01"
                      :precision="2"
                      :max="dataForm.PayMoney"
                    ></el-input-number
                    >&nbsp;&nbsp;元&nbsp;&nbsp;+&nbsp;&nbsp;
                  </el-form-item>
                  <el-form-item :prop="'DiscountPrices[' + index + '].Bonus'">
                    <el-input-number v-model="item.Bonus" style="margin: 0px 5px" size="small" :min="0" :precision="0" :max="dataForm.Bonus"></el-input-number
                    >&nbsp;&nbsp;积分&nbsp;&nbsp;
                  </el-form-item>
                </el-form-item>
              </template>
              <el-form-item
                label="客服台礼品："
                prop="IsMPGift"
                style="width: 700px"
                v-if="dataForm.ExpressType != 1 && dataForm.PayType != 1"
                :rules="[{ required: true, message: '客服台礼品', trigger: 'blur' }]"
              >
                <div style="width: 100%">
                  <el-switch v-model="dataForm.IsMPGift"></el-switch>
                </div>
                <el-checkbox v-model="dataForm.IsMPGiftUseNow" v-if="dataForm.IsMPGift" :disabled="hasShopCoupon"
                  >兑换并核销 <span style="color: #737373">（适用于客服台礼品券兑换完毕后直接进行核销的场景。注意：仅支持由商场核销的券）</span>
                </el-checkbox>
                <el-checkbox v-model="dataForm.IsOnlyMPGift" v-if="dataForm.IsMPGift"
                  >仅作为客服台礼品 <span style="color: #737373">（适用于仅作为客服台礼品发放，不在c端销售的礼品）</span>
                </el-checkbox>
              </el-form-item>
              <el-form-item
                label="客服台价格："
                prop="MPPrice"
                style="width: 700px"
                v-if="dataForm.ExpressType != 1 && dataForm.PayType != 1 && dataForm.IsMPGift"
                :rules="[{ required: true, message: '客服台价格', trigger: 'blur' }]"
              >
                <el-input-number v-model="dataForm.MPPrice" :min="0" :disabled="dataForm.GiftType == 2" :precision="0"></el-input-number>
              </el-form-item>
              <el-row :gutter="24">
                <el-col :span="12">
                  <el-form-item label="礼品说明(富文本)：" prop="Content">
                    <template #label>
                      <span style="display: flex; align-items: center">礼品说明(富文本)：</span>
                    </template>
                    <mcAiEditor v-model="dataForm.Content" :init="{ images_upload_url: config.uploadUrl }"></mcAiEditor>
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item label="兑换须知：" prop="ExchangeDesc">
                    <mcAiEditor v-model="dataForm.ExchangeDesc" :init="{ images_upload_url: config.uploadUrl }"></mcAiEditor>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-form-item label="特殊标签：" prop="Labels" style="width: 700px">
                <el-table :data="dataForm.Labels" style="width: 100%" stripe empty-text="">
                  <el-table-column label="文字">
                    <template v-slot="scope">
                      <el-form-item
                        label=""
                        :prop="'Labels[' + scope.$index + ']'"
                        style="width: 200px"
                        label-width="0px"
                        :rules="[{ required: true, message: '请输入标签', trigger: 'change' }]"
                      >
                        <el-input v-model="dataForm.Labels[scope.$index]"></el-input>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="位置排序" width="180">
                    <template #default="scope">
                      <el-button
                        :disabled="scope.$index == 0"
                        :type="scope.$index == 0 ? '' : 'primary'"
                        class="el-button-banner"
                        @click="moveUp(scope.$index)"
                      >
                        <el-icon> <CaretTop /> </el-icon
                      ></el-button>
                      <el-button
                        :disabled="scope.$index == dataForm.Labels.length - 1"
                        :type="scope.$index == dataForm.Labels.length - 1 ? '' : 'primary'"
                        class="el-button-banner"
                        @click="moveDown(scope.$index)"
                      >
                        <el-icon> <CaretBottom /> </el-icon
                      ></el-button>
                    </template>
                  </el-table-column>
                  <el-table-column align="right" width="100">
                    <template #header>
                      <el-button size="small" type="primary" @click="addTag"> 添加 </el-button>
                    </template>
                    <template #default="scope">
                      <el-button link type="primary" size="small" @click="dataForm.Labels.splice(scope.$index, 1)"
                        ><el-icon> <Delete /> </el-icon>&nbsp;&nbsp;删除</el-button
                      >
                    </template>
                  </el-table-column>
                </el-table>
              </el-form-item>
              <el-form-item label="排序权重：" prop="OrderRank" style="width: 700px">
                <template #label>
                  <span style="display: flex; align-items: center"
                    >排序权重
                    <el-tooltip content="数字越大排序越靠前" placement="right"
                      ><el-icon><QuestionFilled /></el-icon
                    ></el-tooltip>
                    ：</span
                  >
                </template>
                <el-input-number v-model="dataForm.OrderRank" :min="0" :precision="0"></el-input-number>
              </el-form-item>
              <el-form-item label="备注：" prop="Remark" style="width: 700px">
                <el-input v-model="dataForm.Remark"></el-input>
              </el-form-item>
              <h3 class="form-section">分享信息&nbsp;&nbsp;&nbsp;&nbsp;</h3>
              <el-form-item label="图片：" prop="ShareContent.Photo">
                <custom-upload
                  :height="400"
                  :width="500"
                  :showStyWidth="250"
                  :showStyHeight="200"
                  fieldKey="Photo"
                  v-model="dataForm.ShareContent"
                  tipwidth="375px"
                  takeCare="图片尺寸：500*400；图片格式支持：PNG、JPG、JPEG；最大支持4M"
                ></custom-upload>
              </el-form-item>
              <el-form-item label="转发标题：" prop="ShareContent.Title">
                <el-input v-model="dataForm.ShareContent.Title" style="width: 700px"></el-input>
              </el-form-item>
              <el-form-item label="转发内容：" prop="ShareContent.Content">
                <el-input v-model="dataForm.ShareContent.Content" style="width: 700px"></el-input>
              </el-form-item>
              <el-form-item style="margin-top: 20px">
                <el-button type="primary" @click="saveGift(formDataRef)">保存</el-button>
              </el-form-item>
            </el-form>
            <fieldset v-if="dataForm.ID > 0 && opLogs && opLogs.length > 0">
              <legend class="form-section">操作记录</legend>
              <div style="overflow-y: auto; overflow-x: auto; height: 300px">
                <el-descriptions title="" v-for="opLog in opLogs" direction="horizontal" :column="1" style="border-bottom: 1px solid #dcdfe6">
                  <el-descriptions-item label="操作人：">{{ opLog.OperatorName }}，{{ opLog.OperatorTime }}</el-descriptions-item>
                  <template v-if="opLog.OperType == 1">
                    <el-descriptions-item label="礼品分类">创建为 {{ opLog.GCategory.OriginValue }}</el-descriptions-item>
                    <el-descriptions-item label="礼品名称">创建为 {{ opLog.GName.OriginValue }}</el-descriptions-item>
                    <el-descriptions-item label="礼品编码" v-if="opLog.GItemNo && opLog.GItemNo.OriginValue"
                      >创建为 {{ opLog.GItemNo.OriginValue }}</el-descriptions-item
                    >
                    <el-descriptions-item label="库存">创建为 {{ opLog.GStockCount.OriginValue }}</el-descriptions-item>
                    <el-descriptions-item label="上架时间">创建为 {{ opLog.GOnLineTime.OriginValue }}</el-descriptions-item>
                    <el-descriptions-item label="售价">创建为 {{ opLog.GBonus.OriginValue }}</el-descriptions-item>
                    <el-descriptions-item label="金额" v-if="dataForm.PayType == 1 && opLog.GPrice != null"
                      >创建为 {{ opLog.GPrice.OriginValue }}</el-descriptions-item
                    >
                    <el-descriptions-item label="限购设置">创建为 {{ opLog.GLimitCount.OriginValue }}</el-descriptions-item>
                    <el-descriptions-item label="会员权限">创建为 {{ opLog.GCardType.OriginValue }}</el-descriptions-item>
                    <el-descriptions-item label="排序权重">创建为 {{ opLog.GRank.OriginValue }}</el-descriptions-item>
                    <el-descriptions-item label="市场价" v-if="opLog.GMarketPrice">创建为 {{ opLog.GMarketPrice.OriginValue || '无' }}</el-descriptions-item>
                    <el-descriptions-item label="展示设置">创建为 {{ opLog.GShowModel ? opLog.GShowModel.OriginValue : '展示' }}</el-descriptions-item>
                    <el-descriptions-item label="状态">创建为 {{ opLog.GStatus ? opLog.GStatus.OriginValue : '正常' }}</el-descriptions-item>
                  </template>
                  <template v-else>
                    <el-descriptions-item label="礼品分类" v-if="opLog.GCategory && opLog.GCategory.OriginValue != opLog.GCategory.CurrentValue"
                      >修改为 {{ opLog.GCategory.CurrentValue }}</el-descriptions-item
                    >
                    <el-descriptions-item label="礼品名称" v-if="opLog.GName && opLog.GName.OriginValue != opLog.GName.CurrentValue"
                      >修改为 {{ opLog.GName.CurrentValue }}</el-descriptions-item
                    >
                    <el-descriptions-item label="礼品编码" v-if="opLog.GItemNo && opLog.GItemNo.OriginValue != opLog.GItemNo.CurrentValue"
                      >修改为 {{ opLog.GItemNo.CurrentValue }}</el-descriptions-item
                    >
                    <el-descriptions-item label="库存" v-if="opLog.GStockCount && opLog.GStockCount.CurrentValue"
                      >修改为 {{ opLog.GStockCount.CurrentValue > 0 ? '增加' : '减少' }}{{ opLog.GStockCount.CurrentValue }}</el-descriptions-item
                    >

                    <el-descriptions-item label="上架时间" v-if="opLog.GOnLineTime && opLog.GOnLineTime.OriginValue != opLog.GOnLineTime.CurrentValue"
                      >修改为 {{ opLog.GOnLineTime.CurrentValue }}</el-descriptions-item
                    >
                    <el-descriptions-item label="积分" v-if="opLog.GBonus && opLog.GBonus.OriginValue != opLog.GBonus.CurrentValue"
                      >修改为 {{ opLog.GBonus.CurrentValue }}</el-descriptions-item
                    >
                    <el-descriptions-item label="金额" v-if="opLog.GPrice && opLog.GPrice.OriginValue != opLog.GPrice.CurrentValue"
                      >修改为 {{ opLog.GPrice.CurrentValue }}</el-descriptions-item
                    >
                    <el-descriptions-item label="限购设置" v-if="opLog.GLimitCount && opLog.GLimitCount.OriginValue != opLog.GLimitCount.CurrentValue"
                      >修改为 {{ opLog.GLimitCount.CurrentValue }}</el-descriptions-item
                    >
                    <el-descriptions-item label="会员权限" v-if="opLog.GCardType && opLog.GCardType.OriginValue != opLog.GCardType.CurrentValue"
                      >修改为 {{ opLog.GCardType.CurrentValue }}</el-descriptions-item
                    >
                    <el-descriptions-item label="排序权重" v-if="opLog.GRank && opLog.GRank.OriginValue != opLog.GRank.CurrentValue"
                      >修改为 {{ opLog.GRank.CurrentValue }}</el-descriptions-item
                    >
                    <el-descriptions-item
                      label="市场价"
                      v-if="opLog.GMarketPrice && opLog.GMarketPrice.CurrentValue && opLog.GMarketPrice.OriginValue != opLog.GMarketPrice.CurrentValue"
                      >修改为 {{ opLog.GMarketPrice.CurrentValue }}</el-descriptions-item
                    >
                    <el-descriptions-item label="展示设置" v-if="opLog.GShowModel && opLog.GShowModel.OriginValue != opLog.GShowModel.CurrentValue"
                      >修改为 {{ opLog.GShowModel.CurrentValue }}</el-descriptions-item
                    >
                    <el-descriptions-item label="状态" v-if="opLog.GStatus">修改为 {{ opLog.GStatus.CurrentValue }}</el-descriptions-item>
                  </template>
                </el-descriptions>
              </div>
            </fieldset>
          </div>
        </div>
      </div>
      <el-dialog class="iframe-container" title="选择券" v-model="showSelectCouponVisible" width="100%" v-if="showSelectCouponVisible">
        <select-coupon :obj="couponObjConfig" @getSelectCoupon="doSelectCoupon"> </select-coupon>
      </el-dialog>
      <discount-core
        v-if="showdiscountCoreVisible"
        @cancel="discountCoreCancel"
        @confirm="discountCoreConfirm"
        :id="dataForm.DiscountCoreConfigInfoID"
        :businessId="dataForm.ID"
      >
      </discount-core>
      <el-dialog title="展示商户" v-model="showShopVisible" width="500px" v-if="showShopVisible" class="el-dialog_shop">
        <el-button class="shop-text" v-for="item in showShopList">{{ item }}</el-button>
      </el-dialog>
      <el-dialog v-model="isShowAddCategoryDialog" title="新增分类" width="800px" v-if="isShowAddCategoryDialog">
        <el-form ref="categoryFormRef" :model="categoryFormData" label-width="100px">
          <el-form-item label="分类名称：" prop="Name" style="width: 700px" :rules="[{ required: true, message: '请填写分类名称', trigger: 'blur' }]">
            <el-input v-model="categoryFormData.Name" :maxlength="22"></el-input>
          </el-form-item>
          <el-form-item label="排序权重：" prop="Sort" style="width: 700px">
            <el-input-number v-model="categoryFormData.Sort" :min="0" />
          </el-form-item>
          <el-form-item label="分类描述：" prop="Desc" style="width: 700px">
            <el-input v-model="categoryFormData.Desc" :rows="6" type="textarea" />
          </el-form-item>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" plain @click="isShowAddCategoryDialog = !isShowAddCategoryDialog">取消</el-button>
            <el-button type="primary" @click="doSaveCategory(categoryFormRef)">确认</el-button>
          </span>
        </template>
      </el-dialog>

      <el-dialog title="AI帮写" class="aigc-iframe-container" v-model="isShowAIGC" v-if="isShowAIGC">
        <aigc :obj="AiGCObjConfig" v-model="dataForm.Name" @cancel="isShowAIGC = !isShowAIGC"></aigc>
      </el-dialog>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { defineComponent, onMounted, reactive, ref, defineProps } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessageBox, ElMessage } from 'element-plus'
import { getGiftInfo, getConfig, updateGift, getThirdGiftList, getGiftInfoOpLogList } from '@/api/gift'
import customBatchUpload from '@/components/customBatchUpload/index.vue'
import customUpload from '@/components/customUpload/index.vue'
import customDatePicker from '@/components/customDatePicker/index.vue'
import selectCoupon from '@/components/selectCoupon/index.vue'
import customDateTime from '@/components/customDateTime/index.vue'
import { getGiftCategoryListByMallID, updateCategory } from '@/api/category'
import { getMemberCardConfig } from '@/api/common'
import config from '@/utils/config'
import store from '@/store'
import discountCore from '@/components/discountCore/index.vue'
import { mcAiEditor } from 'mc_editor_v3'
import aigc from '@/components/aigc/index.vue'
const props = defineProps({
  id: Number,
})
const formDataRef = ref<FormInstance>()
const categoryFormRef = ref<FormInstance>()
let mallId: number = store.getters.mallId
interface Category {
  ID: string | number
  Name: string
}
const components = {
  customUpload,
  customDatePicker,
  customBatchUpload,
  selectCoupon,
  customDateTime,
  discountCore,
  aigc,
}
const couponObjConfig = ref({
  url: config.coupon_mp_baseUrl + '/CVRuleTemp/SelCVRule/ListWhole?mallid=' + mallId + '&platformsToShow="1,3"&orgurl=',
})
const AiGCObjConfig = ref({
  url: config.baseUrl + '/a/publicpage/ai?mallId=' + mallId,
})
const use_Router = useRouter()
const route = useRoute()
const activeName = ref(1)
const isLoading = ref(true)
const showSelectCouponVisible = ref(false)
const showdiscountCoreVisible = ref(false)
const isShowAIGC = ref(false)
const showShopVisible = ref(false)
let showShopList = ref([])
const crmGifts = ref([])
const hasCrmloading = ref(false)
let dataForm = ref({
  ID: 0,
  MallID: null,
  MallName: '',
  GiftType: 1,
  GiftTypeName: '',
  ItemNo: '',
  Name: '',
  CrmGiftName: '',
  Photo: '',
  IsHaveThumbnail: false,
  Thumbnail: '',
  Content: '',
  Bonus: 0,
  StockCount: 0,
  ThirdStockCount: null,
  CouponCount: 0,
  ExchangedCount: 0,
  MaxChangeCount: 0,
  Status: null,
  StatusExt: null,
  GiftCategoryID: undefined,
  GiftCategoryName: '',
  OrderRank: 0,
  IsNeedCard: false,
  MallCardTypeList: [],
  MallCardTypeIDList: [],
  IsNeedVIPCard: false,
  OnlineTime: '',
  OfflineTime: '',
  CardVoucherRuleID: 0,
  CardVoucherRealID: '',
  VoucherCoupon: null,
  ExchangeStartTime: '',
  ExchangeEndTime: '',
  IsMPGift: true,
  IsMPGiftUseNow: false,
  IsOnlyMPGift: false,
  MPPrice: 0,
  ExchangeDesc: '',
  IsAdvancedRestriction: false,
  AdvancedRestriction: undefined,
  WeekRestriction: null,
  MarketPrice: undefined,
  Remark: '',
  IsNotShowInGiftList: false,
  PayType: 0,
  PayTypeName: '',
  PayMoney: 0,
  CouponType: null,
  IsShowTakePlace: false,
  TakePlace: '',
  IsNeedConfirmTakePlace: false,
  ExpressType: null,
  ExpressTypeName: '',
  CRMGiftNoCoupon: 0,
  ShareContent: {
    Title: '',
    Content: '',
    Photo: '',
  },
  IsNotShowSellStock: false,
  Photos: [],
  IsWheelPlanting: false,
  WheelPlantingRate: 0,
  IsOpenDiscount: false,
  DiscountPrices: [],
  VoucherCoupons: [],
  IsNewPeopleGift: false,
  NewPeopleGiftRule: null,
  DiscountCoreConfigInfoID: '',
  DiscountCoreId: '',
  IsDiscountUpdate: 0,
  FirstOnlineTime: null,
  IsOld: 0,
  IsShare: true,
  LimitStockType: undefined,
  LimitCount: 0,
  LimitStockCount: 0,
  UpdateLimitStockCountTime: null,
  IsRefund: false,
  RefundInfo: {
    IsAnyTimeRefund: true,
    IsExpireAutoRefund: true,
    IsRefundAudit: true,
    IsWholeRefund: true,
  },
  IsCaptcha: false,
  IsLimitStock: false,
  SingleExCount: '',
  Labels: [],
})
let photoSize: any = ref({
  Width: 750,
  Height: 320,
})

let thumbnailSize: any = ref({
  Width: 375,
  Height: 375,
})
let categorys: any = ref<Category[]>([])

let giftConfig: any = ref({
  IsCaptcha: false,
})
let memberCards: any = ref([])
let isShowAddCategoryDialog = ref(false)
let categoryFormData = ref({
  Name: '',
  Sort: 0,
  Desc: '',
})
const showAIGC = () => {
  isShowAIGC.value = true
}
const hasShopCoupon = ref(false)
const crmGiftRemoteMethod = async (query: string) => {
  hasCrmloading.value = true
  let res: any = await getThirdGiftList({ MallID: mallId, Name: query, Limit: 100 })
  if (res.m == 1 && res.d) {
    crmGifts.value = res.d || []
  } else {
    ElMessage.error(res.e || '网络异常，请稍后重试')
  }
  hasCrmloading.value = false
}
const formatIsMPGiftUseNow = () => {
  hasShopCoupon.value = dataForm.value.VoucherCoupons.some((item) => item.Verification == '商家')
  if (hasShopCoupon.value) {
    dataForm.value.IsMPGiftUseNow = false
  }
}
const moveUp = (index: number) => {
  const item = dataForm.value.Labels[index] // 要移动的元素
  dataForm.value.Labels.splice(index, 1) // 从当前位置删除元素
  dataForm.value.Labels.splice(index - 1, 0, item) // 在上一个位置插入元素
}
const moveDown = (index: number) => {
  const item = dataForm.value.Labels[index] // 要移动的元素
  dataForm.value.Labels.splice(index, 1) // 从当前位置删除元素
  dataForm.value.Labels.splice(index + 1, 0, item) // 在下一个位置插入元素
}
const addTag = () => {
  var labels = dataForm.value.Labels || []
  labels.push('')
  Object.assign(dataForm.value, {
    Labels: labels,
  })
}
const addCategory = () => {
  isShowAddCategoryDialog.value = true
}
const doSaveCategory = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid: any, fields: any) => {
    if (valid) {
      let res: any = await updateCategory({ ...categoryFormData.value, MallID: mallId })
      if (res.m == 1 && res.d) {
        categorys.value.push({ ...res.d })
        Object.assign(dataForm.value, {
          GiftCategoryID: res.d.ID,
          GiftCategoryName: res.d.Name,
        })
        isShowAddCategoryDialog.value = false
      } else {
        ElMessage.error(res.e || '网络异常，请稍后重试')
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}
const showdiscountCore = () => {
  showdiscountCoreVisible.value = true
}
const discountCoreConfirm = (data: any) => {
  console.log(data, 'data')
  Object.assign(dataForm.value, {
    DiscountCoreConfigInfoID: data.ID,
    IsDiscountUpdate: 1,
  })
  showdiscountCoreVisible.value = false
}
const discountCoreCancel = () => {
  showdiscountCoreVisible.value = false
}
//展示商户
const showShop = (shops: string) => {
  showShopList.value = shops.split('、')
  showShopVisible.value = true
}
//复制地址
let copyPageUrl = () => {
  navigator.clipboard
    .writeText(dataForm.value.PageUrl)
    .then(() => {
      ElMessage.success('地址复制成功！')
    })
    .catch((err) => {
      ElMessage.error('地址复制失败：', err)
    })
}
let getData = async () => {
  let res: any = await getGiftInfo({ MallID: mallId, ID: dataForm.value.ID, PayType: dataForm.value.PayType, ExpressType: dataForm.value.ExpressType })
  isLoading.value = false
  if (res.m == 1) {
    dataForm.value = res.d
  } else {
    ElMessage.error(res.e || '网络异常，请稍后重试')
  }
}

const saveGift = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid: any, fields: any) => {
    if (valid) {
      isLoading.value = true
      if (dataForm.value.GiftCategoryID) {
        var category = categorys.value.find((item: any) => item.ID == dataForm.value.GiftCategoryID)
        if (category) {
          dataForm.value.GiftCategoryName = category.Name
        } else {
          dataForm.value.GiftCategoryName = ''
        }
      } else {
        dataForm.value.GiftCategoryName = ''
      }
      let postData: any = { ...dataForm.value }
      let res: any = await updateGift(postData)
      if (res.m == 1) {
        // use_Router.back()
        ElMessage.success('操作成功')
        use_Router.push({
          path: '/a/gift/Gift/List',
          query: {
            mallId: mallId,
          },
        })
      } else {
        ElMessage.error(res.e || '网络异常，请稍后重试')
        isLoading.value = false
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}

let gotoSingleExCountConfig = () => {
  const url = use_Router.resolve({
    path: '/a/gift/GiftConfig',
    query: {
      mallId: mallId,
    },
  }).href
  window.open(url, '_blank')
}
//验证新人专享
const validateNewPeopleGiftRuleCreateStartTime = (rule: any, value: any, callback: any) => {
  let newPeopleGiftRule = dataForm.value.NewPeopleGiftRule
  if (newPeopleGiftRule.NewPeopleGiftType == 1 && !newPeopleGiftRule.CreateStartTime) {
    callback(new Error('请选择开始时间'))
  } else if (
    newPeopleGiftRule.NewPeopleGiftType == 1 &&
    newPeopleGiftRule.CreateEndTime &&
    new Date(newPeopleGiftRule.CreateEndTime) < new Date(newPeopleGiftRule.CreateStartTime)
  ) {
    callback(new Error('结束时间需晚于开始时间'))
  }
  callback()
}

const validateNewPeopleGiftRuleCreateEndTime = (rule: any, value: any, callback: any) => {
  let newPeopleGiftRule = dataForm.value.NewPeopleGiftRule
  if (newPeopleGiftRule.NewPeopleGiftType == 1 && !newPeopleGiftRule.CreateEndTime) {
    callback(new Error('请选择结束时间'))
  } else if (
    newPeopleGiftRule.NewPeopleGiftType == 1 &&
    newPeopleGiftRule.CreateStartTime &&
    new Date(newPeopleGiftRule.CreateEndTime) < new Date(newPeopleGiftRule.CreateStartTime)
  ) {
    callback(new Error('结束时间需晚于开始时间'))
  }
  callback()
}
const validateNewPeopleGiftRuleDay = (rule: any, value: any, callback: any) => {
  let newPeopleGiftRule = dataForm.value.NewPeopleGiftRule
  if (newPeopleGiftRule.NewPeopleGiftType == 2 && !newPeopleGiftRule.Day) {
    callback(new Error('请输入大于0的整数'))
  } else if (newPeopleGiftRule.NewPeopleGiftType == 2 && newPeopleGiftRule.Day < 1) {
    callback(new Error('请输入一个最小为 1 的值'))
  }
  callback()
}
//验证
const validateOfflineTime = (rule: any, value: any, callback: any) => {
  let onlineTime = dataForm.value.OnlineTime
  let offlineTime = dataForm.value.OfflineTime
  if (!onlineTime || !offlineTime) {
    callback()
  } else if (new Date(offlineTime) < new Date(onlineTime)) {
    callback(new Error('上架时间不能小于下架时间'))
  } else {
    callback()
  }
}

const validateExchangeEndTime = (rule: any, value: any, callback: any) => {
  let exchangeStartTime = dataForm.value.ExchangeStartTime
  let exchangeEndTime = dataForm.value.ExchangeEndTime
  if (!exchangeStartTime || !exchangeEndTime) {
    callback()
  } else if (new Date(exchangeEndTime) < new Date(exchangeStartTime)) {
    callback(new Error('兑换结束时间不能小于兑换开始时间'))
  } else {
    callback()
  }
}

const validateVoucherCouponsCount = (rule: any, value: any, callback: any) => {
  // 由于我们使用 setup，我们可以从 rule 中获取当前的索引
  const index = parseInt(rule.field.replace(/[^\d]/g, ''))
  let voucherCoupons = dataForm.value.VoucherCoupons || []
  if (voucherCoupons.length <= index) {
    callback(new Error('数据异常'))
  }
  let voucherCoupon = voucherCoupons[index]
  var lcc = dataForm.value.StockCount * value
  if (lcc > voucherCoupon.StoreOverCount) {
    voucherCoupon.Count = parseInt(voucherCoupon.StoreOverCount / dataForm.value.StockCount)
    voucherCoupon.LockCount = dataForm.value.StockCount * voucherCoupon.Count
    callback(new Error('券锁定库存不能大于可用库存'))
  }
  callback()
}
const switchChange = (val: any, fieldKey: String) => {
  if (fieldKey == 'IsLimitStock') {
    if (val) {
      if (dataForm.value.LimitStockType == 0) {
        Object.assign(dataForm.value, {
          LimitStockType: 1,
        })
      }
    }
  } else if (fieldKey == 'IsNeedCard') {
    if (val) {
      var mallCardTypeIDList = memberCards.value.map((item) => {
        return item.ID + '-' + (item.IsVipCard ? 1 : 0)
      })
      Object.assign(dataForm.value, {
        MallCardTypeIDList: mallCardTypeIDList,
      })
      switchChange(dataForm.value.MallCardTypeIDList, 'MallCardTypeIDList')
    }
  } else if (fieldKey == 'IsOpenDiscount') {
    if (val) {
      var discountPrices = []
      var oldDiscountPrices = dataForm.value.DiscountPrices || []
      memberCards.value.forEach((item) => {
        if (
          !dataForm.value.IsNeedCard ||
          dataForm.value.MallCardTypeList.some((subItem) => item.ID + '-' + (item.IsVipCard ? 1 : 0) == subItem.ID + '-' + (subItem.IsVipCard ? 1 : 0))
        ) {
          var discountPrice = {
            Icon: item.Icon,
            DiscountID: '',
            ID: item.ID,
            Name: item.Title,
            IsVipCard: item.IsVipCard,
            Bonus: dataForm.value.Bonus,
            Price: dataForm.value.PayMoney,
          }
          var oldDiscountPrice = oldDiscountPrices.find((olditem) => item.ID + '-' + (item.IsVipCard ? 1 : 0) == olditem.ID + '-' + (olditem.IsVipCard ? 1 : 0))
          if (oldDiscountPrice) {
            Object.assign(discountPrice, {
              Bonus: oldDiscountPrice.Bonus,
              Price: oldDiscountPrice.Price,
              DiscountID: oldDiscountPrice.DiscountID,
            })
          }
          discountPrices.push(discountPrice)
        }
      })
      Object.assign(dataForm.value, {
        DiscountPrices: discountPrices,
      })
    }
  } else if (fieldKey == 'MallCardTypeIDList') {
    var mallCardTypeList = []
    if (val) {
      memberCards.value.forEach((item) => {
        if (val.some((subItem) => item.ID + '-' + (item.IsVipCard ? 1 : 0) == subItem)) {
          mallCardTypeList.push({
            ID: item.ID,
            Name: item.Title,
            IsVipCard: item.IsVipCard,
          })
        }
      })
    }
    Object.assign(dataForm.value, {
      MallCardTypeList: mallCardTypeList,
    })
    switchChange(dataForm.value.IsOpenDiscount, 'IsOpenDiscount')
  } else if (fieldKey == 'IsWheelPlanting') {
    if (val && !dataForm.value.WheelPlantingRate) {
      Object.assign(dataForm.value, {
        WheelPlantingRate: 3,
      })
    }
  } else if (fieldKey == 'IsNewPeopleGift') {
    if (val && !dataForm.value.NewPeopleGiftRule) {
      Object.assign(dataForm.value, {
        NewPeopleGiftRule: {
          NewPeopleGiftType: 1,
          CreateStartTime: '',
          CreateEndTime: '',
          Day: undefined,
        },
      })
    }
  } else if (fieldKey == 'IsAdvancedRestriction') {
    if (val && !dataForm.value.AdvancedRestriction) {
      Object.assign(dataForm.value, {
        AdvancedRestriction: 1,
      })
    }
  } else if (fieldKey == 'CrmItemNo') {
    var crmGift: any = crmGifts.value.find((item: any) => item.ID == val)
    if (crmGift) {
      Object.assign(dataForm.value, {
        Name: crmGift.Title,
        CrmGiftName: crmGift.Title,
        Bonus: crmGift.Point,
        StockCount: crmGift.StockCount,
        ItemNo: crmGift.ID,
        ThirdStockCount: crmGift.StockCount,
        MPPrice: crmGift.Point,
        Remark: crmGift.Remark || '',
      })
    } else {
      ElMessage.error('程序异常')
    }
  }
}
//选择券
const showSelectCoupon = () => {
  var litCount = 0
  if (!dataForm.value.StockCount) {
    ElMessage.error('请先输入礼品库存!')
    return false
  }
  let voucherCoupons = dataForm.value.VoucherCoupons || []
  if (voucherCoupons.map((item: any) => item.Count).reduce((accumulator: any, currentValue: any) => accumulator + currentValue, 0) >= 100) {
    ElMessage.error('用户单次能兑换券的数量最多为100张!')
    return false
  }
  showSelectCouponVisible.value = true
}
const doSelectCoupon = (data: any) => {
  if (!data) {
    return false
  }
  let voucherCoupons = dataForm.value.VoucherCoupons || []
  if (dataForm.value.VoucherCoupons.length >= 20) {
    ElMessage.error('兑换券最多设置20种!')
    return false
  }
  let selectedCoupon = data.returnItem
  if (!selectedCoupon) {
    //App.showTips('请先选择投放的券!');
    return false
  }
  if (voucherCoupons.some((item) => item.RuleNo == selectedCoupon.RuleNo)) {
    ElMessage.error('已添加相同的券!')
    return false
  }

  if (selectedCoupon.PlatformType != 1 && selectedCoupon.PlatformType != 5) {
    if (voucherCoupons.length > 0) {
      ElMessage.error('第三方券只能添加1种且不能与猫酷券组合投放!')
      return false
    }
  }

  if (dataForm.value.StockCount > selectedCoupon.StoreOverCount) {
    ElMessage.error('您输入的礼品库存是' + dataForm.value.StockCount + ',已大于券的可用库存' + selectedCoupon.StoreOverCount + ',请重新选择券!')
    return false
  }

  let VoucherCouponObj = {}

  VoucherCouponObj.FixedDateEnd = selectedCoupon.FixedDateEnd
  VoucherCouponObj.IsFixedDate = selectedCoupon.IndateType == 2
  // 券种类
  VoucherCouponObj.TypeName = selectedCoupon.TypeName
  // 券编号
  VoucherCouponObj.RuleNo = selectedCoupon.RuleNo
  // 券名称
  VoucherCouponObj.Name = selectedCoupon.Name
  // 设置数量
  VoucherCouponObj.Count = 1
  VoucherCouponObj.LockCount = dataForm.value.StockCount
  // 库存
  VoucherCouponObj.StoreCount = selectedCoupon.StoreCount
  //可用库存
  VoucherCouponObj.StoreOverCount = selectedCoupon.StoreOverCount
  //核销方
  VoucherCouponObj.Verification = selectedCoupon.Verification == 1 ? '无需核销' : selectedCoupon.Verification == 2 ? '商场' : '商家'
  var shopStr = ''
  if (selectedCoupon.JoinShopList != undefined && selectedCoupon.JoinShopList != null) {
    selectedCoupon.JoinShopList.forEach(function (shop) {
      shopStr += shop.Name + '、'
    })

    if (shopStr != undefined && shopStr != '') {
      shopStr = shopStr.substring(0, shopStr.length - 1)
    }
  }
  VoucherCouponObj.JoinShopStr = shopStr
  //支持口令验证
  VoucherCouponObj.IsPwdForVerify = selectedCoupon.IsPwdForVerify ? '是' : '否'
  VoucherCouponObj.YXQ = selectedCoupon.YXQ
  //券状态
  VoucherCouponObj.StatuName = selectedCoupon.StatuName
  VoucherCouponObj.ID = selectedCoupon.ID
  VoucherCouponObj.PlatformType = selectedCoupon.PlatformType
  voucherCoupons.push(VoucherCouponObj)
  Object.assign(dataForm.value, {
    VoucherCoupons: voucherCoupons,
  })
  showSelectCouponVisible.value = false
  formatIsMPGiftUseNow()
}
const deleteCoupon = (index: number) => {
  dataForm.value.VoucherCoupons.splice(index, 1)
  formatIsMPGiftUseNow()
}
let opLogs: any = ref([])
const getGiftInfoOpLog = async () => {
  if (dataForm.value.ID && dataForm.value.ID > 0) {
    let res: any = await getGiftInfoOpLogList({ MallID: mallId, ID: dataForm.value.ID })
    if (res.m == 1) {
      opLogs.value = res.d
    } else {
      //ElMessage.error(res.e || '网络异常，请稍后重试')
    }
  }
}
onMounted(() => {
  Object.assign(dataForm.value, {
    ID: route.query.giftId || props.id || '',
    PayType: route.query.payType || '',
    ExpressType: route.query.expressType || '',
    IsCopy: route.query.isCopy || false,
  })
  Promise.all([
    getGiftCategoryListByMallID({ MallID: mallId }),
    getGiftInfo({
      MallID: mallId,
      ID: dataForm.value.ID,
      PayType: dataForm.value.PayType,
      ExpressType: dataForm.value.ExpressType,
      IsCopy: dataForm.value.IsCopy,
    }),
    getMemberCardConfig({ MallID: mallId }),
    getConfig({ MallID: mallId }),
  ])
    .then((values) => {
      let categorysRes: any = values[0]
      categorys.value = categorysRes.d || []

      let giftInfoRes: any = values[1]
      if (giftInfoRes.m != 1 || !giftInfoRes.d) {
        ElMessage.error(giftInfoRes.e || '网络异常，请稍后重试')
      }
      if (giftInfoRes.d.ID) {
         giftInfoRes.d.PageUrl = config.gift_m_url.replace('{mid}',mallId).replace('{gid}',giftInfoRes.d.ID)
      }
      if (giftInfoRes.d.GiftType == 2) {
        crmGifts.value = [
          {
            ID: giftInfoRes.d.ItemNo,
            Title: giftInfoRes.d.CrmGiftName,
          },
        ]
      }
      Object.assign(dataForm.value, { ...giftInfoRes.d })
      console.log(dataForm.value, 'dataForm.value')
      if (dataForm.value.ID) {
        formatIsMPGiftUseNow()
      }
      if (!dataForm.value.GiftCategoryID) {
        dataForm.value.GiftCategoryID = undefined
      }
      let memberCardConfigRes: any = values[2]
      if (memberCardConfigRes.d) {
        memberCards.value = memberCardConfigRes.d.MemberCards || []
      }
      let configRes: any = values[3]
      if (configRes.d) {
        if (configRes.d.ThumbnailSize) {
          thumbnailSize.value = configRes.d.ThumbnailSize
        }
        if (configRes.d.PhotoSize) {
          photoSize.value = configRes.d.PhotoSize
        }
        Object.assign(giftConfig.value, { ...configRes.d })
      }
      isLoading.value = false
      getGiftInfoOpLog()
    })
    .catch((error) => {
      console.error(error)
    })
})
</script>
<style scoped>
.el-tabs /deep/.el-tabs__header {
  margin: 0px !important;
}
.el-tabs /deep/.el-tabs__content {
  padding: 10px 0px !important;
}
.el-tabs /deep/.mg-result-box {
  padding: 0px 0px !important;
}
.portlet-title {
  background: #eee !important;
  color: #666;
  border-bottom: none;
  margin-bottom: 20px;
}
.portlet-title h1 {
  font-size: 16px !important;
  color: #666 !important;
  font-weight: normal;
}
.help-inline {
  font-size: 13px;
  color: #737373;
  display: inline-block;
  padding-left: 5px;
  background-color: #ffffff;
}
hr {
  height: 1px;
  border: 0;
  background: #e9e9e9;
  margin: 0 0 16px 0;
  clear: both;
}
.sub-title {
  font-size: 21px;
  font-weight: normal;
  color: #333;
  margin: 0 0 1px 0;
}
.form-section {
  margin: 30px 0px 30px 0px;
  padding-bottom: 5px;
  border-bottom: 1px solid #e7ecf1;
  font-weight: 300;
  font-size: 24px;
}
.el-custom-radio-group.el-radio-group {
  display: flex;
  flex-direction: column; /* 使子元素垂直排列 */
  align-items: start; /* 使子元素在容器的开始位置对齐 */
}
.label-tip {
  line-height: 30px;
  margin-top: 5px;
}
.label-danger {
  background-color: #dfba49;
  color: #ffffff;
  font-size: 12px;
  padding: 3px 6px 3px 6px;
}
/deep/ .iframe-container {
  margin: 0px !important;
  height: 100% !important;
}
/deep/ .iframe-container .el-dialog__body {
  max-height: unset !important;
  padding: 0px 20px !important;
}
.shop-text {
  margin-left: 10px;
  margin-top: 10px;
}
.el-dialog_shop /deep/.el-dialog__body {
  padding: 0 !important;
}
/* //日志 */
fieldset {
  padding: 0;
  margin: 0;
  border: 0;
}
legend {
  display: block;
  width: 100%;
  padding: 0;
  margin-bottom: 20px;
  font-size: 21px;
  line-height: inherit;
  color: #333;
  border: 0;
  border-bottom: 1px solid #e5e5e5;
}
/deep/ .aigc-iframe-container {
  padding: 0px 0px !important;
  border-radius: 12px 12px 12px 12px;
}
/deep/ .aigc-iframe-container .el-dialog__header {
  display: none;
}
/deep/ .aigc-iframe-container .el-dialog__body {
  padding: 0 !important;
  width: 1000px;
  height: 550px;
  max-height: none;
  overflow: visible;
}
</style>
