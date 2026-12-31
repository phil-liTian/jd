<template>
  <div class="app-container">
    <div class="mg-box">
      <base-head></base-head>
      <div class="step">
        <detail-title title="STEP 1：查找用户"></detail-title>
        <div class="content">
          <el-radio-group v-model="searchKey" @input="changeRadio">
            <el-radio label="mobile">手机号</el-radio>
            <el-radio label="cardNo">会员号</el-radio>
          </el-radio-group>
          <div style="display: flex;margin-top: 10px;" :class="[errorTip ? 'error-style' : '']">
            <el-input
              style="width: 300px;margin-right: 20px;"
              v-model="searchValue"
              :placeholder="'请输入' + placeHolderMap[searchKey]"
              @keydown.native.enter="searchUser"
            ></el-input>
            <el-button type="primary" plain round @click="searchUser">搜索</el-button>
          </div>
          <div style="color: red;margin-top: 8px;" v-show="errorTip">{{ errorTip }}</div>
          <div class="info" v-if="Object.keys(userInfo).length > 0">
            <div class="item">用户名称：{{ userInfo.nickName }}</div>
            <div class="item">手机号码：{{ userInfo.mobile }}</div>
            <div class="item">会员卡号：{{ userInfo.cardNo }}</div>
            <div class="item">会员等级：{{ userInfo.cardTitle }}</div>
            <div class="item">会员状态：{{ userInfo.status | cardNoFormat }}</div>
            <div class="item">当前积分：{{ userInfo.bonus }}</div>
            <!-- <div class="item">
							身份证号：
							<span v-if="userInfo.idNum">{{ userInfo.idNum | maskIdNum }}</span>
							<span v-else style="color: red;">请客户完善身份证信息</span>
						</div> -->
            <div class="item">身份证号：{{ userInfo.idNum | maskIdNum }}</div>
            <div class="item">护照：{{ userInfo.passportNum }}</div>
            <div class="item">开卡时间：{{ userInfo.applyTime }}</div>
          </div>
          <div
            class="step1_error"
            v-show="
              Object.keys(userInfo).length &&
                !userInfo.passportNum &&
                !userInfo.idNum &&
                searchValue
            "
          >
            <span style="color: red;">会员身份证号、护照任一字段必填</span>
            &nbsp;&nbsp;
            <a :href="updateUrl" style="color: #50A6FF;" target="_blank">会员编辑 ></a>
          </div>
        </div>
      </div>
      <div class="step">
        <detail-title title="STEP 2：选择活动"></detail-title>
        <div class="content">
          <el-select
            :disabled="disabledConcierge"
            v-model="conciergeId"
            placeholder="请选择"
            style="width: 200px;margin-right: 20px;"
            filterable
            @change="conciergeSelectChange"
          >
            <el-option
              v-for="item in conciergeOptions"
              :key="item.id"
              :label="item.conciergeName"
              :value="item.id"
            >
            </el-option>
          </el-select>
          <!-- 活动分类 -->
          <el-select
            v-model="classifyId"
            placeholder="请选择"
            style="width: 200px;margin-right: 20px;"
            filterable
            @change="classifyIdChange"
          >
            <el-option
              v-for="item in activityClassOptions"
              :key="item.id"
              :label="item.classifyName"
              :value="item.id"
            >
            </el-option>
          </el-select>

          <el-select
            v-model="value"
            placeholder="请选择"
            style="width: 300px;margin-right: 20px;"
            filterable
            @change="selectChange"
          >
            <el-option
              v-for="item in options"
              :key="item.id"
              :label="item.activityName"
              :value="item.id"
            >
            </el-option>
          </el-select>
          <!-- <div style="color: red;margin-top: 8px;" v-show="errorSelect">{{ errorSelect }}</div> -->
          <div class="info2" v-show="conciergeId && value">
            <div class="item2">
              <div style="display: flex;">
                <div style="flex-shrink: 0;">活动描述：</div>
                <div>
                  {{ activityData.desc }}
                </div>
              </div>
            </div>
            <div class="item2" v-if="activityRule.eventRuleValue">
              营销规则：单笔消费每满
              <span>&nbsp;{{ activityRule.eventRuleValue }}元&nbsp;</span> 送权益奖励
            </div>
            <div class="item2" v-if="activityData.sendEventConditionGroup?.conditions?.length > 0">
              营销条件：
              <div v-html="getConditionHtml()"></div>
            </div>
            <div class="item2">
              活动限制：
              <div class="item2_child">
                <div class="item2_child_child" style="margin-bottom:10px;">
                  单次最多录入<span>{{ activityData.receiptCountLimit }}张 </span>消费小票
                </div>
                <div
                  class="item2_child_child"
                  v-if="activityData.consumptionTimeLimit"
                  style="margin-bottom:10px;"
                >
                  单次若提交多张小票，则消费时间 均需要在活动{{
                    activityMap[activityData.consumptionTimeLimit]
                  }}
                </div>
                <div
                  class="item2_child_child"
                  v-if="activityData.marketingAmount"
                  :style="{ marginBottom: hideMarginBottom ? '0' : '10px' }"
                >
                  单张小票营销金额不超过
                  <span>{{ activityData.marketingAmount | countFormat }}</span
                  >元
                  <el-tooltip
                    content="举例：单张小票营销金额设置为不超过10000元，用户实际小票金额如果是12500元，则系统按10000元计算营销奖励。"
                    placement="top-start"
                  >
                    <i class="el-icon-question" :style="{ color: iconColor }"></i>
                  </el-tooltip>
                </div>
                <div
                  class="item2_child_child"
                  v-if="activityData.limitPerStore"
                  :style="{ marginBottom: hideMarginBottom ? '0' : '10px' }"
                >
                  每个店铺 {{ activityData.limitType | activeRules }} 总共可营销
                  {{ activityData.limitPerStore }} 次
                  <el-tooltip placement="top-start">
                    <div slot="content">
                      <span
                        >店铺周期（如：每日）次数限制，需要基于小票的「消费时间」计算限制次数</span
                      ><br />
                      <span
                        >举例：客服人员在 2025-12-20 16:45:59 录入消费时间为 2025-12-19 12:00:00
                        的小票</span
                      ><br />
                      <span>则系统判断店铺限制次数，需要基于 2025-12-19 进行限制次数计算</span>
                    </div>
                    <i class="el-icon-question" :style="{ color: iconColor }"></i>
                  </el-tooltip>
                </div>
                <div
                  class="item2_child_child"
                  v-if="activityData.activityPeriodLimitPerStore"
                  style="margin-bottom: 0;"
                >
                  每个店铺 活动期间 总共可营销 {{ activityData.activityPeriodLimitPerStore }} 次
                  <el-tooltip content="单店铺营销次数限制，0表示不限制" placement="top-start">
                    <i class="el-icon-question" :style="{ color: iconColor }"></i>
                  </el-tooltip>
                </div>
              </div>
            </div>
            <div
              class="item2"
              v-if="
                activityData.mutuallyExclusiveActivityIdsStr &&
                  activityData.mutuallyExclusiveActivityIdsStr.length > 0
              "
            >
              <div style="display: flex;">
                <div style="flex-shrink: 0;">活动互斥：</div>
                <div>
                  参与过
                  <span>{{ activityData.mutuallyExclusiveActivityIdsStr.join("，") }}</span>
                  的小票,将不可参与当前小票活动
                </div>
              </div>
            </div>
            <div class="item2">
              <div style="display: flex;">
                <div style="flex-shrink: 0;">活动库存：</div>
                <div>
                  <div style="margin-bottom:10px ;">
                    投放量 <span> {{ activityData.deliveryCount }}</span>
                  </div>
                  剩余量 <span> {{ activityData.remainCount }}</span>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
      <div class="step">
        <detail-title title="STEP 3：录入小票"></detail-title>
        <div class="content">
          <el-table :data="tableData" style="width: 100%;margin-top: 20px;">
            <el-table-column prop="consumptionTime" width="210">
              <template #header>
                <span style="color: red;">*</span>
                消费时间
              </template>
              <template slot-scope="scope">
                <el-date-picker
                  v-if="!scope.row.isSubmit && !isUpdate"
                  v-model="scope.row.consumptionTime"
                  type="datetime"
                  placeholder="选择日期时间"
                  value-format="yyyy-MM-dd HH:mm:ss"
                  style="width: 100%;"
                >
                </el-date-picker>
                <span v-else>{{ scope.row.consumptionTime }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="consumptionAmount" width="120">
              <template #header>
                <span style="color: red;">*</span>
                消费金额
              </template>
              <template slot-scope="scope">
                <el-input
                  v-if="!scope.row.isSubmit && !isUpdate"
                  v-model="scope.row.consumptionAmount"
                  placeholder="小票金额"
                  @input="v => validateInput(v, scope.row)"
                ></el-input>
                <span v-else>{{ scope.row.consumptionAmount | countFormat }}</span>
              </template>
            </el-table-column>
            <el-table-column width="120">
              <template #header>
                营销金额
                <el-tooltip
                  content="举例：单张小票营销金额设置为不超过10000元，用户实际小票金额如果是12500元，则系统按10000元计算营销奖励。"
                  placement="top-start"
                >
                  <i class="el-icon-question" :style="{ color: iconColor }"></i>
                </el-tooltip>
              </template>
              <template slot-scope="scope">
                {{ computedMoney(scope.row.consumptionAmount) }}
              </template>
            </el-table-column>
            <el-table-column prop="consumptionStoreName" width="160">
              <template #header>
                <span style="color: red;">*</span>
                消费店铺
              </template>
              <template slot-scope="scope">
                <template v-if="!scope.row.isSubmit && !isUpdate">
                  <select-Shop
                    :shopName="scope.row.consumptionStoreName"
                    @getShop="data => setShop(data, scope.row)"
                  ></select-Shop>
                  <!-- <div style="text-align: center;">{{ scope.row.consumptionStoreName }}</div> -->
                </template>
                <span v-else>{{ scope.row.consumptionStoreName }}</span>
              </template>
            </el-table-column>
            <el-table-column label="交易流水号" width="160">
              <template slot-scope="scope">
                <el-input
                  v-if="!scope.row.isSubmit && !isUpdate"
                  v-model="scope.row.transactionSerialNumber"
                  placeholder="输入交易流水号"
                ></el-input>
                <span v-else>{{ scope.row.transactionSerialNumber }}</span>
              </template>
            </el-table-column>
            <el-table-column label="POS机号" width="100">
              <template slot-scope="scope">
                <el-input
                  v-if="!scope.row.isSubmit && !isUpdate"
                  v-model="scope.row.pos"
                  placeholder="输入pos号"
                ></el-input>
                <span v-else>{{ scope.row.pos }}</span>
              </template>
            </el-table-column>
            <el-table-column label="是否积分" width="80">
              <template slot-scope="scope">
                <template v-if="!scope.row.isSubmit && !isUpdate">
                  <el-select v-model="scope.row.isBonus" placeholder="请选择">
                    <el-option label="是" :value="true"></el-option>
                    <el-option label="否" :value="false"></el-option>
                  </el-select>
                </template>
                <span v-else>{{ scope.row.isBonus ? "是" : "否" }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="isDepositForm" label="是否定金单" width="100">
              <template slot-scope="scope">
                <template v-if="!scope.row.isSubmit && !isUpdate">
                  <el-select v-model="scope.row.isDepositForm" placeholder="请选择">
                    <el-option label="是" :value="true"></el-option>
                    <el-option label="否" :value="false"></el-option>
                  </el-select>
                </template>
                <span v-else>{{ scope.row.isDepositForm ? "是" : "否" }}</span>
              </template>
            </el-table-column>
            <el-table-column label="小票" width="100">
              <template slot-scope="scope">
                <d-upload
                  v-if="!scope.row.isSubmit && !isUpdate"
                  :image="scope.row.receiptUrl"
                  @uploadSuccess="url => uploadSuccess(url, scope.row)"
                ></d-upload>
                <template v-else>
                  <el-image
                    v-if="scope.row.receiptUrl"
                    style="width: 50px; height: 30px"
                    :src="scope.row.receiptUrl"
                    :preview-src-list="[scope.row.receiptUrl]"
                  >
                  </el-image>
                </template>
              </template>
            </el-table-column>
            <el-table-column prop="receiveType" label="自领/代领" width="120">
              <template slot-scope="scope">
                <el-select
                  v-model="scope.row.receiveType"
                  placeholder="请选择"
                  v-if="!scope.row.isSubmit && !isUpdate"
                >
                  <el-option label="自领" :value="1"></el-option>
                  <el-option label="代领" :value="2"></el-option>
                </el-select>
                <span v-else>{{ scope.row.receiveType === 1 ? "自领" : "代领" }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="desc" label="备注" width="200">
              <template slot-scope="scope">
                <el-input
                  v-if="!scope.row.isSubmit && !isUpdate"
                  v-model="scope.row.desc"
                  placeholder="该备注信息C端可见"
                ></el-input>
                <span v-else>{{ scope.row.desc }}</span>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="100" fixed="right" v-if="!isUpdate">
              <template slot-scope="scope">
                <el-button type="text" @click="handlerData(scope.row)">{{
                  scope.row.isSubmit ? "编辑" : "保存"
                }}</el-button>
                <el-button type="text" @click="tableDel(scope.$index, scope.row)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
          <template v-if="!isUpdate">
            <div style="margin-top: 10px;">
              消费总额 / 张数：
              <span style="color: #409EFF;">{{ countMoney }}元 / {{ tableData.length }}张 </span>
              &nbsp;&nbsp;&nbsp;&nbsp; 营销总额：
              <span style="color: #409EFF;">{{ allcomputedMoney }}元</span>
            </div>
            <el-button
              type="text"
              style="margin-top: 10px;"
              :disabled="receiptDisabled"
              v-if="!hideAddReceipt"
              @click="addReceipt"
              >+ 录入小票</el-button
            >
            <div class="bottom-btns">
              <el-popconfirm title="提交后不可撤回，确认提交当前小票？" @confirm="onSubmit">
                <el-button
                  slot="reference"
                  type="primary"
                  style="margin-right: 10px;width: 80px;"
                  round
                  >提交</el-button
                >
              </el-popconfirm>
              <el-button
                style="width: 80px;"
                plain
                @click="$router.push({ name: 'ifsreceiptList', query: { mallid: mallId } })"
                round
                >取消</el-button
              >
            </div>
          </template>
        </div>
      </div>
      <!-- 营销结果 -->
      <market-result
        :isUpdate="isUpdate"
        @reEnter="reEnter"
        :tableResData="tableResData"
        @toList="$router.push({ name: 'ifsreceiptList', query: { mallid: mallId } })"
        @showMarket="showMarket"
        @refresh="getMarketList"
      ></market-result>
    </div>
    <!-- 营销弹窗 -->
    <marketing :isShow.sync="marketingShow" :title="title" :url="iframeHref"></marketing>
  </div>
</template>
<script>
import marketResult from "../components/marketResult";
import selectShop from "../components/selectShop";
import baseHead from "../components/baseHead";
import detailTitle from "../components/detail_head";
import dUpload from "../components/upload";
import { mapGetters } from "vuex";
import marketing from "../components/marketing";
import { getConditionTemplate } from "@/utils";
import { activeRestriction } from "../components/addActivity/options";
import {
  queryUser,
  saveReceipt,
  batchEdit,
  deleteFailedReceipt,
  getReceiptPlanList,
  getReceiptMarketingResult,
  getReceiptByEnterId,
  conciergeList,
  receiptGetList,
  receiptDetail,
  getMarketingEventData,
  getReceiptMarketingResultByEnterID,
  classifyList
} from "@/api/ifsReceipt-api";
const maskIdNum = idNum => {
  if (!idNum || idNum.length < 8) return idNum;
  const start = idNum.slice(0, 3);
  const end = idNum.slice(-5);
  const stars = "*".repeat(idNum.length - 8);
  return `${start}${stars}${end}`;
};
const cardNoFormat = type => {
  if (type === 1) {
    return "正常";
  }
};
const activeRules = k => {
  const map = {
    1: "每日",
    2: "每周",
    3: "每月",
    4: "每季度",
    5: "每年"
  };
  return map[k];
};
let timer = null;
export default {
  components: { baseHead, detailTitle, selectShop, dUpload, marketResult, marketing },
  filters: {
    maskIdNum,
    cardNoFormat,
    activeRules,
    countFormat(v) {
      return Number(v).toFixed(2);
    }
  },
  data() {
    return {
      activityMap: {},
      activityClassOptions: [],
      iconColor: "#AAAAAA",
      condition: {},
      limitTypeMap: {
        1: "每日",
        2: "每周",
        3: "每月",
        4: "每季度",
        5: "每年"
      },
      conciergeOptions: [], //礼宾台下拉选项
      isUpdate: false, //true是编辑，重新录入，  false新增
      value: "",
      uuid: null,
      placeHolderMap: {
        cardNo: "会员卡号",
        mobile: "手机号"
      },
      enterId: "",
      loading: false,
      options: [], //活动列表
      activityData: {}, //step 2 选择的活动数据
      conciergeId: "", //礼宾台id
      tableData: [], //step 3  列表数据
      tableResData: {}, //结果列表数据
      userInfo: {}, // 搜索的 用户信息
      searchValue: "", // 搜索输入框的值
      searchKey: "mobile", // radio的 key
      errorTip: "", //错误提示 step1
      errorSelect: "", //活动选择 错误提示 step2
      activityRule: {}, //活动校验结果
      marketingShow: false,
      title: "",
      iframeHref: "",
      rawRemainCount: 0, //原始库存值
      remainCountIsUpdate: false, //记录 消费金额 是否改变
      classifyId: "", //活动分类
      once: false
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    hideAddReceipt() {
      return this.tableData.length >= this.activityData.receiptCountLimit;
    },
    countMoney() {
      const res = this.tableData.reduce((p, v) => p + (+v.consumptionAmount || 0), 0);
      return res.toFixed(2);
    },
    //会员编辑路径
    updateUrl() {
      return `${process.env.VUE_APP_USERCENTER_MP}Member/MallMemberEdit/${this.userInfo.cardId}?mallID=${this.mallId}&groupID=5`;
    },
    //录入小票 是否禁用
    receiptDisabled() {
      return this.tableData.some(i => !i.isSubmit);
    },
    //礼宾台是否禁用
    disabledConcierge() {
      return !!(this.errorTip || (!this.userInfo.idNum && !this.userInfo.passportNum));
    },
    //计算总营销金额
    allcomputedMoney() {
      return this.tableData.reduce((p, v) => p + this.computedMoney(+v.consumptionAmount || 0), 0);
    },
    hideMarginBottom() {
      const arr = [
        this.activityData.marketingAmount,
        this.activityData.limitPerStore,
        this.activityData.activityPeriodLimitPerStore
      ];
      let count = 0;
      arr.forEach(i => {
        if (i) {
          count++;
        }
      });
      return count === 1;
    }
  },
  methods: {
    async getMarketingEventList() {
      const res = await getMarketingEventData();
      if (res.m === 1 && res.d) {
        const { bizCode, data } = res.d;
        if (bizCode === 1) {
          this.condition = data;
        }
      }
    },
    getConditionHtml() {
      return getConditionTemplate(
        this.condition,
        this.activityData?.sendEventConditionGroup?.operator,
        this.activityData?.sendEventConditionGroup?.conditions,
        "ConsumeBonus"
      );
    },
    showMarket(type) {
      const { planID } = this.tableResData;
      let baseurl = `${process.env.VUE_APP_MPHost}a/ims/v2/marketingPlan`;
      if (type === "1") {
        //营销统计
        this.title = "营销统计";
        const day = this.tableResData.createTime ? this.tableResData.createTime?.split(" ")[0] : "";
        this.iframeHref = `${baseurl}/statisticsDetailIframe?projectID=${this.activityRule.projectID}&planID=${planID}&mallID=${this.mallId}&startDate=${day}&endDate=${day}&type=2&uid=${this.userInfo.userId}`;
      } else {
        this.title = "营销日志";
        this.iframeHref = `${baseurl}/planLogsIframe?projectID=${this.activityRule.projectID}&planID=${planID}&type=2&uid=${this.userInfo.userId}`;
      }
      this.marketingShow = true;
    },
    validateInput(v, item) {
      item.consumptionAmount = v
        .replace(/[^\d.]/g, "")
        .replace(/(\..*)\./g, "$1")
        .replace(/^\./, "0.")
        .replace(/^0+(\d)/, "$1")
        .replace(/(\.\d{2})\d+/, "$1")
        .replace(/^(\d{8})\.?(\d*)/, (m, p1, p2) => {
          return p2 ? `${p1}.${p2}` : p1;
        });
      this.remainCountIsUpdate = true;
    },
    //获取营销结果
    async getMarketingRes(params) {
      const {
        d: { bizCode, data }
      } = await getReceiptMarketingResultByEnterID(params);
      if (bizCode !== 1) return;
      return data;
    },

    //获取营销结果
    async getMarketList() {
      const params = {
        enterId: this.enterId,
        userId: this.userInfo.userId,
        activityNumber: this.value
      };
      this.tableResData = await this.getMarketingRes(params);
      if (this.tableResData?.status === 1 || this.tableResData?.status === 2) {
        clearInterval(timer);
      }
    },
    //轮询营销结果
    async loopMarketingRes() {
      await this.getMarketList();
      if (timer) clearInterval(timer);
      let count = 15;
      timer = setInterval(async () => {
        await this.getMarketList();
        count--;
        if (count === 0) {
          clearInterval(timer);
          timer = null;
        }
      }, 2000);
    },
    //提交
    async onSubmit() {
      if (this.loading) return;
      if (this.receiptDisabled) return this.$message.error("当前存在正在填写的小票，请稍后提交！");
      if (this.tableData.length === 0)
        return this.$message.error("当前录入小票数据为空，请稍后提交");
      const res = this.beforeVerify();
      if (!res) return;
      const params = this.margeParams({
        receiptDetails: this.tableData.map(i => {
          if (i.enterId) delete i.enterId;
          return i;
        })
      });
      this.loading = true;
      const {
        d: { bizCode }
      } = await batchEdit(params);
      this.loading = false;
      if (bizCode === 1) {
        this.isUpdate = true;
        this.loopMarketingRes();
      }
    },
    //删除
    async tableDel(idx, item) {
      //isAll 全部删除  全删 不用减库存
      if (item.id) {
        await deleteFailedReceipt({ id: item.id });
      }
      this.tableData.splice(idx, 1);
      //处理库存
      this.activityData.remainCount = this.rawRemainCount - this.computedRemainCount();
    },
    setShop(data, item) {
      item.consumptionStoreId = data.ID;
      item.consumptionStoreName = data.Name;
    },
    //保存前置校验
    beforeVerify(item) {
      const data = item ? [item] : this.tableData; //不传 校验整个table
      if (Object.keys(this.userInfo).length === 0) {
        this.$message.error("用户信息不能为空");
        return;
      }
      if (!this.userInfo.idNum && !this.userInfo.passportNum) {
        this.$message.error("会员身份证号、护照任一必填");
        return;
      }
      if (Object.keys(this.activityData).length === 0) {
        this.$message.error("请选择活动");
        return;
      }
      if (!this.classifyId) {
        this.$message.error("请选择活动分类");
        return;
      }
      if (this.errorSelect) {
        this.$message.error(this.errorSelect);
        return;
      }
      //判断 MA营销计划 状态 是否为启用 1启用 2禁用
      if (this.activityRule.status === 2) {
        this.$message.error("MA营销计划状态为禁用，请先启用");
        return;
      }
      const currentDate = new Date().getTime();
      const r = data.some(i => {
        if (!i.consumptionTime || !i.consumptionStoreId || !i.consumptionAmount) {
          this.$message.error("小票信息填写不完整");
          return true;
        }
        if (new Date(i.consumptionTime).getTime() > currentDate) {
          this.$message.error("消费时间不能大于当前时间");
          return true;
        }
        return false;
      });
      return !r;
    },
    //合并请求参数
    margeParams(params) {
      const data = {
        receiptActivityName: this.activityData.activityName,
        receiptActivityId: this.activityData.id,
        conciergeId: this.conciergeId,
        classifyId: this.classifyId,
        mobile: this.userInfo.mobile,
        cardNo: this.userInfo.cardNo,
        userId: this.userInfo.userId,
        enterId: this.enterId,
        projectID: this.activityRule.projectID,
        planID: this.activityRule.planID
      };
      return { ...params, ...data };
    },
    //编辑 and 保存
    async handlerData(item) {
      if (item.isSubmit) {
        //编辑
        item.isSubmit = false;
      } else {
        //保存
        const res = this.beforeVerify(item);
        if (res) {
          try {
            item.consumptionAmount = Number(item.consumptionAmount).toFixed(2);
            item.enterId ? delete item.enterId : "";
            const params = this.margeParams(item);
            const {
              d: { bizCode, data }
            } = await saveReceipt(params);
            if (bizCode === 1) {
              if (this.activityRule.eventRuleValue && this.remainCountIsUpdate) {
                //有每满  计算库存数  编辑的时候不减
                this.activityData.remainCount = this.rawRemainCount - this.computedRemainCount();
              }
              item.isSubmit = true;
              item.id = data;
              this.remainCountIsUpdate = false;
            }
          } catch (e) {
            console.log(e);
          }
        }
      }
    },
    //上传
    uploadSuccess(url, item) {
      item.receiptUrl = url;
    },
    //添加小票
    addReceipt() {
      if (Object.keys(this.activityData).length === 0) {
        return this.$message.error("请先选择活动");
      }
      if (this.activityData.remainCount === 0 && this.tableData.length === 0) {
        return this.$message.error("当前所选活动库存不足，请补充库存~");
      }
      if (this.errorSelect) {
        this.$message.error(this.errorSelect);
        return;
      }
      if (this.activityRule.status === 2) {
        this.$message.error("MA营销计划状态为禁用，请先启用");
        return;
      }
      this.tableData.push({
        id: 0,
        consumptionAmount: "", //消费金额
        consumptionStoreName: "", //消费店铺
        consumptionStoreId: "", //店铺id
        consumptionTime: "", //消费时间
        transactionSerialNumber: "", //交易流水号
        pos: "", //pos机
        isBonus: true, //是否积分
        isDepositForm: false, //是否定金单
        receiptUrl: "", //小票
        desc: "", //备注
        isSubmit: false, //是否保存过 false：保存  true：编辑
        receiveType: 1 //自领/代领类型
      });
      this.activityData.remainCount = this.rawRemainCount - this.computedRemainCount();
    },
    //计算库存剩余量
    computedRemainCount() {
      let count = 0;
      if (this.activityRule.eventRuleValue) {
        //有每满 按消费金额总和 算库存数
        const money = Number(this.allcomputedMoney);
        count = Math.floor(money / this.activityRule.eventRuleValue);
      } else if (this.tableData.length > 0) {
        // 无每满  只减一次库存 1
        count = 1;
      }
      return count;
    },
    //计算营销金额
    computedMoney(money) {
      if (this.activityData.marketingAmount) {
        return money > this.activityData.marketingAmount
          ? this.activityData.marketingAmount
          : money;
      }
      return money;
    },
    //校验营销计划 是否符合
    async selectChange(v) {
      //获取详情
      const {
        d: { bizCode: bizcode2, data: data2 }
      } = await receiptDetail({ id: v });
      if (bizcode2 === 1) {
        this.activityData = data2;
        this.rawRemainCount = this.activityData.remainCount;
      }
      if (this.activityData.remainCount === 0)
        return (this.errorSelect = "所选小票活动库存不足，请重新选择");

      const {
        d: { bizCode, msg, data }
      } = await getReceiptPlanList({ activityNumber: v });
      if (bizCode === 0) {
        //活动是否满足MA规则
        this.errorSelect = msg;
        this.activityRule = {};
      } else {
        this.errorSelect = "";
        this.activityRule = data || {};
      }
      this.tableData.forEach(async i => {
        if (i.id) {
          await deleteFailedReceipt({ id: i.id });
        }
      });
      this.tableData = [];
    },
    //获取活动分类
    async getActivityClassList() {
      const {
        d: { bizCode, data }
      } = await classifyList({ status: 1, conciergeId: this.conciergeId });
      if (bizCode === 1) {
        this.activityClassOptions = data;
      }
    },
    //礼宾台 选择 change事件
    conciergeSelectChange() {
      this.value = undefined;
      this.classifyId = undefined;
      this.tableData.forEach(async i => {
        if (i.id) {
          await deleteFailedReceipt({ id: i.id });
        }
      });
      this.tableData = [];
      this.options = [];
      this.activityData = {};
      this.activityRule = {};
      this.getActivityClassList();
    },
    //活动分类 change
    classifyIdChange() {
      this.value = undefined;
      this.tableData.forEach(async i => {
        if (i.id) {
          await deleteFailedReceipt({ id: i.id });
        }
      });
      this.tableData = [];
      this.activityData = {};
      this.activityRule = {};
      this.getActivityList();
    },
    //切换卡号类型
    changeRadio() {
      this.userInfo = {};
      this.searchValue = "";
    },
    // 清除 第二步  第三步数据、
    clearNextData() {
      this.conciergeId = undefined;
      this.value = undefined;
      this.classifyId = undefined;
      this.tableData.forEach(async i => {
        if (i.id) {
          await deleteFailedReceipt({ id: i.id });
        }
      });
      this.tableData = [];
      this.options = [];
      this.activityData = {};
      this.activityRule = {};
      this.activityClassOptions = [];
    },
    //查询用户信息
    async searchUser() {
      if (!this.searchValue) {
        this.errorTip = "请输入会员卡号或手机号";
        return;
      }
      try {
        const {
          d: { bizCode, data }
        } = await queryUser({ [this.searchKey]: this.searchValue });
        if (bizCode === 1) {
          this.userInfo = data;
          this.errorTip = "";
          if (!this.once) {
            this.clearNextData();
          }
        } else {
          this.errorTip = `该${this.placeHolderMap[this.searchKey]}不存在`;
          this.userInfo = {};
        }
      } finally {
        this.once = false; // 录入失败 点击重新录入 会回显之前数据 防止 回显的时候 清除掉
      }
    },
    //获取活动列表
    async getActivityList() {
      const params = {
        // activityName: this.activityData.activityName,
        conciergeId: this.conciergeId,
        classifyId: this.classifyId
      };
      const {
        d: { bizCode, data }
      } = await receiptGetList(params);
      if (bizCode === 1) {
        this.options = data;
      }
    },
    //礼宾台下拉
    async getConciergeList() {
      const {
        d: { bizCode, data }
      } = await conciergeList({ status: 1 });
      if (bizCode === 1) {
        this.conciergeOptions = data;
      }
    },
    //查询 失败小票信息 重新录入时 执行
    async resetEnter(enterId) {
      const {
        d: { bizCode, data }
      } = await getReceiptByEnterId({ enterId, queryAll: false });
      if (bizCode === 1) {
        this.tableData = data.map(i => ({ ...i, isSubmit: false, id: 0 }));
        this.activityData.remainCount = this.rawRemainCount - this.computedRemainCount();
      }
    },
    //重新录入
    reEnter() {
      const route = this.$router.resolve({
        name: "ifsaddReceipt",
        query: {
          searchKey: this.searchKey,
          searchValue: this.searchValue,
          mallid: this.mallId,
          // ids: this.tableData.filter(i => i.id === 2).join(','),
          // activityNum: this.value,
          classifyId: this.classifyId,
          enterId: this.enterId,
          value: this.value,
          conciergeId: this.conciergeId
        }
      });
      window.open(route.href, "_blank");
    },
    async init() {
      const { searchKey, searchValue, enterId, conciergeId, value, classifyId } = this.$route.query;
      if (searchValue && searchKey && conciergeId && value) {
        //重新录入
        this.searchKey = searchKey;
        this.searchValue = searchValue;
        this.conciergeId = Number(conciergeId);
        await this.getActivityList(); //活动下拉
        this.getActivityClassList(); //活动分类下拉
        this.value = value;
        this.classifyId = Number(classifyId);
        await this.selectChange(value); //活动校验
        this.searchUser();
        this.resetEnter(enterId);
        this.once = true; //重新录入 首次自动查询信息 不清空后面 2 3 步数据
      }
      this.getConciergeList();
    },
    setActiveMap() {
      const map = {};
      activeRestriction.forEach(i => {
        map[i.value] = i.label;
      });
      this.activityMap = map;
    }
  },
  created() {
    (async () => {
      const { v4 } = await import("uuid");
      this.enterId = v4();
    })();
    this.init();
    this.getMarketingEventList();
    this.setActiveMap();
  },
  beforeDestroy() {
    timer && clearInterval(timer);
  }
};
</script>
<style lang="scss" scoped>
@import "./index.scss";

.app-container {
  margin-left: 0;
}
</style>
