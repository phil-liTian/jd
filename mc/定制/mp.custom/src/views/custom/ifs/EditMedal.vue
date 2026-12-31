<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <el-form :model="entity" :rules="rules" ref="entity" label-width="120px" class="form">
        <el-form-item label="勋章名称" prop="Name">
          <el-input v-model="entity.Name" placeholder="建议长度不超过5个中文"></el-input>
        </el-form-item>
        <el-form-item label="勋章类型" prop="Type">
          <el-select v-model="entity.Type" placeholder="请选择勋章类型" style="width: 100%">
            <el-option
              v-for="item in types"
              :key="item.Value"
              :value="item.Value"
              :label="item.Key"
            ></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="关联勋章" prop="StandardMedalId">
          <el-select v-model="entity.StandardMedalId" placeholder="请选择勋章" style="width: 100%">
            <el-option
              v-for="item in StandardMedal"
              :key="item.id"
              :value="item.id"
              :label="item.name"
            ></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="深色logo图" prop="DarkLogo">
          <el-col :span="11">
            <custom-upload
              :height="288"
              :width="288"
              :ShowSty="{
                width: 80,
                height: 80
              }"
              fKey="DarkLogo"
              v-model="entity"
            ></custom-upload>
          </el-col>
          <el-col class="line" :span="2">示例：</el-col>
          <el-col :span="5">
            <img
              src="https://i1.mallcoo.cn/sp_mall/6ewawbab-6af9-4842-965d-d811841f424a.png"
              width="80"
              height="80"
            />
          </el-col>
        </el-form-item>
        <el-form-item label="浅色logo图" prop="LightLogo">
          <el-col :span="11">
            <custom-upload
              :height="288"
              :width="288"
              :ShowSty="{
                width: 80,
                height: 80
              }"
              fKey="LightLogo"
              v-model="entity"
            ></custom-upload>
          </el-col>
          <el-col class="line" :span="2">示例：</el-col>
          <el-col :span="5">
            <img
              src="https://i1.mallcoo.cn/sp_mall/63w2w340-c9d8-4c0f-b6c8-a5ae22a9b4f0.png"
              width="80"
              height="80"
            />
          </el-col>
        </el-form-item>
        <el-form-item label="勋章描述" prop="Describe">
          <quill-editor :height="220" v-model="entity.Describe"></quill-editor>
        </el-form-item>
        <el-form-item label="页面跳转">
          <el-button type="primary" icon="el-icon-plus" @click="addVisible = !addVisible"
            >按钮</el-button
          >
        </el-form-item>
        <el-form-item label="" prop="Buttons" style="width: 1000px">
          <el-table :data="entity.Buttons" style="width: 100%">
            <el-table-column prop="BtnType" label="按钮用途" width="180">
              <template slot-scope="{ row }">
                {{ buttonType[row.BtnType] }}
              </template>
            </el-table-column>
            <el-table-column prop="Name" label="按钮名称" width="180"> </el-table-column>
            <el-table-column prop="Link" label="跳转地址"> </el-table-column>
            <el-table-column label="操作" width="120">
              <template slot-scope="{ row }">
                <el-button
                  type="text"
                  size="small"
                  @click="
                    row.update = true;
                    row.BtnType += '';
                    btnModel = row;
                    addVisible = true;
                  "
                  >编辑</el-button
                >
                <el-button type="text" size="small" @click="entity.Buttons.splice(index, 1)"
                  >删除</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>
        <el-form-item label="勋章奖励描述">
          <el-input type="textarea" v-model="entity.RewardDescribe"></el-input>
        </el-form-item>
        <el-form-item label="分享奖励">
          <el-col :span="4">
            <el-input-number
              v-model="entity.ShareRewardPoint"
              controls-position="right"
              :step="1"
            ></el-input-number>
          </el-col>
          <el-col :span="2">&nbsp;</el-col>
          <el-col :span="4">积分</el-col>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="submitForm">提交</el-button>
          <el-button @click="CancleForm()">取消</el-button>
        </el-form-item>
      </el-form>
    </div>
    <el-dialog
      :title="'新增按钮'"
      :visible.sync="addVisible"
      width="400px"
      @close="btnModel.update = false"
    >
      <el-form
        label-position="right"
        :rules="btnModelRules"
        ref="btnModel"
        label-width="80px"
        :model="btnModel"
      >
        <el-form-item label="按钮用途" prop="BtnType">
          <el-select v-model="btnModel.BtnType" placeholder="按钮用途" style="width: 100%">
            <el-option
              v-for="(item, index) in buttonType"
              :value="index + ''"
              :key="index"
              :label="item"
              :disabled="disabledBtn(item, index)"
            ></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="按钮名称" prop="Name">
          <el-input v-model="btnModel.Name"></el-input>
        </el-form-item>
        <el-form-item label="跳转地址" prop="Link">
          <el-input v-model="btnModel.Link"></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="btnaddBtn">提 交</el-button>
        <el-button type="primary" @click="btncancelBtn">取 消</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { DropDown, MedalEdit, MedalDetail, StandardMedalIdList } from "@/api/ifs-api";
