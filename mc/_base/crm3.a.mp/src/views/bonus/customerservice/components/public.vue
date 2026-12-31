<template>
  <div class="set-main">
    <el-form :model="formData" size="large" label-width="170px" :rules="rules" ref="formData">
      <el-row>
        <el-col :span="24">
          <div class="title secondlevel-title">
            <strong>会员信息</strong>
          </div>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="16">
          <el-form-item label="消费项目">
            <span>{{ formData.consumeProject }}</span>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="12">
          <el-form-item prop="account" label="会员手机号/会员卡号" :class="{'is-error': showErr}">
            <div style="position: relative">
              <el-input
                v-if="type == 1"
                v-model="formData.account"
                placeholder="会员手机号/会员卡号"
                @blur="getMessage"
                maxlength="20"
              ></el-input>
              <p v-else>{{ formData.account }}</p>
              <div class="el-form-item__error" v-if="showErr">未找到会员信息</div>
            </div>
            <div class="info" v-show="showMsg">
              <div class="items" v-for="(item, index) in infos" :key="index">
                <span class="lab">{{ item.label }}:</span>
                <span class="val">{{ item.value }}</span>
              </div>
            </div>
          </el-form-item>
        </el-col>
      </el-row>
      <!-- <el-row v-show="showMsg">
        <el-col :span="16">
          <el-form-item prop="" label="">
            <div class="info">
              <div class="items" v-for="(item, index) in infos" :key="index">
                <span class="lab">{{ item.label }}: </span>
                <span class="val">{{ item.value }}</span>
              </div>
            </div>
          </el-form-item>
        </el-col>
      </el-row>-->
      <el-row>
        <el-col :span="24">
          <div class="title secondlevel-title">
            <strong>消费信息</strong>
          </div>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="12">
          <el-form-item prop="consumeStore" label="消费商户">
            <el-select
              v-model="formData.consumeStore"
              filterable
              remote
              :remote-method="remoteMethod"
              @blur="blurMethod"
              clearable
              style="width: 100%"
              placeholder="商户名/快速查询号"
            >
              <el-option
                v-for="(item, index) in options"
                :key="index"
                :value="item.id"
                :label="item.name"
              ></el-option>
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="12">
          <el-form-item prop="money" label="积分金额">
            <el-input v-model="formData.money" placeholder="请输入参与积分的金额" maxlength="9"></el-input>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="12">
          <el-form-item prop="time" label="消费时间">
            <el-date-picker
              style="width: 100%"
              v-model="formData.time"
              type="datetime"
              :picker-options="pickerOptions"
              placeholder="选择日期时间"
            ></el-date-picker>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="12">
          <el-form-item prop="water" label="交易流水号">
            <el-input v-model="formData.water" placeholder="小票上的流水号" maxlength="50"></el-input>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="12">
          <el-form-item prop="pos" label="POS机号">
            <el-input v-model="formData.pos" placeholder="POS机号" maxlength="50"></el-input>
          </el-form-item>
        </el-col>
      </el-row>

      <el-row>
        <el-col :span="12">
          <el-form-item label="支付明细">
            <el-button @click="handleAddConsumePay">添加</el-button>
          </el-form-item>
         
          <el-form-item>
             <div class="payTypeSelector">
              <el-table :data="formData.consumePay">
                <el-table-column label="支付方式" >
                  <template slot-scope="scope">
                  <el-select
                    v-model.number="scope.row.payType"
                    filterable
                    remote
                    @blur="blurMethod"
                    clearable
                    style="width: 100%"
                    placeholder="支付方式"
                  >
                    <el-option
                      v-for="item in that.enums.payTypeEnumList"
                      :key="item.Id"
                      :value="item.value"
                      :label="item.label"
                    ></el-option>
                  </el-select>
                  </template>
                </el-table-column>
                <el-table-column label="支付金额">
                  <template slot-scope="scope">
                    <el-input v-model="scope.row.amount" maxlength="9" 
                    onkeyup="this.value = this.value.replace(/[^\d.]/g,'')
                            .toString()
                            .replace(/\.{2,}/g,'.')
                            .replace('.','$#$')
                            .replace(/\./g,'')
                            .replace('$#$','.')"
                    />
                  </template>
                </el-table-column>
                <el-table-column label="支付单号">
                  <template slot-scope="scope">
                    <el-input v-model="scope.row.payNo" maxlength="50" />
                  </template>
                </el-table-column>
                <el-table-column>
                  <template slot-scope="scope">
                    <el-button
                      type="text"
                      size="small"
                      plain
                      @click="handleDeleteConsumePayItem(scope.$index)"
                      >删除</el-button
                    >
                  </template>
                </el-table-column>
               </el-table>
              </div>
            </el-form-item>
        </el-col>
    </el-row>

      <el-row>
        <el-col :span="24">
          <div class="title secondlevel-title">
            <strong>其他</strong>
          </div>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="12">
          <el-form-item prop="remark" label="备注">
            <el-input
              type="textarea"
              v-model="formData.remark"
              placeholder="长度150个汉字以内"
              maxlength="150"
            ></el-input>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="24">
          <div class="title"></div>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="24">
          <el-form-item prop label>
            <el-button size="large" type="primary" @click="submitHandle()" :loading="loading">提 交</el-button>
            <el-button size="large" v-if="showCancel" @click="$router.go(-1)">取 消</el-button>
          </el-form-item>
        </el-col>
      </el-row>
    </el-form>
  </div>
