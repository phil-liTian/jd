<template>
  <div v-if="project && groupOptions" class="baseInfo">
    <div class="info">
      <el-form ref="baseInfo" :model="project" :rules="rules">
        <el-form-item v-if="project.projectID" label="项目ID" prop="projectID">
          <el-input v-model="project.projectID" size="large" disabled />
        </el-form-item>
        <el-form-item label="项目名称" prop="name">
          <el-input v-model="project.name" :disabled="$EnvIsMallcoo" size="large" autocomplete="off" />
        </el-form-item>
        <el-form-item v-if="!$EnvIsMallcoo || project.enName" label="英文名称" prop="enName">
          <el-input v-model="project.enName" :disabled="$EnvIsMallcoo" size="large" autocomplete="off" />
        </el-form-item>
        <el-form-item label="项目类型" prop="projectType">
          <el-select v-model="project.projectType" size="large" :disabled="project.projectID" placeholder="请选择项目类型">
            <el-option v-for="item in projectTypeOptions" :key="item.value" :label="item.label" :value="item.value" />
          </el-select>
        </el-form-item>
        <el-form-item label="项目所属集团" prop="groupIDs">
          <div class="applyGroup">
            <div v-for="(p, i) in project.groupIDs" :key="i" class="apply-item">
              <span class="wordellipsis">{{ groupjson[p] }}<i v-if="!$EnvIsMallcoo" @click="delGroup(i)"/></span>
            </div>
            <el-autocomplete
              v-if="showGroupList"
              v-model="inputGroup"
              :fetch-suggestions="querySearchAsync"
              value-key="name"
              size="large"
              placeholder="请输入集团名称 | ID"
              class="addInput"
              @select="handleSelectGroup"
            />
            <el-button
              type="text"
              v-if="!$EnvIsMallcoo && ((project.projectType == 'Single' && project.groupIDs.length == 0) || project.projectType == 'Group')"
              @click="selectGroup"
              >+添加集团</el-button
            >
          </div>
        </el-form-item>
        <el-form-item label="同步集团事件数据" prop="isSyncGroupEventData">
          <el-switch v-if="$EnvIsMallcoo" v-model="project.isSyncGroupEventData" @change="submitProjectInfo('baseInfo')"> </el-switch>
          <el-switch v-else v-model="project.isSyncGroupEventData"> </el-switch>
          <el-popover
            popper-class="wenhao-pop"
            placement="bottom-start"
            title=""
            width="300"
            trigger="hover"
            content="仅适用于集团项目项目，开启后，该项目对应的项目激活会员在集团层发生的事件（与单项目没有关系，如会员卡自动升降级、积分清零等）数据会同步到本项目。"
          >
            <i slot="reference" :style="{ 'vertical-align': 'middle', 'margin-left': '10px', cursor: 'pointer' }" class="iconwenhao el-icon-question"> </i>
          </el-popover>
        </el-form-item>
        <el-form-item label="数据上线日期" prop="onlineDate">
          <el-date-picker
            v-model="project.onlineDate"
            size="large"
            type="date"
            value-format="yyyy-MM-dd"
            @change="submitProjectInfo('baseInfo')"
            placeholder="选择日期"
          />
        </el-form-item>
        <el-form-item label="城市" prop="city">
          <el-select v-model="project.city" size="large" @change="submitProjectInfo('baseInfo')" filterable placeholder="请选择城市">
            <el-option v-for="item in citys" :key="item.code" :label="item.name" :value="item.name" />
          </el-select>
        </el-form-item>
      </el-form>
    </div>
    <div class="footerbtn" v-if="!$EnvIsMallcoo">
      <el-button size="large" @click="cancel()">返 回</el-button>
      <el-button type="primary" size="large" @click="submitProjectInfo('baseInfo')">保 存</el-button>
    </div>
  </div>
</template>
<script>
import BI_config from '@/utils/config'
import { editProject, addProject, getWeatherCitys } from '@/api/api'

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
      await this.$refs[formName].validate(async valid => {
        if (valid) {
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
    display: flex;
    justify-content: center;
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
