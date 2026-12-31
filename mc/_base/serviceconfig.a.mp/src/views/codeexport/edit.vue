<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>券码导出</h1>
      </div>
      <div class="mg-con-box">
        <el-form ref="form" :model="form" label-width="230px" size="large">
          <el-form-item label="券模板名称" prop="couponRuleDto.name">
            {{ form.couponRuleDto.name }}
          </el-form-item>
          <el-form-item label="券模板ID" prop="couponRuleDto.ruleNo">
            {{ form.couponRuleDto.ruleNo }}
          </el-form-item>
          <el-form-item label="当前可用库存" prop="couponRuleDto.storeOverCount">
            {{ form.couponRuleDto.storeOverCount }} 张
          </el-form-item>

          <div class="coupon-title">
            券码导出
            <span class="tab-tip">
              (每个券码只可被一个用户进行使用)
            </span>
          </div>

          <el-form-item label="共生成券码" prop="codePutInInfoDto.storeCount">
            <span class="div-left-width">{{ form.codePutInInfoDto.storeCount }} 张</span>
            <span class="div-left-width mg-l-10">
              <el-button
                type="primary"
                size="small"
                :loading="loading"
                @click="changeStoreShow(1)"
                v-if="checkPermission('couponcode_export_setting')"
                >+增加</el-button
              >
              <el-button
                type="primary"
                size="small"
                :loading="loading"
                @click="exportPureCode(1)"
                v-if="checkPermission('couponcode_export_setting')"
                >↓导出券码</el-button
              >
            </span>

            <p class="tab-tip">选择增加券码将基于上述券模板生成券码</p>
          </el-form-item>

          <el-form-item label="已领取券码" prop="codePutInInfoDto.useCount">
            <span class="div-left-width">{{ getCodePutInUseStore() }} 张</span>
            <span class="div-left-width mg-l-10">
              <el-button type="primary" size="small" :loading="loading" @click="exportPureCode(2)"
                >↓导出券码</el-button
              >
            </span>

            <p class="tab-tip">已被用户领取的券码</p>
          </el-form-item>

          <el-form-item label="未领取券码" prop="codePutInInfoDto.remnantCount">
            <span class="div-left-width">{{ form.codePutInInfoDto.remnantCount }} 张</span>
            <span class="div-left-width mg-l-10">
              <el-button
                type="primary"
                size="small"
                :loading="loading"
                @click="changeStoreShow(2)"
                v-if="checkPermission('couponcode_export_setting')"
                >-减少</el-button
              >
              <el-button
                type="primary"
                size="small"
                :loading="loading"
                @click="exportPureCode(3)"
                v-if="checkPermission('couponcode_export_setting')"
                >↓导出券码</el-button
              >
            </span>

            <p class="tab-tip">
              未被用户领取的券码
            </p>
          </el-form-item>

          <el-form-item label="特别注意">
            <label slot="label" class="color-red">特别注意</label>
            <span class="tab-tip"
              >券码不可直接核销使用，需被用户领取后，才可以进行核销。</span
            >
          </el-form-item>
        </el-form>
      </div>
    </div>

    <!--增加库存-->
    <el-dialog :title="getStoreKeyDesc() + '库存'" :visible.sync="dialogStoreVisible" width="600px">
      <el-form
        :model="cprData"
        label-width="100px"
        ref="cprData"
        :rules="cprRules"
        key="cprData"
        size="large"
      >
        <el-form-item label="库存" prop="changeStore">
          <el-input
            placeholder="请输入大于0的整数"
            v-model="cprData.changeStore"
            type="number"
            clearable
          >
          </el-input>
          <p class="tab-tip">请输入要{{ getStoreKeyDesc() }}的库存数量（大于0的整数）</p>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogStoreVisible = false" :loading="this.loading">取 消</el-button>
        <el-button type="primary" @click="saveStoreData()" :loading="this.loading">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import {
  getRulePutInfo,
  addCodePutInInfo,
  updateCodePutInStore,
  addGetCodeGetInfo,
  updateGetCodeGetInfo,
  exportCode
} from "@/api/couponcodeexport";
import {
  //小程序环境配置
  getBusinessMiniAppData,
  getLiteAppMalls,
  saveBusinessMiniAppData
} from "@/api/liteapp";
import { formatTime, liteappBusinessType, liteappEnvironmentType } from "@/utils/common";
import { mapGetters } from "vuex";
import config from "@/utils/config";
export default {
  data() {
    //券码导出 库存文本框校验
    var checkCodePutInStore = (rule, value, callback) => {
      if (!value) {
        return callback(Error("请输入要变更的库存数量"));
      }

      var numRe = new RegExp(/^[0-9]*$/);
      if (!numRe.test(value)) {
        return callback(Error("请输入整数值"));
      }

      if (value < 0) {
        return callback(new Error("要变更的库存必须要大于0"));
      }

      if (value > 100000) {
        return callback(new Error("要变更的库存不能大于100000"));
      }

      //减少库存
      if (this.dialogStoreType == 2) {
        if (!this.haveCodePutIn()) {
          return callback(new Error("您还未配置过库存，无法减少"));
        }
        if (value > this.form.codePutInInfoDto.remnantCount) {
          return callback(
            new Error("要减少的库存不能大于" + this.form.codePutInInfoDto.remnantCount)
          );
        }
      } else {
        //增加库存
        if (value > this.form.couponRuleDto.storeOverCount) {
          return callback(
            new Error("要变更的库存不能大于" + this.form.couponRuleDto.storeOverCount)
          );
        }
      }

      return callback();
    };
    
    return {
      form: {
        couponRuleDto: {
          ruleId: 0,
          ruleNo: null,
          name: null,
          storeCount: 0,
          storeOverCount: 0
        },
        codePutInInfoDto: {
          id: 0,
          mallId: 0,
          ruleId: 0,
          picmId: 0,
          storeCount: 0,
          remnantCount: 0
        }
      },
      table: {
        pageData: []
      },
      loading: false,
      //券码导出设置主键ID
      cprId: 0,
      cprData: {
        changeStore: 0
      },
      //券码导出 变更库存弹窗
      dialogStoreVisible: false,
      //券码导出 库存弹窗类别（1：增加库存，2：减少库存）
      dialogStoreType: 1,
      cprRules: {
        changeStore: [
          { required: true, message: "请输入要变更的库存数量", trigger: "blur" },
          { validator: checkCodePutInStore, trigger: "blur" }
        ]
      },
      liteappRules: {
        selectBusiness: [{ required: true, message: "请选择业务", trigger: "blur" }],
        selectedEnvironment: [{ required: true, message: "请选择打开环境", trigger: "blur" }],
        selectedMiniId: [{ required: true, message: "请选择小程序", trigger: "blur" }]
      }
    };
  },
  created() {
    this.getInfo();
  },
  mounted() {
    
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    formatTime(time) {
      return formatTime(time, "yyyy-MM-dd HH:mm:ss");
    },
    getInfo() {
      let data = {
        mallId: this.mallId,
        ruleNo: this.$route.query.ruleNo,
        platformType: this.$route.query.platformType
      };
      this.loading = true;
      getRulePutInfo(data).then(res => {
        this.loading = false;
        if (res.m == 1 && res.d.bizCode == 1 && !!res.d.data) {
          if (res.d.data.couponRuleDto != null) {
            this.form.couponRuleDto = res.d.data.couponRuleDto;
          }
          if (res.d.data.codePutInInfoDto != null) {
            this.form.codePutInInfoDto = res.d.data.codePutInInfoDto;
          }
          this.table.pageData = res.d.data.codeRuleDtos;
        } else {
          this.$message({
            message: "获取数据失败，请刷新页面后重试",
            type: "error",
            duration: 5000
          });
        }
      });
    },
    //获取券码导出 已添加至用户券包的数量
    getCodePutInUseStore() {
      if (this.form.codePutInInfoDto == null) {
        return 0;
      }

      return this.form.codePutInInfoDto.storeCount - this.form.codePutInInfoDto.remnantCount;
    },
    //增加/减少 库存 关键字描述
    getStoreKeyDesc() {
      return this.dialogStoreType == 1 ? "增加" : "减少";
    },
    //增加/减少 库存 显示操作框
    changeStoreShow(type) {
      this.dialogStoreVisible = true;
      this.dialogStoreType = type;
    },
    //增加/减少库存 保存数据
    saveStoreData() {
      this.$refs.cprData.validate(valid => {
        if (!valid) {
          return false;
        }

        if (this.dialogStoreType == 1) {
          this.saveAddStore();
        } else {
          this.saveMinusStore();
        }
      });
    },
    //增加库存 保存数据
    saveAddStore() {
      this.loading = true;
      if (this.haveCodePutIn()) {
        //有就修改库存
        this.updateCodePutInStore(Math.abs(this.cprData.changeStore));
      } else {
        //没有就新增
        this.addCodePutIn();
      }
    },
    //减少库存 保存数据
    saveMinusStore() {
      if (this.form.codePutInInfoDto.remnantCount <= 0) {
        this.$message.error("保存失败：可用库存不足");
      }

      this.loading = true;
      //修改库存
      this.updateCodePutInStore(-Math.abs(this.cprData.changeStore));
    },
    //新增券码导出配置
    addCodePutIn() {
      var addData = {
        mallId: this.mallId,
        ruleNo: this.form.couponRuleDto.ruleNo,
        addCount: this.cprData.changeStore
      };
      this.loading = true;
      addCodePutInInfo(addData).then(res => {
        this.loading = false;
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogStoreVisible = false;
          this.$message({ message: "保存成功", type: "success", duration: 3000 });

          this.getInfo();
        } else {
          this.$message.error(`保存失败：${res.d.msg}`);
        }
      });
    },
    //变更券码导出配置的库存
    updateCodePutInStore(changeStore) {
      var updateDate = {
        id: this.form.codePutInInfoDto.id,
        mallId: this.mallId,
        changeCount: changeStore
      };
      updateCodePutInStore(updateDate).then(res => {
        this.loading = false;
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogStoreVisible = false;
          this.$message({ message: "保存成功", type: "success", duration: 3000 });

          this.getInfo();
        } else {
          this.$message.error(`保存失败：${res.d.msg}`);
        }
      });
    },
    //是否配置过券码导出
    haveCodePutIn() {
      if (this.form.codePutInInfoDto.id > 0) {
        return true;
      }
      return false;
    },
    //导出纯券码
    exportPureCode(exportDataType) {
      this.exportCode(exportDataType, 1);
    },
    //导出可扫码券码
    exportScanCode(exportDataType) {
      this.exportCode(exportDataType, 2);
    },
    //导出券码
    exportCode(exportDataType, exportType) {
      if (!this.haveCodePutIn()) {
        this.$message.error(`您还未配置过库存，无法导出`);
        return;
      }
      var data = {
        id: this.form.codePutInInfoDto.id,
        mallId: this.mallId,
        exportDataType: exportDataType,
        exportType: exportType
      };

      exportCode(data).then(res => {
        this.loading = false;
        if (res.m == 1 && res.d.bizCode == 1) {
          this.$confirm("请等待一段时间后去下载页面下载", "提醒", {
            confirmButtonText: "去下载",
            cancelButtonText: "取消",
            type: "success"
          })
            .then(() => {
              window.open(
                config.couponUrl +
                  "Export/List?mallID=" +
                  this.mallId +
                  "&__its=1&groupID=1"
              );
            })
            .catch(() => {});
        } else {
          this.$message.error(`导出失败：${res.d.msg}`);
        }
      });
    },
  }
};
</script>

<style lang="scss">
.coupon-title {
  padding: 20px;
  font-size: 16px;
  color: #303133;
  line-height: 18px;
  .tab-tip {
    font-size: 13px;
  }
}
.tab-tip {
  font-size: 13px;
  line-height: normal;
  color: #909294;
}
.div-left-width {
  min-width: 100px;
}
.color-red {
  color: red;
}
.color-blue {
  color: #409eff;
}
</style>