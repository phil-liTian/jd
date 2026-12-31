<template>
  <div class="app-container">
    <div class="pg-box">
      <page-head name="积分报表"></page-head>
      <div class="card-list">
        <div class="card-item">
          <div class="c-t"><strong>集团积分对账单</strong></div>
          <div class="c-p">
            可以导出一段时间内，集团下各个项目（同一个积分池下）之间积分互用数量数据等，用做项目间积分对账。
          </div>
          <div class="c-btns">
            <el-button
              type="warning"
              plain
              size="mini"
              @click="
                $router.push(
                  `/tableout/orderlog?groupId=${$store.getters.groupId}`
                )
              "
              >生成记录</el-button
            >
            <el-button
              type="warning"
              plain
              size="mini"
              @click="group.dialogVisible = true"
              >去生成</el-button
            >
          </div>
        </div>
        <div class="card-item">
          <div class="c-t"><strong>集团积分清零预计算表</strong></div>
          <div class="c-p">
            可以导出集团下某个积分池将要被清零的积分池数据，数据细分到每个项目。
          </div>
          <div class="c-btns">
            <el-button
              type="warning"
              plain
              size="mini"
              @click="
                $router.push(
                  `/tableout/pointlog?groupId=${$store.getters.groupId}`
                )
              "
              >生成记录</el-button
            >
            <el-button
              type="warning"
              plain
              size="mini"
              @click="point.dialogVisible = true"
              >去生成</el-button
            >
          </div>
        </div>
      </div>
      <el-dialog
        title="集团积分对账单生成"
        :visible.sync="group.dialogVisible"
        width="600px"
        :before-close="dialoghandleClose"
        :close-on-click-modal="false"
      >
        <el-form
          :model="group.form"
          label-width="140px"
          ref="groupform"
          :rules="group.rules"
        >
          <el-form-item label="积分池" prop="memberpool">
            <el-select v-model="group.form.memberpool">
              <el-option
                v-for="(item, index) in poolsOptions"
                :key="index"
                :label="item.name"
                :value="item.id"
              >
              </el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="起止日期" prop="date">
            <el-date-picker
              v-model="group.form.date"
              type="daterange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
            >
            </el-date-picker>
          </el-form-item>
        </el-form>
        <span slot="footer" class="dialog-footer">
          <el-button @click="dialoghandleClose">取 消</el-button>
          <el-button
            type="primary"
            @click="submitHandle"
            :loading="group.loading"
            >生 成</el-button
          >
        </span>
      </el-dialog>
      <el-dialog
        title="积分清零预计算报表"
        :visible.sync="point.dialogVisible"
        width="600px"
        :before-close="dialoghandleClose1"
        :close-on-click-modal="false"
      >
        <el-form
          :model="point.form"
          label-width="140px"
          ref="pointform"
          :rules="point.rules"
        >
          <el-form-item label="积分池" prop="memberpool">
            <el-select v-model="point.form.memberpool">
              <el-option
                v-for="(item, index) in poolsOptions"
                :key="index"
                :label="item.name"
                :value="item.id"
              >
              </el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="统计日期" prop="type">
            <el-radio-group v-model="point.form.type">
              <el-radio :label="2">按积分清零规则清零时间点分段统计</el-radio>
              <el-radio :label="3">
                统计
                <el-date-picker
                  style="width: 160px"
                  v-model="point.form.date"
                  type="date"
                >
                </el-date-picker>
                前要过期的积分
              </el-radio>
            </el-radio-group>
          </el-form-item>
        </el-form>
        <span slot="footer" class="dialog-footer">
          <el-button @click="dialoghandleClose1">取 消</el-button>
          <el-button
            type="primary"
            @click="submitHandle1"
            :loading="point.loading"
            >生 成</el-button
          >
        </span>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import { postGrouplog, getGrouppoolsList, postPointlog } from "@/api/logs";
