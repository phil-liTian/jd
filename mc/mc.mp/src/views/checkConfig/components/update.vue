<template>
  <el-dialog :visible.sync="visible" :title="title" width="35%" :before-close="dilagHide">
    <el-form ref="form" :model="form" :rules="rules">
      <el-form-item label="配置内容：" label-width="100px" prop="checkValue">
        <el-input
          v-model="form.checkValue"
          placeholder="请输入配置内容"
          style="width: 80%"
          @input="change($event)"
        ></el-input>
      </el-form-item>
      <el-form-item label="配置类型：" label-width="100px" prop="checkType">
        <el-select
          v-model="form.checkType"
          style="width: 50%"
          clearable
          placeholder="请选择"
          filterable
        >
          <el-option :value="1" label="白名单" />
          <el-option :value="2" label="黑名单" />
        </el-select>
      </el-form-item>
      <el-form-item label="业务类型：" label-width="100px" prop="businessType">
        <el-select
          v-model="form.businessType"
          style="width: 50%"
          clearable
          placeholder="请选择"
          filterable
        >
          <el-option :value="1" label="Referer拦截" />
        </el-select>
      </el-form-item>
      <el-form-item label="描述：" label-width="100px" prop="desc">
        <el-input
          type="textarea"
          rows="2"
          v-model="form.desc"
          placeholder=""
          style="width: 80%"
          @input="change($event)"
        ></el-input>
      </el-form-item>
    </el-form>
    <div slot="footer" class="dialog-footer">
      <el-button @click="dilagHide">取消</el-button>
      <el-button type="primary" @click="save">保存</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { save } from "@/api/checkConfig";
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
        id: null,
        checkValue: null,
        checkType: null,
        businessType: 1,
        desc: null
      },
      title: "新增配置",
      rules: {
        checkValue: [{ required: true, message: "请输入配置内容", trigger: "blur" }],
        checkType: [{ required: true, message: "请选择配置类型", trigger: "blur" }],
        businessType: [{ required: true, message: "请选择业务类型", trigger: "blur" }]
      }
    };
  },
  methods: {
    onOpen(row) {
      if (row) {
        this.title = "编辑配置";
        this.form.id = row.id;
        this.form.checkType = row.checkType;
        this.form.checkValue = row.checkValue;
        this.form.businessType = row.businessType;
        this.form.desc = row.desc;
      }
    },
    save() {
      this.$refs.form.validate(async val => {
        if (!val) return;
        save(this.form).then(res => {
          if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
            this.$message({
              message: "保存成功！",
              type: "success"
            });
            this.dilagHide();
          } else {
            this.$message.error("保存失败！");
            console.log(res);
          }
        });
      });
      var that = this;
      setTimeout(function () {
        that.$parent.getPage();
      }, 300);
    },
    dilagHide() {
      this.form = {
        maintId: 0,
        alertDays: null
      };
      this.$emit("update:visible", false);
    },
    change(e) {
      this.$forceUpdate();
    }
  }
};
</script>
