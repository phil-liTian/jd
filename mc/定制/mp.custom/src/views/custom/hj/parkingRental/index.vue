<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}全局配置</h1>
      </div>
      <div class="mg-con-box pm-con" v-loading="loading">
        <el-form ref="form" :rules="rules" :model="formData" label-width="180px">
          <div class="mg-tit-bar">
            <h3>基础信息</h3>
          </div>
          <el-form-item class="mt-20" label="单次购买时长：" prop="day">
            <el-input class="w-315" v-model="formData.day" type="number" maxlength="40"/> 天
          </el-form-item>
          <el-form-item class="mt-20" label="库存上限：" prop="stockLimit">
            <el-input class="w-315" v-model="formData.stockLimit" type="number" placeholder="不填或填0表示不限制"/> 个车位
            <div class="el-upload__tip" style="">同一日期范围内，有效订单数不超过此数量；不填或填0表示不限制</div>
          </el-form-item>
          <el-form-item class="mt-20" label="月租车业务头图：" prop="image">
            <custom-upload :height="210" :width="315" :check="false" :ShowSty="{
                width: 315,
                height: 210
            }" fKey="image" v-model="formData"></custom-upload>
            <div class="el-upload__tip"
                 style="">建议上传图片宽度尺寸为630*420PX的图片
            </div>
          </el-form-item>
          <el-form-item class="mt-20" label="月租车业务头图链接：" prop="url">
            <custom-system ref="editSys" v-if="isInit" :sysId="formData.sysID" v-model="formData.url"/>
          </el-form-item>
          <el-form-item class="mt-40" label="月租车协议：" prop="description">
            <quill-editor :height="220" id="editor" ref="text" v-model="formData.description"
                          class="myQuillEditor w-800"/>
          </el-form-item>
          <div class="mg-tit-bar">
            <h3>套餐管理</h3>
          </div>
          <el-form-item class="mt-20" label-width="40px" label="" prop="setMenuList">
            <el-button class="mt-20" type="primary" @click="addSetMenu()">增加套餐</el-button>
          </el-form-item>
          <el-table class="w-800 ml-40 mt-20" :data="formData.setMenuList">
            <el-table-column align="center" prop="title" width="250" label="套餐名称"/>
            <el-table-column align="center" prop="amount" width="150" label="套餐价格"/>
            <el-table-column align="center" prop="ruleID" width="150" label="套餐ID"/>
            <el-table-column align="center" width="248" label="操作">
              <template v-slot="{row, $index}">
                <el-button type="text" @click="addSetMenu(row, $index)">编辑</el-button>
                <el-button type="text" @click="removeSetMenu($index)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-form>
        <div class="flex-x-center mt-20">
          <el-button class="mt-20" type="primary" @click="saveHandler">确定</el-button>
        </div>
      </div>
    </div>
    <el-dialog :visible.sync="showSetMenu" title="编辑菜单" width="600px">
      <el-form ref="setMenuForm" class="pr-50" :model="setMenuItem" :rules="ruleSetMenu" label-width="100px">
        <el-form-item label="套餐名称：" prop="title">
          <el-input class="flex-1" v-model="setMenuItem.title" type="string"/>
        </el-form-item>
        <el-form-item class="mt-20" label="套餐价格：" prop="amount">
          <el-input class="flex-1" v-model="setMenuItem.amount" type="number"/>
        </el-form-item>
        <el-form-item class="mt-20" label="第三方Id：" prop="ruleID">
          <el-input class="flex-1" v-model="setMenuItem.ruleID" type="number"/>
        </el-form-item>
        <el-form-item class="mt-20" label="套餐须知：" prop="des">
          <quill-editor id="editor2" :height="220" ref="text" v-model="setMenuItem.des" class="myQuillEditor flex-1"/>
        </el-form-item>
      </el-form>
      <div class="flex-x-center">
        <el-button class="ml-40 mt-20" type="primary" @click="saveSetMenu">确定</el-button>
      </div>
    </el-dialog>
  </div>

</template>

<script>
import customUpload from "@/components/customUpload";
import customSystem from "@/components/custom-systemV2/index.vue";
import quillEditor from "@/components/QuillEditor/index.vue";
import {updateCarConfig, getCarConfig} from '@/api/hjParkingRental'
import {mapGetters} from "vuex";

