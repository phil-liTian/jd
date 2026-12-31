<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-operation-box">
          <el-button
            plain
            size="small"
            @click="(currRule = { PutIn: null }), (isAddRule = true)"
            type="primary"
            >新增规则
          </el-button>
          <!-- <el-button plain size="small" @click="globalconfig = true" type="primary"
            >全局配置</el-button
          > -->
        </div>

        <div class="mg-result-box">
          <el-table v-loading="listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="Id" label="ID"></el-table-column>
            <el-table-column prop="Name" label="规则名称"></el-table-column>
            <el-table-column prop="Amount" label="消费金额"></el-table-column>
            <el-table-column prop="Count" label="投放量">
              <template slot-scope="{ row }">
                <span> {{ row.PutIn.PutInCount }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="Count" label="剩余量">
              <template slot-scope="{ row }">
                <span> {{ row.PutIn.RemainCount }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="Count" label="单次发放">
              <template slot-scope="{ row }">
                <span> {{ row.PutIn.RewardCount }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="Count" label="活动次数">
              <template slot-scope="{ row }">
                <span> {{ row.Frequency }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="Count" label="笔数限制"></el-table-column>
            <el-table-column prop="Status" label="状态">
              <template slot-scope="{ row }">
                <span
                  ><label :class="`status status${row.Status}`">·</label>
                  {{ status[row.Status] }}</span
                >
              </template>
            </el-table-column>
            <el-table-column prop="" label="操作" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="default" @click="editrule(row)">编辑</el-button>
                <!-- <el-button type="text" size="default" @click="delrule($index)">删除</el-button> -->
                <el-button
                  v-if="row.Status == 0"
                  type="text"
                  size="default"
                  @click="ChangeRuleStatus(row, 1)"
                  >启用
                </el-button>
                <el-button
                  v-if="row.Status == 1"
                  type="text"
                  size="default"
                  @click="ChangeRuleStatus(row, 0)"
                  >冻结
                </el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
      </div>
    </div>

    <!-- <el-dialog :title="'全局配置'" :visible.sync="globalconfig" width="400px">
      <el-switch v-model="ManyTimes" active-text="每人每天是否可以参加多次"> </el-switch>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="globalconfigChange">提 交</el-button>
        <el-button
          type="primary"
          @click="
            ManyTimes = config.ManyTimes;
            globalconfig = false;
          "
          >取 消</el-button
        >
      </div>
    </el-dialog> -->
    <el-dialog :title="'新增规则'" :visible.sync="isAddRule" width="1200px">
      <el-form ref="form" :model="currRule" label-width="140px" size="mini" width="400px">
        <el-form-item
          label="规则名称"
          prop="Name"
          :rules="[{ required: true, message: '请输入规则名称', trigger: 'blur' }]"
        >
          <el-col :span="8">
            <el-input v-model="currRule.Name"></el-input>
          </el-col>
        </el-form-item>
        <!-- <el-form-item label="活动次数">
          <el-col :span="8">
            <el-input-number
              :style="{ width: '100%' }"
              v-model="currRule.Frequency"
              :step="1"
              :step-strictly="true"
              :controls="false"
              :min="1"
            ></el-input-number>
          </el-col>
        </el-form-item> -->
        <el-form-item
          label="消费金额"
          prop="Amount"
          :rules="[{ required: true, message: '请输入消费金额', trigger: 'blur' }]"
        >
          <el-col :span="8">
            <el-input v-model="currRule.Amount"></el-input>
          </el-col>
        </el-form-item>
        <el-form-item
          label="限制消费笔数"
          prop="Count"
          :rules="[{ required: true, message: '请输入消费金额', trigger: 'blur' }]"
        >
          <el-col :span="8">
            <el-input v-model="currRule.Count"></el-input>
          </el-col>
        </el-form-item>
        <el-form-item label="人/天参加次数">
          <el-col :span="8">
            <el-input :disabled="currRule.Limit" v-model="currRule.limitCount"></el-input>
          </el-col>
          <el-checkbox v-model="currRule.Limit">不限制</el-checkbox>
        </el-form-item>
        <el-form-item label="每天上限">
          <el-col :span="8">
            <el-input :disabled="currRule.LimitDay" v-model="currRule.limitCountDay"></el-input>
          </el-col>
          <el-checkbox v-model="currRule.LimitDay">不限制</el-checkbox>
        </el-form-item>
        <el-button
          type="primary"
          size="small"
          plain
          icon="el-icon-plus"
          @click="showSelectCoupon = true"
          :style="{ 'margin-bottom': '16px' }"
          >选择</el-button
        >
        <el-table :data="Coupontab" class="list-table" stripe>
          <el-table-column
            prop="MallOrShopName"
            label="发放方名称"
            min-width="160"
          ></el-table-column>
          <el-table-column prop="RuleNo" label="券编号" width="180"></el-table-column>
          <el-table-column prop="Name" label="券名称" width="160"></el-table-column>
          <el-table-column prop="StoreCount" label="总库存" width="80"></el-table-column>
          <el-table-column prop="StoreOverCount" label="总可用" width="80"></el-table-column>
          <el-table-column prop="PutInCount" label="投放量" width="100">
            <template slot-scope="{ row }">
              {{ row.PutInCount }}
            </template>
          </el-table-column>
          <el-table-column prop="RemainCount" label="剩余量" width="80"></el-table-column>
          <el-table-column prop="RewardCount" label="单次发放" width="100">
            <template slot-scope="{ row }">
              <el-input-number
                v-if="!row.PutID"
                v-model="row.RewardCount"
                size="mini"
                :step="1"
                :step-strictly="true"
                :controls="false"
                @change="RewardCountChange(row)"
                :min="1"
              ></el-input-number>
              <el-link
                v-else
                type="primary"
                @click="
                  UpPutInCount = true;
                  UpPutInCounttitle = 0;
                "
                >{{ row.RewardCount }}</el-link
              >
            </template>
          </el-table-column>
          <el-table-column prop="Frequency" label="活动次数" width="100">
            <template slot-scope="{ row }">
              <el-input-number
                v-if="!row.PutID"
                v-model="row.Frequency"
                size="mini"
                :step="1"
                :step-strictly="true"
                :controls="false"
                @change="RewardCountChange(row)"
                :min="1"
              ></el-input-number>
              <el-link
                v-else
                type="primary"
                @click="
                  UpPutInCount = true;
                  UpPutInCounttitle = 1;
                "
                >{{ row.Frequency }}</el-link
              >
            </template>
          </el-table-column>
          <el-table-column prop="" label="操作" width="80" fixed="right">
            <template slot-scope="{ $index }">
              <el-button type="text" size="default" @click="removeHandle($index)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" :loading="saveLoad" @click="SaveRule">提 交</el-button>
        <el-button
          type="primary"
          @click="
            currRule = { PutIn: null };
            isAddRule = false;
          "
          >取 消</el-button
        >
      </div>
      <el-dialog
        width="80%"
        height="800px"
        title="选择券"
        :visible.sync="showSelectCoupon"
        append-to-body
      >
        <coupon :obj="objConfig" :height="'100px'" @getSelectCoupon="SelectCoupon"> </coupon>
      </el-dialog>
      <el-dialog
        width="30%"
        :title="UpPutInCounttitle == 0 ? '修改单次发放量' : '修改活动次数'"
        :visible.sync="UpPutInCount"
        append-to-body
      >
        <el-input-number
          :step="1"
          :step-strictly="true"
          v-model="UpdatePutInCount"
        ></el-input-number>
        <span slot="footer" class="dialog-footer">
          <el-button
            @click="
              UpPutInCount = false;
              UpdatePutInCount = 0;
            "
            >取 消</el-button
          >
          <el-button type="primary" @click="UpPutInCountClick">确 定</el-button>
        </span>
      </el-dialog>
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from "vuex";

import {
  IFCConsumeGetConfig,
  IFCConsumeSaveConfig,
  IFCConsumeChangeRuleStatus,
  SaveConfigById,
  GetConfigById
} from "@/api/ifc-api";
import coupon from "@/components/Coupon";

export default {
  components: {
    coupon
  },
  data() {
    return {
      status: {
        0: "冻结",
        1: "启用"
      },
      objConfig: {
        url:
          process.env.VUE_APP_COUPON_MP +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.$store.getters.mallId +
          '&platformsToShow="1,3"&orgurl='
      },
      UpPutInCounttitle: 0,
      UpdatePutInCount: 0,
      UpPutInCount: false,
      showSelectCoupon: false,
      listLoading: false,
      globalconfig: false,
      isAddRule: false,
      // ManyTimes: false,
      currRule: {
        Id: null,
        Name: "",
        Amount: null,
        Count: null,
        Limit: false,
        LimitDay: false,
        limitCount: 0,
        PutIn: {
          PutID: null,
          RuleID: null,
          Name: "",
          StoreCount: null,
          StoreOverCount: null,
          PutInCount: null,
          UpdatePutInCount: null,
          RemainCount: "",
          MallOrShopName: null,
          IsPwdForVerify: null,
          RewardCount: null,
          YXQ: null
        }
      },
      config: {},
      saveLoad: false
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    Coupontab() {
      if (this.currRule.PutIn) {
        return [this.currRule.PutIn];
      } else {
        return [];
      }
    },
    tableData() {
      return this.config.Rules;
    }
  },
  mounted() {
    this.GetConfig();
  },
  methods: {
    ChangeRuleStatus(row, status) {
      IFCConsumeChangeRuleStatus({ Status: status, ID: row.Id }).then(res => {
        this.GetConfig();
      });
    },
    PutInCountChange(row) {
      if (row.PutInCount > row.StoreOverCount) {
        this.$message.warning("投放量不能超过可用库存");
        row.PutInCount = row.StoreOverCount;
      }
      this.currRule.PutIn.RemainCount = row.PutInCount;
    },
    RewardCountChange(row) {
      if (row.RewardCount && row.Frequency) {
        if (row.RewardCount * row.Frequency > row.StoreOverCount) {
          this.$message.warning("投放量不能超过可用库存");
          row.PutInCount = null;
          row.RemainCount = null;
          return;
        }
        row.PutInCount = row.RewardCount * row.Frequency;
        row.RemainCount = row.PutInCount;
      }
    },
    globalconfigChange() {
      // this.config.ManyTimes = this.ManyTimes;
      IFCConsumeSaveConfig(this.config).then(res => {
        if (res.d) {
          this.GetConfig();
          this.globalconfig = false;
        }
      });
    },
    GetConfig() {
      IFCConsumeGetConfig({}).then(res => {
        this.config = res.d;
        // this.ManyTimes = this.config.ManyTimes;
      });
    },
    SaveRule() {
      this.$refs.form.validate(valid => {
        if (valid) {
          if (this.currRule) {
            if (!this.currRule.LimitDay && !this.currRule.limitCountDay) {
              this.$message.error("请输入每天限制次数");
              return;
            }
            if (this.currRule.Id) {
              this.config.Rules.forEach(x => {
                if (x.Id == this.currRule.Id) {
                  x = this.currRule;
                  x.Frequency = this.currRule.PutIn?.Frequency;
                }
                if (x.limitCount == 0 && !x.Limit) {
                  x.Limit = true;
                }
              });
            } else {
              if (!this.currRule.PutIn) {
                this.$message.error("请选择券");
                return;
              }
              if (this.currRule.PutIn.PutInCount % 1 != 0) {
                this.$message.error("投放量必须为整数");
                return;
              }
              if (this.currRule.PutIn.RemainCount % 1 != 0) {
                this.$message.error("剩余量必须为整数");
                return;
              }
              this.currRule.Frequency = this.currRule.PutIn.Frequency;
              this.currRule.Id = 0;
              this.config.Rules.push(this.currRule);
            }
          }
          this.saveLoad = true;
          SaveConfigById(this.currRule).then(res => {
            if (res.d) {
              this.$message.success("保存成功");
              setTimeout(() => {
                window.location.reload();
              }, 500);
            }
            this.saveLoad = false;
          });
          // IFCConsumeSaveConfig(this.config).then(res => {
          //   if (res.d) {
          //     this.$message.success("保存成功");
          //     // this.isAddRule = false;
          //     // this.GetConfig();
          //   }
          // });
        }
      });
    },
    SelectCoupon(data) {
      this.showSelectCoupon = false;
      this.currRule.PutIn = data.returnItem;
    },
    removeHandle() {
      this.currRule.PutIn = null;
    },
    editrule(row) {
      GetConfigById(row).then(res => {
        this.currRule = res.d;
        this.currRule.PutIn.Frequency = res.d.Frequency;
        this.isAddRule = true;
      });
    },
    UpPutInCountClick() {
      if (this.UpPutInCounttitle == 0) {
        if (
          (this.currRule.PutIn.RewardCount + this.UpdatePutInCount) *
            this.currRule.PutIn.Frequency >
          this.currRule.PutIn.StoreOverCount
        ) {
          this.$message.warning("投放量不能超过可用库存");
          return;
        }
        this.currRule.PutIn.RewardCount += this.UpdatePutInCount;
        this.currRule.PutIn.PutInCount += this.UpdatePutInCount * this.currRule.PutIn.Frequency;
        this.currRule.PutIn.UpdatePutInCount +=
          this.UpdatePutInCount * this.currRule.PutIn.Frequency;
        this.currRule.PutIn.RemainCount += this.UpdatePutInCount * this.currRule.PutIn.Frequency;
      } else {
        if (
          (this.currRule.PutIn.Frequency + this.UpdatePutInCount) *
            this.currRule.PutIn.RewardCount >
          this.currRule.PutIn.StoreOverCount
        ) {
          this.$message.warning("投放量不能超过可用库存");
          return;
        }
        this.currRule.PutIn.Frequency += this.UpdatePutInCount;
        this.currRule.Frequency += this.UpdatePutInCount;

        this.currRule.PutIn.PutInCount += this.UpdatePutInCount * this.currRule.PutIn.RewardCount;
        this.currRule.PutIn.UpdatePutInCount +=
          this.UpdatePutInCount * this.currRule.PutIn.RewardCount;
        this.currRule.PutIn.RemainCount += this.UpdatePutInCount * this.currRule.PutIn.RewardCount;
      }
      this.UpPutInCount = false;
      this.UpdatePutInCount = 0;
    },
    delrule(index) {
      this.config.Rules.splice(index, 1);
      IFCConsumeSaveConfig(this.config).then(res => {
        if (res.d) {
          this.$message.success("保存成功");
          this.isAddRule = false;
          this.GetConfig();
        }
      });
    }
  }
};
</script>
<style scoped>
.el-input-number--mini {
  width: 80px;
}

.status {
  font-size: 28px;
  position: relative;
  top: 5px;
}

.status1 {
  color: green;
}

.status0 {
  color: red;
}
</style>
