<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1 style="font-size: 18px">{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="form" :model="formData" label-width="150px" :rules="rules">
          <div class="portlet-title">提货卡基础管理</div>

          <el-form-item label="顶部轮播文案配置：" label-width="170px" prop="topCarouselConfigStr" style="width: 800px">
            <el-input v-model="formData.topCarouselConfigStr" placeholder="提示：多条文案请使用&符号分割" type="text" maxlength="200"
              show-word-limit></el-input>
          </el-form-item>

          <el-form-item label="转赠时效全局配置：" label-width="170px" prop="transferValidity" style="width: 800px">
            <el-input type="number" min="0" minlength="1" v-model="formData.transferValidity"
              placeholder="请输入提货卡转赠时效"></el-input>
          </el-form-item>

          <el-form-item label="活动名称：" label-width="170px" prop="activityTitle" style="width: 800px">
            <el-input v-model="formData.activityTitle" placeholder="例如：充800送1000元" type="text" maxlength="40"
              show-word-limit></el-input>
          </el-form-item>

          <el-form-item label="充值类型：" label-width="170px" prop="rechargeType" style="width: 800px">
            <el-select v-model="formData.rechargeType" clearable placeholder="请选择充值类型" style="width: 100%"
              @change="changeRechargeType">
              <el-option v-for="item in rechargeTypes" :key="item.value" :label="item.label" :value="item.value">
              </el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="" label-width="170px">
            <el-button type="primary" size="small" icon="el-icon-plus" @click="addRechargeAmountList()">添加充值配置</el-button>
          </el-form-item>
          <el-form-item label="" label-width="170px" prop="rechargeAmountConfig" style="width: 1000px">
            <el-table :data="formData.rechargeAmountConfig" style="width: 100%">
              <el-table-column prop="" label="编号">
                <template slot-scope="{ $index }">
                  {{ $index + 1 }}
                </template>
              </el-table-column>
              <el-table-column prop="salesAmount" label="售价(元)"> </el-table-column>
              <el-table-column prop="displayAmount" label="提货卡面值(元)" v-if="formData.rechargeType == 1"> </el-table-column>
              <el-table-column prop="expansionAmount" label="赠金(元)" v-if="formData.rechargeType == 2"> </el-table-column>
              <el-table-column prop="hasPointDeduction" label="支持优惠">
                <template slot-scope="{ row }">
                  <span>{{ row.hasPointDeduction ? '积分优惠' : '' }}</span>
                  <span v-if="row.hasPointDeduction"> <br /> </span>
                  <span>{{ row.hasCouponDeduction ? '券优惠' : '' }}</span>
                </template>
              </el-table-column>

              <el-table-column prop="IDNum" label="位置顺序">
                <template slot-scope="{ $index }">
                  <el-button type="primary" icon="el-icon-top" circle :disabled="$index == 0"
                    @click="moveUpFuncItem($index, formData.rechargeAmountConfig)"></el-button>
                  <el-button type="primary" icon="el-icon-bottom" circle
                    :disabled="$index == formData.rechargeAmountConfig.length - 1"
                    @click="moveDownFuncItem($index, formData.rechargeAmountConfig)"></el-button>
                </template>
              </el-table-column>
              <el-table-column label="操作" width="120">
                <template slot-scope="{ row, $index }">
                  <el-button type="text" size="small" @click="editRechargeAmountItem(row, $index)">编辑</el-button>
                  <el-button type="text" size="small"
                    @click="formData.rechargeAmountConfig.splice($index, 1)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>

          <el-form-item label="适用商家：" label-width="170px">
            <el-link @click="selectShop.dialogVisible = true" type="primary">已选择{{
              selectShop.SelectShop.length
            }}家商户，点击修改
            </el-link>
          </el-form-item>

          <el-form-item label="客服电话配置：" label-width="170px" prop="serviceTel" style="width: 800px">
            <el-input v-model="formData.serviceTel" placeholder="请输入客服电话" type="text" maxlength="200"
              show-word-limit></el-input>
          </el-form-item>

          <el-form-item label="提货卡使用规则：" label-width="170px" prop="usageRules">
            <quill-editor id="ydg01" ref="text" v-model="formData.usageRules" class="myQuillEditor wd-800 hg-300" />
          </el-form-item>

          <el-form-item label="卡详情底部文案：" label-width="170px" prop="bottomTip" style="width: 800px">
            <el-input v-model="formData.bottomTip" placeholder="请输入卡详情底部文案" type="text" maxlength="200"
              show-word-limit></el-input>
          </el-form-item>

          <el-form-item label="电子卡包协议说明：" label-width="170px" prop="agreementDescription">
            <quill-editor id="ydg02" ref="text" v-model="formData.agreementDescription" class="myQuillEditor wd-800" />
          </el-form-item>


          <el-form-item label="支付顺序说明：" label-width="170px" prop="paymentOrderDescription">
            <quill-editor id="ydg03" ref="text" v-model="formData.paymentOrderDescription" class="myQuillEditor wd-800" />
          </el-form-item>

          <el-form-item label="卡包支付说明：" label-width="170px" prop="paymentDescription">
            <quill-editor id="ydg04" ref="text" v-model="formData.paymentDescription" class="myQuillEditor wd-800" />
          </el-form-item>

          <el-form-item label="绑卡指引配置：" label-width="170px" prop="cardBindingGuide">
            <quill-editor id="ydg05" ref="text" v-model="formData.cardBindingGuide" class="myQuillEditor wd-800" />
          </el-form-item>


          <el-form-item label="首页底部广告图设置：" label-width="170px">
            <el-button type="primary" size="small" icon="el-icon-plus"
              @click="addImageList('openCardImageList')">添加图片</el-button>
          </el-form-item>
          <el-form-item label="" label-width="170px" prop="openCardImageList" style="width: 1000px">
            <el-table :data="formData.openCardImageList" style="width: 100%">
              <el-table-column prop="" label="编号">
                <template slot-scope="{ $index }">
                  {{ $index + 1 }}
                </template>
              </el-table-column>
              <el-table-column prop="title" label="标题"> </el-table-column>
              <el-table-column prop="image" label="缩略图">
                <template slot-scope="{ row }">
                  <el-image width="100" height="100" :src="formatImgUrl(row.image, 100, 100)">
                  </el-image>
                </template>
              </el-table-column>
              <el-table-column prop="IDNum" label="位置顺序">
                <template slot-scope="{ $index }">
                  <el-button type="primary" icon="el-icon-top" circle :disabled="$index == 0"
                    @click="moveUpFuncItem($index, formData.openCardImageList)"></el-button>
                  <el-button type="primary" icon="el-icon-bottom" circle
                    :disabled="$index == formData.openCardImageList.length - 1"
                    @click="moveDownFuncItem($index, formData.openCardImageList)"></el-button>
                </template>
              </el-table-column>
              <el-table-column prop="url" label="打开内容" width="180"> </el-table-column>
              <el-table-column label="操作" width="120">
                <template slot-scope="{ row, $index }">
                  <el-button type="text" size="small"
                    @click="editImageItem(row, $index, 'openCardImageList')">编辑</el-button>
                  <el-button type="text" size="small" @click="formData.openCardImageList.splice($index, 1)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>

          <el-form-item label="首页头部广告图设置：" label-width="170px">
            <el-button type="primary" size="small" icon="el-icon-plus"
              @click="addImageList('rechargeAdImageList')">添加图片</el-button>
          </el-form-item>
          <el-form-item label="" label-width="170px" prop="rechargeAdImageList" style="width: 1000px">
            <el-table :data="formData.rechargeAdImageList" style="width: 100%">
              <el-table-column prop="" label="编号">
                <template slot-scope="{ $index }">
                  {{ $index + 1 }}
                </template>
              </el-table-column>
              <el-table-column prop="title" label="标题"> </el-table-column>
              <el-table-column prop="image" label="缩略图">
                <template slot-scope="{ row }">
                  <el-image width="100" height="100" :src="formatImgUrl(row.image, 100, 100)">
                  </el-image>
                </template>
              </el-table-column>
              <el-table-column prop="IDNum" label="位置顺序">
                <template slot-scope="{ $index }">
                  <el-button type="primary" icon="el-icon-top" circle :disabled="$index == 0"
                    @click="moveUpFuncItem($index, formData.rechargeAdImageList)"></el-button>
                  <el-button type="primary" icon="el-icon-bottom" circle
                    :disabled="$index == formData.rechargeAdImageList.length - 1"
                    @click="moveDownFuncItem($index, formData.rechargeAdImageList)"></el-button>
                </template>
              </el-table-column>
              <el-table-column prop="url" label="打开内容" width="180"> </el-table-column>
              <el-table-column label="操作" width="120">
                <template slot-scope="{ row, $index }">
                  <el-button type="text" size="small"
                    @click="editImageItem(row, $index, 'rechargeAdImageList')">编辑</el-button>
                  <el-button type="text" size="small"
                    @click="formData.rechargeAdImageList.splice($index, 1)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>

          <el-form-item label="支付成功页广告图：" label-width="170px">
            <el-button type="primary" size="small" icon="el-icon-plus"
              @click="addImageList('successAdImageList')">添加图片</el-button>
          </el-form-item>
          <el-form-item label="" label-width="170px" prop="successAdImageList" style="width: 1000px">
            <el-table :data="formData.successAdImageList" style="width: 100%">
              <el-table-column prop="" label="编号">
                <template slot-scope="{ $index }">
                  {{ $index + 1 }}
                </template>
              </el-table-column>
              <el-table-column prop="title" label="标题"> </el-table-column>
              <el-table-column prop="image" label="缩略图">
                <template slot-scope="{ row }">
                  <el-image width="100" height="100" :src="formatImgUrl(row.image, 100, 100)">
                  </el-image>
                </template>
              </el-table-column>
              <el-table-column prop="IDNum" label="位置顺序">
                <template slot-scope="{ $index }">
                  <el-button type="primary" icon="el-icon-top" circle :disabled="$index == 0"
                    @click="moveUpFuncItem($index, formData.successAdImageList)"></el-button>
                  <el-button type="primary" icon="el-icon-bottom" circle
                    :disabled="$index == formData.successAdImageList.length - 1"
                    @click="moveDownFuncItem($index, formData.successAdImageList)"></el-button>
                </template>
              </el-table-column>
              <el-table-column prop="url" label="打开内容" width="180"> </el-table-column>
              <el-table-column label="操作" width="120">
                <template slot-scope="{ row, $index }">
                  <el-button type="text" size="small"
                    @click="editImageItem(row, $index, 'successAdImageList')">编辑</el-button>
                  <el-button type="text" size="small"
                    @click="formData.successAdImageList.splice($index, 1)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>


        </el-form>

        <el-divider></el-divider>
        <div class="top20">
          <el-button type="primary" @click="saveConfig()" size="medium" class="wd-80">保 存</el-button>
          <el-button @click="$router.go(-1)" size="medium" class="wd-80">取消</el-button>
        </div>
      </div>
    </div>

    <el-dialog :visible.sync="dialogAddCategoryVisible" title="编辑图片" v-if="dialogAddCategoryVisible">
      <el-form :model="editItemModel" v-loading="confirmEditItemLoading" label-position="right" label-width="180px"
        ref="editItemModel" :rules="editItemRules">
        <el-form-item label="标题：" prop="title" style="width: 85%">
          <el-input v-model="editItemModel.title"></el-input>
        </el-form-item>

        <el-form-item label="Icon：" prop="image">
          <custom-upload :height="editItemModel.height" :width="editItemModel.width" :check="false" :ShowSty="{
            width: editItemModel.width,
            height: editItemModel.height
          }" fKey="image" v-model="editItemModel"></custom-upload>
          <span class="el-upload__tip"
            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传图片宽高尺寸为{{
              editItemModel.width }}*{{ editItemModel.height }}PX的图片</span>
        </el-form-item>

        <el-form-item label="打开内容：" prop="sysID">
          <custom-system ref="editSys" :sysId="editItemModel.sysID" v-model="editItemModel.sysID"></custom-system>
        </el-form-item>

        <el-form-item>
          <el-button type="primary" size="small" @click="saveEdit()">保存</el-button>
          <el-button size="small" @click="cancelEdit()">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>



    <el-dialog :visible.sync="dialogAddRechargeAmountVisible" title="编辑充值配置" v-if="dialogAddRechargeAmountVisible">
      <el-form :model="editRechargeAmountModel" v-loading="confirmEditItemLoading" label-position="right"
        label-width="180px" ref="editRechargeAmountModel" :rules="editRechargeRules">

        <el-form-item label="支付金额：" prop="salesAmount" style="width: 85%">
          <el-input type="number" min="0" minlength="1" v-model="editRechargeAmountModel.salesAmount"
            placeholder="请输入充值支付金额"></el-input>
        </el-form-item>

        <el-form-item label="充值金额：" prop="displayAmount" style="width: 85%" v-if="formData.rechargeType == 1">
          <el-input type="number" min="0" minlength="1" v-model="editRechargeAmountModel.displayAmount"
            placeholder="请输入充值实际到账金额"></el-input>
        </el-form-item>

        <el-form-item label="赠金：" prop="expansionAmount" style="width: 85%" v-if="formData.rechargeType == 2">
          <el-input type="number" min="0" minlength="1" v-model="editRechargeAmountModel.expansionAmount"
            placeholder="请输入充值赠送金额"></el-input>
        </el-form-item>


        <el-form-item label="可用积分抵扣：" prop="hasPointDeduction" style="width:85%">
          <el-switch v-model="editRechargeAmountModel.hasPointDeduction"></el-switch>
        </el-form-item>
        <el-form-item label="积分金额抵扣比率：" v-if="editRechargeAmountModel.hasPointDeduction" prop="deductionBonus"
          style="width:85%;">
          <div style="display: flex; align-items: center;">
            <span style="padding-right: 10px;">每</span>
            <el-input type="number" min="0" minlength="1" style="width: 200px;"
              v-model="editRechargeAmountModel.deductionBonus" placeholder="请输入最小积分值"></el-input><span
              style="padding-left: 10px;padding-right: 10px;">积分可抵扣</span>
            <el-input type="number" min="0" minlength="1" style="width: 200px;"
              v-model="editRechargeAmountModel.deductionAmount" placeholder="请输入最小金额"></el-input><span
              style="padding-left: 10px;">元</span>
          </div>
          <span class="el-upload__tip"
            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">请输入最小抵现积分值和最小可抵扣的金额</span>
        </el-form-item>
        <el-form-item label="最大优惠上限：" v-if="editRechargeAmountModel.hasPointDeduction" prop="deductionMaxAmount"
          style="width:85%;">
          <el-input type="number" min="0" max="9999" v-model="editRechargeAmountModel.deductionMaxAmount"
            placeholder="请输入最大优惠金额"></el-input>
        </el-form-item>

        <el-form-item label="可用券抵扣：" prop="hasCouponDeduction" style="width:85%">
          <el-switch v-model="editRechargeAmountModel.hasCouponDeduction"></el-switch>
        </el-form-item>
        <!-- 当可用券抵扣时配置 -->
        <el-form-item label="抵扣券列表：" v-if="editRechargeAmountModel.hasCouponDeduction" prop="deductionCouponInfoList"
          style="width:85%">
          <el-button size="small" icon="el-icon-plus" @click="showSelectCouponView()" type="primary">选择券</el-button>
        </el-form-item>
        <el-form-item prop="deductionCouponInfoList" v-if="editRechargeAmountModel.hasCouponDeduction"
          style="width: 85%;">
          <el-table :data="editRechargeAmountModel.deductionCouponInfoList" class="list-table" stripe>
            <el-table-column prop="typeName" label="种类" width="150"></el-table-column>
            <el-table-column prop="ruleNo" label="券编号" width="180"></el-table-column>
            <el-table-column prop="couponName" label="券名称" min-width="160"></el-table-column>
            <el-table-column prop="" label="操作" width="80" fixed="right">
              <template slot-scope="{ $index }">
                <el-button type="text" size="small"
                  @click="editRechargeAmountModel.deductionCouponInfoList.splice($index, 1)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>


        <el-form-item>
          <el-button type="primary" size="small" @click="saveRechargeEdit()">保存</el-button>
          <el-button size="small" @click="cancelRechargeEdit()">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>


    <select-shop @OK="SelectShopOk" v-model="selectShop"></select-shop>


    <el-dialog width="80%" height="800px" title="选择券" :visible.sync="showSelectCoupon" append-to-body>
      <coupon :obj="objConfig" :height="'600px'" @getSelectCoupon="SelectCoupon"> </coupon>
    </el-dialog>

  </div>
