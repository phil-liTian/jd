<template>
  <div class="home" :key="unique">
    <div class="home-top dis_flex" :style="{ width: closeLeft ? '100%' : '100%' }">
      <h2>预设标签</h2>
    </div>

    <div class="body">
      <div class="groups">
        <div class="group" v-for="group in groups" :key="group.id">
          <div class="group-name">
            <template v-if="!group.showEditGroup">
              <span>{{ group.name }}</span>
              <el-button
                v-if="$commonJs._point('BI_F0011')"
                type="text"
                size="small"
                @click="
                  group.showEditGroup = true
                  unique++
                "
                >编辑</el-button
              >
            </template>
            <template v-else>
              <el-input size="small" v-model="group.name" placeholder="请输入一级分类名称" maxlength="8"></el-input>
              <el-button type="text" size="small" @click="onPutGroup(group.id, group.name)">保存</el-button>
            </template>
            <el-button v-if="group.categories.length == 0 && $commonJs._point('BI_F0012')" type="text" size="small" @click="onDeleteGroup(group.id)"
              >删除</el-button
            >
          </div>

          <div class="category" v-for="category in group.categories" :key="category.id">
            <div class="category-name">
              <span>{{ category.name }} : </span>
            </div>
            <div class="labels">
              <div class="label" v-for="label in category.labels" :key="label.id">
                <div class="label-name">{{ label.name }}</div>
                <div v-if="$commonJs._point('BI_F0016') || $commonJs._point('BI_F0017')" class="action">
                  <span v-if="$commonJs._point('BI_F0016')" @click="redirectToUpdate(label.id)">编辑</span>
                  <span v-if="$commonJs._point('BI_F0017') && notDelCategory.indexOf(category.name) == -1" @click="onDeleteLabel(label.id, label.name)"
                    >删除</span
                  >
                </div>
              </div>
              <el-button
                v-if="$commonJs._point('BI_F0015') && notDelCategory.indexOf(category.name) == -1"
                type="text"
                size="small"
                @click="redirectToCreate(category.id)"
                ><i class="plusicon">+</i>预设标签</el-button
              >
              <el-button
                type="text"
                size="small"
                v-if="category.labels.length == 0 && $commonJs._point('BI_F0014')"
                @click="onDeleteCategory(group.id, category.id)"
                >删除</el-button
              >
            </div>
          </div>

          <div class="add-category" v-show="group.showAddCategory">
            <span>
              <el-input size="small" v-model="group.categoryName" placeholder="请输入二级分类名称" maxlength="8"></el-input>
            </span>
            <el-button type="text" size="small" @click="onSaveCategory(group.id, group.categoryName)">确定</el-button>
            <el-button
              type="text"
              size="small"
              @click="
                group.showAddCategory = false
                unique++
              "
              >取消</el-button
            >
          </div>
          <el-button
            v-if="$commonJs._point('BI_F0013')"
            type="text"
            size="small"
            @click="
              group.showAddCategory = true
              unique++
            "
            ><i class="plusicon">+</i>二级分类</el-button
          >
        </div>
      </div>

      <div class="add-group" v-show="showAddGroup">
        <span>
          <el-input size="small" v-model="groupName" placeholder="请输入一级分类名称"></el-input>
        </span>
        <el-button type="text" size="small" @click="onSaveGroup(groupName)">确定</el-button>
        <el-button type="text" size="small" @click="showAddGroup = false">取消</el-button>
      </div>
      <el-button v-if="$commonJs._point('BI_F0010')" type="text" size="small" @click="showAddGroup = true"><i class="plusicon">+</i>一级分类</el-button>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import { deleteLabel, putTagCategory, postTagCategory, deleteTagCategory, getDefaultCategorySummaries } from '@/api/bi'

