<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box wd-1000" style="width: 1140px">
          <el-form ref="form" :model="form" :rules="formRules" label-width="170px" size="large">
            <el-form-item label="任务名称" prop="name">
              <el-input v-model="form.name" class="wd-500"></el-input>
            </el-form-item>
            <el-form-item label="有效期" prop="startTimeblock">
              <el-date-picker
                v-model="form.startTimeblock"
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                style="width: 500px"
                value-format="yyyy-MM-dd HH:mm:ss"
              ></el-date-picker>
            </el-form-item>
            <el-form-item label="展示时段" prop="showTimeblock">
              <el-date-picker
                class="wd-920"
                v-model="form.showTimeblock"
                type="datetimerange"
                range-separator="至"
                style="width: 500px"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                value-format="yyyy-MM-dd HH:mm:ss"
              ></el-date-picker>
            </el-form-item>
            <el-form-item label="任务说明" prop="desc">
              <el-input v-model="form.desc" class="wd-500"></el-input>
            </el-form-item>
            <el-form-item label="权重">
              <el-input-number v-model="form.sort" :min="0"></el-input-number>
            </el-form-item>
            <el-form-item label="备注">
              <el-input v-model="form.remark" class="wd-500"></el-input>
            </el-form-item>
            <el-form-item label="任务跳转">
              <system
                ref="editSys"
                :sysRes="resList[0]"
                :isEdit="true"
                :mallID="mallId"
                :isSelect="false"
              ></system>
            </el-form-item>
            <el-form-item label="任务用途" required>
              <el-radio-group v-model="form.missionWay" :disabled="form.allowEdit == false">
                <el-radio :label="0">标准任务</el-radio>
                <el-radio :label="1">升降级任务</el-radio>
              </el-radio-group>
              <el-tooltip
                content="升降级任务仅用于配置升降级勋章使用，且在任务中心不展示"
                placement="right"
                class="mg-l-10"
                ><i class="el-icon-question"></i
              ></el-tooltip>
            </el-form-item>
            <el-form-item label="任务类型" required>
              <el-radio-group
                @change="missiontypeChage"
                v-model="form.type"
                :disabled="form.allowEdit == false"
              >
                <el-radio :label="1">非进度型</el-radio>
                <el-radio :label="2">进度型</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="ims规则引擎" required>
              <el-select
                v-model="form.eventName"
                v-if="form.type == 2"
                :disabled="form.allowEdit == false"
                filterable
                @change="change"
                placeholder="请选择事件类型"
                style="width: 150px; margin-right: 20px"
              >
                <el-option
                  v-for="item in imsevents"
                  :key="item.id"
                  :label="item.name"
                  :value="item.id"
                >
                </el-option>
              </el-select>
              <el-select
                v-if="showImsEvent"
                required
                v-model="form.planID"
                :disabled="form.allowEdit == false"
                filterable
                @change="imschange"
                :filter-method="query"
                placeholder="请选择规则引擎计划"
                style="width: 290px"
              >
                <el-option
                  v-for="item in imsrules"
                  :key="item.id"
                  :label="item.name"
                  :value="item.id"
                >
                  <span style="float: left">{{ item.id }}</span>
                  <span
                    style="
                      float: right;
                      color: #409eff;
                      font-size: 13px;
                      max-width: 400px;
                      text-overflow: ellipsis;
                    "
                    >{{ item.name }}</span
                  >
                </el-option>
              </el-select>
              <span v-if="showImsEvent" style="color: #999">
                <i
                  class="el-icon-plus"
                  @click="openIMSPage"
                  style="font-size: 16px; margin-left: 8px; cursor: pointer"
                  title="新增规则引擎"
                ></i>
                <i
                  class="el-icon-refresh-right"
                  @click="getImsRulesList"
                  style="font-size: 16px; margin-left: 8px; cursor: pointer"
                  title="刷新规则引擎"
                ></i>
              </span>
            </el-form-item>
            <el-form-item v-if="form.type == 2" label-width="0">
              <el-form-item v-if="form.eventName != ''" label="进度方式" prop="unitType">
                <el-radio-group v-model="form.unitType" :disabled="form.allowEdit == false">
                  <el-radio v-if="disableOrtherEvent" :label="3">消费金额</el-radio>
                  <el-radio v-if="disableOrtherEvent" :label="6">消费积分</el-radio>
                  <el-radio v-if="disableOrtherEvent" :label="2">消费笔数</el-radio
                  ><el-radio v-else :label="2">次数</el-radio>
                  <el-radio v-if="disableOrtherEvent" :label="7">消费天数</el-radio
                  ><el-radio v-else :label="7">天数</el-radio>
                  <el-radio v-if="disableOrtherEvent" :label="4">消费店铺数</el-radio>
                  <el-radio v-if="disableOrtherEvent" :label="8"
                    >店铺消费天数
                    <el-tooltip placement="right" class="mg-l-10"
                      ><div slot="content">
                        一个人一天内，只在一个店铺发生过消费 则记 1<br />一个人一天内，在两个不同的店铺发生过消费
                        则记 2<br />一个人三天内，在同一个店铺每天均发生过消费 则记 3
                      </div>
                      <i class="el-icon-question"></i></el-tooltip
                  ></el-radio>

                  <el-radio v-if="disableOrtherEvent" :label="5">消费一级业态数</el-radio>
                </el-radio-group>
              </el-form-item>
              <el-form-item
                v-if="form.eventName != ''"
                label="任务完成值"
                style="margin-top: 10px"
                prop="progressCount"
              >
                <el-input-number
                  v-model="form.progressCount"
                  :precision="form.unitType == 3 ? 2 : 0"
                  :controls="false"
                  style="width: 150px; margin-right: 10px"
                >
                </el-input-number
                ><span v-if="form.unitType == 3">元</span>
                <span v-if="form.unitType == 2"
                  ><span v-if="disableOrtherEvent">笔</span><span v-else>次</span></span
                >
                <span v-if="form.unitType == 1"
                  ><span v-if="disableOrtherEvent">笔</span><span v-else>次</span></span
                >
                <span v-if="form.unitType == 4">家</span>
                <span v-if="form.unitType == 5">个</span>
                <span v-if="form.unitType == 6">积分</span>
                <span v-if="form.unitType == 8">天</span>
                <span v-if="form.unitType == 7">天</span>
              </el-form-item>
            </el-form-item>
            <el-form-item label="任务参与次数" required="" v-if="form.missionWay == 0">
              <el-radio-group
                v-model="form.missionJoinLimitType"
                :disabled="form.allowEdit == false"
              >
                <el-radio style="margin-top: 12px" :label="1"
                  >每个用户任务有效期内 最多可参与1次</el-radio
                >
                <el-radio style="margin-top: 12px" :label="2"
                  >每个用户任务有效期内
                  <el-select
                    :disabled="form.allowEdit == false"
                    v-model="form.missionJoinLimitTime"
                    size="small"
                    style="width: 120px"
                  >
                    <el-option :key="1" label="每天" :value="1">每天</el-option>
                    <el-option :key="2" label="每周" :value="2">每周</el-option>
                    <el-option :key="3" label="每月" :value="3">每月</el-option>
                  </el-select>
                  可参与
                  <el-input
                    :disabled="form.allowEdit == false"
                    v-model="form.missionJoinLimitNumber"
                    type="number"
                    step="1"
                    :pattern="/^[1-9]\d*$/"
                    :controls="false"
                    size="small"
                    style="width: 100px; margin-right: 10px"
                  >
                  </el-input
                  >次， 有效期内最多可参与
                  <el-input
                    :disabled="form.allowEdit == false"
                    v-model="form.missionJoinLimitTotalCount"
                    type="number"
                    step="1"
                    :pattern="/^[1-9]\d*$/"
                    :controls="false"
                    size="small"
                    style="width: 100px; margin-right: 10px"
                  >
                  </el-input
                  >次
                  <el-tooltip
                    content="用户每次完成任务，且领取奖励成功后（或系统自动发放奖励成功后）、如果未达到活动参与次数上限，则C端任务进度条会自动归零。"
                    placement="right"
                    class="mg-l-10"
                    ><i class="el-icon-question"></i
                  ></el-tooltip>
                </el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="领取方式">
              <el-radio-group v-model="form.receiveType">
                <el-radio :label="1">用户手动领取</el-radio>
                <el-radio :label="2">系统自动发放</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item :required="form.missionJoinLimitType == 2" label="奖励配置">
              <el-tag
                :key="tag.tagid"
                v-for="tag in form.prizes"
                :closable="form.allowEdit != false"
                :disable-transitions="false"
                @close="handleCloseTag(tag)"
              >
                {{ tag.Name }}
              </el-tag>
              <el-button
                class="button-new-tag"
                size="small"
                :disabled="form.allowEdit == false"
                @click="selectPrize(false)"
                style="margin-left: 20px"
                >+ 选择奖励</el-button
              >
            </el-form-item>
            <el-form-item label="奖励库存">
              <el-input-number
                :disabled="
                  form.allowEdit == false ||
                    form.prizes == null ||
                    form.prizes.length == 0 ||
                    !isAllowUpdateNum
                "
                v-model="form.limitCount"
                :min="0"
                :max="2147483647"
              ></el-input-number>
              <a
                @click="openAlarmwindow()"
                style="font-size: 13px; color: #409eff; margin-left: 20px"
                >库存预警设置</a
              >
            </el-form-item>
            <!-- <el-form-item label="消息推送">
              <el-switch v-model="form.sendMsg" :active-value="1" :inactive-value="0"></el-switch>
            </el-form-item> -->
            <el-form-item label="是否单独显示">
              <el-switch v-model="form.showType" :active-value="1" :inactive-value="0"></el-switch>
              <el-tooltip
                content="若当前任务已分组，开启后，在当前分组列表中展示，也会在未分组列表中展示"
                placement="right"
                class="mg-l-10"
                ><i class="el-icon-question"></i
              ></el-tooltip>
            </el-form-item>
            <el-form-item label="是否在任务中心显示">
              <el-switch
                v-model="form.showInMissionCenter"
                :active-value="true"
                :inactive-value="false"
              ></el-switch>
              <el-tooltip
                content="开启后，当前任务在任务中心中展示"
                placement="right"
                class="mg-l-10"
                ><i class="el-icon-question"></i
              ></el-tooltip>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" :disabled="isDisabled" @click="onSubmit('form')"
                >保存</el-button
              >
            </el-form-item>
          </el-form>
          <Prize ref="prizeRef" @rowSelected="rowSelected"></Prize>
        </div>
      </div>
      <div>
        <el-dialog
          title="库存预警设置"
          :visible.sync="stockAlarmVisible"
          style="width: 50%; margin: 0 auto ;font-size: 13px;"
        >
          <span style="margin:0 10px">预警值</span>
          <el-input-number
            placeholder="请输入预警值"
            :min="0"
            controls-position="right"
            v-model="stockAlarmCount"
          >
          </el-input-number>
          <el-row style="margin:15px 0">1）奖励库存若低于预警值则进行预警提醒</el-row>
          <el-row
            >2）预警方式详细设置见<a @click="alarmConfig()" style="margin-left:2px; color: #409eff;"
              >库存预警方式</a
            ></el-row
          >
          <div slot="footer" class="dialog-footer">
            <el-button
              @click="
                stockAlarmCount = 0;
                stockAlarmVisible = false;
              "
              >取 消</el-button
            >
            <el-button type="primary" @click="saveStockAlarm()">确认</el-button>
          </div>
        </el-dialog>
      </div>
    </div>
  </div>
