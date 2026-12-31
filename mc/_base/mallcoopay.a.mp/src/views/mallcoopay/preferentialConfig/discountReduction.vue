<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>买单立减配置</h1>
      </div>

      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form :model="formData" :rules="formRules" ref="formData" label-width="120px">
            <div class="sub-title">基本配置</div>
            <el-form-item label="有效期类型：">
              <el-radio
                @change="DateValidityTypeChange"
                v-model="formData.DateValidityType"
                :label="item.value"
                v-for="(item, index) in typeList"
                :key="index"
                >{{ item.label }}</el-radio
              >
            </el-form-item>
            <el-form-item label="活动时间段：" v-show="formData.DateValidityType == 2">
              <el-date-picker
                v-model="formData.OrderTime"
                type="daterange"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                value-format="yyyy-MM-dd"
              >
              </el-date-picker>
            </el-form-item>
            <el-form-item label="周期规则：" v-show="formData.DateValidityType == 3">
              <el-select v-model="formData.ConvertTimeType" clearable placeholder="请选择">
                <el-option v-for="(item, index) in ruleList" :key="index" :label="item.label" :value="item.value"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="星期配置：" v-show="formData.DateValidityType == 3 && formData.ConvertTimeType == 3">
              <el-checkbox-group v-model="formData.Days">
                <el-checkbox v-for="(item, index) in daysCheckList" :key="index" :label="item.label">
                  {{ item.value }}
                </el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item label="优惠可享频率：">
              <el-radio-group v-model="formData.UnLimitType" @change="changeRadio">
                <el-radio label="0">不限制</el-radio>
                <el-radio label="1"
                  >每天
                  <div style="display:inline-block;position:relative" :class="{ 'input-is-error': isInputError }">
                    <el-input
                      v-model.number="formData.DailyPersonLimit"
                      @blur="limitInputDaily()"
                      style="width: 130px;"
                      placeholder="请输入限制数量"
                    ></el-input>
                    <div class="el-form-item__error" style="display:inline-block">{{ dailyError }}</div>
                  </div>
                  次</el-radio
                >
                <!-- <el-radio label="2">不自动获得优惠资格</el-radio> -->
              </el-radio-group>
              <p class="s-detail" style="margin-top:10px;">不限制：则用户每次买单在符合下列条件时都可享受优惠，但可能面临用户拆单支付享受额外优惠</p>
              <!-- <p class="s-detail">不自动获得优惠资格：用户符合下列条件时，也不会自动获得优惠权益，需要通过其他业务发放资格</p> -->
            </el-form-item>
            <el-form-item label="智选：">
              <el-switch v-model="formData.IntellectSwitch"></el-switch>
              <p class="s-detail" style="margin-top:10px;">
                当用户参与优惠金额还有需实付金额时，如用户有可用的此权益，在进入订单页时默认为用户选中立减权益以使用
              </p>
              <p style="color: #f00;">备注：该功能支持的小程序版本号：2.5.53及以上</p>
            </el-form-item>
            <div class="sub-title">结算配置</div>
            <el-form-item label="优惠预算控制：">
              <el-switch v-model="formData.EnableDiscountBudget"></el-switch>
              <p class="s-detail">用户买单产生的实际优惠金额都记为计算使用</p>
            </el-form-item>
            <el-form-item label="预算计算方式：" v-if="formData.EnableDiscountBudget" prop="DiscountBudgetType">
              <el-radio-group v-model="formData.DiscountBudgetType">
                <div>
                  <div>
                    <el-radio style="min-height: 33px;line-height: 33px;margin-right: 0;" :label="1"
                      >优惠总预算
                      <template v-if="formData.DiscountBudgetType === 1">
                        <el-form-item prop="DiscountBudgetAmountDesc1" style="display: inline-block;">
                          <el-input
                            type="text"
                            v-model.trim="formData.DiscountBudgetAmountDesc1"
                            style="width:150px;"
                            clearable
                            v-input.float="2"
                            :disabled="formData.DiscountBudgetType !== 1"
                          />
                        </el-form-item>
                        &nbsp;&nbsp;已使用预算：{{ formData.HasUsedDiscountBudgetDesc1 }}元<el-button
                          type="primary"
                          plain
                          @click="handleResetPrice"
                          style="margin-left: 10px;"
                          :disabled="formData.DiscountBudgetType !== 1"
                          >重置预算</el-button
                        >
                      </template>
                    </el-radio>
                  </div>
                  <p class="s-detail">
                    除非手动重置，将一直累计。预算达到上限后，将不再为后续用户提供与展示此优惠，重置后将重新开始计算。订单被全额退款后，预算额度与优惠权益被同时退回。
                  </p>
                </div>
                <div style="margin-top: 20px;">
                  <div>
                    <el-radio style="min-height: 33px;line-height: 33px;margin-right: 0;" :label="2"
                      >每日优惠预算
                      <template v-if="formData.DiscountBudgetType === 2">
                        <el-form-item prop="DiscountBudgetAmountDesc2" style="display: inline-block;">
                          <el-input
                            type="text"
                            v-model.trim="formData.DiscountBudgetAmountDesc2"
                            style="width:150px;"
                            clearable
                            v-input.float="2"
                            :disabled="formData.DiscountBudgetType !== 2"
                          />
                        </el-form-item>
                        &nbsp;&nbsp;今日已使用预算：{{ formData.HasUsedDiscountBudgetDesc2 }}元<el-button
                          type="primary"
                          plain
                          @click="handleResetPrice"
                          style="margin-left: 10px;"
                          :disabled="formData.DiscountBudgetType !== 2"
                          >重置预算</el-button
                        >
                      </template>
                    </el-radio>
                  </div>
                  <p class="s-detail">
                    每日使用的优惠总预算上限，每日2时自动重置。如当日预算达到上限后，用户将看到提示“今日优惠份额已被领完”的提示。订单在当日被全额退款将释放预算额度。
                  </p>
                </div>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="项目补差：">
              <el-switch v-model="formData.EnableAllowance"></el-switch>
              <p class="s-detail">
                开启项目补差后，优惠将按下方配置由项目承担一部分，从项目预充值资金池内实时划拨资金用于补贴订单的优惠部分。请关注本项目资金池余额，余额不足将造成商户补差部分收入无法到账
              </p>
            </el-form-item>
            <el-form-item label="补差预算上限：" v-show="formData.EnableAllowance">
              <el-checkbox-group v-model="formData.EnableAllowanceUpperLimit">
                <el-checkbox label="开启补差预算控制"></el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item
              label="预算上限："
              prop="AllowanceUpperLimitAmountDesc"
              :rules="[
                { required: formData.EnableAllowanceUpperLimit ? true : false, message: '请输入预算上限', trigger: 'blur' },
                {
                  pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/,
                  message: '请输入正确的格式,可保留两位小数',
                  trigger: 'blur',
                },
              ]"
              v-show="formData.EnableAllowance && formData.EnableAllowanceUpperLimit"
            >
              <div>
                <el-input
                  style="width:150px;"
                  v-model="formData.AllowanceUpperLimitAmountDesc"
                  @input="limitInputRatio($event, 'AllowanceUpperLimitAmountDesc')"
                ></el-input>
                元 已使用预算：{{ formData.HasUsedBudget }}元
                <el-button type="primary" plain @click="handleReCalc">重置预算</el-button>
              </div>
              <p class="s-detail">预算达到上限后，将不再为后续用户提供此优惠。重置预算后将重新开始统计</p>
            </el-form-item>
            <p class="sub-title">优惠配置</p>
            <div class="discount-item" v-for="(discountItem, discountIndex) in formData.DiscountConfigureList" :key="discountIndex">
              <div class="discount-item-del-btn">
                <el-button type="danger" plain @click="handleDelDiscountList(discountIndex)">删除</el-button>
              </div>
              <el-form-item
                label="适用商户："
                :prop="'DiscountConfigureList.' + discountIndex + '.ShopNames'"
                :rules="[{ required: true, message: '请选择适用商户', trigger: 'change' }]"
              >
                <el-select
                  style="width:550px"
                  v-model="discountItem.ShopNames"
                  multiple
                  class="select-readonly"
                  placeholder="请选择"
                  @focus="handleSelectShopData(discountIndex)"
                  @change="changeSelectShopData($event, discountIndex)"
                  :popper-append-to-body="false"
                >
                </el-select>
                <p class="s-detail">选择商户需要开通开通买单产品，用户在买单产品中发起买单，即可享受商户优惠配置</p>
              </el-form-item>
              <el-form-item
                label="项目补差比例："
                v-show="formData.EnableAllowance"
                :prop="'DiscountConfigureList.' + discountIndex + '.AllowanceRatio'"
                :rules="[
                  { required: formData.EnableAllowance ? true : false, message: '请输入比例', trigger: 'blur' },
                  {
                    pattern: /(^[1-9]([0-9]{0,1})?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)|^100$/,
                    message: '请输入小于100的百分比,可保留两位小数',
                    trigger: 'blur',
                  },
                ]"
              >
                <div>
                  <el-input class="c-input" style="width:150px;" v-model="discountItem.AllowanceRatio"></el-input>
                  %
                </div>
                <p class="s-detail">例如：项目补差比例80%时，此优惠规则为用户提供10元优惠，项目即承担8元，商户少收2元以实现优惠</p>
              </el-form-item>
              <el-form-item label="优惠配置：">
                <el-form-item>
                  <el-radio-group v-model="discountItem.DiscountType">
                    <el-radio label="1">统一配置</el-radio>
                    <el-radio label="2">按卡等级配置</el-radio>
                  </el-radio-group>
                </el-form-item>
                <div style="width:700px" v-show="discountItem.DiscountType == '1'">
                  <el-col v-for="(item, index) in discountItem.DiscountItemParmAllList" :key="index">
                    <el-col class="line" :span="1">满</el-col>
                    <el-col class="line" :span="4">
                      <el-form-item
                        :prop="'DiscountConfigureList.' + discountIndex + '.DiscountItemParmAllList.' + index + '.Score'"
                        :rules="[
                          { required: discountItem.DiscountType == '1' ? true : false, message: '请输入金额', trigger: 'blur' },
                          {
                            pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/,
                            message: '请输入正确的格式,可保留两位小数',
                            trigger: 'blur',
                          },
                        ]"
                      >
                        <el-input
                          class="c-input"
                          v-model="item.Score"
                          @input="limitInput($event, 'DiscountConfigureList', discountIndex, 'DiscountItemParmAllList', index, 'Score')"
                        ></el-input>
                      </el-form-item>
                    </el-col>
                    <el-col class="line c-unit" :span="3">元，立减</el-col>
                    <el-col class="line" :span="4">
                      <el-form-item
                        :prop="'DiscountConfigureList.' + discountIndex + '.DiscountItemParmAllList.' + index + '.Price'"
                        :rules="[
                          { required: discountItem.DiscountType == '1' ? true : false, message: '请输入金额', trigger: 'blur' },
                          {
                            pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/,
                            message: '请输入正确的格式,可保留两位小数',
                            trigger: 'blur',
                          },
                        ]"
                      >
                        <el-input
                          class="c-input"
                          v-model="item.Price"
                          @input="limitInput($event, 'DiscountConfigureList', discountIndex, 'DiscountItemParmAllList', index, 'Price')"
                        ></el-input>
                      </el-form-item>
                    </el-col>
                    <el-col class="line c-unit" :span="1">元</el-col>
                    <el-col :span="3"><el-button type="danger" plain @click="handleDelDisContItem(discountIndex, index)">删除</el-button></el-col>
                  </el-col>
                  <el-col>
                    <el-col class="line " :span="2"
                      ><el-link type="primary" :underline="false"
                        ><span style="text-decoration: underline;" @click="handleAddDisContItem(discountIndex)">添加</span></el-link
                      ></el-col
                    >
                  </el-col>
                </div>
                <div style="width:700px" v-show="discountItem.DiscountType == '2'">
                  <div v-for="(item, index) in discountItem.DiscountItemParmByCardList" :key="index">
                    <el-form-item :label="item.CardGradeTitle" label-width="70px">
                      <div v-for="(item2, index2) in item.ItemParmList" :key="index2">
                        <el-col>
                          <el-col class="line" :span="1">满</el-col>
                          <el-col class="line" :span="4">
                            <el-form-item
                              :prop="'DiscountConfigureList.' + discountIndex + '.DiscountItemParmByCardList.' + index + '.ItemParmList.' + index2 + '.Score'"
                              :rules="[
                                { required: discountItem.DiscountType == '2' ? true : false, message: '请输入金额', trigger: 'blur' },
                                {
                                  pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/,
                                  message: '请输入正确的格式,可保留两位小数',
                                  trigger: 'blur',
                                },
                              ]"
                            >
                              <el-input
                                class="c-input"
                                v-model="item2.Score"
                                @input="
                                  limitInputCard(
                                    $event,
                                    'DiscountConfigureList',
                                    discountIndex,
                                    'DiscountItemParmByCardList',
                                    index,
                                    'ItemParmList',
                                    index2,
                                    'Score',
                                  )
                                "
                              ></el-input>
                            </el-form-item>
                          </el-col>
                          <el-col class="line c-unit" :span="3">元，立减</el-col>
                          <el-col class="line" :span="4">
                            <el-form-item
                              :prop="'DiscountConfigureList.' + discountIndex + '.DiscountItemParmByCardList.' + index + '.ItemParmList.' + index2 + '.Price'"
                              :rules="[
                                { required: discountItem.DiscountType == '2' ? true : false, message: '请输入金额', trigger: 'blur' },
                                {
                                  pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/,
                                  message: '请输入正确的格式,可保留两位小数',
                                  trigger: 'blur',
                                },
                              ]"
                            >
                              <el-input
                                class="c-input"
                                v-model="item2.Price"
                                @input="
                                  limitInputCard(
                                    $event,
                                    'DiscountConfigureList',
                                    discountIndex,
                                    'DiscountItemParmByCardList',
                                    index,
                                    'ItemParmList',
                                    index2,
                                    'Price',
                                  )
                                "
                              ></el-input>
                            </el-form-item>
                          </el-col>
                          <el-col class="line c-unit" :span="1">元</el-col>
                          <el-col :span="3"
                            ><el-button type="danger" plain @click="handleDelDisContItemByCard(discountIndex, index, index2)">删除</el-button></el-col
                          >
                        </el-col>
                      </div>
                      <el-col>
                        <el-col class="line " :span="2"
                          ><el-link type="primary" :underline="false"
                            ><span style="text-decoration: underline;" @click="handleAddDisContItemByCard(discountIndex, index)">添加</span></el-link
                          ></el-col
                        >
                      </el-col>
                    </el-form-item>
                  </div>
                </div>
              </el-form-item>
            </div>
            <div style="width:802px">
              <el-button type="primary" style="width:100%" @click="handleAddDiscountList">添加</el-button>
            </div>
            <el-divider></el-divider>
            <el-form-item>
              <el-button type="primary" @click="handleSave('formData')">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog title="提示" :visible.sync="dialogVisible" width="30%">
      <!-- <span v-show="dialogType == 1">将重置活动期间的使用次数，开始重新统计</span> -->
      <span v-show="dialogType == 2">将重置此前统计的预算已使用金额，开始重新统计</span>
      <span v-show="dialogType == 3">
        <template v-if="formData.DiscountBudgetType === 1">
          将重置已使用优惠预算，开始重新统计
        </template>
        <template v-if="formData.DiscountBudgetType === 2">
          将重置今日已使用优惠预算，开始重新统计
        </template>
      </span>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="handleConfirm">确 定</el-button>
      </span>
    </el-dialog>
    <el-dialog title="提示" :visible.sync="zeroDialogVisible" width="30%">
      <span>满减金额有为0的金额，是否仍然保存？</span>
      <span slot="footer" class="dialog-footer">
        <el-button @click="zeroDialogVisible = false">否</el-button>
        <el-button type="primary" @click="handleConfirmZero">是</el-button>
      </span>
    </el-dialog>
    <select-shop ref="selectShopRef" @select-info="getSelectShop" :data="selectData[currentDiscountIndex]" :selected="selectData" :mid="MallID"></select-shop>
  </div>
