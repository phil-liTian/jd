<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">

        <div class="mg-edit-box">

          <el-form ref="form" :model="formData" label-width="170px" :rules="rules">
            <div class="portlet-title">基本配置</div>

            <el-form-item label="有效期类型：" prop="validityType" style="width: 700px" label-width="170px">
              <el-radio-group v-model="formData.validityType">
                <el-radio :label="1">长期优惠</el-radio>
                <el-radio :label="2">定期优惠</el-radio>
                <el-radio :label="3">周期优惠</el-radio>
              </el-radio-group>
            </el-form-item>

            <el-form-item label="活动时间段：" v-if="formData.validityType == 2" prop="startDate" style="width: 700px" label-width="170px">
              <custom-date-time ref="custombeginEnd" v-model="formData" beginKey="startDate" endKey="endDate"
                style="width: 100%"></custom-date-time>
            </el-form-item>


            <el-form-item label="周期规则：" v-if="formData.validityType == 3" prop="periodicRule" style="width: 470px" label-width="170px">
              <el-select v-model="formData.periodicRule" clearable placeholder="请选择" style="width: 100%">
                <el-option v-for="item in periodicRuleTypes" :key="item.value" :label="item.label" :value="item.value">
                </el-option>
              </el-select>
            </el-form-item>

            <el-form-item label="星期配置：" v-if="formData.validityType == 3 && formData.periodicRule == 3"  prop="weekDays" style="width: 700px" label-width="170px">
              <el-checkbox-group v-model="formData.weekDays">
                <el-checkbox v-for="week in weeks" :label="week.value" :key="week.value">{{ week.label }}</el-checkbox>
              </el-checkbox-group>
            </el-form-item>


            <el-divider></el-divider>
            <div class="top20">
              <el-button type="primary" @click="saveConfig()" size="medium" class="wd-80">保 存</el-button>
              <el-button @click="$router.go(-1)" size="medium" class="wd-80">取消</el-button>
            </div>

          </el-form>
        </div>
      </div>
    </div>

  </div>
</template>

<script>
import { mapGetters } from "vuex";
import customDateTime from "@/components/customDateTimeV2";

import { GetPromotionConfig, UpdatePromotionConfig } from "@/api/hj-park-api";

export default {
  components: {
    customDateTime
  },
  data() {
    return {
      periodicRuleTypes: [
        {
          value: 1,
          label: "工作日"
        },
        {
          value: 2,
          label: "节假日"
        },
        {
          value: 3,
          label: "指定星期"
        }
      ],
      weeks: [
        {
          value: 1,
          label: "星期一"
        },
        {
          value: 2,
          label: "星期二"
        },
        {
          value: 3,
          label: "星期三"
        },
        {
          value: 4,
          label: "星期四"
        },
        {
          value: 5,
          label: "星期五"
        },
        {
          value: 6,
          label: "星期六"
        },
        {
          value: 7,
          label: "星期日"
        }
      ],
      formData: {
        id: 0,
        validityType: null,
        startDate: null,
        endDate: null,
        periodicRule: null,
        weekDays: []
      },
      rules: {
        validityType: [{ required: true, message: "请选择有效期类型", trigger: "blur" }],
        periodicRule: [{ required: true, message: "请选择周期规则", trigger: "blur" }],
        weekDays: [{ required: true, message: "请选择星期配置", trigger: "blur" }],
        startDate: [{ required: true, message: "请选择活动时间段", trigger: "blur" }]
      },
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getConfig();
  },
  methods: {
    saveConfig() {
      this.$refs.form.validate(valid => {
        if (valid) {
          this.formData.MallID = this.mallId;
          if (this.formData.validityType == null) {
            this.$message.error("请选择有效期类型");
            return;
          }
          if(this.formData.validityType == 1){
            this.formData.startDate = null;
            this.formData.endDate = null;
            this.formData.periodicRule = null;
            this.formData.weekDays = [];
          }else if(this.formData.validityType == 2){
            this.formData.periodicRule = null;
            this.formData.weekDays = null;
          }else if(this.formData.validityType == 3){
            this.formData.startDate = null;
            this.formData.endDate = null;
            if(this.formData.periodicRule != 3){
              this.formData.weekDays = [];
            }
          }
          UpdatePromotionConfig(this.formData).then(res => {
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
        } else {
          return false;
        }
      });
    },
    getConfig() {
      var self = this;
      GetPromotionConfig({}).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            self.formData = _.cloneDeep(res.d.data);
            if(res.d.data.weekDays == null){
              self.formData.weekDays = [];
            }
            
          }
        } else {
          self.$message.error(res.e);
        }
      });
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