import { parseTime } from "@/utils/index";
export default {
  name: "table-out",
  data() {
    return {
      poolsOptions: [],
      group: {
        dialogVisible: false,
        loading: false,
        form: {
          memberpool: "",
          date: "",
        },
        rules: {
          memberpool: [
            { required: true, trigger: "change", message: "请选择积分池" },
          ],
          date: [
            { required: true, trigger: "change", message: "请选择起止日期" },
          ],
        },
      },
      point: {
        dialogVisible: false,
        loading: false,
        form: {
          memberpool: "",
          date: "",
          type: "",
        },
        rules: {
          memberpool: [
            { required: true, trigger: "change", message: "请选择积分池" },
          ],
          type: [
            { required: true, trigger: "change", message: "请选择统计日期" },
            {
              validator: (rule, value, callback) => {
                if (value == 3 && !this.point.form.date) {
                  callback(new Error("请选择统计日期"));
                }
                callback();
              },
            },
          ],
        },
      },
    };
  },
  created() {
    this.getOptions();
  },
  methods: {
    getOptions() {
      getGrouppoolsList({
        groupId: this.$store.getters.groupId,
      }).then((res) => {
        // console.log(res)
        if (res && res.bizCode == 1) {
          this.poolsOptions = res.data.filter(
            (f) => f.businessType == 2 || f.businessType == 3
          );
        }
      });
    },
    dialoghandleClose() {
      this.group.form.memberpool = "";
      this.group.form.date = "";
      this.$nextTick(() => {
        this.$refs.groupform.clearValidate();
      });
      this.group.dialogVisible = false;
    },
    dialoghandleClose1() {
      this.point.form.memberpool = "";
      this.point.form.date = "";
      this.$nextTick(() => {
        this.$refs.pointform.clearValidate();
      });
      this.point.dialogVisible = false;
    },
    submitHandle() {
      this.$message.closeAll();
      this.$refs["groupform"].validate((val) => {
        if (val) {
          this.point.loading = true;
          let createTimeStart =
            this.point.form.date && this.point.form.date[0]
              ? parseTime(this.point.form.date[0], "{y}-{m}-{d}")
              : "";
          let createTimeEnd =
            this.point.form.date && this.point.form.date[1]
              ? parseTime(this.point.form.date[1], "{y}-{m}-{d}")
              : "";
          postpointlog({
            bonusPoolId: this.point.form.memberpool,
            beginTime: createTimeStart,
            endTime: createTimeEnd,
            groupId: this.$store.getters.groupId,
          })
            .then((res) => {
              this.point.loading = false;
              if (res && res.bizCode == 1) {
                this.$message({
                  message: "生成成功",
                  type: "success",
                });
                setTimeout(() => {
                  this.$router.push(
                    `/tableout/orderlog?groupId=${this.$store.getters.groupId}`
                  );
                }, 500);
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch((err) => {
              this.point.loading = false;
            });
        }
      });
    },
    submitHandle1() {
      this.$message.closeAll();
      this.$refs["pointform"].validate((val) => {
        if (val) {
          this.point.loading = true;
          let createTimeEnd = this.point.form.date
            ? parseTime(this.point.form.date, "{y}-{m}-{d}")
            : "";
          postPointlog({
            bonusPoolId: this.point.form.memberpool,
            createrType: this.point.form.type,
            endTime: createTimeEnd,
            groupId: this.$store.getters.groupId,
          })
            .then((res) => {
              this.point.loading = false;
              if (res && res.bizCode == 1) {
                this.$message({
                  message: "生成成功",
                  type: "success",
                });
                setTimeout(() => {
                  this.$router.push(
                    `/tableout/pointlog?groupId=${this.$store.getters.groupId}`
                  );
                }, 500);
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch((err) => {
              this.point.loading = false;
            });
        }
      });
    },
  },
};
</script>

<style lang="scss" scoped>
.card-list {
  padding: 20px;
  .card-item {
    padding: 20px;
    border: 1px solid #e5e5e5;
    display: inline-block;
    width: 260px;
    margin: 0 20px 20px 0;
  }
  .c-t {
    height: 36px;
    line-height: 36px;
    font-size: 16px;
  }
  .c-p {
    color: #909399;
    font-size: 14px;
    height: 100px;
    line-height: 1.5;
  }
  .c-btns {
    text-align: right;
  }
}
::v-deep .el-dialog__footer {
  border-top: 1px solid #e4e7ed !important;
}
</style>