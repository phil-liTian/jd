<template>
  <div v-if="project && groupOptions" class="baseInfo">
    <div class="info">
      <el-form ref="baseInfo" :model="project" :rules="rules">
        <el-form-item v-if="project.projectID" label="项目ID" prop="projectID">
          <el-input v-model="project.projectID" size="large" disabled />
        </el-form-item>
        <el-form-item label="项目名称" prop="name">
          <el-input v-model="project.name" size="large" :maxlength="30" show-word-limit autocomplete="off" @input="nameValidate = false" />
          <span v-if="nameValidate" style="color: red;display: block;">当前项目名称已存在</span>
        </el-form-item>
        <el-form-item label="项目类型">
          <el-radio v-model="project.projectType" label="Single" :disabled="project.projectID ? true : false">单项目</el-radio>
          <el-radio v-model="project.projectType" label="Group" :disabled="project.projectID ? true : false">项目组</el-radio>
          <el-tooltip effect="dark" placement="right" style="color: #999;margin-left: 3px;">
            <div slot="content">
              <ul>
                <li><span>单项目：</span>单项目只能绑定一个业务，且同一个业务只能绑定到一个 “ 单项目 ”；</li>
                <li><span>项目组：</span>项目组可以绑定多个业务或业务组，即多个业务的数据聚合，同一个业务可以被同时绑定到多个 “ 项目组”；</li>
              </ul>
            </div>
            <span><i class="iconfont iconwenhao4"/></span>
          </el-tooltip>
        </el-form-item>
        <el-form-item label="集团业务数据">
          <el-radio v-model="project.isSyncGroupEventData" :label="true">同步</el-radio>
          <el-radio v-model="project.isSyncGroupEventData" :label="false">不同步</el-radio>
          <el-tooltip
            effect="dark"
            content="开启后，该项目激活的用户在集团层发生的事件（如会员卡自动升降级、积分清零等）数据会同步到本项目。"
            placement="right"
            style="color: #999;margin-left: 3px;"
          >
            <span><i class="iconfont iconwenhao4"/></span>
          </el-tooltip>
        </el-form-item>
        <el-form-item label="数据上线日期" prop="onlineDate">
          <el-date-picker v-model="project.onlineDate" size="large" type="date" value-format="yyyy-MM-dd" placeholder="选择日期" />
        </el-form-item>
        <el-form-item v-if="project.projectType != 'Group'" label="城市" prop="city">
          <el-select v-model="project.city" size="large" filterable placeholder="请选择城市">
            <el-option v-for="item in citys" :key="item.code" :label="item.name" :value="item.name" />
          </el-select>
          <el-tooltip
            effect="dark"
            content="仅适用于 “ 单项目 ” 类型的项目，即项目类型若选择 “ 项目组 ” ，则 “ 城市 ” 配置项不可见。"
            placement="right"
            style="color: #999;margin-left: 3px;"
          >
            <span><i class="iconfont iconwenhao4"/></span>
          </el-tooltip>
        </el-form-item>
        <el-form-item label="显示顺序" prop="order">
          <el-input v-model.number="project.order" size="large" min="0" type="number" autocomplete="off" @input="handleOrderInput" />
        </el-form-item>
      </el-form>
    </div>
    <div class="footerbtn">
      <el-button size="large" @click="cancel()">返 回</el-button>
      <el-button type="primary" size="large" @click="submitProjectInfo('baseInfo')">保 存</el-button>
    </div>
  </div>
</template>
<script>
import BI_config from '@/utils/config'
import { editProject, addProject, getWeatherCitys } from '@/api/api'
import { postProjectNameValidate, getPmsnOrganizationGroupList } from '@/api/baseapi'