export default {
  name: 'tagDefault',
  data() {
    return {
      unique: 0,
      groups: [],
      groupName: '',
      showAddGroup: false,
      notDelCategory: ['会员卡级', '入会时间', '会员生命周期', '活跃度', '最近活跃', '消费贡献', '客单价', '消费频次'],
    }
  },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
    }),
  },
  methods: {
    redirectToCreate(categoryID) {
      this.$router.push({ path: `${BI_config.analysisProxy}/tag/builddefault/default/${this.$route.params.projectID}/category/${categoryID}` })
    },
    redirectToUpdate(labelID) {
      if (!this.$commonJs._point('BI_F0016')) {
        this.$alert(`您的权限不足, 无法编辑`, '提示', {
          confirmButtonText: '我知道了',
        })
        return false
      }
      this.$router.push({ path: `${BI_config.analysisProxy}/tag/builddefault/default/${this.$route.params.projectID}/${labelID}` })
    },
    onDeleteGroup(groupID) {
      let matched = this.groups.find(x => x.id == groupID)
      this.$confirm(`即将删除一级分类 ${matched.name}, 是否继续?`, '确认', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        await deleteTagCategory(groupID)
        this.$message.success('删除成功')
        this.groups = this.groups.filter(x => x.id != groupID)
        this.unique++
      })
    },
    async onPutGroup(groupID, groupName) {
      let matched = this.groups.find(x => x.id == groupID)
      if (!groupName) {
        this.$message.warning('请填写一级分类')
        return
      }
      let nameValidation = this.$commonJs.containsSpecialCharacters(groupName)
      if (!nameValidation.isValid) {
        this.$message.warning(`一级分类不能包含${nameValidation.pattern}等特殊符号`)
        return
      }

      let spec = {
        id: groupID,
        nameCN: groupName,
        labelType: 'Default',
      }
      let response = await putTagCategory(spec)
      if (response.code == 200) {
        this.$message.success('保存成功')
        matched.showEditGroup = false
        this.unique++
      }
    },
    async onSaveGroup(groupName) {
      if (!groupName) {
        this.$message.warning('请填写一级分类')
        return
      }
      let nameValidation = this.$commonJs.containsSpecialCharacters(groupName)
      if (!nameValidation.isValid) {
        this.$message.warning(`一级分类不能包含${nameValidation.pattern}等特殊符号`)
        return
      }

      let spec = {
        nameCN: groupName,
        labelType: 'Default',
      }
      let response = await postTagCategory(spec)
      if (response.code == 200) {
        this.$message.success('保存成功')
        this.groupName = ''
        this.showAddGroup = false
        this.groups.push({ id: response.data, name: groupName, categories: [] })
        this.unique++
      }
    },

    onDeleteCategory(groupID, categoryID) {
      let matchedGroup = this.groups.find(x => x.id == groupID)
      let matchedCategory = matchedGroup.categories.find(x => x.id == categoryID)
      this.$confirm(`即将删除二级分类 ${matchedCategory.name}, 是否继续?`, '确认', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        await deleteTagCategory(categoryID)
        this.$message.success('删除成功')
        matchedGroup.categories = matchedGroup.categories.filter(x => x.id != categoryID)
        this.unique++
      })
    },
    async onSaveCategory(groupID, categoryName) {
      if (!categoryName) {
        this.$message.warning('请填写二级分类')
        return
      }
      let nameValidation = this.$commonJs.containsSpecialCharacters(categoryName)
      if (!nameValidation.isValid) {
        this.$message.warning(`二级分类不能包含${nameValidation.pattern}等特殊符号`)
        return
      }
      let matched = this.groups.find(x => x.id == groupID)
      let spec = {
        nameCN: categoryName,
        parentID: groupID,
        labelType: 'Default',
      }
      let response = await postTagCategory(spec)
      if (response.code == 200) {
        this.$message.success('保存成功')
        matched.categoryName = ''
        matched.showAddCategory = false
        matched.categories.push({ id: response.data, name: categoryName, labels: [] })
        this.unique++
      }
    },
    onDeleteLabel(labelID, labelName) {
      if (!this.$commonJs._point('BI_F0017')) {
        this.$alert(`您的权限不足, 无法删除`, '提示', {
          confirmButtonText: '我知道了',
        })
        return false
      }

      this.$confirm(`即将删除预设标签 <b>${labelName}</b>, 是否继续?`, '确认', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        await deleteLabel(labelID)
        this.$message.success('删除成功')
        await this.getSummaries()
      })
    },
    async getSummaries() {
      let result = await getDefaultCategorySummaries()
      this.groups = result.data
    },
  },
  created() {
    this.getSummaries()
    this.$trackView({ system: 'BI', module: '标签管理', pageName: this.$route.meta.name, path: this.$route.path })
  },
}
</script>

<style lang="scss" scoped>
.home {
  width: calc(100% - 40px);
  position: relative;
  margin: 0 20px;
  .body {
    background: #fff;
    margin-bottom: 20px;
    padding: 60px 20px 20px;
    z-index: 222;
    border-top: 1px solid #e8ecf6;
    .group {
      margin-bottom: 10px;
      &:last-child {
        margin-bottom: 0;
      }
      .group-name {
        font-size: 14px;
        font-weight: bold;
        line-height: 30px;
        margin-bottom: 10px;
        border-bottom: 1px solid #e8ecf6;
        span {
          margin-right: 10px;
        }
      }
      .category {
        display: flex;
        margin-top: 10px;
        &:last-child {
          margin-bottom: 0;
        }
        .category-name {
          color: #244159;
          font-size: 14px;
          text-align: left;
          line-height: 32px;
          span {
            width: 120px;
            display: block;
            flex-shrink: 0;
          }
        }
        .labels {
          display: flex;
          flex-wrap: wrap;
          font-size: 14px;
          align-items: flex-start;
          align-content: center;
          .label {
            color: #666;
            border: 1px solid #ccc;
            text-align: center;
            margin-right: 10px;
            margin-bottom: 10px;
            border-radius: 30px;
            position: relative;
            div {
              width: 135px;
              padding: 5px 10px;
              overflow: hidden;
              text-align: center;
              white-space: nowrap;
              text-overflow: ellipsis;
            }
            .action {
              display: none !important;
              width: 100%;
              height: 100%;
              border-radius: 30px;
              border: 1px solid #929daa;
              background: #929daa;
              color: #fff;
              text-align: center;
              position: absolute;
              top: 0;
              left: 0;
              z-index: 2;
              span {
                display: inline-block;
                height: 18px;
                line-height: 18px;
                margin: 0 10px;
                cursor: pointer;
              }
            }
          }
          .label:hover {
            .action {
              display: block !important;
            }
          }
        }
      }
    }

    .el-input {
      width: 200px;
      margin-right: 10px;
    }
    .el-button {
      font-size: 14px;
    }
  }
}
</style>
