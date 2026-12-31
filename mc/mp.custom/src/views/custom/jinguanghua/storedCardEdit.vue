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
          <el-form-item label="储值卡名称：" prop="cardName" style="width: 700px">
            <el-input v-model="formData.cardName" placeholder="例如：800购1000元" type="text" maxlength="20"
              show-word-limit></el-input>
          </el-form-item>

          <el-form-item label="储值卡面额(元)：" prop="displayAmount" style="width: 700px">
            <el-input type="number" @input="limitInput($event, 'displayAmount')" v-model="formData.displayAmount"
              placeholder="请输入面值金额(元)"></el-input>
          </el-form-item>

          <el-form-item label="市场价(元)：" prop="marketPrice" style="width: 700px">
            <el-input type="number" @input="limitInput($event, 'marketPrice')" v-model="formData.marketPrice"
              placeholder="请输入市场价(元)"></el-input>
          </el-form-item>

          <el-form-item label="储值卡类型：" prop="cardType" style="width: 700px">
            <el-select v-model="formData.cardType" clearable placeholder="请选择储值卡类型" style="width: 100%"
              @change="changeCardType" :disabled="formData.status != null">
              <el-option v-for="item in cardTypes" :key="item.value" :label="item.label" :value="item.value">
              </el-option>
            </el-select>
          </el-form-item>

          <el-form-item :label="cardTypeDes + '：'" prop="salesAmount" style="width: 700px">
            <el-input type="number" @input="limitInput($event, 'salesAmount')" v-model="formData.salesAmount"
              :placeholder="cardTypeDes"></el-input>
          </el-form-item>

          <el-form-item label="是否开启会员优惠价：" :disabled="formData.status != null" label-width="170px" prop="hasForVIP"
            class="wd-600">
            <el-switch v-model="formData.hasForVIP"></el-switch>
            <span style="padding-left: 20px; color: gray;">开启后不同会员等级可享受专属优惠价</span>
          </el-form-item>

          <el-form-item label="会员优惠价：" label-width="170px"
            v-if="formData.hasForVIP && formData.cardLevelAmountList.length !== 0">
            <el-table :data="formData.cardLevelAmountList" border style="width: 342px;">
              <el-table-column prop="title" label="会员卡级" width="150px" show-overflow-tooltip>
                <template slot-scope="{ row }">
                  <span style="color:#F56C6C">* </span>
                  <span>{{ " " + row.title }}</span>
                  <!-- <el-checkbox :label="row.title" :key="row.cardCode" v-model="row.hasSelect" :disabled="formData.status != null">{{ row.title
                  }}</el-checkbox> -->
                </template>
              </el-table-column>
              <el-table-column prop="amount" label="专享优惠价" width="190px" show-overflow-tooltip>
                <template slot-scope="{ row }">
                  <el-input v-model="row.amount" @input="limitCardAmountInput($event, row.cardLevel)" style="width:120px"
                    type="Number"></el-input>
                  <!-- <el-input v-else disabled style="width:70px" type="Number"></el-input> -->
                  <span>{{ " " + cardTypeUnit }}</span>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>


          <!-- v-if="formData.cardType == 1" -->
          <el-form-item label="适用商家：" label-width="170px">
            <el-link @click="selectShop.dialogVisible = true" type="primary">已选择{{
              selectShop.SelectShop.length
            }}家商户，点击修改
            </el-link>
          </el-form-item>


          <el-form-item label="有效期：" prop="useStartTime">
            <custom-date-time ref="custombeginEnd" v-model="formData" beginKey="useStartTime" endKey="useEndTime"
              cType="daterange"></custom-date-time>
          </el-form-item>

          <el-form-item label="购买有效期：" prop="startTime">
            <custom-date-time ref="custombeginEnd" v-model="formData" beginKey="startTime"
              endKey="endTime"></custom-date-time>
          </el-form-item>

          <el-form-item label="总库存：" prop="storeCount" style="width: 700px">
            <el-input type="number" min="0" minlength="1" v-model="formData.storeCount"
              placeholder="请输入储值卡总库存"></el-input>
          </el-form-item>

          <el-form-item label="已售数量：" prop="salesCount" style="width: 700px">
            <span>{{ formData.salesCount }}</span>
          </el-form-item>

          <el-form-item label="每人限购：" prop="limitCount" style="width: 700px">
            <el-input type="number" min="0" minlength="1" v-model="formData.limitCount"
              placeholder="请输入单用户最多可购买储值卡张数"></el-input>
          </el-form-item>

          <el-form-item label="储值卡分类：" prop="cID" style="width: 700px">
            <el-select v-model="formData.cID" clearable placeholder="请选择储值卡分类" style="width: 100%" @change="changeConfig">
              <el-option v-for="item in categoryList" :key="item.categoryID" :label="item.title" :value="item.categoryID">
              </el-option>
            </el-select>
          </el-form-item>

          <el-form-item label="权重：" prop="rank">
            <el-input-number v-model="formData.rank" :min="1" label="请输入权重"></el-input-number>
          </el-form-item>

          <el-form-item label="卡样：" prop="cardImage">
            <custom-upload :height="420" :width="750" :check="false" :ShowSty="{
              width: 250,
              height: 120
            }" fKey="cardImage" v-model="formData"></custom-upload>
            <span class="el-upload__tip"
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传尺寸为750*420PX的图片</span>
          </el-form-item>

          <el-form-item label="卡详情说明：" prop="cardDetail">
            <quill-editor id="ydg01" ref="text" maxlength="5000" :value="formData.cardDetail"
              v-model="formData.cardDetail" class="myQuillEditor wd-700" />
          </el-form-item>

          <el-form-item style="margin-top: 20px">
            <el-button size="medium" class="wd-80" type="primary" @click="submitForm()">保存</el-button>
            <el-button size="medium" class="wd-80" @click="$router.go(-1)">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>

    <select-shop @OK="SelectShopOk" v-model="selectShop"></select-shop>

    <el-dialog title="异常商户" :visible.sync="dialogLogVisible" width="30%" height="500px">
      <span class="el-upload__tip"
        style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">以下所选商户缺少商户自定义编号，请前往商户后台补全</span>
      <el-table :data="logsData" height="450" border style="margin-top: 10px; width:100%;">
        <el-table-column property="id" label="商户ID"></el-table-column>
        <el-table-column property="name" label="商户名称"></el-table-column>
      </el-table>
    </el-dialog>

  </div>