export default {
  name: 'BaseInfo',
  props: {
    project: {
      type: Object,
      default: function() {
        return null
      },
    },
  },
  data() {
    return {
      nameValidate: false,
      rules: {
        name: [
          {
            validator: function(rule, value, callback) {
              if (!value || value === '' || value.trim().length == 0) {
                return callback(new Error('请输入项目名称'))
              }
              callback()
            },
            required: true,
            message: '请输入项目名称',
            trigger: 'blur',
          },
        ],
        projectType: [{ required: true, message: '请选择项目类型', trigger: 'change' }],
        onlineDate: [
          {
            validator: function(rule, value, callback) {
              if (!value) {
                return callback(new Error('请选择数据上线日期'))
              }
              callback()
            },
            required: true,
            message: '请选择数据上线日期',
            trigger: 'blur',
          },
        ],
        groupIDs: [{ required: true, message: '请选择项目所属集团', trigger: 'change' }],
        order: [
          { required: true, message: '请输入正整数', trigger: 'change' },
          {
            validator: function(rule, value, callback) {
              if (value === null || value === undefined || value === '') {
                return callback(new Error('请输入正整数'))
              }
              if (!Number.isInteger(value) || value < 0) {
                return callback(new Error('只能输入正整数'))
              }
              callback()
            },
            trigger: 'change',
          },
        ],
      },
      citys: [],
      groupOptions: null,
      projectTypeOptions: [
        {
          label: '单项目项目',
          value: 'Single',
        },
        {
          label: '项目组',
          value: 'Group',
        },
      ],
      showGroupList: false,
      inputGroup: '',
      groupjson: {},
    }
  },
  async created() {
    await this.getWeatherCitys()
    await this.getProjectGroups()
  },
  methods: {
    selectGroup() {
      this.showGroupList = true
    },

    delGroup(i) {
      this.project.groupIDs.splice(i, 1)
    },

    handleSelectGroup(item) {
      this.project.groupIDs.push(item.id)
      this.showGroupList = false
      this.inputGroup = ''
    },

    querySearchAsync(queryString, cb) {
      var restaurants = this.groupOptions.filter(x => {
        return !this.project.groupIDs.includes(x.id)
      })
      var results = queryString ? restaurants.filter(this.createStateFilter(queryString)) : restaurants

      clearTimeout(this.timeout)
      this.timeout = setTimeout(() => {
        cb(results)
      }, 200)
    },
    createStateFilter(queryString) {
      return state => {
        return state.name.toLowerCase().includes(queryString.toLowerCase())
      }
    },

    async submitProjectInfo(formName) {
      // 名称校验
      const nameres = await postProjectNameValidate({
        id: this.project.projectID,
        name: this.project.name,
      })
      if (!nameres.data) {
        this.nameValidate = true
        return
      }
      await this.$refs[formName].validate(async valid => {
        if (valid) {
          this.$confirm(`项目创建后不可删除，保存前请仔细检查，确认无误后再进行操作，确认提交当前信息？`, '提示', {
            confirmButtonText: '确认',
            cancelButtonText: '取消',
            type: 'warning',
          })
            .then(async () => {
              if (this.project.projectType == 'Group') {
                this.project.city = ''
              }
              if (this.project.projectID) {
                await editProject(this.project)
                this.$emit('reload')
                this.$message.success('保存成功')
              } else {
                await addProject(this.project)
                this.$message.success('保存成功')
                this.$router.push({ path: `${BI_config.manageProxy}/manage/project/list` })
              }
              this.$emit('reload')
            })
            .catch(() => {})
        } else {
          console.log('error submit!!')
          return false
        }
      })
    },

    async getProjectGroups() {
      let res = await getPmsnOrganizationGroupList()
      let newData = res.d.map(x => {
        return {
          id: x.code,
          name: x.name,
        }
      })
      newData.forEach(item => {
        item.name = `${item.name}(${item.id})`
        this.groupjson[item.id] = item.name
      })
      this.groupOptions = newData
    },

    async getWeatherCitys() {
      let res = await getWeatherCitys()
      this.citys = res.data
    },

    handleOrderInput(value) {
      if (value < 0) {
        this.project.order = 0
      }
    },
    cancel() {
      this.$router.push({ path: `${BI_config.manageProxy}/manage/project/list` })
    },
  },
}
</script>
<style lang="scss">
.baseInfo {
  .info {
    .el-form > .el-form-item {
      display: flex;
      > .el-form-item__label {
        width: 142px;
        &::after {
          content: ':';
        }
      }
      > .el-form-item__content {
        flex: 1;
        width: 313px;
        .el-input {
          width: 250px;
        }
        .el-select {
          width: 250px;
        }
      }
    }
  }
  .footerbtn {
    margin-top: 20px;
    display: flex;
    margin-left: 142px;
  }
}
</style>
<style lang="scss" scoped>
.applyGroup {
  line-height: 32px;
  display: flex;
  flex-wrap: wrap;
  align-items: flex-start;
  .apply-item {
    display: inline-block;
    margin-right: 10px;
    span {
      display: inline-block;
      border-radius: 20px;
      background: #e9f3ff;
      border: 1px solid #cdd6e1;
      font-size: 14px;
      color: #666;
      padding: 0 10px;
      height: 32px;
      line-height: 30px;
      position: relative;
      cursor: pointer;
      // max-width: 161px;
      text-overflow: ellipsis;
      i {
        display: none;
        position: absolute;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        text-align: center;
        line-height: 100%;
        border-radius: 30px;
        background: #929daa;
        border: 1px solid #929daa;
        color: #fff;
        &::before {
          content: '删除';
          line-height: 30px;
          font-size: 14px;
        }
      }
      &:hover {
        i {
          display: block;
        }
      }
    }
  }
  .addInput {
    display: inline-block;
    width: 250px;
    margin-right: 10px;
  }
}
</style>
