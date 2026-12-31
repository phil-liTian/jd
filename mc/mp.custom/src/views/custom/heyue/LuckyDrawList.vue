<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="qryLuckyDrawInfoPage">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="抽奖活动名称">
                  <el-input v-model="searchData.name" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="结束时间">
                  <custom-date-time
                      ref="custombeginEnd"
                      v-model="searchData"
                      beginKey="finishTimeStart"
                      endKey="finishTimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button size="small" @click="openForm" type="primary">新增抽奖配置</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="name" label="抽奖活动名称" show-overflow-tooltip></el-table-column>
          <el-table-column prop="finishTime" label="结束时间" :formatter='dateFormat'></el-table-column>
          <el-table-column prop="url" label="链接地址" show-overflow-tooltip></el-table-column>
          <el-table-column prop="remarks" label="备注" show-overflow-tooltip></el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="delInfo(row)">删除
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>

      <el-dialog
          title="抽奖配置新增"
          :visible.sync="dialogFormVisible"
          width="30%"
          :before-close="handleCloseReject"
      >
        <el-form label-width="90px" :model="saveForm" ref="saveForm" label-position="right">
          <el-form-item label="活动名称" :rules="[{ required: true, message: '活动名称不能为空'}]" prop="name">
            <el-input
                v-model="saveForm.name"
                placeholder="请输入活动名称"
                style="width: 80%"
            ></el-input>
          </el-form-item>
          <el-form-item label="结束时间" prop="finishTime" :rules="[{ required: true, message: '结束时间不能为空'}]">
            <el-date-picker
                value-format="yyyy-MM-dd HH:mm:ss"
                v-model="saveForm.finishTime"
                type="datetime"
                style="width: 80%"
                placeholder="请选择结束时间">
            </el-date-picker>
          </el-form-item>
          <el-form-item label="链接地址" :rules="[{ required: true, message: '链接地址不能为空'}]" prop="url">
            <el-input
                v-model="saveForm.url"
                placeholder="请输入链接地址"
                style="width: 80%"
            ></el-input>
          </el-form-item>
          <el-form-item label="备注" prop="remarks">
            <el-input
                type="textarea"
                rows="4"
                v-model="saveForm.remarks"
                placeholder="请输入备注"
                style="width:80%"></el-input>
          </el-form-item>
        </el-form>

        <div slot="footer" class="dialog-footer">
          <el-button @click="dialogFormVisible = false">取 消</el-button>
          <el-button type="primary" @click="saveLuckyDrawInfo">确 定</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import {
  qryLuckyDrawInfoPage,
  saveLuckyDrawInfo,
  delLuckyDrawInfo,
} from "@/api/heyue-api";

import {mapGetters} from "vuex";
import moment from "moment";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      dialogFormVisible: false,
      searchData: {
        name: '',
        finishTimeStart: '',
        finishTimeEnd: ''
      },
      saveForm: {
        name: '',
        url: '',
        remarks: '',
        finishTime: ''
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    dateFormat(row, column) {
      if (row[column.property] !== null) {
        return moment(row[column.property]).format('YYYY-MM-DD HH:mm:ss')
      } else {
        return null
      }
    },
    saveLuckyDrawInfo() {
      this.$refs["saveForm"].validate(valid => {
        if (valid) {
          saveLuckyDrawInfo(this.saveForm).then(res => {
            if (res.m === 1) {
              if (res.d.bizCode === 1) {
                this.$message.success("提交成功");
                this.dialogFormVisible = false;
                this.$refs.customTab.getList();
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
    delInfo(row) {
      this.$confirm("此操作将会删除此二维码, 是否确认?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        delLuckyDrawInfo({id: row.id}).then(res => {
          if (res.m === 1) {
            if (res.d.bizCode === 1) {
              this.$message.success("删除成功");
              this.$refs.customTab.getList();
            } else {
              this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.m);
          }
        })
      }).catch(() => {
      });
    },
    handleCloseReject(done) {
      this.$confirm('确认关闭？')
          .then(_ => {
            done();
          }).catch(_ => {
      });
    },
    openForm() {
      this.dialogFormVisible = true;
      this.saveForm = {
        upType: null,
        name: '',
        url: '',
        remarks: '',
        finishTime: ''
      }
    },
    qryLuckyDrawInfoPage: qryLuckyDrawInfoPage
  }
};
</script>
<style scoped>
</style>