export default {
  components: {
    customSystem,
    quillEditor,
    customUpload
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  data() {
    return {
      rules: {
        day: {
          required: true,
          validator: (rule, value, callback) => {
            if (value > 0) {
              callback()
            } else {
              callback(new Error('请输入正确的单次购买时长'))
            }
          }
        },
        stockLimit: {
          required: false,
          validator: (rule, value, callback) => {
            if (value === '' || value === null || value === undefined || value >= 0) {
              callback()
            } else {
              callback(new Error('库存上限不能为负数'))
            }
          }
        },
        description: {
          required: true,
          message: '请输入月租车协议',
        },
        image: {
          required: true,
          message: '请上传月租车业务头图',
        },
        setMenuList: {
          required: true,
          message: '请设置月租车套餐',
          validator: (rule, value, callback) => {
            if (value?.length) {
              callback()
            } else {
              callback(new Error('请设置月租车套餐'))
            }
          }
        },
      },
      ruleSetMenu: {
        title: {
          required: true,
          message: '请输入套餐名称',
        },
        amount: {
          required: true,
          validator: (rule, value, callback) => {
            if (value > 0) {
              callback()
            } else {
              callback(new Error('请输入正确的套餐价格'))
            }
          }
        },
        ruleID: {
          required: true,
          message: '请输入套餐ID',
        },
        des: {
          required: true,
          message: '请输入套餐须知',
        },
      },
      setMenuItem: {
        title: '',
        amount: '',
        des: '',
        ruleID: ''
      },
      formData: {
        day: '',
        stockLimit: '',
        description: '',
        image: '',
        url: '',
        sysID: '',
        setMenuList: []
      },
      loading: false,
      showSetMenu: false,
      changeIndex: -1,
      isInit: false
    }
  },
  mounted() {
    this.init()
  },
  methods: {
    init() {
      getCarConfig({
        MallID: this.mallId
      }).then(res => {
        if (res.d.bizCode !== 1 && res.d.data) {
          this.isInit = true
          return
        }
        const data = res.d.data || {}
        this.formData = {
          ...this.formData,
          ...data,
          setMenuList: data.menuList || []
        }
        this.isInit = true
      }).catch(() => {
        this.isInit = true
      })
    },
    removeSetMenu(index) {
      this.formData.setMenuList.splice(index, 1)
    },
    addSetMenu(row, index) {
      this.showSetMenu = true;
      this.$nextTick(() => {
        this.$refs.setMenuForm.resetFields()
        this.setMenuItem = {
          ...row
        } || {
          title: '',
          amount: '',
          des: '',
          ruleID: ''
        }
        this.changeIndex = row ? index : -1
      })


    },
    async updateMenu() {
      const urlRes = await this.$refs.editSys.getSysfunctionData()
      if (this.loading) {
        return
      }
      this.loading = true
      const {setMenuList, ...formData} = this.formData
      updateCarConfig({
        ...formData,
        sysID: urlRes.SysId,
        url: urlRes.Url,
        menuList: setMenuList
      }).then(res => {
        this.loading = false
        this.$message.success('保存成功')
      }).catch(err => {
        this.loading = false
      })
    },
    saveHandler() {
      this.$refs.form.validate((valid) => {
        if (valid) {
          this.updateMenu()
        } else {
          console.log('error', 'valid')
          return false
        }
      })
    },
    saveSetMenu() {
      this.$refs.setMenuForm.validate((valid) => {
        if (valid) {
          const {changeIndex} = this
          if(this.changeIndex === -1) {
            this.formData.setMenuList.push({
              ...this.setMenuItem
            })
          }else {
            this.$set(this.formData.setMenuList,changeIndex, {
              ...this.setMenuItem
            } )


          }
          this.showSetMenu = false;
        } else {
          return false;
        }
      })
    }
  }
}
</script>
<style scoped lang="scss">
.el-upload__tip {
  color: #f56c6c;
  background-color: #fef0f0;
  padding: 10px;
  border-radius: 4px;
  margin-top: 10px;
  width: fit-content;
  line-height: 12px;
}

.quill-editor {
  height: 200px;
}

.pr-50 {
  padding-right: 50px;
}

::v-deep .el-form-item__error {
  margin-top: 5px;
}
</style>
