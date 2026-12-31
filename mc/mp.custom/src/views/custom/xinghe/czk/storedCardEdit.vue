<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.pageTitle }}
        </h1>
      </div>

      <div class="mg-con-box">
        <el-form ref="formData" :rules="rules" :model="formData" label-width="180px" v-if="!loading">
          <el-form-item label="活动标题：" prop="cardTitle" style="width: 700px">
            <el-input v-model="formData.cardTitle" placeholder="例如：800购1000元" type="text" maxlength="40"
              show-word-limit></el-input>
          </el-form-item>

          <el-form-item label="活动副标题：" prop="cardSubTitle" style="width: 700px">
            <el-input v-model="formData.cardSubTitle" placeholder="例如：限指定商户可用" type="text" maxlength="50"
              show-word-limit></el-input>
          </el-form-item>

          <el-form-item label="提货卡名称：" prop="cardName" style="width: 700px">
            <el-input v-model="formData.cardName" placeholder="例如：COCO吃货卡" type="text" maxlength="20"
              show-word-limit></el-input>
          </el-form-item>

          <el-form-item label="标签名称：" prop="tagName" style="width: 700px">
            <el-input v-model="formData.tagName" placeholder="例如：吃货钱包" type="text" maxlength="20"
              show-word-limit></el-input>
          </el-form-item>

          <el-form-item label="起售数量：" prop="startingQuantity" style="width: 700px">
            <el-input v-model="formData.startingQuantity" type="number" min="0" minlength="1" maxlength="20"
              show-word-limit></el-input>
          </el-form-item>

          <el-form-item label="商品ID：" prop="cardProductID" style="width: 700px">
            <el-input v-model="formData.cardProductID" placeholder="" type="text" maxlength="50"
              show-word-limit></el-input>
            <span class="el-upload__tip"
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">商品ID 需由银商提供</span>
          </el-form-item>

          <el-form-item label="卡BIN：" prop="productBinID" style="width: 700px">
            <el-input v-model="formData.productBinID" placeholder="" type="text" maxlength="50"
              show-word-limit></el-input>
            <span class="el-upload__tip"
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">卡BIN 需由银商提供</span>
          </el-form-item>
          <el-form-item label="提货卡类型：" prop="cardType" style="width: 700px">
            <el-select v-model="formData.cardType" clearable placeholder="请选择提货卡类型" style="width: 100%"
              @change="changeCardType">
              <el-option v-for="item in cardTypes" :key="item.value" :label="item.label" :value="item.value">
              </el-option>
            </el-select>
          </el-form-item>

          <el-form-item label="提货卡售价：" prop="salesAmount" style="width: 700px">
            <el-input type="number" @input="limitInput($event, 'salesAmount')" v-model="formData.salesAmount"
              placeholder="请输入提货卡售价"></el-input>
          </el-form-item>

          <el-form-item label="赠金(元)：" prop="expansionAmount" style="width: 700px">
            <el-input type="number" @input="limitInput($event, 'expansionAmount')" v-model="formData.expansionAmount"
              placeholder="请输入赠金(元)"></el-input>
          </el-form-item>


          <el-form-item label="提货卡面额(元)：" prop="displayAmount" style="width: 700px">
            <el-input type="number" @input="limitInput($event, 'displayAmount')" v-model="formData.displayAmount"
              placeholder="" disabled></el-input>
            <span class="el-upload__tip"
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">提货卡面额 = 提货卡售价 +
              赠金</span>
          </el-form-item>


          <el-form-item label="可用积分抵扣：" prop="hasPointDeduction" style="width: 700px">
            <el-switch v-model="formData.hasPointDeduction"></el-switch>
          </el-form-item>
          <el-form-item label="积分金额抵扣比率：" v-if="formData.hasPointDeduction" prop="deductionBonus" style="width: 700px">
            <div style="display: flex; align-items: center;">
              <span style="padding-right: 10px;">每</span>
              <el-input type="number" min="0" minlength="1" style="width: 180px;" v-model="formData.deductionBonus"
                placeholder="请输入最小积分值"></el-input><span style="padding-left: 10px;padding-right: 10px;">积分可抵扣</span>
              <el-input type="number" min="0" minlength="1" style="width: 180px;" v-model="formData.deductionAmount"
                placeholder="请输入最小金额"></el-input><span style="padding-left: 10px;">元</span>
            </div>
            <span class="el-upload__tip"
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">请输入最小抵现积分值和最小可抵扣的金额</span>
          </el-form-item>
          <el-form-item label="最大优惠上限：" v-if="formData.hasPointDeduction" prop="deductionMaxAmount"
            style="width: 700px">
            <el-input type="number" min="0" max="9999" v-model="formData.deductionMaxAmount"
              placeholder="请输入最大优惠金额"></el-input>
          </el-form-item>

          <el-form-item label="可用券抵扣：" prop="hasCouponDeduction" style="width: 700px">
            <el-switch v-model="formData.hasCouponDeduction"></el-switch>
          </el-form-item>
          <!-- 当可用券抵扣时配置 -->
          <el-form-item label="抵扣券列表：" v-if="formData.hasCouponDeduction" prop="deductionCouponInfoList"
            style="width: 700px">
            <el-button size="small" icon="el-icon-plus" @click="showSelectCoupon = true;" type="primary">选择券</el-button>
          </el-form-item>
          <el-form-item prop="deductionCouponInfoList" v-if="formData.hasCouponDeduction" style="width: 700px">
            <el-table :data="formData.deductionCouponInfoList" class="list-table" stripe>
              <el-table-column prop="typeName" label="种类" width="100"></el-table-column>
              <el-table-column prop="ruleNo" label="券编号" width="180"></el-table-column>
              <el-table-column prop="couponName" label="券名称" min-width="160"></el-table-column>
              <el-table-column prop="" label="操作" width="60" fixed="right">
                <template slot-scope="{ $index }">
                  <el-button type="text" size="small"
                    @click="formData.deductionCouponInfoList.splice($index, 1)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>


          <!-- <el-form-item label="市场价(元)：" prop="marketPrice" style="width: 700px">
            <el-input type="number" @input="limitInput($event, 'marketPrice')" v-model="formData.marketPrice"
              placeholder="请输入市场价(元)"></el-input>
          </el-form-item> -->

          <!-- v-if="formData.cardType == 1" -->
          <el-form-item v-if="formData.cardType == 2" label="适用商家：" label-width="170px">
            <el-link @click="selectShop.dialogVisible = true" type="primary">已选择{{
              selectShop.SelectShop.length
            }}家商户，点击修改
            </el-link>
          </el-form-item>

          <el-form-item label="列表展示时效：" prop="showStartTime" style="width: 700px">
            <custom-date-time ref="custombeginEnd" v-model="formData" beginKey="showStartTime" endKey="showEndTime"
              cType="daterange" style="width: 100%"></custom-date-time>
          </el-form-item>

          <el-form-item label="购买有效期：" prop="startTime" style="width: 700px">
            <custom-date-time ref="custombeginEnd" v-model="formData" beginKey="startTime" endKey="endTime"
              style="width: 100%"></custom-date-time>
          </el-form-item>

          <el-form-item label="总库存：" prop="storeCount" style="width: 700px">
            <el-input type="number" min="0" minlength="1" v-model="formData.storeCount"
              placeholder="请输入提货卡总库存"></el-input>
          </el-form-item>

          <el-form-item label="已售数量：" prop="salesCount" style="width: 700px">
            <span>{{ formData.salesCount }}</span>
          </el-form-item>

          <el-form-item label="每人限购：" prop="limitCount" style="width: 700px">
            <el-input type="number" min="0" minlength="1" v-model="formData.limitCount"
              placeholder="请输入单用户最多可购买提货卡张数"></el-input>
          </el-form-item>

          
          <el-form-item label="每人每月限购：" prop="monthLimitCount" style="width: 700px">
            <el-input type="number" min="0" minlength="1" v-model="formData.monthLimitCount"
              placeholder="请输入单用户每自然月最多可购买提货卡张数"></el-input>
          </el-form-item>


          <!-- 奖励配置 -->

          <el-form-item label="购卡送积分：" prop="hasRewardPoint" style="width: 700px">
            <el-switch v-model="formData.hasRewardPoint"></el-switch>
          </el-form-item>
          <el-form-item label="赠送积分值：" v-if="formData.hasRewardPoint" prop="rewardBonus" style="width: 700px">
            <el-input type="number" min="0" minlength="1" v-model="formData.rewardBonus"
              placeholder="请输入赠送积分值"></el-input>
          </el-form-item>

          <el-form-item label="购卡送券：" prop="hasRewardCoupon" style="width: 700px">
            <el-switch v-model="formData.hasRewardCoupon"></el-switch>
          </el-form-item>
          <el-form-item label="奖励券：" v-if="formData.hasRewardCoupon" prop="rewardCouponInfoList" style="width: 700px">
            <el-button size="small" icon="el-icon-plus" @click="showSelectRewardCouponClick()"
              type="primary">选择券</el-button>
          </el-form-item>
          <el-form-item prop="rewardCouponInfoList" v-if="formData.hasRewardCoupon" style="width: 1000px">
            <el-table :data="formData.rewardCouponInfoList" class="list-table" stripe>
              <el-table-column prop="typeName" label="种类" min-width="50"></el-table-column>
              <el-table-column prop="ruleNo" label="券编号" min-width="80"></el-table-column>
              <el-table-column prop="couponName" label="券名称" min-width="60"></el-table-column>
              <el-table-column prop="storeCount" label="总库存" min-width="50"></el-table-column>
              <el-table-column prop="storeOverCount" label="总可用" min-width="50"></el-table-column>

              <el-table-column prop="sendCount" label="单次发放" min-width="80">
                <template slot-scope="{ row }">
                  <el-input-number v-model="row.sendCount" controls-position="right" size="mini" :step="1"
                    :step-strictly="true" :controls="false" @change="RewardCountChange(row)" :min="1"></el-input-number>
                </template>
              </el-table-column>

              <el-table-column prop="" label="操作" min-width="60" fixed="right">
                <template slot-scope="{ $index }">
                  <el-button type="text" size="small"
                    @click="formData.rewardCouponInfoList.splice($index, 1)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>

          <el-form-item label="购卡送卡：" prop="hasRewardStoredCard" style="width: 700px">
            <el-switch v-model="formData.hasRewardStoredCard"></el-switch>
          </el-form-item>
          <el-form-item label="奖励提货卡：" v-if="formData.hasRewardStoredCard" prop="rewardCardInfoList"
            style="width: 700px">
            <el-button size="small" icon="el-icon-plus" @click="showSelectRewardStoredCardClick()"
              type="primary">选择提货卡</el-button>
          </el-form-item>
          <el-form-item prop="rewardCardInfoList" v-if="formData.hasRewardStoredCard" style="width: 700px">
            <el-table :data="formData.rewardCardInfoList" class="list-table" stripe>
              <el-table-column prop="cardActID" label="提货卡ID" width="100"></el-table-column>
              <el-table-column prop="cardActName" label="卡名称" width="180"></el-table-column>
              <el-table-column prop="productBinID" label="卡BIN" min-width="160"></el-table-column>
              <el-table-column prop="" label="操作" width="60" fixed="right">
                <template slot-scope="{ $index }">
                  <el-button type="text" size="small"
                    @click="formData.rewardCardInfoList.splice($index, 1)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>



          <el-form-item label="权重：" prop="rank">
            <el-input-number v-model="formData.rank" :min="1" label="请输入权重"></el-input-number>
          </el-form-item>

          <el-form-item label="列表卡样：" prop="cardImage">
            <custom-upload :height="listImage.height" :width="listImage.width" :check="false" :ShowSty="{
              width: listImage.width,
              height: listImage.height
            }" fKey="cardImage" v-model="formData"></custom-upload>
            <span class="el-upload__tip"
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传尺寸为{{
                listImage.width }}*{{ listImage.height }}PX的图片</span>
          </el-form-item>

          <el-form-item label="详情卡样：" prop="cardDetailImage">
            <custom-upload :height="detailImage.height" :width="detailImage.width" :check="false" :ShowSty="{
              width: detailImage.width,
              height: detailImage.height
            }" fKey="cardDetailImage" v-model="formData"></custom-upload>
            <span class="el-upload__tip"
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传尺寸为{{
                detailImage.width }}*{{ detailImage.height }}PX的图片</span>
          </el-form-item>

          <el-form-item label="提货卡使用规则：" prop="usageRules">
            <quill-editor id="ydg01" ref="text" maxlength="15000" :value="formData.usageRules"
              v-model="formData.usageRules" class="myQuillEditor wd-700" />
          </el-form-item>

          <el-form-item style="margin-top: 20px">
            <el-button size="medium" class="wd-80" type="primary" @click="submitForm()">保存</el-button>
            <el-button size="medium" class="wd-80" @click="$router.go(-1)">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>

    <select-shop @OK="SelectShopOk" v-model="selectShop"></select-shop>

    <el-dialog width="80%" height="800px" title="选择券" :visible.sync="showSelectCoupon" v-if="showSelectCoupon"
      append-to-body>
      <coupon :obj="objConfig" :height="'600px'" @getSelectCoupon="SelectCoupon"> </coupon>
    </el-dialog>

    <el-dialog width="80%" height="800px" title="选择券" :visible.sync="showSelectRewardCoupon"
      v-if="showSelectRewardCoupon" append-to-body>
      <coupon :obj="objRewardConfig" :height="'600px'" @getSelectCoupon="SelectRewardCoupon"> </coupon>
    </el-dialog>


    <el-dialog width="80%" height="800px" title="选择提货卡" :visible.sync="showSelectRewardStoredCard">
      <div style="margin-bottom: 20px">
        <el-button type="primary" size="small" @click="confirmSelection()">确定</el-button>
        <el-button type="primary" size="small" @click="cancelSelection()">取消</el-button>
      </div>
      <el-table ref="multipleTable" stripe :data="selectStoredCardTableData">
        <el-table-column label="" prop="id" width="55">
          <template slot-scope="{ row}">
            <input type="radio" v-model="row.selected" @change="handleRadioChange(row)" />
          </template>
        </el-table-column>

        <el-table-column prop="id" width="60" label="ID"></el-table-column>
        <el-table-column prop="cardActivityNo" width="150" label="卡代码"></el-table-column>
        <el-table-column prop="productBinID" width="120" label="卡BIN"></el-table-column>
        <el-table-column prop="cardName" width="150" label="卡名称"></el-table-column>
        <el-table-column prop="displayAmount" width="115" label="提货卡面额(元)"></el-table-column>
        <el-table-column prop="cardType" width="120" label="提货卡类型">
          <template slot-scope="{ row }">
            <el-tag effect="plain" :type="cardTypeCssInit(row.cardType)">{{
              cardTypeInit(row.cardType)
            }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="showTime" width="160" label="列表展示时效">
          <template slot-scope="{ row }">
            <span>{{ row.showStartTime }}<br />{{ row.showEndTime }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="buyTime" width="160" label="购买有效期">
          <template slot-scope="{ row }">
            <span>{{ row.startTime }}<br />{{ row.endTime }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="cTitle" width="120" label="适用商户">
          <template slot-scope="{ row }">
            <el-button type="text" size="small" @click="gotoDetail(row.id)">{{ (row.shopInfoList != null &&
              row.shopInfoList.length > 0) ?
              row.shopInfoList.length + "个商户" : "" }}
            </el-button>
          </template>
        </el-table-column>
        <el-table-column prop="rank" label="权重">
          <template slot-scope="{ row }">
            <el-link type="primary">{{ row.rank }}</el-link>
          </template>
        </el-table-column>
        <el-table-column prop="status" label="状态">
          <template slot-scope="{ row }">
            <el-tag :type="orderStatusCssInit(row.status)">{{
              orderStatusInit(row.status)
            }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="createTimeStr" width="160" label="最后修改">
          <template slot-scope="{ row }">
            <span>{{ row.updateTime }}</span>
          </template>
        </el-table-column>
      </el-table>
      <div class="mg-pagination-box">
        <pagination v-show="selectStoredCardTable.total > 0" :total="selectStoredCardTable.total"
          :page.sync="selectStoredCardTable.pageIndex" :limit.sync="selectStoredCardTable.pageSize"
          @pagination="logPaginationFunc" />
      </div>
    </el-dialog>



  </div>
</template>

<script>
import QuillEditor from "@/components/QuillEditor";
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import selectShop from "@/components/selectShop";
import coupon from "@/components/Coupon";
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination


import { formatImgUrl } from "@/utils";
import { mapGetters } from "vuex";
import {
  GetStoredCardList,
  GetStoredCardDetail,
  UpdateStoredCard
} from "@/api/xingheCZK-api";

export default {
  components: {
    customUpload,
    QuillEditor,
    customDateTime,
    selectShop,
    coupon,
    Pagination
  },
  data() {
    const validatorNumber = (rule, value, callback) => {
      // 包含小数的数字
      let reg = /^[+-]?(0|([1-9]\d*))(\.\d+)?$/g;

      if (value === "") {
        callback(new Error());
      } else if (!reg.test(value)) {
        callback(new Error());
      } else {
        callback();
      }
    };
    return {
      pageTitle: "",
      selectStoredCardTable: {
        type: 1,
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        listLoading: true,
        isSuccess: null
      },
      selectStoredCardTableData: [],
      showSelectRewardStoredCard: false,
      showSelectRewardCoupon: false,
      objRewardConfig: {
        url:
          process.env.VUE_APP_COUPON_MP +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.$store.getters.mallId +
          '&platformsToShow=1&orgurl='
      },
      showSelectCoupon: false,
      objConfig: {
        url:
          process.env.VUE_APP_COUPON_MP +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.$store.getters.mallId +
          '&platformsToShow=1&type=1&orgurl='
      },
      couponInfoList: [],
      selectShop: {
        dialogVisible: false,
        SelectShop: []
      },
      cardTypes: [
        {
          value: 1,
          label: "通用提货卡"
        },
        {
          value: 2,
          label: "品类提货卡"
        }
      ],
      listImage: {
        width: 187,
        height: 112
      },
      detailImage: {
        width: 686,
        height: 384
      },
      formData: {
        id: 0,
        cardActivityNo: null,
        cardProductID: null,
        productBinID: null,
        cardName: null,
        cardTitle: null,
        cardSubTitle: null,
        displayAmount: null,
        expansionAmount: null,
        salesAmount: null,
        startTime: null,
        endTime: null,
        useStartTime: null,
        useEndTime: null,
        showStartTime: null,
        showEndTime: null,
        storeCount: null,
        salesCount: null,
        limitCount: null,
        cardImage: null,
        cardDetailImage: null,
        usageRules: null,
        status: null,
        rank: null,
        cardType: null,
        shopInfoList: [],
        hasCouponDeduction: false,
        hasPointDeduction: false,
        deductionBonus: null,
        deductionAmount: "",
        deductionMaxAmount: "",
        pointDeductionModelList: [],
        deductionCouponInfoList: [],
        hasRewardPoint: false,
        rewardBonus: null,
        hasRewardCoupon: false,
        rewardCouponInfo: null,
        rewardCouponInfoList: null,
        hasRewardStoredCard: false,
        rewardCardInfo: null,
        rewardCardInfoList: null,
      },
      loading: true,
      rules: {
        cardName: [{ required: true, message: "请输入提货卡名称", trigger: "blur" }],
        cardTitle: [{ required: true, message: "请输入活动标题", trigger: "blur" }],
        cardProductID: [{ required: true, message: "请输入商品ID", trigger: "blur" }],
        productBinID: [{ required: true, message: "请输入卡BIN", trigger: "blur" }],
        // expansionAmount: [{
        //   required: true,
        //   validator: validatorNumber,
        //   message: "请输入赠金",
        //   trigger: "blur"
        // }
        // ],
        salesAmount: [{
          required: true,
          validator: validatorNumber,
          message: "请输入提货卡售价",
          trigger: "blur"
        }
        ],
        deductionBonus: [{ required: true, message: "请输入最小抵扣积分值", trigger: "blur" }],
        deductionAmount: [{ required: true, validator: validatorNumber, message: "请输入最小抵扣金额", trigger: "blur" }],
        deductionMaxAmount: [{ required: true, validator: validatorNumber, message: "请输入最大抵扣金额", trigger: "blur" }],
        storeCount: [{ required: true, message: "请输入总库存", trigger: "blur" }],
        limitCount: [{ required: true, message: "请输入限购数量", trigger: "blur" }],
        monthLimitCount: [{ required: true, message: "请输入每月限购数量", trigger: "blur" }],

        rewardBonus: [{ required: true, message: "请输入奖励积分", trigger: "blur" }],
        rewardCouponInfoList: [{ required: true, message: "请选择奖励券", trigger: "blur" }],
        rewardCardInfoList: [{ required: true, message: "请选择奖励提货卡", trigger: "blur" }],

        cardType: [{ required: true, message: "请选择提货卡类型", trigger: "blur" }],
        // cardImage: [{ required: true, message: "请上传列表卡样图片", trigger: "blur" }],
        cardDetailImage: [{ required: true, message: "请上传详情卡样图片", trigger: "blur" }],
        usageRules: [{ required: true, message: "请输入提货卡使用规则", trigger: "blur" }],
        // useStartTime: [{ required: true, message: "请选择使用开始时间", trigger: "blur" }],
        useEndTime: [{ required: true, message: "请选择使用截止时间", trigger: "blur" }],
        startTime: [{ required: true, message: "请选择购买开始时间", trigger: "blur" }],
        endTime: [{ required: true, message: "请选择购买截止时间", trigger: "blur" }]
      },
      selectStoredCardRow: null,
    };
  },
  watch: {
    'formData.deductionMaxAmount'(value) {
      if (value !== null && value !== '') {
        const numericValue = Number(value);
        if (numericValue > 9999) {
          this.formData.deductionMaxAmount = '9999';
        }
      }
    }
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.selectShop = {
      dialogVisible: false,
      SelectShop: []
    };
    this.formData.id = this.$route.query.id || 0;
    this.pageTitle = this.formData.id > 0 ? "提货卡编辑" : "提货卡新增";
    document.title = this.pageTitle;
    this.getStoredCardDetail();
  },
  methods: {
    /**
     * @param {string} value - 输入的值
     * @param {string} name - 匹配的对象属性
     */
    limitInput(value, name) {
      this.formData[name] =
        ("" + value) // 第一步：转成字符串
          .replace(/[^\d^\.]+/g, "") // 第二步：把不是数字，不是小数点的过滤掉
          .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
          .replace(/^\./, "0.") // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
          .match(/^\d*(\.?\d{0,2})/g)[0] || ""; // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数

      if (this.formData[name].length >= 10) {
        this.formData[name] = this.formData[name].slice(0, 9);
      }
      if (name == "salesAmount" || name == "expansionAmount") {
        var sAmount = this.formData.salesAmount;
        var eAmount = this.formData.expansionAmount;

        if (sAmount !== null && sAmount !== undefined && sAmount !== '') {
          sAmount = parseFloat(sAmount);
          eAmount = eAmount !== null && eAmount !== undefined && eAmount !== '' ? parseFloat(eAmount) : 0;
          var dAmount = sAmount + eAmount;
          this.formData.displayAmount = parseFloat(dAmount.toFixed(2));
        }

      }
    },
    cardTypeInit(status) {
      if (status == 1) return "通用提货卡";
      else if (status == 2) return "品类提货卡";
      else return "";
    },
    cardTypeCssInit(status) {
      if (status == 1) return "success";
      else return "warning";
    },
    orderStatusInit(status) {
      if (status == 1) return "已上架";
      else return "已下架";
    },
    orderStatusCssInit(status) {
      if (status == 1) return "success";
      else return "info";
    },
    RewardCountChange(row) {
      debugger;
      var putInCount = row.putInCount != null ? row.putInCount : 0;
      if (row.sendCount * this.formData.storeCount - putInCount > row.storeOverCount) {
        this.$message.warning("[库存*单次发放量]不能超过券总可用");
        return;
      }
    },
    showSelectRewardStoredCardClick() {
      if (this.formData.rewardCardInfoList != null && this.formData.rewardCardInfoList.length >= 1) {
        this.$message.warning("最多可赠送一张卡");
        return;
      }
      this.getStoredCardList(1);
      this.showSelectRewardStoredCard = true;
    },
    showSelectRewardCouponClick() {
      if (this.formData.rewardCouponInfoList != null && this.formData.rewardCouponInfoList.length >= 1) {
        // this.$message.warning("最多可赠送一张券");
        // return;
        //处理一下，已选券 库存 ？？？

      }
      this.showSelectRewardCoupon = true;
    },
    handleRadioChange(row) {
      this.selectStoredCardRow = row;
      this.selectStoredCardTableData.forEach((item) => {
        if (item.id !== row.id) {
          item.selected = false;
        }
      });

    },
    changeCardType(e) {
      // if (e == 1) {
        this.listImage.width = 187;
        this.listImage.height = 112;
      // } else {
      //   this.listImage.width = 700;
      //   this.listImage.height = 276;
      // }
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    getStoredCardDetail() {
      var self = this;
      if (self.formData.id <= 0) {
        self.loading = false;
        return;
      }
      GetStoredCardDetail({ Id: self.formData.id, MallID: this.mallId }).then(response => {
        self.loading = false;
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          self.formData = response.d.data;

          self.changeCardType(self.formData.cardType);

          if (self.formData.shopInfoList != null) {
            self.selectShop = {
              dialogVisible: false,
              SelectShop: self.createSelectShopId(self.formData.shopInfoList)
            };
          }
        }
      });
    },
    createSelectShopId(shopInfoList) {
      let temp = [];
      for (let x of shopInfoList) {
        temp.push({ ID: x.id });
      }
      return temp;
    },
    SelectShopOk() {
      if (this.selectShop.SelectShop.length === 0) {
        this.$message.warning("未选择商户");
      }
      this.formData.shopInfoList = [];
      this.selectShop.SelectShop.forEach(x => {
        this.formData.shopInfoList.push(x);
      });
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {

          debugger;
          if (this.formData.cardType == 2 && (this.formData.shopInfoList == null || this.formData.shopInfoList.length === 0)) {
            this.$message.warning("请选择商户");
            return false;
          }
          if (this.formData.hasRewardCoupon) {
            if (this.formData.rewardCouponInfoList == null || this.formData.rewardCouponInfoList.length === 0) {
              this.$message.warning("请选择奖励券");
              return false;
            }
            this.formData.rewardCouponInfo = this.formData.rewardCouponInfoList[0];
            //控制、校验 券库存
            for (let row of this.formData.rewardCouponInfoList) {
              var putInCount = row.putInCount != null ? row.putInCount : 0;
              if (row.sendCount * this.formData.storeCount - putInCount > row.storeOverCount) {
                this.$message.warning("[库存*单次发放量]不能超过券总可用");
                return;
              }
            }
          }
          if (this.formData.hasRewardStoredCard) {
            if (this.formData.rewardCardInfoList == null || this.formData.rewardCardInfoList.length === 0) {
              this.$message.warning("请选择奖励提货卡");
              return false;
            }
            this.formData.rewardCardInfo = this.formData.rewardCardInfoList[0];
          }

          this.loading = true;
          this.formData.mallID = this.mallId;
          UpdateStoredCard(this.formData).then(res => {
            this.loading = false;
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    this.$router.push(`storedCardList?mallid=${this.mallId}`);
                  }
                });
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        } else {
          return false;
        }
      });
    },

    SelectCoupon(data) {

      if (!data || !data.returnItem) {
        this.$message.error("请选择券");
        return;
      }
      console.log("选择抵扣券信息：", data.returnItem);
      var couponInfo = data.returnItem;
      if (this.formData.deductionCouponInfoList == null) {
        this.formData.deductionCouponInfoList = [];
      }
      if (this.formData.deductionCouponInfoList.some(item => item.ruleID == couponInfo.ID)) {
        this.$message.error("该券已添加，请勿重复选择");
        return;
      }
      this.showSelectCoupon = false;

      this.editCouponInfo = {
        ruleNo: couponInfo.RuleNo,
        putID: "",
        ruleID: couponInfo.ID, //券模板ID
        couponName: couponInfo.Name,
        storeCount: couponInfo.StoreCount,
        storeOverCount: couponInfo.StoreOverCount,
        subName: couponInfo.Subtitle,
        typeName: couponInfo.TypeName,
        type: couponInfo.Type,
        couponYXQ: couponInfo.YXQ,
        hasPwdForVerify: couponInfo.IsPwdForVerify,
        putInCount: "",
        remainCount: "",
        mallOrShopName: couponInfo.MallOrShopName,
        rewardCount: 0
      };
      console.log("整理券信息：", this.editCouponInfo);
      this.formData.deductionCouponInfoList.push(this.editCouponInfo);
    },
    SelectRewardCoupon(data) {

      if (!data || !data.returnItem) {
        this.$message.error("请选择券");
        return;
      }
      console.log("选择奖励券信息：", data.returnItem);
      var couponInfo = data.returnItem;
      if (this.formData.rewardCouponInfoList == null) {
        this.formData.rewardCouponInfoList = [];
      }
      if (this.formData.rewardCouponInfoList.some(item => item.ruleID == couponInfo.ID)) {
        this.$message.error("该券已添加，请勿重复选择");
        return;
      }
      this.showSelectRewardCoupon = false;

      this.editCouponInfo = {
        ruleNo: couponInfo.RuleNo,
        putID: "",
        ruleID: couponInfo.ID, //券模板ID
        couponName: couponInfo.Name,
        storeCount: couponInfo.StoreCount,
        storeOverCount: couponInfo.StoreOverCount,
        subName: couponInfo.Subtitle,
        typeName: couponInfo.TypeName,
        type: couponInfo.Type,
        couponYXQ: couponInfo.YXQ,
        hasPwdForVerify: couponInfo.IsPwdForVerify,
        putInCount: "",
        remainCount: "",
        mallOrShopName: couponInfo.MallOrShopName,
        rewardCount: 0,
        sendCount: 1
      };
      console.log("整理券信息：", this.editCouponInfo);
      this.formData.rewardCouponInfoList.push(this.editCouponInfo);
    },
    logPaginationFunc(e) {
      this.selectStoredCardTable.pageIndex = e.page;
      this.selectStoredCardTable.pageSize = e.limit;
      this.selectStoredCardTable.listLoading = true;
      this.getStoredCardList();
    },
    getStoredCardList(index) {
      if (index) {
        this.selectStoredCardTable.pageIndex = index;
        this.selectStoredCardTable.listLoading = true;
      }
      GetStoredCardList({
        status: 1,
        pageIndex: this.selectStoredCardTable.pageIndex,
        pageSize: this.selectStoredCardTable.pageSize
      }).then(response => {
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          this.selectStoredCardTable.listLoading = false;
          this.selectStoredCardTableData = [];
          response.d.data.data.forEach(item => {
            item.selected = false;
            this.selectStoredCardTableData.push(item);
          });
          this.selectStoredCardTable.total = response.d.data.totalCount;
          this.dialogSelectTableVisible = true;
          this.dialogAddCategoryVisible = false;
        }
      });
    },
    confirmSelection() {
      if (this.selectStoredCardRow == null) {
        this.$message.error("请选择奖励提货卡");
        return;
      }

      if (this.formData.rewardCardInfoList == null || this.formData.rewardCardInfoList.length === 0) {
        this.formData.rewardCardInfoList = [];
      } else {
        if (this.formData.rewardCardInfoList.some(item => item.id == this.selectStoredCardRow.id)) {
          this.$message.error("该提货卡已添加，请勿重复选择");
          return;
        }
      }
      var model = {
        cardActID: this.selectStoredCardRow.id,
        cardActNo: this.selectStoredCardRow.cardActivityNo,
        cardActName: this.selectStoredCardRow.cardName,
        cardProductID: this.selectStoredCardRow.cardProductID,
        productBinID: this.selectStoredCardRow.productBinID
      };
      this.formData.rewardCardInfoList.push(model);

      this.showSelectRewardStoredCard = false;
      this.selectStoredCardRow = null;
    },
    cancelSelection() {
      this.showSelectRewardStoredCard = false;
    },
    gotoDetail(id) {
      if (id) {
        window.open(
          `${process.env.VUE_APP_LOCAL}a/custom/xinghe/czk/storedCardDetail?mallid=${this.mallId}&id=${id}`
        );
      }
    },
  }
};
</script>

<style lang="scss" scoped></style>