</template>

<script>
import {
  getProjecDetail,
  getMessageByMember,
  getStoresList,
  getMallsByKey,
} from "@/api/memberpool";
import { parseTime } from "@/utils/index";
import { payTypeEnum} from "@/utils/enum/enums";
export default {
  name: "customer-service-public",
  props: ["type", "loading", "message"],
  data() {
    return {
      that:this,
      enums: {
        payTypeEnumList: []
      },
      formData: {
        consumeProject: "",
        account: "",
        consumeStore: "",
        money: "",
        time: "",
        water: "",
        pos: "",
        remark: "",
        consumePay:[]
      },
      rules: {
        account: [
          {
            required: true,
            trigger: "blur",
            message: "请输入会员手机号/会员卡号",
          },
        ],
        consumeStore: [
          { required: true, trigger: "change", message: "请选择消费商户" },
        ],
        money: [
          { required: true, trigger: "blur", message: "请输入积分金额" },
          {
            validator: (rules, value, callback) => {
              let pattern = /^(0|[1-9]\d*)(\.\d+)?$/;
              if (!pattern.test(value)) {
                callback(new Error("请输入正确的积分金额"));
              } else if (Number(value) > 99999999) {
                callback(new Error("最大输入99999999"));
              }
              callback();
            },
          },
        ],
        time: [
          { required: true, trigger: "change", message: "请选择消费时间" },
          {
            validator: (rules, value, callback) => {
              if (new Date(value).getTime() > Date.now()) {
                callback(new Error("消费时间不能大于当前时间"));
              }
              callback();
            },
          },
        ],
      },
      infos: [
        { label: "用户id", value: "", prop: "userId" },
        { label: "手机号", value: "", prop: "mobile" },
        { label: "会员卡号", value: "", prop: "cardNo" },
        { label: "会员等级", value: "", prop: "title" },
        { label: "可用积分", value: "", prop: "bonus" },
        { label: "开卡时间", value: "", prop: "createTime" },
      ],
      options: [],
      showMsg: false,
      userId: "",
      memberId: "",
      showErr: false,
      showCancel:true,
      pickerOptions: {
        disabledDate(time) {
          return time.getTime() > Date.now();
        },
      },
    };
  },
  created() {
    this.buildEnum();
    this.getProjecDetail();
    this.getOptions();
    if (this.$route.query.account) {
      this.formData.account = this.$route.query.account;
      this.getMessage();
    } 
    if(this.$route.query.msd){
      this.showCancel=false;
    }
  },
  watch: {
    message(val) {
      if (val) {
        this.formData = {
          consumeProject: val.projectName,
          account: val.mobile ? val.mobile : val.cardNo ? val.cardNo : "",
          consumeStore: val.shopId,
          money: val.amount,
          time: val.tradeTime,
          water: val.serialNo,
          pos: val.deviceId,
          remark: val.remark,
        };
        if (val.member) {
          this.infos.forEach((f) => {
            f.value = val.member[f.prop];
          });
          this.userId = val.member.userId;
          this.memberId = val.member.id;
          this.showMsg = true;
        }
      }
    },
  },
  methods: {
     buildEnum() {
       if (this.enums.payTypeEnumList.length == 0) {
        this.enums.payTypeEnumList = payTypeEnum.getList();
      }
    },
    blurMethod() {
      if (!this.options.length) {
        this.formData.consumeStore = "";
        this.remoteMethod("");
      }
    },
    getProjecDetail() {
      getProjecDetail({ id: this.$store.getters.projectId }).then((res) => {
        if (res && res.bizCode == 1) {
          this.formData.consumeProject = res.data.pjName;
        }
      });
    },
    getMessage() {
      this.showErr = false;
      if (!this.formData.account) return;
      getMessageByMember({
        mobileOrCardNo: this.formData.account,
        projectId: this.$store.getters.projectId,
      })
        .then((res) => {
          if (res && res.bizCode == 1 && res.data) {
            this.infos.forEach((f) => {
              f.value = res.data[f.prop];
            });
            this.userId = res.data.userId;
            this.memberId = res.data.id;
            this.showMsg = true;
            this.showErr = false;
          } else {
            this.showMsg = false;
            this.showErr = true;
          }
        })
        .catch(() => {
          this.showMsg = false;
          this.showErr = true;
        });
    },
    getOptions() {
      // getStoresList({
      //   groupId: this.$store.getters.groupId,
      //   projectId: this.$store.getters.projectId
      // }).then(res => {
      //   if(res && res.bizCode == 1) {
      //     this.options = res.data
      //   }
      // }).catch(res => {})
      this.remoteMethod();
    },
    remoteMethod(val) {
      // if(val) {
      getMallsByKey({
        groupId: this.$store.getters.groupId,
        projectId: this.$store.getters.projectId,
        shopNameOrSearchNum: val || "",
      })
        .then((res) => {
          if (res && res.bizCode == 1) {
            this.options = res.data.filter((item) => item.bizStatus == 1);
          } else {
            this.options = [];
          }
        })
        .catch((res) => {});
      // }
    },
    // 支付方式 - 添加
    handleAddConsumePay() {
      // 如果数组为空，则没有以下限制
      if (this.formData.consumePay.length == 0) {
        this.formData.consumePay.splice(0, 0, {
          payType: "",
          amount: "",
          payNo: ""
        });
      } else {
        let index=this.formData.consumePay.length - 1;
        this.formData.consumePay.splice(index + 1, 0, {
          payType: "",
          amount: "",
          payNo: ""
        });
      }
    },

     // 支付方式 - 删除
    handleDeleteConsumePayItem(index) {
      this.formData.consumePay.splice(index, 1);
    },

    submitHandle() {
      this.$refs.formData.validate((val) => {
        if (val) {
          if (!this.showMsg) {
            this.$message.error("未找到会员信息, 请输入正确的会员手机号/卡号");
            return false;
          }
          if (Number(this.formData.money) >= 100000) {
            this.$confirm("您输入的消费金额较大，确认要继续吗?", "提示", {
              confirmButtonText: "确定",
              cancelButtonText: "取消",
              type: "warning",
            })
              .then(() => {
                let _data = {
                  amount: this.formData.money,
                  deviceId: this.formData.pos,
                  memberId: this.memberId,
                  projectId: this.$store.getters.projectId,
                  remark: this.formData.remark,
                  shopId: this.formData.consumeStore,
                  tradeSerialNo: this.formData.water,
                  tradeTime: this.formData.time
                    ? parseTime(this.formData.time, "{y}-{m}-{d} {h}:{i}:{s}")
                    : "",
                  userId: this.userId,
                  consumePay:this.formData.consumePay
                };
                this.$emit("submit", _data);
              })
              .catch(() => {});
          } else {
            let _data = {
              amount: this.formData.money,
              deviceId: this.formData.pos,
              memberId: this.memberId,
              projectId: this.$store.getters.projectId,
              remark: this.formData.remark,
              shopId: this.formData.consumeStore,
              tradeSerialNo: this.formData.water,
              tradeTime: this.formData.time
                ? parseTime(this.formData.time, "{y}-{m}-{d} {h}:{i}:{s}")
                : "",
              userId: this.userId,
              consumePay:this.formData.consumePay
            };
            this.$emit("submit", _data);
          }
        }
      });
    },

    clearData(){
      this.$refs.formData.resetFields();
    }
  },
};
</script>

<style lang="scss" scoped>
@import "./setmain.scss";
.payTypeSelector{
  width:800px !important
}
</style>