</template>

<script>
import SelectShop from '@/components/SelectShop'
import common from '@/utils/common'
import { editFullMinusRightsSet, editFullMinusBudget, getFullMinusRightsSet, editFullMinusRightSetTime } from '@/api/pay'
export default {
  components: {
    SelectShop,
  },
  data() {
    const validateDiscountBudgetType = (rule, value, callback) => {
      if (this.formData.EnableDiscountBudget && !value) {
        callback(new Error(rule.message))
      } else {
        callback()
      }
    }

    const validateDiscountBudgetAmountDesc1 = (rule, value, callback) => {
      if (this.formData.EnableDiscountBudget && this.formData.DiscountBudgetType === 1 && value === '') {
        callback(new Error(rule.message))
      } else {
        callback()
      }
    }

    const validateDiscountBudgetAmountDesc2 = (rule, value, callback) => {
      if (this.formData.EnableDiscountBudget && this.formData.DiscountBudgetType === 2 && value === '') {
        callback(new Error(rule.message))
      } else {
        callback()
      }
    }

    return {
      dialogType: '',
      dialogVisible: false,
      zeroDialogVisible: false,
      daysCheckList: [
        {
          value: '周一',
          label: 1,
        },
        {
          value: '周二',
          label: 2,
        },
        {
          value: '周三',
          label: 3,
        },
        {
          value: '周四',
          label: 4,
        },
        {
          value: '周五',
          label: 5,
        },
        {
          value: '周六',
          label: 6,
        },
        {
          value: '周日',
          label: 0,
        },
      ],
      ruleList: [
        {
          label: '工作日',
          value: 2,
        },
        {
          label: '节假日',
          value: 1,
        },
        {
          label: '指定星期',
          value: 3,
        },
      ],
      typeList: [
        {
          label: '长期优惠',
          value: 1,
        },
        {
          label: '定期优惠',
          value: 2,
        },
        {
          label: '周期优惠',
          value: 3,
        },
      ],
      cTypeList: [
        {
          label: '折扣优惠',
          value: 1,
        },
        {
          label: '每笔金额优惠',
          value: 2,
        },
      ],
      mTypeList: [
        {
          label: '不限制',
          value: 0,
        },
        {
          label: '每日首笔',
          value: 1,
        },
        {
          label: '每会员首笔',
          value: 2,
        },
      ],
      uTypeList: [
        {
          label: '所有人（包括游客）',
          value: '0',
        },
        {
          label: '用户或会员',
          value: '1',
        },
      ],
      DiscountItemParmByCardListDefault: [
        {
          CardGradeTitle: '金卡',
          ItemParmList: [
            {
              Score: '', //满
              Price: '', //减
            },
          ],
        },
        {
          CardGradeTitle: '钻石卡',
          ItemParmList: [
            {
              Score: '', //满
              Price: '', //减
            },
          ],
        },
      ],
      formData: {
        DateValidityType: 0,
        OrderTime: [],
        ConvertTimeType: '',
        UnLimitType: '0',
        IntellectSwitch: true, //智选开关
        EnableAllowance: false,
        AllowanceRatio: 0,
        EnableAllowanceUpperLimit: false,
        AllowanceUpperLimitAmountDesc: 0,
        AllowanceUpperLimitAmount: 0,
        HasUsedBudget: 0,
        Days: [],
        DailyPersonLimit: 0,
        PeriodLimit: 0,
        DiscountConfigureList: [
          {
            AllowanceRatio: '',
            ShopIds: [],
            ShopNames: [],
            DiscountType: '1', //优惠配置单选
            //统一配置列表
            DiscountItemParmAllList: [
              {
                Score: '', //满
                Price: '', //减
              },
            ],
            //优惠配置--按卡等级配置
            DiscountItemParmByCardList: [
              {
                CardGradeTitle: '金卡',
                ItemParmList: [
                  {
                    Score: '', //满
                    Price: '', //减
                  },
                ],
              },
              {
                CardGradeTitle: '钻石卡',
                ItemParmList: [
                  {
                    Score: '', //满
                    Price: '', //减
                  },
                ],
              },
            ],
          },
        ],
        EnableDiscountBudget: false,
        DiscountBudgetType: 0,
        DiscountBudgetAmountDesc1: '',
        DiscountBudgetAmountDesc2: '',
        HasUsedDiscountBudgetDesc1: 0,
        HasUsedDiscountBudgetDesc2: 0,
      },
      MallID: 0,
      selectData: [],
      rulesPrice: [
        { required: false, message: '请输入金额', trigger: 'blur' },
        { pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/, message: '请输入正确的格式,可保留两位小数', trigger: 'blur' },
      ],
      rulesProportion: [
        { required: false, message: '请输入比例', trigger: 'blur' },
        { pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/, message: '请输入正确的格式,可保留两位小数', trigger: 'blur' },
      ],
      rulesLimit: [
        { required: false, message: '请输入预算上限', trigger: 'blur' },
        { pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/, message: '请输入正确的格式,可保留两位小数', trigger: 'blur' },
      ],
      formRules: {
        DiscountBudgetType: [{ required: true, validator: validateDiscountBudgetType, message: '请选择预算计算方式', trigger: 'blur' }],
        DiscountBudgetAmountDesc1: [{ required: true, validator: validateDiscountBudgetAmountDesc1, message: '请输入优惠总预算', trigger: 'blur' }],
        DiscountBudgetAmountDesc2: [{ required: true, validator: validateDiscountBudgetAmountDesc2, message: '请输入每日优惠预算', trigger: 'blur' }],
      },
      currentDiscountIndex: 0,
      CardScoreSetList: [],
      dailyError: '',
      isInputError: false,
    }
  },
  created() {
    let { MallID, mallID } = this.$route.query
    this.MallID = MallID || mallID
  },
  mounted() {
    this.getRandomRightsSet()
  },
  methods: {
    limitInputRatio(value, name) {
      this.formData[name] =
        ('' + value) // 第一步：转成字符串
          .replace(/[^\d^\.]+/g, '') // 第二步：把不是数字，不是小数点的过滤掉
          .replace(/^0+(\d)/, '$1') // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
          .replace(/^\./, '0.') // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
          .match(/^\d*/g)[0] || '' // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数
    },
    limitInputDaily() {
      if (this.formData.UnLimitType == '1') {
        if (this.formData.DailyPersonLimit == '') {
          this.dailyError = '请输入次数'
          this.isInputError = true
        } else {
          this.dailyError = ''
          this.isInputError = false
        }
      }
    },
    changeRadio() {
      if (this.formData.UnLimitType != '1') {
        this.dailyError = ''
        this.isInputError = false
      } else {
        if (this.formData.DailyPersonLimit == '') {
          this.dailyError = '请输入次数'
          this.isInputError = true
        }
      }
    },
    limitInput(value, f_name, discountIndex, s_name, index, name) {
      this.formData[f_name][discountIndex][s_name][index][name] =
        ('' + value) // 第一步：转成字符串
          .replace(/[^\d^\.]+/g, '') // 第二步：把不是数字，不是小数点的过滤掉
          .replace(/^0+(\d)/, '$1') // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
          .replace(/^\./, '0.') // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
          .match(/^\d*(\.?\d{0,2})/g)[0] || '' // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数
    },
    limitInputCard(value, f_name, discountIndex, s_name, index, t_name, index2, name) {
      this.formData[f_name][discountIndex][s_name][index][t_name][index2][name] =
        ('' + value) // 第一步：转成字符串
          .replace(/[^\d^\.]+/g, '') // 第二步：把不是数字，不是小数点的过滤掉
          .replace(/^0+(\d)/, '$1') // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
          .replace(/^\./, '0.') // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
          .match(/^\d*(\.?\d{0,2})/g)[0] || '' // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数
    },
    DateValidityTypeChange(labelV) {
      if (labelV != 2 && this.formData.UnLimitType == 2) {
        this.formData.UnLimitType = '0'
      }
    },
    /**
     * 添加优惠配置--统一配置
     */
    handleAddDisContItem(index) {
      let item = {
        Score: '', //满
        Price: '', //减
      }
      this.formData.DiscountConfigureList[index].DiscountItemParmAllList.push(item)
    },
    /**
     * 删除优惠配置--统一配置
     */
    handleDelDisContItem(discountIndex, index) {
      this.formData.DiscountConfigureList[discountIndex].DiscountItemParmAllList.splice(index, 1)
    },
    /**
     * 添加优惠配置--按卡等级配置
     */
    handleAddDisContItemByCard(discountIndex, index) {
      let item = {
        Score: '', //满
        Price: '', //减
      }
      // let ItemParmList = this.formData.DiscountConfigureList[discountIndex].DiscountItemParmByCardList[index].ItemParmList
      this.formData.DiscountConfigureList[discountIndex].DiscountItemParmByCardList[index].ItemParmList.push(item)
    },
    handleDelDisContItemByCard(discountIndex, index, index2) {
      this.formData.DiscountConfigureList[discountIndex].DiscountItemParmByCardList[index].ItemParmList.splice(index2, 1)
    },
    handleAddDiscountList() {
      let DiscountItemParmByCardListDefault = []
      this.CardScoreSetList.forEach(item => {
        DiscountItemParmByCardListDefault.push({
          CardGradeID: item.CardGradeID,
          CardGradeTitle: item.CardGradeTitle,
          ItemParmList: [
            {
              Score: '',
              Price: '',
            },
          ],
        })
      })
      let DiscountItemParmByCardList = DiscountItemParmByCardListDefault
      let item = {
        ShopIds: [],
        ShopNames: [],
        DiscountType: '1', //优惠配置单选
        //统一配置列表
        DiscountItemParmAllList: [
          {
            Score: '', //满
            Price: '', //减
          },
        ],
        //优惠配置--按卡等级配置
        DiscountItemParmByCardList,
      }
      this.formData.DiscountConfigureList.push(item)
    },
    handleDelDiscountList(index) {
      this.formData.DiscountConfigureList.splice(index, 1)
      this.selectData.splice(index, 1)
    },
    async getRandomRightsSet() {
      let res = await getFullMinusRightsSet({ MallID: this.MallID })
      if (res.m == 1) {
        let data = res.d

        this.formData.DateValidityType = data.DateValidityType
        this.formData.StartTime = data.StartTime || ''
        this.formData.EndTime = data.EndTime || ''
        if (this.formData.DateValidityType == 2) {
          this.formData.OrderTime.push(`${this.formData.StartTime}`)
          this.formData.OrderTime.push(`${this.formData.EndTime}`)
        } else if (this.formData.DateValidityType == 3) {
          this.formData.ConvertTimeType = data.ConvertTimeType == 0 ? '' : data.ConvertTimeType
          if (this.formData.ConvertTimeType == 3) {
            this.formData.Days = data.Days || []
          }
        }

        this.formData.UnLimitType = data.UseFrequency + ''
        this.formData.DailyPersonLimit = this.formData.UnLimitType == 1 ? data.UsedTimesDailyLimit + '' : ''
        this.formData.IntellectSwitch = data.IsIntellegent
        this.formData.EnableAllowance = data.EnableAllowance
        // this.formData.AllowanceRatio = data.EnableAllowance ? data.AllowanceRatio : 0
        this.formData.EnableAllowanceUpperLimit = data.EnableAllowanceUpperLimit
        this.formData.AllowanceUpperLimitAmountDesc = this.formData.EnableAllowanceUpperLimit ? common.signFigures(data.AllowanceUpperLimitAmount / 100) : 0
        this.formData.HasUsedBudget = this.formData.EnableAllowanceUpperLimit ? common.signFigures(data.HasUsedBudget / 100) : 0
        let dataDetail = data.Details
        let DiscountItemParmByCardListDefault = []

        dataDetail.forEach((item, index) => {
          item.DiscountItemParmByCardList = []
          if (item.DiscountType == 1) {
            item.DiscountItemParmAllList.forEach(itemD => {
              itemD.Score = itemD.Score == null ? '' : itemD.Score / 100
              itemD.Price = itemD.Price == null ? '' : itemD.Price / 100
            })
          } else if (item.DiscountType == 2) {
            item.DiscountItemParmAllList = [
              {
                Score: '', //满
                Price: '', //减
              },
            ]
          }
          item.CardScoreSetList.forEach(itemC => {
            let ItemParmList = [
              {
                Score: itemC.Score == null ? '' : itemC.Score / 100,
                Price: itemC.Price == null ? '' : itemC.Price / 100,
              },
            ]
            item.DiscountItemParmByCardList.push({
              CardGradeID: itemC.CardGradeID,
              CardGradeTitle: itemC.CardGradeTitle,
              ItemParmList: ItemParmList,
            })
          })
          item.DiscountType = item.DiscountType + ''
          this.selectData[index] = item.ShopIds
          //初始化Shops
          let Shops = []
          item.ShopIds.map(function(c, i) {
            Shops.push({
              ID: c,
              Name: item.ShopNames[i],
            })
          })
          item.Shops = Shops
        })
        this.CardScoreSetList = dataDetail[0].CardScoreSetList
        this.DiscountItemParmByCardListDefault = { ...DiscountItemParmByCardListDefault }
        this.formData.DiscountConfigureList = dataDetail

        this.formData.EnableDiscountBudget = data.EnableDiscountBudget
        this.formData.DiscountBudgetType = data.DiscountBudgetType || 0

        const discountBudgetAmount = data.DiscountBudgetAmount ? common.priceToYuan(data.DiscountBudgetAmount, true) : ''
        const hasUsedDiscountBudget = data.HasUsedDiscountBudget ? common.priceToYuan(data.HasUsedDiscountBudget, true) : 0

        if (this.formData.DiscountBudgetType == 1) {
          this.formData.DiscountBudgetAmountDesc1 = discountBudgetAmount
          this.formData.DiscountBudgetAmountDesc2 = ''
          this.formData.HasUsedDiscountBudgetDesc1 = hasUsedDiscountBudget
          this.formData.HasUsedDiscountBudgetDesc2 = 0
        } else if (this.formData.DiscountBudgetType == 2) {
          this.formData.DiscountBudgetAmountDesc1 = ''
          this.formData.DiscountBudgetAmountDesc2 = discountBudgetAmount
          this.formData.HasUsedDiscountBudgetDesc1 = 0
          this.formData.HasUsedDiscountBudgetDesc2 = hasUsedDiscountBudget
        } else {
          this.formData.DiscountBudgetAmountDesc1 = ''
          this.formData.DiscountBudgetAmountDesc2 = ''
          this.formData.HasUsedDiscountBudgetDesc1 = 0
          this.formData.HasUsedDiscountBudgetDesc2 = 0
        }
      }
    },
    getSelectShop(e) {
      let ShopIds = []
      let ShopNames = []
      e.forEach(item => {
        ShopNames.push(item.Name)
        ShopIds.push(item.ID)
      })
      let index = this.currentDiscountIndex
      this.formData.DiscountConfigureList[index].Shops = e
      this.formData.DiscountConfigureList[index].ShopNames = ShopNames
      this.formData.DiscountConfigureList[index].ShopIds = ShopIds
      this.selectData[index] = ShopIds
    },
    handleSelectShopData(index) {
      this.currentDiscountIndex = index
      this.$refs.selectShopRef.show()
    },
    changeSelectShopData(event, discountIndex) {
      let Shops = this.formData.DiscountConfigureList[discountIndex].Shops
      // let ShopNames = this.formData.DiscountConfigureList[discountIndex].ShopNames
      let newShopIds = []

      event.forEach(item => {
        Shops.forEach(item2 => {
          if (item == item2.Name) {
            let shopId = item2.ID
            newShopIds.push(shopId)
          }
        })
      })
      this.selectData[discountIndex] = newShopIds
      this.formData.DiscountConfigureList[discountIndex].ShopIds = newShopIds
    },
    // handleResetRecord() {
    //   this.dialogType = 1
    //   this.dialogVisible = !this.dialogVisible
    // },
    handleReCalc() {
      this.dialogType = 2
      this.dialogVisible = !this.dialogVisible
    },
    handleResetPrice() {
      this.dialogType = 3
      this.dialogVisible = !this.dialogVisible
    },
    handleConfirm() {
      this.handleTime(this.dialogType)
    },
    async handleTime(type) {
      let res = null
      let postData = {}
      if (type == 1 || type == 2) {
        postData = {
          MallID: this.MallID,
          EditTimeType: type,
        }
        res = await editFullMinusRightSetTime(postData)
      } else if (type == 3) {
        postData = {
          MallID: this.MallID,
        }
        res = await editFullMinusBudget(postData)
      }
      if (res.m == 1) {
        this.$message.success('操作成功')
        this.getRandomRightsSet()
      } else {
        this.$message.error(res.e)
      }
      this.dialogVisible = !this.dialogVisible
    },
    handleConfirmZero() {
      this.zeroDialogVisible = !this.zeroDialogVisible
      this.handleSubmit('formData')
    },
    handleSave(formName) {
      // 前置判断
      if (this.checkZero()) {
        this.zeroDialogVisible = !this.zeroDialogVisible
        return
      } else {
        this.handleSubmit(formName)
      }
    },
    handleSubmit(formName) {
      if (this.checkModel()) {
        this.$refs[formName].validate(valid => {
          if (valid) {
            this.save()
          } else {
            this.$message({
              type: 'error',
              message: '保存失败，请检查数据填写是否正确！',
              offset: 80,
            })
          }
        })
      }
    },
    checkZero() {
      let d = false
      this.formData.DiscountConfigureList.forEach(item => {
        if (item.DiscountType == '1') {
          item.DiscountItemParmAllList.forEach(i => {
            if (i.Score == '0' || i.Price == '0') {
              d = true
            }
          })
        } else if (item.DiscountType == '2') {
          item.DiscountItemParmByCardList.forEach(j => {
            j.ItemParmList.forEach(item2 => {
              if (item2.Score == '0' || item2.Price == '0') {
                d = true
              }
            })
          })
        }
      })
      return d
    },
    checkModel() {
      let flag = true,
        msg = ''
      if (this.formData.DailyPersonLimit == '' && this.formData.UnLimitType == '1') {
        msg += `请输入优惠可享频率次数|`
        flag = false
      }
      if (this.formData.DateValidityType == 3) {
        if (this.formData.ConvertTimeType == '') {
          msg += `周期优惠必须选择周期规则|`
          flag = false
        } else if (this.formData.ConvertTimeType == 3 && !this.formData.Days.length) {
          msg += `周期优惠必须选择星期配置|`
          flag = false
        }
      } else if (this.formData.DateValidityType == 2 && this.formData.OrderTime.length != 2) {
        msg += `活动时间段必须选择|`
        flag = false
      }

      // if (this.formData.EnableAllowance) {
      //   msg += `请输入启用补差比例|`
      //   flag = false
      // }
      // if (this.selectData.length == 0) {
      //   msg += `请选择适用买单商户|`
      //   flag = false
      // } else {
      //   this.selectData.forEach(item => {
      //     flag = flag && item.length > 0
      //   })
      // }
      if (!flag) {
        msg = msg.substring(0, msg.length - 1)
        this.$message.error(msg)
      }
      return flag
    },
    async save() {
      // debugger
      let flag = true
      this.formData.MallID = this.MallID
      this.formData.DateValidityTypeValue = this.formData.DateValidityType
      switch (this.formData.DateValidityType) {
        case 1:
          this.formData.ConvertTimeType = 0
          this.formData.Days = []
          this.formData.StartTime = ''
          this.formData.EndTime = ''
          break
        case 2:
          this.formData.ConvertTimeType = 0
          this.formData.Days = []
          this.formData.StartTime = this.formData.OrderTime[0]
          this.formData.EndTime = this.formData.OrderTime[1]
          break
        case 3:
          this.formData.StartTime = ''
          this.formData.EndTime = ''
          break
      }
      this.formData.ConvertTimeTypeValue = this.formData.ConvertTimeType

      this.formData.UseFrequency = this.formData.UnLimitType
      this.formData.UsedTimesDailyLimit = 0
      if (this.formData.UseFrequency == 1) {
        this.formData.UsedTimesDailyLimit = this.formData.DailyPersonLimit
      }
      this.formData.IsIntellegent = this.formData.IntellectSwitch
      if (this.formData.EnableAllowanceUpperLimit) {
        this.formData.AllowanceUpperLimitAmount = this.formData.AllowanceUpperLimitAmountDesc * 100
      }
      // 优惠配置组
      this.formData.Details = []
      if (this.formData.DiscountConfigureList.length == 0) {
        this.$message.error(`请进行优惠配置`)
        return
      }
      this.formData.DiscountConfigureList.forEach(item => {
        let AllowanceRatio = 0
        if (this.formData.EnableAllowance) {
          AllowanceRatio = item.AllowanceRatio
        }
        let DiscountType = item.DiscountType
        var tempA = {
          ShopIds: item.ShopIds,
          ShopNames: item.ShopNames,
          AllowanceRatio: AllowanceRatio,
          DiscountType: DiscountType,
        }
        let tempArr = []
        if (DiscountType == 1) {
          tempA['CardScoreSetList'] = []
          item.DiscountItemParmAllList.forEach((itemG, index) => {
            tempArr.push({
              IndexValue: index,
              Score: itemG.Score * 100,
              Price: itemG.Price * 100,
            })
          })
          tempA['DiscountItemParmAllList'] = tempArr
        } else if (DiscountType == 2) {
          tempA['DiscountItemParmAllList'] = []
          item.DiscountItemParmByCardList.forEach(itemG => {
            itemG.ItemParmList.forEach((itemDetail, IndexValue) => {
              tempArr.push({
                CardGradeID: itemG.CardGradeID,
                CardGradeTitle: itemG.CardGradeTitle,
                IndexValue: IndexValue,
                Score: itemDetail.Score * 100,
                Price: itemDetail.Price * 100,
              })
            })
          })
          tempA['CardScoreSetList'] = tempArr
        }
        this.formData.Details.push(tempA)
      })

      if (this.formData.EnableDiscountBudget && this.formData.DiscountBudgetType) {
        const type = this.formData.DiscountBudgetType
        this.formData.DiscountBudgetAmount = this.formData[`DiscountBudgetAmountDesc${type}`] ? this.formData[`DiscountBudgetAmountDesc${type}`] * 100 : ''
        this.formData.HasUsedDiscountBudget = this.formData[`HasUsedDiscountBudgetDesc${type}`] ? this.formData[`HasUsedDiscountBudgetDesc${type}`] * 100 : 0
      }

      if (!flag) {
        this.$message.error(`优惠配置有误，请确认后重新提交`)
        return
      }

      let res = await editFullMinusRightsSet(this.formData)

      if (res.m == 1) {
        // this.$message.success('保存成功')
        this.$router.push({ name: 'configIndex', query: { mallID: this.$route.query.mallID } })
      } else {
        this.$message.error(res.e)
      }
    },
  },
}
</script>

<style lang="scss">
/* 隐藏el-select下拉框 */
.select-readonly .el-select-dropdown {
  display: none !important;
}
</style>

<style lang="scss" scoped>
.c-item {
  font-size: 14px;
  padding: 10px 0;
}
.c-input {
  width: 100%;
}
.c-unit {
  text-align: center;
}
.disflex {
  display: flex;
}
.ruleGroup {
  width: 500px;
  border-bottom: 1px solid #eee;
  margin-bottom: 10px;
}
.ruleGroup:last-child {
  border-bottom: none;
}
.ruleName {
  min-width: 120px;
  text-align: right;
  margin-right: 15px;
}
.discount-item {
  border: 1px solid #e1e1e1;
  border-radius: 12px;
  width: 800px;
  padding-top: 30px;
  position: relative;
  margin-bottom: 20px;
}
.discount-item-del-btn {
  position: absolute;
  right: 10px;
  top: 10px;
}
::v-deep .input-is-error input {
  border-color: #f56c6c;
}
</style>
