<template>
  <el-dialog :title="'调整维保时间'" :visible="visible" width="30%" :before-close="dilagHide">
    <el-form ref="form" :model="form" :rules="rules">
      <el-form-item label="维保生效时段" label-width="150px" prop="effectTime">
        <el-date-picker
          style="width: 80%"
          v-model="form.effectTime"
          type="daterange"
          range-separator="至"
          value-format="yyyy-MM-dd HH:mm:ss"
          :picker-options="pickerOptions0"
        ></el-date-picker>
      </el-form-item>
      <el-form-item label="备注" label-width="150px" prop="remark">
        <el-input
          v-model="form.remark"
          placeholder="请输入备注"
          clearable
          style="width: 80%"
          maxlength="200"
        ></el-input>
      </el-form-item>
    </el-form>
    <div slot="footer" class="dialog-footer">
      <el-button style="margin-right: 50px" @click="dilagHide">取消</el-button>
      <el-button style="margin-right: 180px" type="primary" @click="save">保存</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { updateTime } from "@/api/maint";
export default {
  props: {
    visible: {
      type: Boolean,
      default: true
    }
  },
  data() {
    return {
      form: {
        maintId: 0,
        effectTime: null,
        remark: null
      },
      rules: {
        effectTime: [{ required: true, message: "请选择维保生效时段", trigger: "blur" }],
        remark: [{ required: true, message: "请输入备注", trigger: "blur" }]
      },
      pickerOptions0: null
    };
  },
  methods: {
    onOpen(row) {
      this.form.maintId = row.id;
      var endTime =
        row.maintOrderList && row.maintOrderList.length > 1
          ? row.maintOrderList[1].startTime
          : null;
      this.pickerOptions0 = {
        disabledDate: time => {
          if (endTime != null) {
            return time.getTime() > new Date(endTime);
          }
        }
      };
    },
    save() {
      this.$refs.form.validate(async val => {
        if (!val) return;
        debugger;
        var req = this.form;
        req.startTime = req.effectTime[0];
        req.endTime = req.effectTime[1];
        updateTime(req).then(res => {
          if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
            this.$message({
              message: "提交成功！",
              type: "success"
            });
            this.dilagHide();
          } else {
            this.$message.error("提交失败！");
            console.log(res);
          }
        });
      });
      var that = this;
      setTimeout(function () {
        that.$parent.getList();
      }, 300);
    },
    dilagHide() {
      this.form = {
        delayDays: null,
        remark: null
      };
      this.$emit("update:visible", false);
    }
  }
};
</script>
