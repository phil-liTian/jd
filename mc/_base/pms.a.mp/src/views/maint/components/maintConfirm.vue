<template>
  <el-dialog :title="'维保信息确认'" :visible="visible" width="40%" :before-close="dilagHide">
    <el-form ref="form" :model="form" :rules="rules">
      <el-form-item label="维保时段" label-width="150px" prop="dateRange">
        <el-date-picker
          v-model="form.dateRange"
          type="daterange"
          range-separator="至"
          start-placeholder="开始日期"
          end-placeholder="结束日期"
        >
        </el-date-picker>
      </el-form-item>
      <!-- <el-form-item label="使用周期" label-width="150px" prop="contractDays">
        <el-input v-model="form.contractDays" disabled style="width: 80%"></el-input>
        <span class="mg-l-10">天</span>
      </el-form-item> -->
      <!-- <el-form-item label="付费金额" label-width="150px" prop="amount">
        <el-input
        type="number"
          v-model="form.amount"
          placeholder="请输入维保金额"
          clearable
          style="width: 80%"
          maxlength="10"
        ></el-input>
        <span class="mg-l-10">元</span>
      </el-form-item> -->
      <el-form-item label="维保到期预警" label-width="150px" prop="alertDays">
        <el-input
          v-model="form.alertDays"
          placeholder="请输入预警天数"
          clearable
          style="width: 50%"
          maxlength="5"
        ></el-input>
        <span class="mg-l-10">天</span>
      </el-form-item>
    </el-form>
    <div slot="footer" class="dialog-footer">
      <el-button style="margin-right: 50px" @click="dilagHide">取消</el-button>
      <el-button style="margin-right: 180px" type="primary" @click="save">保存</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { confirmMaint } from "@/api/maint";
export default {
  props: {
    visible: {
      type: Boolean,
      default: true
    }
  },
  data() {
    let checkdate = (rule, value, callback) => {
      if (!this.form.dateRange || !this.form.dateRange[0] || !this.form.dateRange[1]) {
        callback(new Error("请选择维保时段"));
      }
      callback();
    };
    return {
      form: {
        maintId: 0,
        dateRange: [],
        startTime: null,
        endTime: null,
        amount: null,
        alertDays: null
      },
      rules: {
        dateRange: [
          { required: true, message: "请选择维保时段", trigger: "blur", validator: checkdate }
        ],
        // amount: [
        //   { required: true, message: "请输入维保金额", trigger: "blur" },
        //   {
        //     pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/,
        //     message: "请输入正确的金额格式"
        //   }
        // ],
        alertDays: [
          { required: true, message: "请输入维保到期预警天数", trigger: "blur" },
          { pattern: /^[1-9]\d*$/, message: "请输入数字格式" }
        ]
      },
      startTime: null,
      pickerOptions: {
        disabledDate(time) {
          return time.getTime() < Date.now() - 8.64e7;
        }
      }
    };
  },
  methods: {
    onOpen(row) {
      this.form.maintIdList = [row.id];
      this.startTime = row.startTime || row.createTime;
      this.form.dateRange = [this.startTime, this.endTime];
    },
    // onEndTimeChange(endTime) {
    //   var start = new Date(this.startTime);
    //   var end = new Date(endTime);
    //   var days = end.getTime() - start.getTime();
    //   var day = parseInt(days / (1000 * 60 * 60 * 24));
    //   this.form.contractDays = day + 1;
    // },
    save() {
      this.$refs.form.validate(async val => {
        if (!val) return;
        var req = this.form;
        req.startTime = this.formatDate(req.dateRange[0]) + " 00:00:00";
        req.endTime = this.formatDate(req.dateRange[1]) + " 00:00:00";
        confirmMaint(req).then(res => {
          if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
            this.$message({
              message: "确认成功！",
              type: "success"
            });
            var that = this;
            setTimeout(function () {
              that.$parent.getList();
            }, 300);
            this.dilagHide();
          } else {
            this.$message.error("确认失败！");
            console.log(res);
          }
        });
      });
    },
    dilagHide() {
      this.form = {
        maintId: 0,
        effectTime: null,
        contractDays: null,
        amount: null,
        alertDays: null
      };
      this.$emit("update:visible", false);
    },
    formatDate(date) {
      debugger
      date = new Date(date);
      console.log(date);
      var y = date.getFullYear();
      console.log(y);
      var m = date.getMonth() + 1;
      m = m < 10 ? "0" + m : m;
      var d = date.getDate();
      d = d < 10 ? "0" + d : d;
      return y + "-" + m + "-" + d;
    }
  }
};
</script>
