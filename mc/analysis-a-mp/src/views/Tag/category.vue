<template>
  <div class="home">
    <div class="home-top dis_flex" :style="{ width: closeLeft ? '100%' : '100%' }">
      <h2>标签分类</h2>
    </div>

    <div class="body">
      <div class="conditions">
        <div class="condition">
          <el-input
            size="medium"
            clearable
            placeholder="请输入关键字"
            prefix-icon="el-icon-search"
            v-model="criteria.keywords"
            @input="onInput"
            @keyup.enter.native="onEnter"
          ></el-input>
        </div>
      </div>

      <div class="actions" v-if="$commonJs._point('BI_F0018')">
        <el-button class="outline" size="small" round @click="onInsert"><i class="plusicon">+</i>新建标签分类</el-button>
      </div>

      <div class="table" v-if="list && paging">
        <el-table :data="list" stripe border>
          <el-table-column prop="id" label="标签分类ID" width="90"></el-table-column>
          <el-table-column prop="nameCN" label="标签分类" align="left"></el-table-column>
          <el-table-column label="标签数量" width="100">
            <template slot-scope="scope">{{ getTagCount(scope.row.id) }}</template>
          </el-table-column>
          <el-table-column prop="weight" label="排序权重" width="100"></el-table-column>
          <el-table-column prop="updateTime" label="更新时间" width="160"></el-table-column>
          <el-table-column prop="updater" label="更新人" width="140"></el-table-column>
          <el-table-column v-if="$commonJs._point('BI_F0019') || $commonJs._point('BI_F0020')" label="操作" fixed="right" width="100">
            <template slot-scope="scope">
              <el-button v-if="$commonJs._point('BI_F0019')" type="text" size="medium" @click.native.prevent="onUpdate(scope.row)">编辑</el-button>
              <el-button
                v-if="$commonJs._point('BI_F0020')"
                type="text"
                size="medium"
                @click.native.prevent="onDelete(scope.row)"
                :disabled="getTagCount(scope.row.id) > 0"
                >删除</el-button
              >
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          layout="total, sizes, prev, pager, next"
          :total="paging.availCnt"
          :page-size="paging.size"
          :page-sizes="sizes"
          :current-page="paging.index + 1"
          @size-change="onSizeChanged"
          @current-change="onPageChanged"
        ></el-pagination>
      </div>
    </div>

    <el-dialog
      class="category-dialog"
      width="500px"
      :title="spec.id ? '编辑标签分类' : '新建标签分类'"
      :visible.sync="visible"
      :append-to-body="true"
      :close-on-click-modal="false"
    >
      <div class="dialog-body">
        <el-form label-position="left" label-width="80px">
          <el-form-item label="标签分类">
            <el-input size="medium" autocomplete="off" v-model="spec.nameCN" maxlength="8" placeholder="不超过8个字"></el-input>
          </el-form-item>
          <el-form-item label="排序权重">
            <el-input size="medium" autocomplete="off" v-model="spec.weight" type="number"></el-input>
          </el-form-item>
        </el-form>
      </div>

      <div class="dialog-footer">
        <el-button size="small" class="cancel" @click="visible = false">取消</el-button>
        <el-button size="small" type="primary" @click="onSave">保存</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import { getTagCategoryList, deleteTagCategory, postTagCategory, putTagCategory } from '@/api/bi'

export default {
  name: 'tagCategory',
  data() {
    return {
      list: null,
      paging: null,
      badges: null,
      visible: false,
      criteria: {
        labelType: 'Custom',
        keywords: '',
        paging: {},
      },

      spec: {
        id: 0,
        nameCN: '',
        weight: 0,
        labelType: 'Custom',
      },
      timer: 0,
      sizes: [20, 50, 100],
    }
  },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
    }),
  },
  methods: {
    async getList() {
      let result = await getTagCategoryList(this.criteria)
      this.list = result.data.list
      this.paging = result.data.paging
      this.badges = result.data.badges
    },
    getTagCount: function(id) {
      var match = this.badges.find(x => x.labelCategoryID == id)
      return match ? match.count : 0
    },
    onDelete(row) {
      this.$confirm(`即将删除标签分类 ${row.nameCN}, 是否继续?`, '确认', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        await deleteTagCategory(row.id)
        this.$message.success('删除成功')
        this.getList()
      })
    },
    onSizeChanged(size) {
      this.criteria.paging.size = size
      this.getList()
    },
    onPageChanged(page) {
      this.criteria.paging.index = page - 1
      this.getList()
    },

    onInput() {
      let that = this
      clearTimeout(that.timer)
      that.timer = setTimeout(function() {
        that.getList()
      }, 1000)
    },
    onEnter() {
      clearTimeout(this.timer)
      this.getList()
    },
    onInsert() {
      this.visible = true
      this.spec = {
        id: 0,
        nameCN: '',
        weight: 0,
        labelType: 'Custom',
      }
    },
    onUpdate(row) {
      this.visible = true
      this.spec = {
        id: row.id,
        nameCN: row.nameCN,
        weight: row.weight,
        labelType: 'Custom',
      }
    },
    async onSave() {
      if (!this.spec.nameCN) {
        this.$message.warning('请填写标签分类')
        return
      }

      let nameValidation = this.$commonJs.containsSpecialCharacters(this.spec.nameCN)
      if (!nameValidation.isValid) {
        this.$message.warning(`标签分类不能包含${nameValidation.pattern}等特殊符号`)
        return
      }

      if (this.spec.id) {
        let response = await putTagCategory(this.spec)
        if (response.code == 200) {
          this.$message.success('保存成功')
          this.visible = false
          await this.getList()
        }
      } else {
        let response = await postTagCategory(this.spec)
        if (response.code == 200) {
          this.$message.success('保存成功')
          this.visible = false
          await this.getList()
        }
      }
    },
  },
  async created() {
    this.criteria.paging = {
      size: this.sizes[0],
    }
    await this.getList()

    this.$trackView({ system: 'BI', module: '标签管理', pageName: this.$route.meta.name, path: this.$route.path })
  },
}
</script>

<style lang="scss" scoped>
.home {
  width: calc(100% - 40px) !important;
  position: relative;
  margin: 0 20px;
  .body {
    background: #fff;
    margin-bottom: 20px;
    padding: 60px 20px 20px;
    z-index: 222;
    border-top: 1px solid #e8ecf6;
  }

  .conditions {
    display: flex;
    margin-top: 5px;
    margin-bottom: 15px;

    .condition {
      display: flex;
      align-items: center;
      margin-right: 30px;

      .el-input,
      .el-select {
        width: 250px;
      }

      .el-input {
        .el-input__inner {
          padding-left: 30px;
        }
      }
    }
  }

  .actions {
    margin: 15px 0;
  }

  .table {
    margin-top: 5px;

    .el-button {
      padding: 0;
    }
  }

  .el-pagination {
    margin-top: 20px;
  }
}
</style>

<style lang="scss">
.table {
  .el-table td,
  .el-table th {
    padding: 10px 0;
  }
}

.el-message-box.delete-bookmark {
  width: 600px;
}

.category-dialog {
  .dialog-body {
    width: 400px;
    margin: 0 auto;
  }
  .dialog-footer {
    text-align: right;
  }
}
</style>
