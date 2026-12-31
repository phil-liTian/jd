<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable
        ref="customTab"
        @selection-change="handleSelectionChange"
        v-model="searchData"
        :SearchFun="getDrawLotsList"
      >
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="抽签商品名称" prop="Title">
                  <el-input v-model="searchData.title" autocomplete="off"></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="是否白名单">
                  <el-select
                    v-model="searchData.hasWhiteList"
                    clearable
                    placeholder="是否白名单"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in whiteListConfig"
                      :key="item.key"
                      :label="item.value"
                      :value="item.key"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="上架状态">
                  <el-select
                    v-model="searchData.status"
                    clearable
                    placeholder="上架状态"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in drawLotsStatus"
                      :key="item.key"
                      :label="item.value"
                      :value="item.key"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="展示时间">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="showTimeStart"
                    endKey="showTimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="预约时间">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="subscribeTimeStart"
                    endKey="subscribeTimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="开奖时间">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="drawTimeStart"
                    endKey="drawTimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>
        <template #ActionBtn>
          <div v-if="showBatchOperation == -1">
            <el-button plain size="small" @click="showConfig()" type="primary">基础配置</el-button>
            <el-button plain size="small" @click="gotoPage(1)" type="primary"
              >新增抽签商品</el-button
            >
            <el-button plain size="small" @click="batchOperation(1)" type="primary"
              >批量上架</el-button
            >
            <el-button plain size="small" @click="batchOperation(0)" type="primary"
              >批量下架</el-button
            >
            <el-button plain size="small" @click="gotoPage(2)" type="primary">参与记录</el-button>
            <el-button plain size="small" @click="gotoPage(3)" type="primary">中奖记录</el-button>
            <!-- <el-button plain size="small" @click="gotoPage(4)" type="primary">白名单</el-button> -->
          </div>
          <div v-if="showBatchOperation != -1">
            <el-button
              size="small"
              type="primary"
              plain
              @click="batchUpdateStatus(showBatchOperation)"
              >{{ showBatchOperation == 1 ? "批量上架" : "批量下架" }}</el-button
            >
            <el-button size="small" type="primary" plain @click="batchOperation(-1)"
              >关闭批量操作</el-button
            >
          </div>
        </template>
        <template #TableContent>
          <el-table-column
            type="selection"
            width="55"
            v-if="showBatchOperation != -1"
          ></el-table-column>
          <el-table-column prop="itemNo" label="商品编号" width="100"></el-table-column>
          <el-table-column prop="title" label="商品标题" min-width="100%"></el-table-column>
          <el-table-column prop="storeCount" label="总库存" width="80"></el-table-column>
          <el-table-column prop="goodsSpecModelList" label="规格名称及库存" min-width="200%">
            <template slot-scope="{ row }">
              <div v-for="item in row.goodsSpecModelList" :key="item.specId">
                <div v-if="item.hasSecondSpec">
                  <p style="font-size: 15px" v-for="spec in item.secondSpec" :key="spec.specId">
                    {{ item.specName + " / " + spec.specName + " ：" + spec.specNum }}
                  </p>
                </div>
                <div v-else>
                  <p style="font-size: 15px">{{ item.specName + " ：" + item.specNum }}</p>
                </div>
              </div>
            </template>
          </el-table-column>
          <el-table-column prop="rank" width="60" label="权重">
            <template slot-scope="{ row }">
              <el-link
                type="primary"
                icon="el-icon-edit-outline"
                @click="
                  dialogEditRankVisible = true;
                  editDrawLotsRank = row;
                "
                >{{ row.rank }}</el-link
              >
            </template>
          </el-table-column>
          <el-table-column prop="hasWhiteList" label="是否支持白名单" width="120">
            <template slot-scope="{ row }">
              <span>{{ row.hasWhiteList ? "是" : "否" }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="showTime" label="展示时间" width="180">
            <template slot-scope="{ row }">
              <p style="font-size: 15px">{{ row.showStartTime }}</p>
              <p style="font-size: 15px">{{ row.showEndTime }}</p>
            </template>
          </el-table-column>
          <el-table-column prop="startTime" label="预约开始时间" width="180">
            <template slot-scope="{ row }">
              <p style="font-size: 15px">{{ row.startTime }}</p>
              <p style="font-size: 15px">{{ row.endTime }}</p>
            </template>
          </el-table-column>
          <el-table-column prop="drawTime" label="开奖时间" width="150">
            <template slot-scope="{ row }">
              <span :style="{ 'color:#': row.drawStatus == 0 ? 'f56c6c' : '000' }">{{
                row.drawTime
              }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="status" label="上架状态" width="110">
            <template slot-scope="{ row }">
              <el-link type="primary" icon="el-icon-edit-outline" @click="updateStatus(row)">{{
                row.status == null ? "未上架" : row.status == 1 ? "已上架" : "已下架"
              }}</el-link>
            </template>
          </el-table-column>

          <el-table-column prop="createTime" label="创建时间/创建人" width="200">
            <template slot-scope="{ row }">
              <span>{{ row.createTime }},{{ row.creator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="updateTime" label="修改时间/修改人" width="220">
            <template slot-scope="{ row }">
              <span>{{ row.updateTime }},{{ row.updator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作" width="160" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" icon="el-icon-document-copy" size="small" @click="gotoPage(6, row)">复制抽签</el-button>
              <el-button v-if="row.status != 1" icon="el-icon-edit-outline" type="text" size="small" @click="gotoPage(5, row)"
                >编辑</el-button
              >
              <el-button v-if="row.status != 1" type="text" icon="el-icon-folder-delete" size="small" @click="del(row)"
                >删除</el-button
              >
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog :visible.sync="dialogEditRankVisible" title="修改分类权重" width="30%">
      <el-form
        :model="editDrawLotsRank"
        v-loading="confirmLoading"
        label-position="right"
        label-width="180px"
        ref="editDrawLotsRank"
      >
        <el-form-item label="标题：" prop="title">
          <span>{{ editDrawLotsRank.title }}</span>
        </el-form-item>

        <el-form-item label="权重：" prop="rank" style="width: 85%">
          <el-input-number
            v-model="editDrawLotsRank.rank"
            controls-position="right"
            :step="1"
            :step-strictly="true"
            :controls="false"
            :min="1"
          ></el-input-number>
        </el-form-item>

        <el-form-item>
          <el-button size="small" type="primary" @click="updateDrawLotsRank()">保存</el-button>
          <el-button size="small" @click="dialogEditRankVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>

    <el-dialog title="全局配置" :visible.sync="dialogEditGlobalConfigVisible">
      <el-form
        label-position="right"
        ref="editGlobalConfig"
        label-width="180px"
        style="width: 90%"
        :model="editGlobalConfig"
      >
        <el-form-item
          label="列表头图片"
          prop="image"
          :rules="{ required: true, message: '请上传列表头图', trigger: 'blur' }"
        >
          <el-col :span="20">
            <custom-upload
              :height="225"
              :width="685"
              :check="false"
              :ShowSty="{
                width: 300,
                height: 100
              }"
              fKey="image"
              v-model="editGlobalConfig"
            ></custom-upload>
            <span
              class="el-upload__tip"
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
              >建议上传图片尺寸为680PX*220PX的图片</span
            >
          </el-col>
        </el-form-item>

        <el-form-item label="全局说明" prop="explain">
          <quill-editor :height="220" v-model="editGlobalConfig.explain"></quill-editor>
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogEditGlobalConfigVisible = false">取 消</el-button>
        <el-button type="primary" @click="saveGlobalConfig">保 存</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customUpload from "@/components/customUpload";
import QuillEditor from "@/components/QuillEditor";
import customDateTime from "@/components/customDateTimeV2";
import { mapGetters } from "vuex";
import { formatImgUrl } from "@/utils";

import {
  GetDrawLotsConfig,
  SaveDrawLotsConfig,
  GetDrawLotsList,
  UpdateDrawLotsStatus,
  UpdateDrawLotsRank,
  DelDrawLots
} from "@/api/wy-api";

export default {
  components: {
    customUpload,
    QuillEditor,
    customTable,
    customDateTime
  },
  data() {
    return {
      searchData: {
        title: null,
        hasWhiteList: null,
        status: null,
        showTimeStart: null,
        showTimeEnd: null,
        subscribeTimeStart: null,
        subscribeTimeEnd: null,
        drawTimeStart: null,
        drawTimeEnd: null
      },
      whiteListConfig: [
        {
          key: 0,
          value: "非白名单"
        },
        {
          key: 1,
          value: "白名单用户"
        }
      ],
      drawLotsStatus: [
        {
          key: 0,
          value: "已下架"
        },
        {
          key: 1,
          value: "已上架"
        }
      ],
      editGlobalConfig: {
        image: "",
        explain: ""
      },
      dialogEditGlobalConfigVisible: false,
      editDrawLotsRank: {
        id: 0,
        title: "",
        rank: 0
      },
      dialogEditRankVisible: false,
      dialogEditStatusVisible: false,
      editDrawLotsStatus: {
        id: 0,
        title: "",
        rank: 0
      },
      showBatchOperation: -1,
      selectTable: [],
      confirmLoading: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    formatImgUrl: formatImgUrl,
    getDrawLotsList: GetDrawLotsList,
    showConfig() {
      this.dialogEditGlobalConfigVisible = true;
      this.getGlobalConfig();
    },
    getGlobalConfig() {
      this.editGlobalConfig = {
        image: "",
        explain: ""
      };
      GetDrawLotsConfig({ MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.editGlobalConfig = res.d.data;
          }
        }
      });
    },
    saveGlobalConfig() {
      this.editGlobalConfig.mallID = this.mallId;
      SaveDrawLotsConfig(this.editGlobalConfig).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.$message({
              message: "保存配置成功",
              type: "success",
              onClose: () => {}
            });
            this.dialogEditGlobalConfigVisible = false;
            return;
          }
        }
      });
    },
    gotoPage(type, row) {
      if (type == 1) {
        //新增抽奖
        this.$router.push({ name: "DrawLotsEdit", query: { mallid: this.mallId } });
      } else if (type == 2) {
        //参与列表
        this.$router.push({ name: "DrawLotsRecordList", query: { mallid: this.mallId } });
      } else if (type == 3) {
        //中奖列表
        this.$router.push({ name: "DrawLotsOwnList", query: { mallid: this.mallId } });
      } else if (type == 4) {
        //白名单
        this.$router.push({ name: "DrawLotsWhiteList", query: { mallid: this.mallId } });
      } else if (type == 5) {
        //编辑抽奖
        this.$router.push({ name: "DrawLotsEdit", query: { mallid: this.mallId, id: row.id } });
      } else if (type == 6) {
        //Copy抽奖
        this.$router.push({ name: "DrawLotsCopy", query: { mallid: this.mallId, id: row.id } });
      }
    },
    batchOperation(type) {
      this.showBatchOperation = type;
      this.searchData.status = null;
      if (type == 0) {
        this.searchData.status = 2; //上架和未上架
      } else if (type == 1) {
        this.searchData.status = 3; //下架和未上架
      }
      this.$refs.customTab.getList();
    },
    handleSelectionChange(value) {
      this.selectTable = _.cloneDeep(value);
    },
    updateStatus(row) {
      this.$confirm("此操作为修改抽奖商品的状态?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          var status = 0;
          if (row.status == null || row.status == 0) {
            status = 1;
          }
          UpdateDrawLotsStatus({
            idList: [row.id],
            status: status
          }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$refs.customTab.getList();
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        })
        .catch(() => {});
    },
    batchUpdateStatus(status) {
      debugger;
      if (this.selectTable == null || this.selectTable.length == 0) {
        this.$message.error("请选择需要批量操作的抽奖商品");
        return;
      }
      this.$confirm("此操作为批量修改抽奖商品的状态?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          UpdateDrawLotsStatus({
            idList: this.selectTable.map(item => item.id),
            status: status
          }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$refs.customTab.getList();
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        })
        .catch(() => {});
    },
    del(row) {
      let then = this;
      then
        .$confirm("是否删除该抽签商品?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          DelDrawLots({ id: row.id }).then(res => {
            if (res.d) {
              this.$refs.customTab.getList();
            }
          });
        })
        .catch(() => {});
    },
    updateDrawLotsRank() {
      UpdateDrawLotsRank({
        id: this.editDrawLotsRank.id,
        rank: this.editDrawLotsRank.rank
      }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.dialogEditRankVisible = false;
            this.$message({
              message: "权重修改保存成功",
              type: "success",
              onClose: () => {
                // this.$refs.customTab.getList();
              }
            });
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    }
  },
  mounted() {}
};
</script>
<style scoped>
.addModel,
.GatherConfig {
  width: 60%;
}
.status {
  font-size: 28px;
  position: relative;
  top: 5px;
}
.status1 {
  color: green;
}
.status0 {
  color: red;
}
</style>
