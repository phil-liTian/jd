<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getDoorConfigList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="门ID：" prop="doorID">
                  <el-input placeholder="门ID" v-model="searchData.doorID" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="addDoorConfig()" type="primary">新增门禁</el-button>

          <el-button plain size="small" @click="gotoRecordList()" type="primary">门禁记录</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" width="150" label="ID"></el-table-column>
          <el-table-column prop="doorID" label="门ID"></el-table-column>
          <el-table-column prop="doorName" label="门名称"></el-table-column>

          <el-table-column label="卡级积分配置">
            <template slot-scope="scope">
              <el-table :data="scope.row.cardRules.filter(item => item.hasSelect)">
                <el-table-column prop="cardTitle" label="支持卡名称">
                  <template slot-scope="{ row }">
                    <span> {{ row.cardTitle }}</span>
                  </template>
                </el-table-column>
                <el-table-column prop="bonus" label="使用积分">
                  <template slot-scope="{ row }">
                    <span> {{ row.bonus }}</span>
                  </template>
                </el-table-column>
              </el-table>
            </template>
          </el-table-column>

          <el-table-column prop="createTimeStr" width="160" label="最新操作人">
            <template slot-scope="{ row }">
              <span>{{ row.updator }},<br />{{ row.updateTime }}</span>
            </template>
          </el-table-column>

          <el-table-column prop="operation" width="200" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click=" editDoorConfig(row)">编辑
              </el-button>

              <el-button type="text" size="small" @click="delDoorConfig(row.id)">删除
              </el-button>

            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog :visible.sync="dialogEditDoorConfigVisible" title="编辑门禁配置" v-if="dialogEditDoorConfigVisible">
      <el-form :model="editDoorConfigModel" v-loading="confirmEditItemLoading" label-position="right" label-width="180px"
        ref="editDoorConfigModel" :rules="editItemRules">

        <el-form-item label="门名称：" prop="doorName" label-width="170px" style="width: 85%">
          <el-input type="text" v-model="editDoorConfigModel.doorName" placeholder="请输入门名称"></el-input>
        </el-form-item>

        <el-form-item label="门ID：" prop="doorID" label-width="170px" style="width: 85%">
          <el-input type="text" v-model="editDoorConfigModel.doorID" placeholder="请输入门唯一编号"></el-input>
        </el-form-item>

        <el-form-item label="卡级规则：" label-width="170px" style="width: 85%"
          v-if="editDoorConfigModel.cardRules.length !== 0">
          <el-table :data="editDoorConfigModel.cardRules" border style="width: 1120px;">
            <el-table-column prop="cardTitle" label="会员卡级" show-overflow-tooltip>
              <template slot-scope="{ row }">
                <el-checkbox :label="row.cardTitle" :key="row.cardLevel" v-model="row.hasSelect">{{ row.cardTitle
                }}</el-checkbox>
              </template>
            </el-table-column>
            <el-table-column prop="bonus" label="所需积分" show-overflow-tooltip>
              <template slot-scope="{ row }">
                <el-input v-if="row.hasSelect" v-model="row.bonus" placeholder="0表示不限制" type="Number"></el-input>
                <el-input v-else disabled placeholder="0表示不限制" type="Number"></el-input>
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" size="small" @click="saveRechargeEdit()">保存</el-button>
          <el-button size="small" @click="cancelRechargeEdit()">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>



  </div>
</template>
  
  
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";

import { mapGetters } from "vuex";
import { GetDoorConfigList, UpdateDoorConfig, DeleteDoorConfig } from "@/api/taikoo-api";
import { MemberCardConfig } from "@/api/common";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      searchData: {
        doorID: ""
      },
      memberCardConfigData: [],
      dialogEditDoorConfigVisible: false,
      confirmEditItemLoading: false,
      editDoorConfigModel: {
        id: 0,
        doorID: "",
        doorName: "",
        cardRules: [],
      },
      editItemRules: {
        doorID: [{ required: true, message: "请输入门唯一编号", trigger: "blur" }],
      },
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getMemberCardConfig();
  },
  methods: {
    getDoorConfigList: GetDoorConfigList,
    gotoRecordList() { 
      window.open(
                `${process.env.VUE_APP_LOCAL}a/custom/Taikoo/DoorRecordList?mallid=${this.mallId}`
            );
    },
    delDoorConfig(cid) {
      this.$confirm("此操作将会删除该配置吗, 是否确认删除?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          DeleteDoorConfig({ id: cid }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1 && res.d.data) {
                this.$message({
                  message: "删除成功",
                  type: "success",
                  onClose: () => {
                    this.$refs.customTab.getList();
                  }
                });

              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.e);
            }

          });

        })
        .catch(() => { });



    },
    getMemberCardConfig() {
      MemberCardConfig({}).then(res => {
        if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          this.memberCardConfigData = res.d.data.sort((a, b) => {
            return a.CardLevel - b.CardLevel;
          });
        }
      });
    },
    addDoorConfig() {
      if (this.memberCardConfigData != null && this.memberCardConfigData.length > 0) {
        this.editDoorConfigModel = {
          id: 0,
          doorID: "",
          doorName: "",
        };
        this.dialogEditDoorConfigVisible = true;
        let temp = [];
        this.memberCardConfigData.forEach(element => {
          temp.push(
            {
              cardID: element.ID,
              cardTitle: element.Title,
              cardLevel: element.CardLevel,
              bonus: "",
              hasSelect: false
            }
          );
        });
        this.editDoorConfigModel.cardRules = _.cloneDeep(temp);
      } else {
        this.$message.error("未获取到会员卡级信息");
      }

    },
    editDoorConfig(row, index) {
      this.editDoorConfigModel = row;
      this.editDoorConfigModel.update = true;
      this.editDoorConfigModel.index = index;
      this.dialogEditDoorConfigVisible = true;
    },
    cancelRechargeEdit() {
      this.dialogEditDoorConfigVisible = false;
    },
    saveRechargeEdit() {
      this.$refs.editDoorConfigModel.validate(valid => {
        if (valid) {

          this.editDoorConfigModel.mallId = this.mallId

          UpdateDoorConfig(this.editDoorConfigModel).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1 && res.d.data) {
                this.dialogEditDoorConfigVisible = false;

                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    this.$refs.customTab.getList();
                  }
                });

              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.e);
            }
          });
        }
      });
    },
  }
};
</script>
<style lang="scss" scoped>
.hidden-row {
  display: none;
  background-color: yellow;
}
</style>