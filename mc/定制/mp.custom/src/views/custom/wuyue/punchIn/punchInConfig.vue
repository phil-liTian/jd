<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="formData" :model="formData" label-width="180px">
            <el-form-item label="打卡成功提示文案：" prop="PunchInSuccessTip" class="wd-600">
              <el-input
                v-model="formData.PunchInSuccessTip"
                placeholder="请输入打卡成功提示文案"
                type="textarea"
                :rows="3"
              ></el-input>
            </el-form-item>
            <el-form-item label="开启券库存提醒" prop="OpenStockReminder">
              <el-switch v-model="formData.OpenStockReminder"> </el-switch>
            </el-form-item>
            <el-form-item
              label=""
              prop="StockReminder.Count"
              v-if="formData.OpenStockReminder"
              :rules="[{ required: true, message: '请输入库存提醒数量', trigger: 'blur' }]"
            >
              <span>库存数量低于: </span>
              <el-input-number
                v-model="formData.StockReminder.Count"
                placeholder="请输入库存提醒数量"
                style="width: 150px"
                :min="1"
              ></el-input-number
              ><span>&nbsp;时提醒: </span>
            </el-form-item>
            <el-form-item
              label=""
              prop="StockReminder.MobileList"
              v-if="formData.OpenStockReminder"
              :rules="[{ required: true, message: '请输入提醒联系人', trigger: 'blur' }]"
            >
              <span>提醒联系人（多个联系人逗号隔开）: </span>
              <el-input
                v-model="formData.StockReminder.MobileList"
                placeholder="请输入提醒联系人"
                style="width: 400px"
              ></el-input>
            </el-form-item>
            <el-form-item
              label=""
              prop="StockReminder.StartHour"
              v-if="formData.OpenStockReminder"
              :rules="[{ validator: validateHour, message: '请输入提醒时段', trigger: 'blur' }]"
            >
              <span>提醒时段: </span>
              <el-input-number
                v-model="formData.StockReminder.StartHour"
                placeholder="请输入提醒时段"
                style="width: 150px"
                :min="0"
                :max="22"
              ></el-input-number>
              <span>&nbsp;时至&nbsp;</span
              ><el-input-number
                v-model="formData.StockReminder.EndHour"
                placeholder="请输入提醒时段"
                style="width: 150px"
                :min="1"
                :max="23"
              ></el-input-number
              ><span>&nbsp;时</span>
            </el-form-item>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" type="primary" @click="submitForm()">保存</el-button>
              <el-button size="medium" @click="GetPunchInConfig()">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { getPunchInConfig, updatePunchInConfig } from "@/api/wy-api";

export default {
  data() {
    return {
      formData: {
        id: 0,
        PunchInSuccessTip: "",
        OpenStockReminder: false,
        StockReminder: {
          Count: "",
          MobileList: "",
          StartHour: "",
          EndHour: ""
        }
      }
    };
  },
  mounted() {
    this.GetPunchInConfig();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    validateHour(rule, value, callback) {
      if (
        this.formData.OpenStockReminder &&
        (this.formData.StockReminder.StartHour==null || !this.formData.StockReminder.EndHour==null)
      ) {
        callback(new Error(rule.message));
      } else {
        callback();
      }
    },
    GetPunchInConfig() {
      getPunchInConfig({ MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
              debugger;
              var formData = _.cloneDeep(res.d.data);
              if (!formData.OpenStockReminder) {
                formData.StockReminder = _.cloneDeep({
                  Count: "",
                  MobileList: "",
                  StartHour: "",
                  EndHour: ""
                });
              }
              this.formData = _.cloneDeep(formData);
            }
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        debugger;
        if (valid) {
          var formData = this.formData;
          if (!formData.OpenStockReminder) {
            formData.StockReminder = null;
          }
          updatePunchInConfig(formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    this.GetPunchInConfig();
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
