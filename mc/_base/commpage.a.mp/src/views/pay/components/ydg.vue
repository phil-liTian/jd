<template>
  <div class="app-container compay-container">
    <div class="mg-box">
      <div class="mg-con-box" ref="resizableElement">
        <div class="mg-edit-box">
          <el-form :model="form" label-width="140px" size="large">
            <el-form-item label="资格限制启用">
              <el-switch v-model="form.Enabled" @change="enableHandle"></el-switch>
            </el-form-item>
          </el-form>
          <el-form ref="form" :model="form" :rules="rules" label-width="140px" size="large" :disabled="!form.Enabled">
            <!-- <el-form-item label="资格限制启用">
              <el-switch v-model="form.delivery"></el-switch>
            </el-form-item> -->

            <el-form-item label="时间限制">
              <div>
                <el-switch v-model="form.IsSupportTime"></el-switch>
                <el-form-item prop="TimeStart" v-if="form.IsSupportTime" label="">
                  可用时间段：
                  <el-date-picker v-model="startEndTime" type="datetimerange" value-format="yyyy-MM-dd HH:mm"
                    format="yyyy-MM-dd HH:mm" range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期"
                    :default-time="['00:00:00', '23:59:59']">
                  </el-date-picker>
                </el-form-item>
              </div>
            </el-form-item>

            <el-form-item label="星期限制">
              <div>
                <el-switch v-model="form.IsSupportWeek"></el-switch>
                <template v-if="form.IsSupportWeek">
                  <el-form-item prop="WeekLimit" label="">
                    <el-checkbox-group v-model="form.WeekLimit">
                      <el-checkbox :label="1">周一</el-checkbox>
                      <el-checkbox :label="2">周二</el-checkbox>
                      <el-checkbox :label="3">周三</el-checkbox>
                      <el-checkbox :label="4">周四</el-checkbox>
                      <el-checkbox :label="5">周五</el-checkbox>
                      <el-checkbox :label="6">周六</el-checkbox>
                      <el-checkbox :label="0">周日</el-checkbox>
                    </el-checkbox-group>
                  </el-form-item>
                  <el-form-item style="margin-top: 20px;" prop="DailyPartTimeList" class="">
                    <el-checkbox v-model="form.IsSupportWeekTime">设置每日可用时间段</el-checkbox>
                    <el-button v-if="form.IsSupportWeekTime" type="primary" size="small" @click="handleAddDailyPartTime"
                      style="margin-left: 10px;">新增</el-button>
                    <p style="color: #999;font-size: 12px;">
                      若不填写适用时间，则默认可用时间段为每日00:00:00 - 23:59:59
                    </p>
                    <div class="time-list" v-if="dailyPartTimeList?.length">
                      <div class="time-item" v-for="(item, index) in dailyPartTimeList" :key="index">
                        <el-time-select size="small" v-model="item.TimeBegin" value-format="HH:mm" format="HH:mm"
                          :picker-options="{
                            start: '00:00',
                            step: '00:01',
                            end: '23:59'
                          }" placeholder="开始时间">
                        </el-time-select>
                        &nbsp;至&nbsp;
                        <el-time-select size="small" v-model="item.TimeEnd" value-format="HH:mm" format="HH:mm"
                          :picker-options="{
                            start: '00:00',
                            step: '00:01',
                            end: '23:59'
                          }" placeholder="结束时间">
                        </el-time-select>
                        <el-button size="small" style="margin-left: 10px;"
                          @click="handleDeleteDailyPartTime(index)">删除</el-button>
                      </div>
                    </div>
                  </el-form-item>
                </template>
              </div>
            </el-form-item>

            <el-form-item label="可参与用户类型" :prop="form.Enabled ? 'UserLimitType' : ''">
              <el-checkbox-group v-model="form.UserLimitType">
                <el-checkbox :label="1">游客</el-checkbox>
                <el-checkbox :label="2">用户</el-checkbox>
                <el-checkbox :label="3">会员</el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item label="参与次数" prop="LimitType">
              <div>
                <el-radio v-model="form.LimitType" :label="0">不限制</el-radio>
              </div>
              <!-- <div class="mg-b-10">
                <el-radio v-model="form.LimitType" :label="1">全生命周期次数限制</el-radio>
                <el-input
                  v-model.number="form.CountOne"
                  placeholder="请输入内容"
                  class="wd-150"
                  clearable
                ></el-input>
                次
              </div>
              <div class="mg-b-10">
                <el-radio v-model="form.LimitType" :label="2">周期次数限制</el-radio>
                <el-select
                  v-model="form.LimitFrequencySec"
                  placeholder="请选择"
                  class="mg-r-10 wd-150"
                >
                  <el-option
                    v-for="item in weekoptions"
                    :key="item.value"
                    :label="item.label"
                    :value="item.value"
                  >
                  </el-option>
                </el-select>
                <el-input
                  v-model.number="form.CountSec"
                  placeholder="请输入内容"
                  class="wd-150"
                  clearable
                ></el-input>
                次
              </div>
              <div class="mg-b-10">
                <el-radio v-model="form.LimitType" :label="3">按日次数限制</el-radio>
                <el-select
                  v-model="form.LimitFrequencyThird"
                  placeholder="请选择"
                  class="mg-r-10 wd-150"
                >
                  <el-option
                    v-for="item in weekoptions2"
                    :key="item.value"
                    :label="item.label"
                    :value="item.value"
                  >
                  </el-option>
                </el-select>
                <el-select
                  v-model="form.LimitItem"
                  placeholder="请选择"
                  multiple
                  class="mg-r-10 wd-150"
                >
                  <el-option
                    v-for="item in weeksoptions"
                    :key="item.value"
                    :label="item.label"
                    :value="item.value"
                  >
                  </el-option>
                </el-select>
                <span>各</span>
                <el-input
                  v-model.number="form.CountThird"
                  clearable
                  placeholder="请输入内容"
                  class="wd-150 mg-l-10"
                ></el-input>
                次
              </div> -->
              <div class="el-form-item__error" v-show="isShowError">{{ errorText }}</div>
            </el-form-item>
            <el-form-item label="" prop="CountOne">
              <div class="mg-b-10">
                <el-radio v-model="form.LimitType" :label="1">全生命周期次数限制</el-radio>
                <el-input v-model="form.CountOne" placeholder="请输入内容" class="wd-150" clearable></el-input>
                次
              </div>
            </el-form-item>
            <el-form-item label="" prop="CountSec">
              <div class="mg-b-10">
                <el-radio v-model="form.LimitType" :label="2">周期次数限制</el-radio>
                <el-select v-model="form.LimitFrequencySec" placeholder="请选择" class="mg-r-10 wd-150">
                  <el-option v-for="item in weekoptions" :key="item.value" :label="item.label" :value="item.value">
                  </el-option>
                </el-select>
                <el-input v-model="form.CountSec" placeholder="请输入内容" class="wd-150" clearable></el-input>
                次
              </div>
            </el-form-item>
            <el-form-item label="" prop="CountThird">
              <div class="mg-b-10">
                <el-radio v-model="form.LimitType" :label="3">按日次数限制</el-radio>
                <el-select v-model="form.LimitFrequencyThird" @change="limitHandle" placeholder="请选择"
                  class="mg-r-10 wd-150">
                  <el-option v-for="item in weekoptions2" :key="item.value" :label="item.label" :value="item.value">
                  </el-option>
                </el-select>
                <el-select key="day_1" v-if="form.LimitFrequencyThird == 2" v-model="form.LimitItem" placeholder="请选择"
                  multiple class="mg-r-10 wd-150">
                  <el-option v-for="item in weeksoptions" :key="item.value" :label="item.label" :value="item.value">
                  </el-option>
                </el-select>
                <el-select key="day_2" v-if="form.LimitFrequencyThird == 3" v-model="form.LimitItem" placeholder="请选择"
                  multiple class="mg-r-10 wd-150">
                  <el-option v-for="item in dayoptions" :key="item.value" :label="item.label" :value="item.value">
                  </el-option>
                </el-select>
                <span>各</span>
                <el-input v-model="form.CountThird" clearable placeholder="请输入内容" class="wd-150 mg-l-10"></el-input>
                次
              </div>
            </el-form-item>

            <el-form-item label="高级条件限制">
              <el-switch v-model="form.AdvancedEnabled" @change="seniorChangeHandle"></el-switch>
              <template v-if="form.AdvancedEnabled">
                <el-radio-group v-model="form.AdvancedType" @change="advancedHandle">
                  <el-radio :label="0" class="mg-l-20"> 需下列条件全部满足 </el-radio>
                  <el-radio :label="1" class="mg-l-20"> 需同时满足下列条件中 </el-radio>
                </el-radio-group>
                <el-select v-model="form.AdvancedCount" placeholder="请选择" clearable class="mg-l-10 wd-150">
                  <el-option v-for="item in numberoptions" :key="item.value" :label="item.label" :value="item.value">
                  </el-option>
                </el-select>
              </template>
            </el-form-item>
            <template v-if="form.AdvancedEnabled">
              <div v-for="(item, index) in form.AdvancedTerms" :key="index">
                <el-form-item :label="titleobj[item.Type]" :prop="propHandle(item.Type, index)"
                  :rules="ruleHandle(item)">
                  <el-switch v-model="item.Enabled" @change="swHandle(item.Type, index, $event)"></el-switch>
                  <el-checkbox-group v-model="item.TermList" :disabled="!item.Enabled"
                    v-if="item.Type == 1 && item.Enabled">
                    <el-checkbox v-for="item in memberCard" :label="item.ID" :key="item.ID">
                      {{ item.Name }}
                    </el-checkbox>
                  </el-checkbox-group>
                  <el-checkbox-group v-model="item.TermList" :disabled="!item.Enabled"
                    v-if="item.Type == 2 && item.Enabled">
                    <el-checkbox v-for="item in paiedMemberCard" :label="item.ID" :key="item.ID">
                      {{ item.Name }}
                    </el-checkbox>
                  </el-checkbox-group>
                  <el-link type="primary" :href="tagsrc" target="_blank" class="mg-l-20"
                    v-show="item.Type == 5 && item.Enabled" :disabled="!item.Enabled || !form.Enabled">去配置标签</el-link>
                  <el-link type="primary" :href="medalsrc" target="_blank" class="mg-l-20"
                    v-show="item.Type == 3 && item.Enabled" :disabled="!item.Enabled || !form.Enabled">去配置勋章</el-link>
                  <div v-show="item.Type == 4 && item.Enabled">
                    当日消费满<el-input v-model="item.ConsumAmount" clearable placeholder="请输入金额" :disabled="!item.Enabled"
                      class="wd-150 mg-l-10 mg-r-10"></el-input>元时，可获资格
                  </div>
                </el-form-item>
                <template v-if="item.Type == 5 && item.Enabled">
                  <div class="pd-l-75">
                    <el-form-item label="选择标签" :prop="`AdvancedTerms.${index}.TermNameList`" :rules="{
                      required: item.Enabled ? true : false,
                      message: messages[item.Type],
                      trigger: 'change'
                    }">
                      <el-select v-model="item.TermNameList" multiple clearable filterable placeholder="请选择"
                        :disabled="!item.Enabled" style="width: 90%" @change="handleTermChange($event, item, index)">
                        <el-option v-for="item in tagoptions" :key="item.ID" :label="item.Name" :value="item.Name">
                        </el-option>
                      </el-select>
                      <div class="help-block">标签D+1更新，无当日新增数据</div>
                    </el-form-item>
                    <el-form-item label="判断逻辑">
                      <el-radio-group v-model="item.MedalCheckType" :disabled="!item.Enabled"
                        @change="handleCheckTypeChange($event, index)">
                        <el-radio :label="0">有以上任意标签时</el-radio>
                        <el-radio :label="1">需拥有以上全部时</el-radio>
                        <el-radio :label="2">需拥有以上
                          <el-form-item label="" style="display: inline-block;"
                            :prop="`AdvancedTerms.${index}.MedalCheckNum`" :rules="ruleHandleCheckNum(item)">
                            <el-input v-model.number="item.MedalCheckNum" clearable class="wd-100"></el-input>
                          </el-form-item>
                          个时</el-radio>
                      </el-radio-group>
                    </el-form-item>
                  </div>
                </template>
                <template v-if="item.Type == 3 && item.Enabled">
                  <div class="pd-l-75">
                    <el-form-item label="选择勋章" :prop="`AdvancedTerms.${index}.TermList`" :rules="{
                      required: item.Enabled ? true : false,
                      message: messages[item.Type],
                      trigger: 'change'
                    }">
                      <el-select v-model="item.TermList" multiple clearable filterable placeholder="请选择"
                        :disabled="!item.Enabled" style="width: 90%" @change="handleTermChange($event, item, index)">
                        <el-option v-for="item in medaloptions" :key="item.ID" :label="item.Name" :value="item.ID">
                        </el-option>
                      </el-select>
                    </el-form-item>
                    <el-form-item label="判断逻辑">
                      <el-radio-group v-model="item.MedalCheckType" :disabled="!item.Enabled"
                        @change="handleCheckTypeChange($event, index)">
                        <el-radio :label="0">有以上任意勋章时</el-radio>
                        <el-radio :label="1">需拥有以上全部时</el-radio>
                        <el-radio :label="2">需拥有以上
                          <el-form-item label="" style="display: inline-block;"
                            :prop="`AdvancedTerms.${index}.MedalCheckNum`" :rules="ruleHandleCheckNum(item)">
                            <el-input v-model.number="item.MedalCheckNum" clearable class="wd-100"></el-input>
                          </el-form-item>
                          个时</el-radio>
                      </el-radio-group>
                    </el-form-item>
                  </div>
                </template>
              </div>
            </template>
          </el-form>
        </div>
      </div>
      <div v-if="showArrow" class="ab-bottom-tip-box">
        <div class="ab-bottom-tip-arrows">
          <div class="ab-bottom-tip-arrow"></div>
          <div class="ab-bottom-tip-arrow"></div>
          <div class="ab-bottom-tip-arrow"></div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import {
  GetQualificationTGL,
  SaveQualificationTGL,
  GetHighConfigYDG,
  GetQualificationTitle
} from "@/api/pay";
import { param2Obj } from "@/utils";
import config from "@/utils/config";
const ContKey = {
  1: "One",
  2: "Sec",
  3: "Third"
};
const dayoptions = new Array(31).fill({ value: "", label: "" }).map((item, index) => ({
  value: index + 1,
  label: `${index + 1}号`
}));
export default {
  name: "ydg",
  data () {
    const CountOne = (rule, value, callback) => {
      let { LimitType } = this.form;
      if (LimitType != 1) {
        callback();
      }
      if (value === "") {
        callback(new Error("请输入次数"));
      } else if (value && /^\d+$/.test(value) == false) {
        callback(new Error("请输入正确的次数"));
      } else if (Number(value) <= 0) {
        callback(new Error("请输入一个大于0的数字"));
      } else {
        callback();
      }
    };

    const CountSec = (rule, value, callback) => {
      let { LimitType, LimitFrequencySec } = this.form;
      if (LimitType != 2) {
        callback();
      }
      if (!value || !LimitFrequencySec) {
        callback(new Error("请输入完周期次数限制"));
      }
      if (value === "") {
        callback(new Error("请输入完周期次数限制"));
      } else if (value && /^\d+$/.test(value) == false) {
        callback(new Error("请输入正确的次数"));
      } else if (Number(value) <= 0) {
        callback(new Error("请输入一个大于0的数字"));
      } else {
        callback();
      }
    };

    const CountThird = (rule, value, callback) => {
      let { LimitType, LimitFrequencyThird, LimitItem } = this.form;
      if (LimitType != 3) {
        callback();
      }
      if (!value || !LimitFrequencyThird || !LimitItem) {
        callback(new Error("请输入完按日次数限制"));
      }
      if (value === "") {
        callback(new Error("请输入完按日次数限制"));
      } else if (value && /^\d+$/.test(value) == false) {
        callback(new Error("请输入正确的次数"));
      } else if (Number(value) <= 0) {
        callback(new Error("请输入一个大于0的数字"));
      } else {
        callback();
      }
    };

    const validateTimeStart = (rule, value, callback) => {
      const { IsSupportTime } = this.form;
      if (IsSupportTime && !value) {
        callback(new Error("请选择日期"));
      } else {
        callback();
      }
    };

    const validateWeekLimit = (rule, value, callback) => {
      const { IsSupportWeek } = this.form;
      if (IsSupportWeek && !value?.length) {
        callback(new Error("请选择周"));
      } else {
        callback();
      }
    };

    // 判断时间段是否存在重合时段
    function checkTimeIntervals (d) {
      let array = JSON.parse(JSON.stringify(d));

      array.forEach(item => {
        if (item.TimeBegin) {
          item.TimeBegin = item.TimeBegin.replace(":", "");
        }
        if (item.TimeEnd) {
          item.TimeEnd = item.TimeEnd.replace(":", "");
        }
      });

      // 对时间段按开始时间进行排序
      array.sort(function (a, b) {
        var startTimeA = parseInt(a.TimeBegin);
        var startTimeB = parseInt(b.TimeBegin);

        if (startTimeA < startTimeB) {
          return -1;
        } else if (startTimeA > startTimeB) {
          return 1;
        } else {
          return 0;
        }
      });

      if (!array.length) {
        return { errMsg: "请添加至少一项时间段", result: false };
      } else {
        if (array.some(item => item.TimeBegin == "" || item.TimeEnd == "")) {
          return { errMsg: "添加时间不能为空", result: false };
        }

        for (let j = 0; j <= array.length - 1; j++) {
          let current = array[j];
          let currentTimeRange = {
            start: parseInt(current.TimeBegin),
            end: parseInt(current.TimeEnd)
          };

          // 检查当前对象的结束时间是否大于开始时间
          if (currentTimeRange.end <= currentTimeRange.start) {
            return { errMsg: "结束时间必须大于开始时间", result: false };
          }

          for (let i = 0; i <= array.length - 1; i++) {
            if (i !== j) {
              let other = array[i];
              let otherTimeRange = {
                start: parseInt(other.TimeBegin),
                end: parseInt(other.TimeEnd)
              };

              // 检查当前对象与其他对象是否存在重合时段, 判断交、并
              if (
                (otherTimeRange.start >= currentTimeRange.start &&
                  otherTimeRange.end <= currentTimeRange.end) ||
                (otherTimeRange.start <= currentTimeRange.start &&
                  otherTimeRange.end >= currentTimeRange.start) ||
                (otherTimeRange.start >= currentTimeRange.start &&
                  otherTimeRange.start <= currentTimeRange.start &&
                  otherTimeRange.end >= currentTimeRange.end)
              ) {
                return { errMsg: "添加时段不能重合", result: false };
              }
            }
          }
        }
      }

      return { errMsg: "", result: true };
    }

    const validatDailyPartTime = (rule, value, callback) => {
      const { IsSupportWeek, IsSupportWeekTime } = this.form;
      if (IsSupportWeek && IsSupportWeekTime) {
        const { result, errMsg } = checkTimeIntervals(this.dailyPartTimeList);
        if (!result) {
          callback(new Error(errMsg));
        } else {
          callback();
        }
      } else {
        callback();
      }
    };

    return {
      medalsrc: "",
      tagsrc: "",
      isShowError: false,
      errorText: "请输入完次数限制",
      form: {
        CountOne: "",
        CountSec: "",
        CountThird: "",
        ID: "",
        Enabled: true,
        LimitItem: [],
        UserLimitType: [],
        LimitType: 0,
        AdvancedEnabled: false,
        AdvancedType: 0,
        AdvancedCount: "",
        LimitFrequencySec: "",
        LimitFrequencyThird: "",
        AdvancedTerms: [
          { Type: 1, Enabled: false, TermList: [] },
          { Type: 2, Enabled: false, TermList: [] },
          {
            Type: 5,
            Enabled: false,
            TermList: [],
            TermNameList: [],
            MedalCheckType: 0,
            MedalCheckNum: ""
          },
          {
            Type: 3,
            Enabled: false,
            TermList: [],
            MedalCheckType: 0,
            MedalCheckNum: ""
          },
          { Type: 4, Enabled: false, ConsumAmount: "" }
        ],
        IsSupportTime: false,
        TimeStart: "",
        TimeEnd: "",
        IsSupportWeek: false,
        IsSupportWeekTime: false,
        WeekLimit: [],
        DailyPartTimeList: []
      },
      dailyPartTimeList: [],
      resResult: {},
      titleobj: {
        1: "会员卡等级",
        2: "付费会员卡级条件",
        3: "拥有勋章条件",
        4: "消费条件",
        5: "用户标签条件"
      },
      messages: {
        1: "请选择会员卡等级",
        2: "请选择付费会员卡级条件",
        3: "请选择勋章",
        4: "请输入消费价格",
        5: "请选择标签"
      },
      triggers: {
        1: "blur",
        2: "blur",
        3: "blur",
        4: "blur",
        5: "blur"
      },
      weekoptions: [
        {
          value: 1,
          label: "每日"
        },
        {
          value: 2,
          label: "每周"
        },
        {
          value: 3,
          label: "每月"
        },
        {
          value: 4,
          label: "每年"
        }
      ],
      weekoptions2: [
        {
          value: 2,
          label: "每周"
        },
        {
          value: 3,
          label: "每月"
        }
      ],
      weeksoptions: [
        {
          value: 1,
          label: "周一"
        },
        {
          value: 2,
          label: "周二"
        },
        {
          value: 3,
          label: "周三"
        },
        {
          value: 4,
          label: "周四"
        },
        {
          value: 5,
          label: "周五"
        },
        {
          value: 6,
          label: "周六"
        },
        {
          value: 0,
          label: "周日"
        }
      ],
      dayoptions,
      numberoptions: [
        {
          value: 1,
          label: "1项时"
        },
        {
          value: 2,
          label: "2项时"
        },
        {
          value: 3,
          label: "3项时"
        },
        {
          value: 4,
          label: "4项时"
        }
      ],
      memberCard: [],
      paiedMemberCard: [],
      medaloptions: [],
      tagoptions: [],
      rules: {
        UserLimitType: [{ required: true, message: "请选择可参与用户类型", trigger: "blur" }],
        CountOne: [{ required: true, validator: CountOne, trigger: "blur" }],
        CountSec: [{ required: true, validator: CountSec, trigger: "blur" }],
        CountThird: [{ required: true, validator: CountThird, trigger: "blur" }],
        TimeStart: [{ required: true, validator: validateTimeStart, trigger: "change" }],
        WeekLimit: [
          { type: "array", required: true, validator: validateWeekLimit, trigger: "change" }
        ],
        DailyPartTimeList: [
          {
            type: "array",
            required: true,
            validator: validatDailyPartTime,
            trigger: ["change", "blur"]
          }
        ]
      },
      showArrow: false,
      eleObserver: null
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    startEndTime: {
      get () {
        if (this.form.TimeStart && this.form.TimeEnd) {
          return [this.form.TimeStart, this.form.TimeEnd];
        } else {
          return [];
        }
      },
      set (value) {
        if (value?.length) {
          this.form.TimeStart = value[0];
          this.form.TimeEnd = value[1];
        } else {
          this.form.TimeStart = "";
          this.form.TimeEnd = "";
        }
      }
    }
  },
  created () { },
  mounted () {
    this.medalsrc = `${config.medalSrc}?mallID=${this.mallId}`;
    this.tagsrc = `${config.tagSrc}?mallID=${this.mallId}`;
    this.getMessage();
    this.GetHighConfig();
    this.GetQualificationTitle();
    // 监听页面滚动
    window.addEventListener("scroll", this.handleScroll);
    // 监听元素高度变化
    if ("ResizeObserver" in window) {
      this.eleObserver = new ResizeObserver(entries => {
        if (entries.length) {
          this.handleScroll();
        }
      });
      if (this.$refs.resizableElement) {
        this.eleObserver.observe(this.$refs.resizableElement);
      }
    }
  },
  beforeDestroy () {
    this.eleObserver && this.eleObserver.disconnect();
    window.removeEventListener("scroll", this.handleScroll);
  },
  watch: {
    "form.LimitType": function (val, oldval) {
      let key = ContKey[oldval];
      let s = `Count${key}`;
      this.$refs.form.clearValidate(s);
    }
  },
  methods: {
    handleScroll () {
      const scrollPosition = window.pageYOffset || document.documentElement.scrollTop;
      const windowHeight = window.innerHeight || document.documentElement.clientHeight;
      const documentHeight = document.height || document.body.scrollHeight;
      if (scrollPosition + windowHeight >= documentHeight - 30) {
        this.showArrow = false;
      } else {
        this.showArrow = true;
      }
    },
    /**
     * @Author: fdb
     * @Date: 2021-09-13 19:45:53
     * @Desc: 高级条件限制切换
     */
    advancedHandle (val) {
      this.form.AdvancedCount = val ? val : "";
    },
    /**
     * @Author: fdb
     * @Date: 2021-09-06 18:00:34
     * @Desc: 开关关闭去掉验证提示
     */
    swHandle (type, index, val) {
      if (val) {
        return;
      }
      switch (type) {
        case 1:
        case 2:
          let s = `AdvancedTerms.${index}.TermList`;
          this.$refs.form.clearValidate(s);
          break;
        case 3:
          let s3 = `AdvancedTerms.${index}.MedalCheckNum`;
          this.$refs.form.clearValidate(s3);
        case 4:
          let s4 = `AdvancedTerms.${index}.ConsumAmount`;
          this.$refs.form.clearValidate(s4);
          break;
        case 5:
          let s5 = `AdvancedTerms.${index}.MedalCheckNum`;
          this.$refs.form.clearValidate(s5);
          let s5_1 = `AdvancedTerms.${index}.TermNameList`;
          this.$refs.form.clearValidate(s5_1);
          break;
        default:
          break;
      }
    },
    /**
     * @Author: fdb
     * @Date: 2021-09-06 20:45:19
     * @Desc: 绑定rules
     */
    ruleHandle (item) {
      var validatePrice = (rule, value, callback) => {
        if (!rule.required) {
          callback();
        }
        if (value === "") {
          callback(new Error("请输入消费金额"));
        } else if (value && /\./.test(value) == false && /^\d+$/.test(value) == false) {
          callback(new Error("请输入正确的消费金额"));
        } else if (value && /^\d+(\.\d{1,2})?$/.test(value) == false) {
          callback(new Error("请输入正确的消费金额(金额小数点后面最多是2位小数)"));
        } else if (Number(value) <= 0) {
          callback(new Error("请输入一个大于0的数字"));
        } else {
          callback();
        }
      };

      let type = item.Type;
      let { messages, triggers, requiredHandle } = this;
      switch (type) {
        case 1:
        case 2:
        case 3:
        case 5:
          return {
            required: requiredHandle(item.Enabled, item.Type),
            message: messages[item.Type],
            trigger: triggers[item.Type]
          };
          break;
        case 4:
          return {
            required: requiredHandle(item.Enabled, item.Type),
            validator: validatePrice,
            trigger: triggers[item.Type]
          };
          break;
        default:
          break;
      }
    },

    ruleHandleCheckNum (item) {
      let required = item.Enabled && item.MedalCheckType === 2;
      var validatePrice = (rule, value, callback) => {
        if (!rule.required || !required) {
          callback();
        }
        if (value === "") {
          callback(new Error("请输入值"));
        } else if (isNaN(Number(value))) {
          callback(new Error("请输入数字"));
        } else if (Number(value) < 0) {
          callback(new Error("不允许输入负数"));
        } else {
          callback();
        }
      };

      return {
        required,
        trigger: "blur",
        validator: validatePrice
      };
    },

    /**
     * @Author: fdb
     * @Date: 2021-09-06 18:00:59
     * @Desc: 绑定prop
     */
    propHandle (type, index) {
      switch (type) {
        case 1:
        case 2:
          return `AdvancedTerms.${index}.TermList`;
          break;
        case 3:
        case 5:
          return "";
          break;
        case 4:
          return `AdvancedTerms.${index}.ConsumAmount`;
          break;
        default:
          break;
      }
    },
    /**
     * @Author: fdb
     * @Date: 2021-09-06 18:01:19
     * @Desc: 是否开启验证
     */
    requiredHandle (enabled, type) {
      switch (type) {
        case 1:
        case 2:
        case 4:
          return enabled ? true : false;
          break;
        case 3:
        case 5:
          return false;
          break;
        default:
          break;
      }
    },
    /**
     * @Author: fdb
     * @Date: 2021-09-03 11:09:27
     * @Desc: 获取会员卡级,付费会员卡级,勋章,用户标签
     */
    GetHighConfig () {
      let { mallId: MallID } = this;
      GetHighConfigYDG({ MallID }).then(res => {
        let { m, d } = res;
        if (m == 1) {
          let { medal, memberCard, paiedMemberCard, userTag } = d;
          this.memberCard = memberCard || [];
          this.paiedMemberCard = paiedMemberCard || [];
          this.medaloptions = medal || [];
          this.tagoptions = userTag || [];
        }
        this.getQualification();
      });
    },
    enableHandle (val) {
      if (!val) {
        // this.form.AdvancedEnabled = false;
        this.$refs.form.clearValidate();
      }
    },
    /**
     * @Author: fdb
     * @Date: 2021-09-02 14:52:23
     * @Desc: 获取折扣条件
     */
    getQualification () {
      let { mallId: MallID } = this;
      let { BusinessID, SceneID, BusiType, ID } = param2Obj(location.href);
      let data = { MallID, BusinessID, SceneID, BusiType, ID };
      BusinessID = BusinessID == "undefined" ? "" : BusinessID;
      ID = ID == "undefined" ? "" : ID;
      if (!BusinessID && !ID) {
        return;
      }

      GetQualificationTGL(data).then(res => {
        let data = res.d;
        if (!data) {
          return;
        }
        data.AdvancedTerms.forEach(item => {
          item.TermList = item.TermList ? item.TermList : [];
          item.TermNameList = item.TermNameList ? item.TermNameList : [];
          item.ConsumAmount = item.ConsumAmount ? item.ConsumAmount : "";
          item.MedalCheckNum = item.MedalCheckNum !== null ? item.MedalCheckNum : "";
        });
        data.UserLimitType = data.UserLimitType ? data.UserLimitType : [];
        data.Count = data.Count ? data.Count : "";

        data.WeekLimit = data.WeekLimit || []
        data.DailyPartTimeList = data.DailyPartTimeList || [];
        data.TimeStart = data.TimeStart || "";
        data.TimeEnd = data.TimeEnd || "";

        // 过滤出一周中某个星期对应的项
        if (data.DailyPartTimeList?.length) {
          this.dailyPartTimeList = data.DailyPartTimeList.filter(
            item2 => item2.Week === data.DailyPartTimeList[0].Week
          );
        }

        let { LimitType, LimitFrequency, Count, LimitItem } = data;

        switch (LimitType) {
          case 1:
            data.CountOne = Count;
            data.LimitItem = [];
            break;
          case 2:
            data.CountSec = Count;
            data.LimitFrequencySec = LimitFrequency;
            data.LimitItem = [];
            break;
          case 3:
            data.CountThird = Count;
            data.LimitFrequencyThird = LimitFrequency;
            data.LimitItem = LimitItem || [];
            break;
          default:
            data.LimitItem = [];
            break;
        }

        this.form = { ...data };
      });
    },
    /**
     * @Author: fdb
     * @Date: 2021-09-14 17:59:43
     * @Desc: 切换按日次数限制
     */
    limitHandle () {
      this.form.LimitItem = [];
    },
    /**
     * @Author: fdb
     * @Date: 2021-09-02 14:52:46
     * @Desc: 保存折扣信息
     */
    SaveQualification () {
      let { mallId: MallID } = this;
      let { BusinessID, BusiType, SceneID } = param2Obj(location.href);
      let data = { ...this.form };
      let { LimitType } = data;

      switch (LimitType) {
        case 1:
          data.Count = data.CountOne;
          data.LimitItem = [];
          break;
        case 2:
          data.Count = data.CountSec;
          data.LimitFrequency = data.LimitFrequencySec;
          data.LimitItem = [];
          break;
        case 3:
          data.Count = data.CountThird;
          data.LimitFrequency = data.LimitFrequencyThird;
          break;
        default:
          data.LimitItem = [];
          break;
      }

      let arr = [0, 1, 2, 3];
      arr.forEach(item => {
        if (item != LimitType) {
          data[`Count${ContKey[item]}`] = "";
          data[`LimitFrequency${ContKey[item]}`] = "";
        }
      });

      if (!data.IsSupportTime) {
        data.TimeStart = "";
        data.TimeEnd = "";
      }

      if (!data.IsSupportWeek) {
        data.WeekLimit = [];
        data.IsSupportWeekTime = false;
        data.DailyPartTimeList = [];
        this.dailyPartTimeList = [];
      }
      if (!data.IsSupportWeekTime) {
        data.DailyPartTimeList = [];
        this.dailyPartTimeList = [];
      } else {
        if (data.WeekLimit?.length && this.dailyPartTimeList?.length) {
          let timeArr = [];
          for (let i = 0; i < this.dailyPartTimeList.length; i++) {
            for (let j = 0; j < data.WeekLimit.length; j++) {
              timeArr.push({
                TimeBegin: this.dailyPartTimeList[i].TimeBegin,
                TimeEnd: this.dailyPartTimeList[i].TimeEnd,
                Week: data.WeekLimit[j]
              });
            }
          }
          data.DailyPartTimeList = timeArr;
        } else {
          data.DailyPartTimeList = [];
        }
      }

      let submitdata = { ...data, MallID, BusinessID, BusiType, SceneID };

      this.form = { ...submitdata };

      this.$refs.form.validate((valid, error) => {
        if (!valid) {
          return;
        }
        let { AdvancedType, AdvancedCount, AdvancedTerms, Enabled, AdvancedEnabled } = this.form;
        let selectarr = AdvancedTerms.filter(item => item.Enabled);

        if (AdvancedEnabled && AdvancedType == 0 && !selectarr.length) {
          this.$message({
            type: "error",
            message: "请至少选择1个高级条件限制",
            offset: 200,
            duration: 2000
          });
          return;
        }

        if (AdvancedEnabled && selectarr.length < AdvancedCount) {
          this.$message({
            type: "error",
            message: `请至少选择${AdvancedCount}个高级条件限制`,
            offset: 200,
            duration: 2000
          });
          return;
        }
        this.postStart();

        SaveQualificationTGL(submitdata).then(res => {
          let { m, d, e } = res;
          this.resResult = { ...res };

          if (m == 1) {
            this.$message({
              type: "success",
              message: "提交成功",
              offset: 200,
              duration: 1500,
              onClose: () => {
                this.postMessage();
                this.postEnd();
              }
            });
          } else {
            this.$message({
              type: "error",
              message: e,
              offset: 200,
              duration: 2000,
              onClose: () => {
                this.postMessage();
                this.postEnd();
              }
            });
          }
        });
      });
    },
    /**
     * @Author: fdb
     * @Date: 2021-09-06 16:51:18
     * @Desc: 发送表单提交结束
     */
    postStart () {
      window.parent.postMessage(
        {
          type: "mp-paypoststart"
        },
        "*"
      );
    },
    /**
     * @Author: fdb
     * @Date: 2021-09-06 16:51:18
     * @Desc: 发送表单开始提交
     */
    postEnd () {
      window.parent.postMessage(
        {
          type: "mp-paypostend"
        },
        "*"
      );
    },
    /**
     * @Author: fdb
     * @Date: 2021-09-03 11:06:29
     * @Desc: 向页面发送信息
     */
    postMessage (data = {}) {
      let { form, resResult } = this;
      window.parent.postMessage(
        {
          type: "mp-paymessage",
          fromSource: { form, resResult, ...data }
        },
        "*"
      );
    },
    /**
     * @Author: fdb
     * @Date: 2021-09-03 11:06:05
     * @Desc: 接受页面发送的信息
     */
    getMessage () {
      window.addEventListener("message", e => {
        let { type, fromSource } = e.data;
        if (type == "mp-pagemessage") {
          let data = fromSource;
          let { form } = this;
          this.form = { ...form, ...data };
          // this.GetQualificationTitle(data);
        }
        if (type == "mp-wantmessage") {
          this.SaveQualification();
        }
      });
    },
    async GetQualificationTitle () {
      let { SceneID, BusiType } = param2Obj(location.href);
      SceneID = SceneID == "undefined" ? "" : SceneID;
      BusiType = BusiType == "undefined" ? "" : BusiType;
      if (!SceneID && !BusiType) {
        return;
      }
      let submitdata = { SceneID, BusiType };
      let res = await GetQualificationTitle(submitdata);
      let titledata = res?.d || {};
      this.postMessage({ titledata });
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-17 17:17:55
     * @Desc:高级条件限制切换
     * @value:切换的值
     */
    seniorChangeHandle (value) {
      // let init = {
      //   AdvancedType: 0,
      //   AdvancedCount: "",
      //   AdvancedTerms: [
      //     { Type: 1, Enabled: false, TermList: [] },
      //     { Type: 2, Enabled: false, TermList: [] },
      //     { Type: 5, Enabled: false, TermList: [], TermNameList: [], MedalCheckType: 0, MedalCheckNum: "" },
      //     { Type: 3, Enabled: false, TermList: [], MedalCheckType: 0, MedalCheckNum: "" },
      //     { Type: 4, Enabled: false, ConsumAmount: "" }
      //   ]
      // };
      // this.form = { ...this.form, ...init };
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-17 17:21:51
     * @Desc:  点击确定按钮提交
     * @Params:
     */
    onSubmit () {
      this.$refs.form.validate((valid, error) => { });
    },
    handleTermChange (e, item, index) {
      if (item.Type === 5) {
        this.form.AdvancedTerms[index].TermList = this.tagoptions
          .filter(item => this.form.AdvancedTerms[index].TermNameList.includes(item.Name))
          .map(item => item.ID);
      }
    },
    handleCheckTypeChange (e, index) {
      if (e !== 2) {
        this.form.AdvancedTerms[index].MedalCheckNum = "";
        this.$refs.form.clearValidate([`AdvancedTerms.${index}.MedalCheckNum`]);
      }
    },
    handleDeleteDailyPartTime (index) {
      this.dailyPartTimeList.splice(index, 1);
    },
    handleAddDailyPartTime () {
      this.dailyPartTimeList.push({
        Week: "",
        TimeBegin: "",
        TimeEnd: ""
      });
    }
  }
};
</script>
<style lang="scss" scoped>
.mg-box {
  padding-right: 0;
}

.mg-edit-box {
  padding: 0;
}

.compay-container {
  color: #606266;
}

::v-deep .item-xiaofei {
  .el-form-item__error {
    padding-left: 80px;
  }
}

::v-deep .el-select__tags-text {
  max-width: 140px;
}

.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}

.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}

.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}