import { getMedalList } from "@/api/medal-api";
import { mapGetters } from "vuex";
import customUpload from "@/components/customUpload";
import { formatImgUrl } from "@/utils";
import QuillEditor from "@/components/QuillEditor";

export default {
  components: {
    customUpload,
    QuillEditor
  },
  data() {
    return {
      btnModel: {
        update: false,
        BtnType: null,
        Name: null,
        Link: null
      },
      addVisible: false,
      types: [],
      StandardMedal: [],
      entity: {
        Name: null,
        Type: null,
        TypeName: null,
        StandardMedalId: null,
        DarkLogo: null,
        LightLogo: null,
        Buttons: [],
        RewardDescribe: null,
        ShareRewardPoint: null
      },
      btnModelRules: {
        BtnType: [{ required: true, message: "请选择按钮用途", trigger: "blur" }],
        Name: [{ required: true, message: "请输入按钮名称", trigger: "blur" }],
        Link: [{ required: true, message: "跳转地址", trigger: "blur" }]
      },
      rules: {
        Name: [{ required: true, message: "请输入勋章名称", trigger: "blur" }],
        Type: [{ required: true, message: "请选择勋章类型", trigger: "blur" }],
        StandardMedalId: [{ required: true, message: "请选择勋章", trigger: "blur" }],
        DarkLogo: [{ required: true, message: "请上传深色logo", trigger: "blur" }],
        LightLogo: [{ required: true, message: "请上传浅色logo", trigger: "blur" }],
        Describe: [{ required: true, message: "请输入勋章描述", trigger: "blur" }]
      },
      buttonType: {
        0: "勋章描述中跳转",
        1: "完成勋章链接地址",
        2: "获得勋章前扩展按钮1",
        3: "获得勋章前扩展按钮2",
        4: "获得勋章后扩展按钮1",
        5: "获得勋章后扩展按钮2"
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    DropDown({}).then(res => {
      this.types = res.d;
    });
    StandardMedalIdList({}).then(res1 => {
      getMedalList({}, data => {
        data.params.mallID = data.params.MallID;
      }).then(res => {
        console.info(res);
        console.info(res1);
        this.StandardMedal = res.d;
        this.StandardMedal = this.StandardMedal.filter(x => {
          if (res1.d.indexOf(x.id) != -1) {
            if (this.$route.query.StandardMedalId && this.$route.query.StandardMedalId == x.id) {
              return true;
            }
            return false;
          } else {
            return true;
          }
        });
      });
    });

    if (this.$route.query.Id) {
      MedalDetail({ ID: this.$route.query.Id }).then(res => {
        this.entity = res.d;
      });
    }
  },
  methods: {
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    disabledBtn(item, index) {
      return this.entity.Buttons.filter(x => x.BtnType == index + "" && !x.update).length > 0;
    },
    btnaddBtn() {
      this.$refs.btnModel.validate(valid => {
        if (valid) {
          if (!this.btnModel.update) {
            this.btnModel.update = false;
            this.entity.Buttons.push(this.btnModel);
          }
          this.addVisible = false;
          this.btnModel = {
            update: false,
            BtnType: null,
            Name: null,
            Link: null
          };
        }
      });
    },
    btncancelBtn() {
      this.addVisible = false;
      this.btnModel = {
        update: false,
        BtnType: null,
        Name: null,
        Link: null
      };
    },
    submitForm() {
      this.entity.TypeName = this.types.filter(x => x.Value == this.entity.Type)[0].Key;
      this.$refs.entity.validate(valid => {
        if (valid) {
          MedalEdit(this.entity).then(res => {
            if (res.d) {
              this.$router.go(-1);
            } else {
              this.$message.error(res.e);
            }
          });
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    },
    CancleForm() {
      this.$router.go(-1);
    }
  }
};
</script>
<style scoped>
.form {
  margin-left: 60px;
  margin-top: 20px;
  width: 880px;
}
.line {
  position: relative;
}
</style>