</template>

<script>
import QuillEditor from "@/components/QuillEditor";
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import selectShop from "@/components/selectShop";

import { formatImgUrl } from "@/utils";
import { mapGetters } from "vuex";
import {
  GetStoredCardConfigByMallID,
  GetStoredCardDetail,
  UpdateStoredCard
} from "@/api/jinguanghua-api";

export default {
  components: {
    customUpload,
    QuillEditor,
    customDateTime,
    selectShop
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
      cardTypeDes: "储值卡售价",
      cardTypeUnit: "元",
      categoryList: [],
      selectShop: {
        dialogVisible: false,
        SelectShop: []
      },
      cardTypes: [
        {
          value: 0,
          label: "现金支付"
        },
        {
          value: 1,
          label: "积分支付"
        }
      ],
      formData: {
        id: 0,
        cardActivityNo: "",
        cardName: "",
        displayAmount: null,
        salesAmount: null,
        marketPrice: null,
        useStartTime: null,
        useEndTime: null,
        startTime: null,
        endTime: null,
        storeCount: null,
        salesCount: null,
        limitCount: null,
        status: null,
        cID: "",
        cardType: "",
        shopInfoList: [],
        cTitle: "",
        cardImage: "",
        cardDetail: "",
        rank: 1,
        hasForVIP: false,
        cardLevelAmountList: [],

      },
      loading: true,
      dialogLogVisible: false,
      logsData: [],
      rules: {
        cardName: [{ required: true, message: "请输入卡标题", trigger: "blur" }],
        displayAmount: [
          {
            required: true,
            validator: validatorNumber,
            message: "请输入储值卡面额",
            trigger: "blur"
          }
        ],
        salesAmount: [
          {
            required: true,
            validator: validatorNumber,
            message: "请输入储值卡售价",
            trigger: "blur"
          }
        ],
        marketPrice: [
          { required: true, validator: validatorNumber, message: "请输入市场价", trigger: "blur" }
        ],
        storeCount: [{ required: true, message: "请输入总库存", trigger: "blur" }],
        limitCount: [{ required: true, message: "请输入限购属性", trigger: "blur" }],
        cID: [{ required: true, message: "请选择分类", trigger: "blur" }],
        cardType: [{ required: true, message: "请选择储值卡类型", trigger: "blur" }],
        cardImage: [{ required: true, message: "请上传卡样图片", trigger: "blur" }],
        cardDetail: [{ required: true, message: "请输入详情", trigger: "blur" }],
        useStartTime: [{ required: true, message: "请选择使用开始时间", trigger: "blur" }],
        useEndTime: [{ required: true, message: "请选择使用截止时间", trigger: "blur" }],
        startTime: [{ required: true, message: "请选择购买开始时间", trigger: "blur" }],
        endTime: [{ required: true, message: "请选择购买截止时间", trigger: "blur" }]
      },
    };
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
    this.pageTitle = this.formData.id > 0 ? "储值卡编辑" : "储值卡新增";
    document.title = this.pageTitle;
    this.getStoredCardConfigByMallID();
    this.getStoredCardDetail();
  },
  methods: {
    /**
     * @param {string} value - 输入的值
     * @param {string} name - 匹配的对象属性
     */
    limitInput(value, name) {

      if (name == "salesAmount" && this.formData.cardType == 1) {
        this.formData[name] =
          ("" + value) // 第一步：转成字符串
            .replace(/[^\d]+/g, "") // 第二步：把不是数字的过滤掉
            .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
            .replace(/^\./, "0") // 第四步：如果输入的第一位为小数点，则替换成 0 实现自动补全
            .match(/^\d*/g)[0] || ""; // 第五步：最终匹配得到结果，以数字开头
      } else {
        this.formData[name] =
          ("" + value) // 第一步：转成字符串
            .replace(/[^\d^\.]+/g, "") // 第二步：把不是数字，不是小数点的过滤掉
            .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
            .replace(/^\./, "0.") // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
            .match(/^\d*(\.?\d{0,2})/g)[0] || ""; // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数

      }

      if (this.formData[name].length >= 10) {
        this.formData[name] = this.formData[name].slice(0, 9);
      }
    },
    limitCardAmountInput(value, cardLevel) {
      this.formData.cardLevelAmountList.forEach(element => {
        if (element.cardLevel == cardLevel) {
          if (this.formData.cardType == 1) {
            element.amount =
              ("" + value) // 第一步：转成字符串
                .replace(/[^\d]+/g, "") // 第二步：把不是数字的过滤掉
                .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
                .replace(/^\./, "0") // 第四步：如果输入的第一位为小数点，则替换成 0 实现自动补全
                .match(/^\d*/g)[0] || ""; // 第五步：最终匹配得到结果，以数字开头
          } else {
            element.amount =
              ("" + value) // 第一步：转成字符串
                .replace(/[^\d^\.]+/g, "") // 第二步：把不是数字，不是小数点的过滤掉
                .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
                .replace(/^\./, "0.") // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
                .match(/^\d*(\.?\d{0,2})/g)[0] || ""; // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数
          }
        }
        if (element.amount.length >= 10) {
          element.amount = element.amount.slice(0, 9);
        }
      });
    },
    changeConfig(e) {
      this.categoryList.forEach(element => {
        if (element.categoryID == e) {
          this.formData.cID = element.categoryID;
          this.formData.cTitle = element.title;
        }
      });
    },
    changeCardType(e) {
      if (e == 1) {
        this.cardTypeDes = "储值卡售价(积分)";
        this.cardTypeUnit = "积分";
      } else {
        this.cardTypeDes = "储值卡售价(元)";
        this.cardTypeUnit = "元";
      }
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    getStoredCardConfigByMallID() {
      GetStoredCardConfigByMallID({}).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.categoryList = res.d.data.categoryList != null ? res.d.data.categoryList : [];
          }
        }
      });
    },
    getStoredCardDetail() {
      var self = this;
      // if (self.formData.id <= 0) {
      //   self.loading = false;
      //   return;
      // }
      GetStoredCardDetail({ Id: self.formData.id, MallID: this.mallId }).then(response => {
        self.loading = false;
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          self.formData = response.d.data;
          if (self.formData.cardType == 1) {
            self.cardTypeDes = "储值卡售价(积分)";
            self.cardTypeUnit = "积分";
          } else {
            self.cardTypeDes = "储值卡售价(元)";
            self.cardTypeUnit = "元";
          }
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
      if (this.formData.status != 1) {
        if (this.selectShop.SelectShop.length === 0) {
          this.$message.warning("未选择商户");
        }
        var shopNames = [];
        this.formData.shopInfoList = [];
        this.selectShop.SelectShop.forEach(x => {
          if (x.code != null && x.code != "") {
            this.formData.shopInfoList.push(x);
          } else {
            shopNames.push(x);
          }
        });
        if (shopNames != null && shopNames.length > 0) {
          this.logsData = shopNames;
          this.dialogLogVisible = true;
          this.selectShop.SelectShop = _.cloneDeep(this.formData.shopInfoList);
        }

      } else {
        this.selectShop = {
          dialogVisible: false,
          SelectShop: this.createSelectShopId(this.formData.shopInfoList)
        };
      }
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {

          // if (this.formData.cardType == 1 && (this.formData.shopInfoList == null || this.formData.shopInfoList.length === 0)) {
          //   this.$message.warning("未选择商户");
          //   return false;
          // }
          if (this.formData.shopInfoList == null || this.formData.shopInfoList.length === 0) {
            this.$message.warning("未选择商户");
            return false;
          }
          if (this.formData.hasForVIP && (this.formData.cardLevelAmountList == null || this.formData.cardLevelAmountList.length === 0)) {
            this.$message.warning("未配置会员优惠价格");
            return false;
          }
          var isValid = true;
          this.formData.cardLevelAmountList.forEach(x => {
            if (x.amount <= 0) {
              isValid = false;
            }
          });
          if (!isValid && this.formData.hasForVIP) {
            this.$message.warning("请给所有卡等级配置会员优惠价格");
            return false;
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
                    // this.$router.go(-1);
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
    }
  }
};
</script>

<style lang="scss" scoped></style>