.avatar {
  width: 120px;
  height: 120px;
  display: block;
}

.time-list {
  margin-top: 10px;
  border: 1px solid #ddd;
  display: inline-block;

  .time-item {
    display: flex;
    align-items: center;
    padding: 7px;

    &:not(:last-child) {
      border-bottom: 1px solid #ddd;
    }
  }
}

.help-block {
  font-size: 14px;
  color: #999;
  margin-top: 10px;
}

.ab-bottom-tip-box {
  position: fixed;
  left: 50%;
  transform: translateX(-50%);
  bottom: -20px;
  height: 80px;
  z-index: 2;
}

.ab-bottom-tip-arrows {
  position: relative;
  display: flex;
  justify-content: center;
  height: 100%;
}

.ab-bottom-tip-arrow {
  position: absolute;
  width: 25px;
  height: 6px;
  opacity: 0;
  transform: scale(0.3);
  animation: move-arrow 3s ease-out infinite;
}

.ab-bottom-tip-arrow:first-child {
  animation: move-arrow 3s ease-out 1s infinite;
}

.ab-bottom-tip-arrow:nth-child(2) {
  animation: move-arrow 3s ease-out 2s infinite;
}

.ab-bottom-tip-arrow:before,
.ab-bottom-tip-arrow:after {
  content: "";
  position: absolute;
  top: 0;
  height: 100%;
  width: 50%;
  background: rgba(#409EFF, 0.6);
}

.ab-bottom-tip-arrow:before {
  left: 0;
  transform: skewY(30deg);
}

.ab-bottom-tip-arrow:after {
  right: 0;
  width: 50%;
  transform: skewY(-30deg);
}

@keyframes move-arrow {
  25% {
    opacity: 1;
  }

  33.3% {
    opacity: 1;
    transform: translateY(27px);
  }

  66.6% {
    opacity: 1;
    transform: translateY(38px) scale(0.7);
  }

  100% {
    opacity: 0;
    transform: translateY(57px) scale(0.5);
  }
}
</style>
