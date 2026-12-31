<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="5">
                <el-form-item label="权益名称">
                  <el-input placeholder="权益名称" v-model="searchData.Name" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="5">
                <el-form-item label="卡等级">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.CardTypeID"
                    clearable
                    placeholder="全部"
                  >
                    <el-option
                      v-for="item in cardList"
                      :key="item.CardTypeID"
                      :value="item.CardTypeID"
                      :label="item.CardTypeName"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
              <el-button size="small" round @click="reset">重 置</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button plain size="small" @click="add" type="primary">新增</el-button>
        </div>

        <div class="mg-result-box">
          <el-table
            @sort-change="tabSort"
            v-loading="table.listLoading"
            :data="tableData"
            ref="multipleTable"
            stripe
            :default-sort="{ prop: 'Weight', order: 'descending' }"
          >
            <el-table-column prop="CardTypeID" label="权益ID"></el-table-column>
            <el-table-column prop="Name" label="权益名称"></el-table-column>
            <el-table-column
              sortable="custom"
              prop="CardTypeName"
              label="所属等级"
            ></el-table-column>
            <el-table-column prop="Icon" label="权益图标">
              <template slot-scope="{ row }">
                <img :src="formatImgUrl(row.Icon, 80, 80)" />
              </template>
            </el-table-column>
            <el-table-column sortable prop="Weight" label="权重"></el-table-column>
            <el-table-column prop="CreateTime" width="280" label="创建时间">
              <template slot-scope="{ row }">
                <span>{{ row.CreateTime }}&nbsp;{{ row.Creator }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="UpdateTime" width="280" label="最后修改">
              <template slot-scope="{ row }">
                <span>{{ row.UpdateTime }}&nbsp;{{ row.Updator }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="operation" label="操作">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="endit(row)">编辑</el-button>
                <el-button type="text" size="small" @click="del(row)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
    <el-dialog :title="'新增'" :visible.sync="addVisible" width="800px">
      <el-form :model="addModel" :rules="rules" ref="addModel" label-width="100px" class="addModel">
        <el-form-item label="所属等级" prop="CardTypeID">
          <el-select
            style="width: 100%"
            @change="CardChange"
            v-model="addModel.CardTypeID"
            placeholder="全部"
          >
            <el-option
              v-for="item in cardList"
              :key="item.CardTypeID"
              :value="item.CardTypeID"
              :label="item.CardTypeName"
            ></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="权益标题" prop="Name">
          <el-input v-model="addModel.Name" placeholder="权益标题"></el-input>
        </el-form-item>
        <el-form-item label="权益副标题" prop="ViceName">
          <el-input v-model="addModel.ViceName" placeholder="权益副标题"></el-input>
        </el-form-item>
        <el-form-item label="权益描述" prop="Describe">
          <quill-editor class="wd-600" :height="220"  v-model="addModel.Describe"></quill-editor>
        </el-form-item>
        <el-form-item label="权益图标" prop="Icon">
          <customUpload :height="80" :width="80" fKey="Icon" v-model="addModel"></customUpload>
        </el-form-item>
        <el-form-item label="权重" prop="Weight">
          <el-input v-model.number="addModel.Weight" placeholder="权重"></el-input>
        </el-form-item>
        <el-form-item label="IMS规则ID" prop="ImsRuleId">
          <el-input
            v-model.number="addModel.ImsRuleId"
            placeholder="填写依据IMS配置的权益项获得的ID"
          >
          </el-input>
          <el-button @click="GotoImslink" class="Imslink">配置</el-button>
        </el-form-item>
        <el-form-item label="跳转链接地址" prop="LinkUrl">
          <el-input
            v-model="addModel.LinkUrl"
            placeholder="添加链接地址后，权益描述不再显示，点击图标直接跳转到该地址"
          ></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="btnsave">确 认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import customUpload from "@/components/customUpload";
import QuillEditor from "@/components/QuillEditor";

import { formatImgUrl } from "@/utils";
import {
  GetHappinessRightsList,
  SaveHappinessRight,
  GetHappinessRightsDetail,
  DelHappinessRight,
  GetHappinessRatingSystemConfig
} from "@/api/wuyeu-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customUpload,
    QuillEditor },
  data() {
    return {
      rules: {
        CardTypeID: [{ required: true, message: "请选择所属等级", trigger: "blur" }],
        Name: [{ required: true, message: "请输入权益标题", trigger: "blur" }],
        Icon: [{ required: true, message: "请上传权益图标" }]
      },
      addModel: {
        Id: 0,
        Name: null,
        ViceName: null,
        CardTypeID: null,
        CardTypeName: null,
        Level: null,
        Describe: null,
        Icon: null,
        Weight: 0,
        ImsRuleId: null,
        LinkUrl: null
      },
      addVisible: false,
      cardList: [],
      searchData: {
        Name: null,
        CardTypeID: null,
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        listLoading: true
      },
      tableData: []
    };
  },
  mounted() {
    GetHappinessRatingSystemConfig({}).then(res => {
      if (res.m == 1) {
        this.cardList = res.d;
      }
    });
    this.getList();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    GotoImslink() {
      if (this.addModel.ImsRuleId) {
        window.open(process.env.VUE_APP_ImsPlanHref.format({ planID: this.addModel.ImsRuleId }));
      }
    },
    del(row) {
      let then = this;
      then
        .$confirm("是否删除该权益?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          DelHappinessRight({ ID: row.ID }).then(res => {
            if (res.d) {
              then.getList();
              then.$message({
                type: "success",
                message: "删除成功!"
              });
            } else {
              then.$message.error(res.e);
            }
          });
        })
        .catch(() => {});
    },
    endit(row) {
      GetHappinessRightsDetail({ ID: row.ID }).then(res => {
        if (res.d) {
          this.addModel = { ...res.d };
          this.addVisible = true;
        }
      });
    },
    tabSort(v1) {
      let sorttype = 0;
      if (v1.order == "descending") {
        sorttype = 1;
      }
      this.searchData.pageInfo.Sort = [
        {
          Prop: v1.prop,
          type: sorttype
        }
      ];
      this.getList();
    },
    CardChange(v1) {
      let tem = this.cardList.filter(x => x.CardTypeID == v1);
      if (tem.length == 1) {
        this.addModel.CardTypeID = tem[0].CardTypeID;
        this.addModel.CardTypeName = tem[0].CardTypeName;
        this.addModel.Level = tem[0].Level;
      }
    },
    btnsave() {
      let then = this;
      this.$refs["addModel"].validate(valid => {
        if (valid) {
          SaveHappinessRight(then.addModel).then(res => {
            if (res.d) {
              then.getList();
              then.$message.success("保存成功");
              then.addModel = {
                Id: 0,
                Name: null,
                ViceName: null,
                CardTypeID: null,
                CardTypeName: null,
                Level: null,
                Describe: null,
                Icon: null,
                Weight: 0,
                ImsRuleId: null,
                LinkUrl: null
              };
              then.addVisible = false;
            } else {
              then.$message.error(res.e);
            }
          });
        }
      });
    },
    reset() {
      this.$refs.multipleTable.clearSort();
      this.searchData = {
        Name: null,
        CardTypeID: null,
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      };
    },
    async getList(c) {
      if (c) {
        this.searchData.pageInfo.PageIndex = 1;
        this.searchData.pageInfo.PageSize = 10;
      }
      GetHappinessRightsList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d;
          this.table.total = response.c;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageInfo = { pageIndex: this.table.pageIndex, pageSize: this.table.pageSize };
      this.getList();
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    add() {
      this.addModel = {
        Id: 0,
        Name: null,
        ViceName: null,
        CardTypeID: null,
        CardTypeName: null,
        Level: null,
        Describe: null,
        Icon: null,
        Weight: 0,
        ImsRuleId: null,
        LinkUrl: null
      };
      this.addVisible = !this.addVisible;
    }
  }
};
</script>
<style scoped>
.top20 {
  margin-top: 20px;
}
.max {
  width: 100%;
}
.center {
  text-align: center;
}
.addModel {
  width: 60%;
}
.Imslink {
  float: left;
  position: absolute;
  margin-left: 7px;
}
</style>