</template>
  
<script>
import QuillEditor from "@/components/QuillEditor";
import { mapGetters } from "vuex";
import customUpload from "@/components/customUpload";
import customSystem from "@/components/custom-system";
import { formatImgUrl } from "@/utils";
import selectShop from "@/components/selectShop";
import coupon from "@/components/Coupon";

import { GetStoredCardConfigByMallID, SaveStoredCardConfig } from "@/api/xingheCZK-api";

export default {
  components: {
    QuillEditor,
    customUpload,
    customSystem,
    selectShop,
    coupon
  },
  data() {
    return {
      rules: {},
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
      rechargeTypes: [
        {
          value: 1,
          label: "优惠价充值"
        },
        {
          value: 2,
          label: "充值送赠金"
        }
      ],
      formData: {
        id: 0,
        activityTitle:"",
        openCardImageList: [],
        rechargeAdImageList: [],
        topCarouselConfig: [],
        topCarouselConfigStr: '',
        transferValidity: null,
        serviceTel: '',
        shopInfoList: [],
        usageRules: '',
        bottomTip: '',
        agreementDescription: '',
        rechargeType: null,
        rechargeAmountConfig: [],
        successAdImageList: [],
        paymentOrderDescription: '',
        paymentDescription: '',
        cardBindingGuide: ''
      },
      dialogAddRechargeAmountVisible: false,
      editRechargeAmountModel: {
        itemId: 0,
        displayAmount: "",
        expansionAmount: "",
        salesAmount: "",
        hasCouponDeduction: false,
        hasPointDeduction: false,
        deductionBonus: null,
        deductionAmount: "",
        deductionMaxAmount: "",
        pointDeductionModelList: [],
        deductionCouponInfoList: [],
      },

      dialogAddCategoryVisible: false,
      editItemModel: {
        itemId: 0,
        title: "",
        image: "",
        url: "",
        sysID: ""
      },
      confirmEditItemLoading: false,
      rules: {
        transferValidity: [{ required: true, message: "请输入转赠时效", trigger: "blur" }],
      },
      editItemRules: {
        title: [{ required: true, message: "请输入标题", trigger: "blur" }],
        image: [{ required: true, message: "请选择图片", trigger: "blur" }]
      },
      editRechargeRules: {
        displayAmount: [{ required: true, message: "请输入充值实际到账金额", trigger: "blur" }],
        expansionAmount: [{ required: true, message: "请输入充值赠送金额", trigger: "blur" }],
        salesAmount: [{ required: true, message: "请输入充值支付金额", trigger: "blur" }],
        deductionBonus: [{ required: true, message: "请输入最小抵扣积分值", trigger: "blur" }],
        deductionAmount: [{ required: true, message: "请输入最小抵扣金额", trigger: "blur" }],
        deductionMaxAmount: [{ required: true, message: "请输入最大抵扣金额", trigger: "blur" }]
      },
      options: []
    };
  },
  watch: {
    'editRechargeAmountModel.deductionMaxAmount'(value) {
      if (value !== null && value !== '') {
        const numericValue = Number(value);
        if (numericValue > 9999) {
          this.editRechargeAmountModel.deductionMaxAmount = '9999';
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
    this.getConfig();
  },
  methods: {
    changeRechargeType(e) {
      this.formData.rechargeAmountConfig = [];
      // this.categoryList.forEach(element => {
      //   if (element.categoryID == e) {
      //     this.formData.cID = element.categoryID;
      //     this.formData.cTitle = element.title;
      //   }
      // });
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    addRechargeAmountList() {
      this.editRechargeAmountModel = {
        itemId: "",
        displayAmount: "",
        expansionAmount: "",
        salesAmount: "",
        hasCouponDeduction: false,
        hasPointDeduction: false,
        deductionBonus: null,
        deductionAmount: "",
        deductionMaxAmount: "",
        pointDeductionModelList: [],
        deductionCouponInfoList: []
      };
      debugger;
      this.dialogAddRechargeAmountVisible = true;
    },
    editRechargeAmountItem(row, index) {
      this.editRechargeAmountModel = row;
      this.editRechargeAmountModel.update = true;
      this.editRechargeAmountModel.index = index;
      this.dialogAddRechargeAmountVisible = true;
    },
    cancelRechargeEdit() {
      this.dialogAddRechargeAmountVisible = false;
    },
    saveRechargeEdit() {
      this.$refs.editRechargeAmountModel.validate(valid => {
        if (valid) {
          debugger;
          if (this.editRechargeAmountModel.hasPointDeduction) {
            var bonus = this.editRechargeAmountModel.deductionBonus,
              amount = this.editRechargeAmountModel.deductionAmount,
              maxAmount = this.editRechargeAmountModel.deductionMaxAmount,
              e, t;
            if (bonus === null || bonus === "" || bonus === 0) {
              this.$message.error("积分不可为空，且必须大于0");
              return;
            }
            if (amount === null || amount === "" || amount === 0) {
              this.$message.error("抵扣金额不可为空，且必须大于0");
              return;
            }
            if (maxAmount === null || maxAmount === "" || maxAmount === 0) {
              this.$message.error("抵扣上限不可为空，且必须大于0");
              return;
            }
            if (maxAmount < amount) {
              this.$message.error("抵扣上限不可小于抵扣金额");
              return;
            }
            e = Math.floor(maxAmount / amount);
            t = 0;
            this.editRechargeAmountModel.pointDeductionModelList = [];
            for (t = 0; t < e; t++) {
              var pointDeduction = { bonus: bonus * (t + 1), amount: Number((amount * (t + 1)).toFixed(2)) };
              this.editRechargeAmountModel.pointDeductionModelList.push(pointDeduction);
            }
          }

          if (this.editRechargeAmountModel.hasCouponDeduction) {
            if (this.editRechargeAmountModel.deductionCouponInfoList == null || this.editRechargeAmountModel.deductionCouponInfoList.length == 0) {
              this.$message.error("请选择优惠券");
              return;
            }
          }

          var sAmount = Number(this.editRechargeAmountModel.salesAmount);
          var eAmount = Number(this.editRechargeAmountModel.expansionAmount);
          var dAmount = Number(this.editRechargeAmountModel.displayAmount);
          var itemModel = {
            //赠金，计算好面值
            displayAmount: this.formData.rechargeType == 2 ? Number((sAmount + eAmount).toFixed(2)) : dAmount,
            expansionAmount: this.formData.rechargeType == 2 ? eAmount : 0,
            salesAmount: sAmount,
            hasPointDeduction: this.editRechargeAmountModel.hasPointDeduction,
            hasCouponDeduction: this.editRechargeAmountModel.hasCouponDeduction,
            deductionBonus: this.editRechargeAmountModel.deductionBonus,
            deductionAmount: this.editRechargeAmountModel.deductionAmount,
            deductionMaxAmount: this.editRechargeAmountModel.deductionMaxAmount,
            pointDeductionModelList: this.editRechargeAmountModel.pointDeductionModelList,
            deductionCouponInfoList: this.editRechargeAmountModel.deductionCouponInfoList
          };
          if (itemModel.displayAmount > 5000) {
            this.$message.error("充值金额请勿超过5000元");
            this.editRechargeAmountModel.displayAmount = "";
            return;
          }
          if (!this.editRechargeAmountModel.update) {
            this.formData.rechargeAmountConfig.push(itemModel);
          } else {
            this.formData.rechargeAmountConfig.forEach((item, index) => {
              if (index == this.editRechargeAmountModel.index) {
                item.displayAmount = itemModel.displayAmount;
                item.expansionAmount = itemModel.expansionAmount;
                item.salesAmount = itemModel.salesAmount;
                item.hasPointDeduction = itemModel.hasPointDeduction;
                item.hasCouponDeduction = itemModel.hasCouponDeduction;
                item.deductionBonus = itemModel.deductionBonus;
                item.deductionAmount = itemModel.deductionAmount;
                item.deductionMaxAmount = itemModel.deductionMaxAmount;
                item.pointDeductionModelList = itemModel.pointDeductionModelList;
                item.deductionCouponInfoList = itemModel.deductionCouponInfoList;
              }
            });
          }
          this.dialogAddRechargeAmountVisible = false;
        }
      });
    },
    addImageList(typeStr) {
      if (typeStr == "openCardImageList" && this.formData.openCardImageList != null && this.formData.openCardImageList.length >= 1) {
        // this.$message.error("开卡广告图请不要超过三个");
        this.$message.error("首页底部广告图请不要超过一个");
        return;
      } else if (typeStr == "rechargeAdImageList" && this.formData.rechargeAdImageList != null && this.formData.rechargeAdImageList.length >= 1) {
        // this.$message.error("充值广告图请不要超过一个");
        this.$message.error("首页头部广告图请不要超过一个");
        return;
      }
      this.editItemModel = {
        type: typeStr,
        itemId: "",
        title: "",
        image: "",
        url: "",
        sysID: ""
      };
      if (typeStr == "openCardImageList") {
        if (this.formData.openCardImageList == null || this.formData.openCardImageList.length == 0) {
          this.editItemModel.width = 692;
          this.editItemModel.height = 173;
        } else {
          this.editItemModel.width = 168;
          this.editItemModel.height = 72;
        }
      } else if (typeStr == "rechargeAdImageList") {
        this.editItemModel.width = 690;
        this.editItemModel.height = 133;
      } else if (typeStr == "successAdImageList") {
        this.editItemModel.width = 343;
        this.editItemModel.height = 145;
      }

      this.dialogAddCategoryVisible = true;
    },
    editImageItem(row, index, typeStr) {
      this.editItemModel = row;
      this.editItemModel.update = true;
      this.editItemModel.index = index;
      this.editItemModel.type = typeStr;
      this.dialogAddCategoryVisible = true;

      if (typeStr == "openCardImageList") {
        if (index == 0) {
          this.editItemModel.width = 692;
          this.editItemModel.height = 173;
        } else {
          this.editItemModel.width = 168;
          this.editItemModel.height = 72;
        }
      } else if (typeStr == "rechargeAdImageList") {
        this.editItemModel.width = 690;
        this.editItemModel.height = 133;
      } else if (typeStr == "successAdImageList") {
        this.editItemModel.width = 343;
        this.editItemModel.height = 145;
      }
    },
    //排序-上
    moveUpFuncItem(index, modelList) {
      modelList[index] = modelList.splice(index - 1, 1, modelList[index])[0];
    },
    //排序-下
    moveDownFuncItem(index, modelList) {
      modelList[index] = modelList.splice(index + 1, 1, modelList[index])[0];
    },
    cancelEdit() {
      this.dialogAddCategoryVisible = false;
    },
    async saveEdit() {
      var sysData = await this.$refs.editSys.getSysfunctionData();
      this.$refs.editItemModel.validate(valid => {
        debugger
        if (valid) {
          var itemModel = {
            itemId: "",
            title: this.editItemModel.title,
            url: sysData.Url,
            sysID: sysData.SysId,
            image: this.editItemModel.image
          };
          if (this.editItemModel.type == "openCardImageList") {

            if (!this.editItemModel.update) {
              this.formData.openCardImageList.push(itemModel);
            } else {
              this.formData.openCardImageList.forEach((item, index) => {
                if (index == this.editItemModel.index) {
                  item.title = itemModel.title;
                  item.url = itemModel.url;
                  item.sysID = itemModel.sysID;
                  item.image = itemModel.image;
                }
              });
            }
          } else if (this.editItemModel.type == "rechargeAdImageList") {

            if (!this.editItemModel.update) {
              this.formData.rechargeAdImageList.push(itemModel);
            } else {
              this.formData.rechargeAdImageList.forEach((item, index) => {
                if (index == this.editItemModel.index) {
                  item.title = itemModel.title;
                  item.url = itemModel.url;
                  item.sysID = itemModel.sysID;
                  item.image = itemModel.image;
                }
              });
            }
          } else if (this.editItemModel.type == "successAdImageList") {

            if (!this.editItemModel.update) {
              this.formData.successAdImageList.push(itemModel);
            } else {
              this.formData.successAdImageList.forEach((item, index) => {
                if (index == this.editItemModel.index) {
                  item.title = itemModel.title;
                  item.url = itemModel.url;
                  item.sysID = itemModel.sysID;
                  item.image = itemModel.image;
                }
              });
            }
          }

          this.dialogAddCategoryVisible = false;
        }
      });
    },

    saveConfig() {
      //   this.$refs.form.validate(valid => {
      //     if (valid) {
      debugger;
      this.formData.MallID = this.mallId;
      if (this.formData.topCarouselConfigStr != null && this.formData.topCarouselConfigStr.length > 0) {
        this.formData.topCarouselConfig = this.formData.topCarouselConfigStr.split("&");
      }
      SaveStoredCardConfig(this.formData).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.$message.success("保存成功");
            this.getConfig();
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
      //     } else {
      //       return false;
      //     }
      //   });
    },
    getConfig() {
      var self = this;
      GetStoredCardConfigByMallID({}).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            self.formData = _.cloneDeep(res.d.data);
            if (self.formData.shopInfoList != null) {
              self.selectShop = {
                dialogVisible: false,
                SelectShop: self.createSelectShopId(self.formData.shopInfoList)
              };
            }
            // if (self.formData.deductionCouponInfoList != null) {
            //   self.couponInfoList = [];
            //   self.couponInfoList.push(self.formData.deductionCouponInfoList);
            // }
          }
        } else {
          self.$message.error(res.e);
        }
      });
    },
    //商户 相关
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
      debugger
      this.formData.shopInfoList = [];
      this.selectShop.SelectShop.forEach(x => {
        this.formData.shopInfoList.push(x);
      });

      // if (this.formData.status != 1) {
      // } else {
      //   this.selectShop = {
      //     dialogVisible: false,
      //     SelectShop: this.createSelectShopId(this.formData.shopInfoList)
      //   };
      // }
    },
    //券 相关
    showSelectCouponView() {
      this.showSelectCoupon = true;
    },
    removeHandle(index) {
      this.couponInfoList.splice(index, 1);
    },
    SelectCoupon(data) {

      if (!data || !data.returnItem) {
        this.$message.error("请选择券");
        return;
      }
      console.log("选择券信息：", data.returnItem);
      var couponInfo = data.returnItem;
      if (this.editRechargeAmountModel.deductionCouponInfoList == null) {
        this.editRechargeAmountModel.deductionCouponInfoList = [];
      }
      if (this.editRechargeAmountModel.deductionCouponInfoList.some(item => item.ruleID == couponInfo.ID)) {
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
      this.editRechargeAmountModel.deductionCouponInfoList.push(this.editCouponInfo);
    },
  },
  created() {
    // this.getConfig()
  }
};
</script>
  
<style scoped>
.mg-search-box {
  margin-left: 60px;
  width: 67%;
}

.status {
  font-size: 28px;
  position: relative;
  top: 5px;
}

.status2 {
  color: rgb(255, 0, 0);
}

.status1 {
  color: rgb(132, 135, 138);
}

.status1 {
  color: #00fb00;
}

.statusfalse {
  color: red;
}

.top20 {
  margin-top: 20px;
  margin-left: 170px;
  margin-bottom: 20px;
}

.portlet-title {
  margin-bottom: 10px;
  padding: 0 10px;
  background: #eee;
  color: #666;
  font-size: 16px;
  line-height: 40px;
}
</style>