</template>

<script>
//import System from "@/components/System";
import System from "mp.sys";
import Prize from "../mission/prize.vue";
import { mapGetters } from "vuex";
import { getImsRulesList, getMissionByID, getImsEvents, saveMission } from "@/api/mission";
import { getRes, updateRes } from "@/api/system";
import config from "@/utils/config";
export default {
  components: { System, Prize },
  data() {
    return {
      form: {
        sort: 0,
        limitCount: 0,
        type: 1,
        receiveType: 1,
        sendMsg: 0,
        unitType: 3,
        limitRule: 0,
        startTimeblock: [],
        showTimeblock: [],
        mallID: "",
        planID: "",
        eventName: "",
        prizes: [],
        missionWay: 0,
        showInMissionCenter: true,
        missionJoinLimitType: 1,
        missionJoinLimitTime: 1,
        missionJoinLimitNumber: "",
        missionJoinLimitTotalCount: "",
        stockAlarmCount: 0
      },
      stockAlarmCount: 0,
      disableOrtherEvent: false,
      showImsEvent: true,
      isAllowUpdateNum: false,
      oldrefID: "",
      oldNUm: 0,
      isDisabled: false,
      formRules: {
        name: [{ required: true, message: "必填", trigger: "change" }],
        desc: [{ required: true, message: "必填", trigger: "change" }],
        startTimeblock: [{ required: true, message: "必填", trigger: "change" }],
        showTimeblock: [{ required: true, message: "必填", trigger: "change" }],
        unitType: [{ required: true, message: "必填", trigger: "change" }],
        progressCount: [{ required: true, message: "必填", trigger: "blur" }],
        planID: [{ required: true, message: "必填", trigger: "change" }]
      },
      StockCount: 999999999,
      isEdit: false,
      resList: [{}],
      imsrules: [],
      imsevents: [{ id: "ConsumeBonus", name: "CRM会员消费积分" }],
      imsrulesCopy: [],
      objConfig: {
        url:
          config.couponMp +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.mallId +
          '&platformsToShow="1,3"&orgurl='
      },
      stockAlarmVisible: false
    };
  },
  computed: {
    ...mapGetters(["mallId", "mallInfo"])
  },
  created() {
    this.getImsRulesList();
    this.getImsEvents();
    var id = this.$route.query.id;
    if (id && id > 0) {
      this.isEdit = true;
      this.getByID(id);
      if (this.$route.query.opt == 3) {
        this.isAllowUpdateNum = true;
      }
    } else {
      this.isAllowUpdateNum = true;
    }
  },
  mounted() {
    this.form.mallID = this.mallId;
  },
  methods: {
    async getRes(data) {
      await getRes(data).then(res => {
        this.resList = res?.d || [{}];
      });
    },
    async getImsRulesList() {
      let res = await getImsRulesList({ mallID: this.mallId });
      if (res.m == 1) {
        this.imsrulesCopy = res.d;
        this.imsrules = res.d;
        if (this.imsevents != null && this.imsevents.length > 0) {
          this.imsevents = this.imsevents.filter(p => {
            return this.imsrulesCopy.find(t => t.eventName == p.id) != null;
          });
        }
      }
    },
    async getImsEvents() {
      let res = await getImsEvents();
      if (res.m == 1) {
        this.imsevents = res.d
          .filter(m => {
            if (this.imsrulesCopy != null && this.imsrulesCopy.length > 0) {
              return this.imsrulesCopy.find(p => p.eventName == m.Code) != null;
            }
            return true;
          })
          .map(n => {
            return { id: n.Code, name: n.Name };
          });
      }
    },
    openIMSPage() {
      setTimeout(() => {
        // window.open(
        //   `${config.local}a/home/export/mlist?mallID=${this.mallId}&groupID=6`
        // );
      }, 500);
    },
    async getByID(id) {
      let res = await getMissionByID({ id: id });
      if (res.m == 1) {
        if (res.d.prizes != null && res.d.prizes.length > 0) {
          this.oldrefID = res.d.prizes[0].RefID;
          this.oldNUm = res.d.limitCount;
        }
        var opt = this.$route.query.opt;
        //复制任务
        if (opt && opt == 3) {
          res.d.id = 0;
          res.d.allowEdit = true;
          res.d.prizes.forEach(n => {
            n.id = 0;
            n.totalPrizeCount = 0;
            n.prizeCount = 0;
          });
        }
        let data = { ...res.d, startTimeblock: "", showTimeblock: "" };
        this.form = data;
        this.form.startTimeblock = [data.startTime, data.endTime];
        this.form.showTimeblock = [data.showStartTime, data.showEndTime];
        this.form.prizes.forEach((item, index) => {
          item.Name = this.showTagName(item);
        });
        this.getRes({ resIDList: [data.sysfunctionResID] });
        setTimeout(() => {
          this.change(res.d.eventName, 1);
        }, 500);
      }
    },
    selectPrize(e) {
      this.$refs.prizeRef.showDialog();
    },
    rowSelected(e) {
      if (e) {
        if (e.prizeType == 1) {
          this.StockCount = e.StockCount;
        }
        if (e.RefID != this.oldrefID) {
          this.isAllowUpdateNum = true;
        } else {
          this.isAllowUpdateNum = false;
          this.form.limitCount = this.oldNUm;
        }

        var tagid = Math.random();
        e.tagid = tagid;
        //奖励只有一条
        this.form.prizes = [];
        this.form.prizes.push(e);
      }
    },
    query(val) {
      this.imsrules = this.imsrulesCopy;
      if (val) {
        this.imsrules = this.imsrulesCopy.filter(item => {
          if (item.name.indexOf(val) > -1 || ("" + item.id).indexOf(val) > -1) {
            return true;
          }
        });
      } else {
        //val为空时，还原数组
        this.imsrules = this.imsrulesCopy;
      }
    },
    alarmConfig() {
      const url = this.$router.resolve({
        name: "Alarmconfig",
        query: { mallID: this.mallId }
      }).href;
      window.open(url, "_blank");
    },
    openAlarmwindow() {
      this.stockAlarmVisible = true;
      this.stockAlarmCount = _.cloneDeep(this.form.stockAlarmCount);
    },
    saveStockAlarm() {
      if (this.stockAlarmCount == 0) {
        this.$message.error("预警值必须大于0");
        return;
      }
      this.form.stockAlarmCount = _.cloneDeep(this.stockAlarmCount);
      this.stockAlarmVisible = false;
    },
    change(eventName, opt) {
      if (this.form.type == 2) {
        if (opt == null) {
          this.form.unitType = "";
          this.showImsEvent = true;
          this.form.planID = "";
        }
        this.imsrules = this.imsrulesCopy.filter(item => {
          if (item.eventName == eventName) {
            return true;
          }
        });
        if (eventName == "ConsumeBonus") {
          this.disableOrtherEvent = true;
        } else {
          this.disableOrtherEvent = false;
        }
      }
    },
    missiontypeChage(value) {
      if (value == 1) {
        this.form.planID = "";
        this.showImsEvent = true;
        this.imsrules = Object.assign({}, this.imsrulesCopy);
      } else {
        this.showImsEvent = false;
        this.form.planID = "";
        this.imsrules = [];
        this.form.eventName = "";
      }
    },
    imschange(id) {
      if (this.form.type == 2) {
        this.form.planID = id;
        this.imsrules = this.imsrulesCopy.filter(item => {
          if (
            this.form.eventName != null &&
            this.form.eventName != "" &&
            item.eventName == this.form.eventName
          ) {
            return true;
          }
        });
      } else {
        this.form.planID = id;
      }
    },
    showTagName(prize) {
      if (prize.prizeType == 2) {
        return "【积分】" + prize.Bonus + "积分";
      } else if (prize.prizeType == 1) {
        return "【券】" + prize.CVRName;
      } else if (prize.prizeType == 3) {
        return "【抽奖机会】" + prize.LotteryName;
      } else if (prize.prizeType == 5) {
        return "【团购机会】" + prize.TuanName;
      }
    },
    handleCloseTag(tag) {
      var index = this.form.prizes.indexOf(tag);
      this.form.prizes.splice(index, 1);
      if (this.form.prizes.length == 0) {
        this.form.limitCount = 0;
      }
    },
    onSubmit() {
      this.$refs.form.validate((valid, error) => {
        if (!valid) {
          return false;
        } else {
          this.doSave();
        }
      });
    },
    async doSave() {
      var id = this.$route.query.id;
      var opt = this.$route.query.opt;
      if (id > 0 && opt == 2) {
        this.form.id = id;
      }
      var resdata = this.$refs.editSys.getData();
      resdata.mallID = this.mallId;
      if (opt == 3) {
        resdata.ID = 0;
      }
      var result = await updateRes({ updateList: [resdata] });
      if (result.m == 1) {
        this.form.sysfunctionResID = result.d[0];
      } else {
        this.$message.error(res.e);
        return;
      }
      this.form.startTime = this.form.startTimeblock[0];
      this.form.endTime = this.form.startTimeblock[1];
      this.form.showStartTime = this.form.showTimeblock[0];
      this.form.showEndTime = this.form.showTimeblock[1];
      this.form.mallName = this.$store.getters.mallInfo.name;
      if (this.form.type == 1) {
        //1非进度型,没有进度和单位
        this.form.progressCount = 0;
        this.form.unitType = null;
      } else {
        if (this.form.progressCount <= 0) {
          this.$message.error("任务完成值必须大于0");
          return;
        }
        if (
          (this.form.planID == 0 || this.form.planID == "") &&
          (this.form.eventName == null || this.form.eventName == "")
        ) {
          this.$message.error("请选择事件类型！");
          return;
        }
      }
      if (this.form.planID == 0 || this.form.planID == "" || this.form.planID == null) {
        this.$message.error("请选择IMS规则引擎！");
        return;
      }
      if (this.form.missionWay == 0 && this.form.missionJoinLimitType == 2) {
        if (
          this.form.missionJoinLimitNumber == "" ||
          this.form.missionJoinLimitNumber <= 0 ||
          this.form.missionJoinLimitTotalCount == "" ||
          this.form.missionJoinLimitTotalCount <= 0
        ) {
          this.$message.error("任务参与次数限制必须大于0");
          return;
        }
        if (this.form.missionJoinLimitTotalCount < this.form.missionJoinLimitNumber) {
          this.$message.error("任务参与次总次数必须不小于有效期内任务参与次数");
          return;
        }
        if (this.form.prizes == null || this.form.prizes.length == 0) {
          this.$message.error("任务参与次数设置多次的时候，需要选择奖励");
          return;
        }
      }
      //次数和笔数才限制规则
      if (this.form.unitType != 1 && this.form.unitType != 2) {
        this.form.limitRule = 0;
      }
      if (this.form.prizes.length > 0) {
        if (this.form.limitCount == 0) {
          this.$message.error("请设置奖励库存");
          return;
        }
        if (
          this.form.prizes.some(n => n.prizeType == 1) &&
          this.form.limitCount > this.StockCount
        ) {
          this.$message.error("优惠券的数量不能超过最大库存");
          return;
        }
      }
      this.isDisabled = true;
      var res = await saveMission(this.form).catch(() => {
        this.isDisabled = false;
      });
      this.isDisabled = false;
      if (res.m == 1) {
        if (res.d) {
          this.$message.success("保存成功");
          this.$router.push({ name: "MissionList", query: { mallID: this.mallId } });
        } else {
          this.$message.success("保存失败");
        }
      }
    }
  }
};
</script>
<style scope>
.el-tag--small {
  height: 32px;
  padding: 0 8px;
  line-height: 30px;
  margin-left: 8px;
}
</style>
