<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="stepcls">
        <el-steps :active="activeStep" align-center>
          <el-step v-for="(item, index) in stepTitles" :key="index" :title="item" class="stepCss"
            @click.native="handleStep(index)"></el-step>
        </el-steps>
      </div>
      <div class="step_content">
        <div v-if="activeStep == 0">
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" size="small" icon="el-icon-plus" @click="addFocusPhoto()">添加</el-button>
              <span style="padding-left: 30px; padding-right: 10px">是否开启轮播</span>
              <el-switch @change="switchChange" :active-value="1" :inactive-value="0"
                v-model="RotationList[activeStep]"></el-switch>
            </el-col>
          </el-row>

          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-table :data="foucsPhotos" border>
                <el-table-column prop="Photo" label="图片" width="180">
                  <template slot-scope="{ row }">
                    <el-image v-if="row.Photo.indexOf('mp4') == -1" :src="row.Photo"
                      :preview-src-list="formatImgPreview(row.Photo)" class="avatar" />
                    <el-image v-else-if="row.CoverPhoto" :src="formatImgUrl(row.CoverPhoto, 100, 100)"
                      :preview-src-list="formatImgPreview(row.CoverPhoto)" class="avatar" />
                    <video v-else :src="row.Photo" class="avatar-file" controls="controls">
                      您的浏览器不支持视频播放
                    </video>
                  </template>
                </el-table-column>
                <el-table-column prop="Name" label="名称" width="180"> </el-table-column>
                <el-table-column prop="Url" label="跳转链接"> </el-table-column>
                <el-table-column prop="Url" label="展示时间" width="300">
                  <template slot-scope="{ row }">
                    {{ row.ShowStartTime }}~{{ row.ShowEndTime }}
                  </template>
                </el-table-column>
                <el-table-column prop="PlaySeconds" label="播放时长(秒)" width="120">
                </el-table-column>
                <el-table-column prop="Order" label="权重" width="100">
                  <template slot="header" slot-scope="scope">
                    权重
                    <el-tooltip class="item" effect="dark" content="权重数字越大优先级越高" placement="top">
                      <i class="el-icon-question"></i>
                    </el-tooltip>
                  </template>
                </el-table-column>
                <el-table-column label="操作">
                  <template slot-scope="{ row, $index }">
                    <!-- <span v-if="$index > 0" @click="moveIndex($index, $index - 1)" class="icontb"><i
                        class="el-icon-top"></i></span>
                    <span class="icontb" @click="moveIndex($index, $index + 1)"
                      v-if="foucsPhotos.length != 1 && $index != foucsPhotos.length - 1"><i
                        class="el-icon-bottom"></i></span> -->
                    <el-button type="text" size="small" @click="editFoucsPhoto(row)">编辑</el-button>
                    <el-button type="text" size="small" @click="delFoucsPhoto(row, $index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" plain size="medium" @click="handleStep(1)">下一步<i
                  class="el-icon-arrow-right el-icon--right"></i></el-button>
            </el-col>
          </el-row>
        </div>
        <el-dialog :title="activeStep == 0 ? '轮播图' : activeStep == 1 ? '主题活动' : 'IGO配置'"
          :visible.sync="foucsPhotoDialogVisible" width="40%">
          <el-form label-position="right" ref="foucsPhotoForm" label-width="100px" style="width: 90%"
            :model="foucsPhotoForm">
            <el-form-item label="名称" prop="Name" :rules="{ required: true, message: '请输入轮播图名称', trigger: 'blur' }">
              <el-input v-model="foucsPhotoForm.Name"> </el-input>
            </el-form-item>
            <el-form-item label="跳转链接" prop="Url" :rules="{ required: true, message: '请输入跳转链接', trigger: 'blur' }">
              <el-input v-model="foucsPhotoForm.Url"> </el-input>
            </el-form-item>

            <el-form-item v-if="activeStep == 0" label="上传文件" prop="Photo"
              :rules="{ required: true, message: '请上传文件', trigger: 'blur' }">
              <el-col :span="20">
                <el-upload :http-request="uploadFile" action="#" class="avatar-uploader" :before-upload="beforeUpload"
                  :auto-upload="true" :multiple="false" :show-file-list="false">
                  <img v-if="foucsPhotoForm.Photo && foucsPhotoForm.Photo.indexOf('mp4') == -1"
                    :src="foucsPhotoForm.Photo" class="avatar-file" />
                  <video v-else-if="foucsPhotoForm.Photo && foucsPhotoForm.Photo.indexOf('mp4') != -1"
                    :src="foucsPhotoForm.Photo" class="avatar-file" controls="controls">
                    您的浏览器不支持视频播放
                  </video>
                  <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                  <div slot="tip" class="el-upload__tip">
                    请上传宽为750px的图片(jpg/png/jpeg/gif)或小于20M的mp4文件
                  </div>
                </el-upload>
              </el-col>
            </el-form-item>
            <el-form-item v-if="activeStep == 1 || activeStep == 8" label="上传图片" prop="Photo"
              :rules="{ required: true, message: '请上传文件', trigger: 'blur' }">
              <el-col :span="20">
                <el-upload :http-request="uploadFile" action="#" class="avatar-uploader" :before-upload="beforeUpload"
                  :auto-upload="true" :multiple="false" :show-file-list="false">
                  <img v-if="foucsPhotoForm.Photo && foucsPhotoForm.Photo.indexOf('mp4') == -1"
                    :src="foucsPhotoForm.Photo" class="avatar-file" />
                  <video v-else-if="foucsPhotoForm.Photo && foucsPhotoForm.Photo.indexOf('mp4') != -1"
                    :src="foucsPhotoForm.Photo" class="avatar-file" controls="controls">
                    您的浏览器不支持视频播放
                  </video>
                  <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                  <div slot="tip" class="el-upload__tip">
                    {{ activeStep == 1 ? "请上传670px*306px的图片" : "请上传宽为750px的图片" }}
                  </div>
                </el-upload>
              </el-col>
            </el-form-item>
            <el-form-item label="封面图片" v-if="foucsPhotoForm.Photo && foucsPhotoForm.Photo.indexOf('mp4') != -1"
              prop="CoverPhoto">
              <el-col :span="20">
                <custom-upload2 tipwidth="200px" :height="0" :width="750" :ShowSty="{
                  width: 100,
                  height: 100
                }" :checkTip="'请上传宽为750px的图片'" fKey="CoverPhoto" v-model="foucsPhotoForm"></custom-upload2>
              </el-col>
            </el-form-item>
            <el-form-item label="展示日期" prop="ShowStartTime"
              :rules="{ required: true, message: '请选择展示日期', trigger: 'blur' }">
              <custom-date-time v-model="foucsPhotoForm" beginKey="ShowStartTime"
                endKey="ShowEndTime"></custom-date-time>
            </el-form-item>
            <el-form-item label="播放时长" prop="PlaySeconds"
              :rules="{ required: true, message: '请输入播放时长', trigger: 'blur' }">
              <el-input placeholder="请输入播放时长" v-model.number="foucsPhotoForm.PlaySeconds">
                <template slot="append">秒</template>
              </el-input>
            </el-form-item>
            <el-form-item label="权重" prop="Order" :rules="{ required: true, message: '请输入权重', trigger: 'blur' }">
              <el-input placeholder="请输入权重" v-model.number="foucsPhotoForm.Order"> </el-input>
            </el-form-item>
          </el-form>
          <span slot="footer" class="dialog-footer">
            <el-button @click="foucsPhotoDialogVisible = false">取 消</el-button>
            <el-button type="primary" @click="saveFoucsPhoto">保 存</el-button>
          </span>
        </el-dialog>
        <div v-if="activeStep == 1">
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" size="small" icon="el-icon-plus" @click="addFocusPhoto()">添加</el-button>
              <span style="padding-left: 30px; padding-right: 10px">是否开启轮播</span>
              <el-switch @change="switchChange" :active-value="1" :inactive-value="0"
                v-model="RotationList[activeStep]"></el-switch>
            </el-col>
          </el-row>

          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-table :data="TopicActivityList" border>
                <el-table-column prop="Photo" label="图片" width="180">
                  <template slot-scope="{ row }">
                    <el-image v-if="row.Photo.indexOf('mp4') == -1" :src="row.Photo"
                      :preview-src-list="formatImgPreview(row.Photo)" class="avatar" />
                    <el-image v-else-if="row.CoverPhoto" :src="formatImgUrl(row.CoverPhoto, 100, 100)"
                      :preview-src-list="formatImgPreview(row.CoverPhoto)" class="avatar" />
                    <video v-else :src="row.Photo" class="avatar-file" controls="controls">
                      您的浏览器不支持视频播放
                    </video>
                  </template>
                </el-table-column>
                <el-table-column prop="Name" label="名称" width="180"> </el-table-column>
                <el-table-column prop="Url" label="跳转链接"> </el-table-column>
                <el-table-column prop="Url" label="展示时间" width="300">
                  <template slot-scope="{ row }">
                    {{ row.ShowStartTime }}~{{ row.ShowEndTime }}
                  </template>
                </el-table-column>
                <el-table-column prop="PlaySeconds" label="播放时长(秒)" width="120">
                </el-table-column>
                <el-table-column prop="Order" label="权重" width="100">
                  <template slot="header" slot-scope="scope">
                    权重<el-tooltip class="item" effect="dark" content="权重数字越大优先级越高" placement="top">
                      <i class="el-icon-question"></i>
                    </el-tooltip>
                  </template>
                </el-table-column>
                <el-table-column label="操作">
                  <template slot-scope="{ row, $index }">
                    <!-- <span v-if="$index > 0" @click="moveIndex($index, $index - 1)" class="icontb"><i
                        class="el-icon-top"></i></span>
                    <span class="icontb" @click="moveIndex($index, $index + 1)"
                      v-if="foucsPhotos.length != 1 && $index != foucsPhotos.length - 1"><i
                        class="el-icon-bottom"></i></span> -->
                    <el-button type="text" size="small" @click="editFoucsPhoto(row)">编辑</el-button>
                    <el-button type="text" size="small" @click="delFoucsPhoto(row, $index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" plain size="medium" @click="handleStep(2)">下一步<i
                  class="el-icon-arrow-right el-icon--right"></i></el-button>
            </el-col>
          </el-row>
        </div>
        <!-- <div v-if="activeStep == 1">
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-form label-position="right" ref="topicActivityForm" label-width="100px" style="width: 90%"
                :model="topicActivityForm">
                <el-form-item label="活动名称" prop="Name"
                  :rules="{ required: true, message: '请输入轮播图名称', trigger: 'blur' }">
                  <el-input v-model="topicActivityForm.Name"> </el-input>
                </el-form-item>
                <el-form-item label="跳转链接" prop="Url" :rules="{ required: true, message: '请输入跳转链接', trigger: 'blur' }">
                  <el-input v-model="topicActivityForm.Url"> </el-input>
                </el-form-item>
                <el-form-item label="图片" prop="Photo" :rules="{ required: true, message: '请上传图片', trigger: 'blur' }">
                  <el-col :span="20">
                    <custom-upload :height="306" :width="670" :ShowSty="{
                      width: 335,
                      height: 153
                    }" fKey="Photo" v-model="topicActivityForm"></custom-upload>
                  </el-col>
                </el-form-item>
                <el-form-item>
                  <el-button type="primary" size="medium" @click="saveTopicActivity">保 存</el-button>
                  <el-button type="primary" plain size="medium" @click="handleStep(2)">下一步<i
                      class="el-icon-arrow-right el-icon--right"></i></el-button>
                </el-form-item>
              </el-form>
            </el-col>
          </el-row>
        </div> -->
        <div v-if="activeStep == 2">
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" size="small" icon="el-icon-plus" @click="addGift()">添加</el-button>
              <span style="padding-left: 30px; padding-right: 10px">是否开启轮播</span>
              <el-switch @change="switchChange" :active-value="1" :inactive-value="0"
                v-model="RotationList[activeStep]"></el-switch>
            </el-col>
          </el-row>

          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-table :data="giftList" border>
                <el-table-column prop="ID" label="礼品ID" width="90"> </el-table-column>
                <el-table-column prop="Photo" label="图片" width="160">
                  <template slot-scope="{ row }">
                    <el-image :src="formatImgUrl(row.Photo, 100, 100)" :preview-src-list="formatImgPreview(row.Photo)"
                      class="avatar" />
                  </template>
                </el-table-column>
                <el-table-column prop="Name" label="名称" width="180"> </el-table-column>
                <el-table-column prop="Bonus" label="积分" width="80"> </el-table-column>
                <el-table-column prop="CouponNameStrs" label="券"> </el-table-column>
                <el-table-column prop="Url" label="展示时间" width="300">
                  <template slot-scope="{ row }">
                    {{ row.ShowStartTime }}~{{ row.ShowEndTime }}
                  </template>
                </el-table-column>
                <el-table-column prop="PlaySeconds" label="播放时长(秒)" width="120">
                </el-table-column>
                <el-table-column prop="Order" label="权重" width="100">
                  <template slot="header" slot-scope="scope">
                    权重<el-tooltip class="item" effect="dark" content="权重数字越大优先级越高" placement="top">
                      <i class="el-icon-question"></i>
                    </el-tooltip> </template></el-table-column>
                <el-table-column label="操作">
                  <template slot-scope="{ row, $index }">
                    <!-- <span v-if="$index > 0" @click="moveIndex($index, $index - 1)" class="icontb"><i
                        class="el-icon-top"></i></span>
                    <span class="icontb" @click="moveIndex($index, $index + 1)"
                      v-if="giftList.length != 1 && $index != giftList.length - 1"><i class="el-icon-bottom"></i></span> -->
                    <el-button type="text" size="small" @click="editGiftInfo(row)">编辑</el-button>
                    <el-button type="text" size="small" @click="delGiftInfo(row, $index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" plain size="medium" @click="handleStep(3)">下一步<i
                  class="el-icon-arrow-right el-icon--right"></i></el-button>
            </el-col>
          </el-row>

          <el-dialog title="积分兑礼" :visible.sync="giftDialogVisible" width="40%">
            <el-form label-position="right" ref="giftForm" label-width="100px" style="width: 90%" :model="giftForm">
              <el-form-item label="选择礼品" prop="ID" :rules="{ required: true, message: '请选择礼品', trigger: 'blur' }">
                <el-select v-model="giftForm.ID" filterable remote :remote-method="searchRemoteGift" :loading="loading"
                  @change="selectGift" placeholder="请输入礼品名称">
                  <el-option v-for="item in searchGiftList" :key="item.ID" :label="item.Name" :value="item.ID">
                  </el-option>
                </el-select>
              </el-form-item>
              <el-form-item label="名称" prop="Name" :rules="{ required: true, message: '请输入礼品名称', trigger: 'blur' }">
                <el-input v-model="giftForm.Name"> </el-input>
              </el-form-item>
              <el-form-item label="积分" prop="Bonus" :rules="{ required: true, message: '请输入积分', trigger: 'blur' }">
                <el-input type="number" v-model="giftForm.Bonus"> </el-input>
              </el-form-item>
              <el-form-item label="单价" prop="Price" v-if="false">
                <el-input type="number" v-model="giftForm.Price"> </el-input>
              </el-form-item>
              <el-form-item label="券" prop="CouponNameStrs"
                :rules="{ required: true, message: '请输入券名称', trigger: 'blur' }">
                <el-input v-model="giftForm.CouponNameStrs"> </el-input>
              </el-form-item>

              <el-form-item label="礼品图片" prop="Photo" :rules="{ required: true, message: '请上传图片', trigger: 'blur' }">
                <el-col :span="20">
                  <custom-upload :height="400" :width="400" :ShowSty="{
                      width: 200,
                      height: 200
                    }" fKey="Photo" :tipwidth="50" v-model="giftForm"></custom-upload>
                </el-col>
              </el-form-item>
              <el-form-item label="展示日期" prop="ShowStartTime"
                :rules="{ required: true, message: '请选择展示日期', trigger: 'blur' }">
                <custom-date-time v-model="giftForm" beginKey="ShowStartTime" endKey="ShowEndTime"></custom-date-time>
              </el-form-item>
              <el-form-item label="播放时长" prop="PlaySeconds"
                :rules="{ required: true, message: '请输入播放时长', trigger: 'blur' }">
                <el-input placeholder="请输入播放时长" v-model.number="giftForm.PlaySeconds">
                  <template slot="append">秒</template>
                </el-input>
              </el-form-item>
              <el-form-item label="权重" prop="Order" :rules="{ required: true, message: '请输入权重', trigger: 'blur' }">
                <el-input placeholder="请输入权重" v-model.number="giftForm.Order"> </el-input>
              </el-form-item>
            </el-form>
            <span slot="footer" class="dialog-footer">
              <el-button @click="giftDialogVisible = false">取 消</el-button>
              <el-button type="primary" @click="saveGiftInfo">保 存</el-button>
            </span>
          </el-dialog>
        </div>
        <div v-if="activeStep == 3">
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" size="small" icon="el-icon-plus" @click="addHui()">添加</el-button>
              <span style="padding-left: 30px; padding-right: 10px">是否开启轮播</span>
              <el-switch @change="switchChange" :active-value="1" :inactive-value="0"
                v-model="RotationList[activeStep]"></el-switch>
            </el-col>
          </el-row>

          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-table :data="huiList" border>
                <el-table-column prop="ID" label="优惠ID" width="90"> </el-table-column>
                <el-table-column prop="Photo" label="图片" width="160">
                  <template slot-scope="{ row }">
                    <el-image :src="formatImgUrl(row.Photo, 100, 100)" :preview-src-list="formatImgPreview(row.Photo)"
                      class="avatar" />
                  </template>
                </el-table-column>
                <el-table-column prop="Name" label="名称"> </el-table-column>
                <!-- <el-table-column prop="RemainCount" label="数量" width="80"> </el-table-column> -->
                <el-table-column label="展示时间" width="300">
                  <template slot-scope="{ row }">
                    {{ row.ShowStartTime }}~{{ row.ShowEndTime }}
                  </template>
                </el-table-column>
                <el-table-column prop="PlaySeconds" label="播放时长(秒)" width="120">
                </el-table-column>
                <el-table-column prop="Order" label="权重" width="100">
                  <template slot="header" slot-scope="scope">
                    权重
                    <el-tooltip class="item" effect="dark" content="权重数字越大优先级越高" placement="top">
                      <i class="el-icon-question"></i>
                    </el-tooltip>
                  </template>
                </el-table-column>
                <el-table-column label="操作">
                  <template slot-scope="{ row, $index }">
                    <!-- <span v-if="$index > 0" @click="moveIndex($index, $index - 1)" class="icontb"><i
                        class="el-icon-top"></i></span>
                    <span class="icontb" @click="moveIndex($index, $index + 1)"
                      v-if="huiList.length != 1 && $index != huiList.length - 1"><i class="el-icon-bottom"></i></span> -->
                    <el-button type="text" size="small" @click="editHui(row)">编辑</el-button>
                    <el-button type="text" size="small" @click="delHui(row, $index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" plain size="medium" @click="handleStep(4)">下一步<i
                  class="el-icon-arrow-right el-icon--right"></i></el-button>
            </el-col>
          </el-row>

          <el-dialog title="优惠添加" :visible.sync="huiDialogVisible" width="40%">
            <el-form label-position="right" ref="huiForm" label-width="100px" style="width: 90%" :model="huiForm">
              <el-form-item label="选择优惠" prop="ID" :rules="{ required: true, message: '请选择优惠', trigger: 'blur' }">
                <el-select v-model="huiForm.ID" filterable remote :loading="loading" @change="selectHui"
                  placeholder="请输入优惠名称">
                  <el-option v-for="item in searchHuiList" :key="item.ID" :label="item.Name" :value="item.ID">
                  </el-option>
                </el-select>
              </el-form-item>
              <el-form-item label="名称" prop="Name" :rules="{ required: true, message: '请输入优惠名称', trigger: 'blur' }">
                <el-input v-model="huiForm.Name"> </el-input>
              </el-form-item>
              <el-form-item v-if="false" label="剩余量" prop="RemainCount"
                :rules="{ required: true, message: '请输入剩余量', trigger: 'blur' }">
                <el-input type="number" v-model="huiForm.RemainCount"> </el-input>
              </el-form-item>

              <el-form-item label="优惠图片" prop="Photo" :rules="{ required: true, message: '请上传图片', trigger: 'blur' }">
                <el-col :span="20">
                  <custom-upload :height="400" :width="400" :ShowSty="{
                      width: 200,
                      height: 200
                    }" fKey="Photo" :tipwidth="50" v-model="huiForm"></custom-upload>
                </el-col>
              </el-form-item>
              <el-form-item label="展示日期" prop="ShowStartTime"
                :rules="{ required: true, message: '请选择展示日期', trigger: 'blur' }">
                <custom-date-time v-model="huiForm" beginKey="ShowStartTime" endKey="ShowEndTime"></custom-date-time>
              </el-form-item>
              <el-form-item label="播放时长" prop="PlaySeconds"
                :rules="{ required: true, message: '请输入播放时长', trigger: 'blur' }">
                <el-input placeholder="请输入播放时长" v-model.number="huiForm.PlaySeconds">
                  <template slot="append">秒</template>
                </el-input>
              </el-form-item>
              <el-form-item label="权重" prop="Order" :rules="{ required: true, message: '请输入权重', trigger: 'blur' }">
                <el-input placeholder="请输入权重" v-model.number="huiForm.Order"> </el-input>
              </el-form-item>
            </el-form>
            <span slot="footer" class="dialog-footer">
              <el-button @click="huiDialogVisible = false">取 消</el-button>
              <el-button type="primary" @click="saveHui">保 存</el-button>
            </span>
          </el-dialog>
        </div>
        <div v-if="activeStep == 4">
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" size="small" icon="el-icon-plus" @click="addFoodShop()">添加</el-button>
              <span style="padding-left: 30px; padding-right: 10px">是否开启轮播</span>
              <el-switch @change="switchChange" :active-value="1" :inactive-value="0"
                v-model="RotationList[activeStep]"></el-switch>
            </el-col>
          </el-row>

          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-table :data="foodShopList" border>
                <el-table-column prop="Photo" label="图片" width="160">
                  <template slot-scope="{ row }">
                    <el-image :src="formatImgUrl(row.Photo, 100, 100)" :preview-src-list="formatImgPreview(row.Photo)"
                      class="avatar" />
                  </template>
                </el-table-column>
                <el-table-column prop="Name" label="名称" width="180"> </el-table-column>
                <el-table-column prop="Position" label="铺位" width="120"> </el-table-column>
                <el-table-column prop="Url" label="跳转链接"> </el-table-column>
                <el-table-column prop="Url" label="展示时间" width="300">
                  <template slot-scope="{ row }">
                    {{ row.ShowStartTime }}~{{ row.ShowEndTime }}
                  </template>
                </el-table-column>
                <el-table-column prop="PlaySeconds" label="播放时长(秒)" width="120">
                </el-table-column>
                <el-table-column prop="Order" label="权重">
                  <template slot="header" slot-scope="scope">
                    权重
                    <el-tooltip class="item" effect="dark" content="权重数字越大优先级越高" placement="top">
                      <i class="el-icon-question"></i>
                    </el-tooltip>
                  </template>
                </el-table-column>
                <el-table-column label="操作" width="120">
                  <template slot-scope="{ row, $index }">
                    <!-- <span v-if="$index > 0" @click="moveIndex($index, $index - 1)" class="icontb"><i
                        class="el-icon-top"></i></span>
                    <span class="icontb" @click="moveIndex($index, $index + 1)"
                      v-if="foodShopList.length != 1 && $index != foodShopList.length - 1"><i
                        class="el-icon-bottom"></i></span> -->
                    <el-button type="text" size="small" @click="editFoodShop(row)">编辑</el-button>
                    <el-button type="text" size="small" @click="delFoodShop(row, $index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" plain size="medium" @click="handleStep(5)">下一步<i
                  class="el-icon-arrow-right el-icon--right"></i></el-button>
            </el-col>
          </el-row>

          <el-dialog title="味蕾尝鲜" :visible.sync="foodShopDialogVisible" width="40%">
            <el-form label-position="right" ref="foodShopForm" label-width="100px" style="width: 90%"
              :model="foodShopForm">
              <!-- <el-form-item
                label="选择商户"
                prop="ID"
                :rules="{ required: true, message: '请选择商户', trigger: 'blur' }"
              >
                <el-select
                  v-model="foodShopForm.ID"
                  filterable
                  remote
                  :remote-method="searchRemoteShop"
                  :loading="loading"
                  @change="selectShop"
                  value-key="ID"
                  placeholder="请输入商户名称"
                >
                  <el-option
                    v-for="item in searchShopList"
                    :key="item.ID"
                    :label="item.Name"
                    :value="item.ID"
                  >
                  </el-option>
                </el-select>
              </el-form-item> -->
              <el-form-item label="名称" prop="Name" :rules="{ required: true, message: '请输入名称', trigger: 'blur' }">
                <el-input v-model="foodShopForm.Name"> </el-input>
              </el-form-item>
              <el-form-item label="商户楼层" prop="Position"
                :rules="{ required: true, message: '请输入商户楼层', trigger: 'blur' }">
                <el-input v-model="foodShopForm.Position"> </el-input>
              </el-form-item>
              <el-form-item label="跳转链接" prop="Url" :rules="{ required: true, message: '请输入跳转链接', trigger: 'blur' }">
                <el-input v-model="foodShopForm.Url"> </el-input>
              </el-form-item>
              <el-form-item label="图片" prop="Photo" :rules="{ required: true, message: '请上传图片', trigger: 'blur' }">
                <el-col :span="20">
                  <custom-upload :height="280" :width="496" :ShowSty="{
                      width: 248,
                      height: 140
                    }" fKey="Photo" :tipwidth="50" v-model="foodShopForm"></custom-upload>
                </el-col>
              </el-form-item>
              <el-form-item label="展示日期" prop="ShowStartTime"
                :rules="{ required: true, message: '请选择展示日期', trigger: 'blur' }">
                <custom-date-time v-model="foodShopForm" beginKey="ShowStartTime"
                  endKey="ShowEndTime"></custom-date-time>
              </el-form-item>
              <el-form-item label="播放时长" prop="PlaySeconds"
                :rules="{ required: true, message: '请输入播放时长', trigger: 'blur' }">
                <el-input placeholder="请输入播放时长" v-model.number="foodShopForm.PlaySeconds">
                  <template slot="append">秒</template>
                </el-input>
              </el-form-item>
              <el-form-item label="权重" prop="Order" :rules="{ required: true, message: '请输入权重', trigger: 'blur' }">
                <el-input placeholder="请输入权重" v-model.number="foodShopForm.Order"> </el-input>
              </el-form-item>
            </el-form>
            <span slot="footer" class="dialog-footer">
              <el-button @click="foodShopDialogVisible = false">取 消</el-button>
              <el-button type="primary" @click="saveFoodShop">保 存</el-button>
            </span>
          </el-dialog>
        </div>
        <div v-if="activeStep == 5">
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" size="small" icon="el-icon-plus" @click="addActivity()">添加</el-button>
              <span style="padding-left: 30px; padding-right: 10px">是否开启轮播</span>
              <el-switch @change="switchChange" :active-value="1" :inactive-value="0"
                v-model="RotationList[activeStep]"></el-switch>
            </el-col>
          </el-row>

          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-table :data="activityList" border>
                <el-table-column prop="ID" label="活动ID" width="80"> </el-table-column>
                <el-table-column prop="Photo" label="图片" width="160">
                  <template slot-scope="{ row }">
                    <el-image :src="formatImgUrl(row.Photo, 100, 100)" :preview-src-list="formatImgPreview(row.Photo)"
                      class="avatar" />
                  </template>
                </el-table-column>
                <el-table-column prop="Name" label="名称" width="180"> </el-table-column>
                <el-table-column prop="Category" label="分类" width="100"> </el-table-column>
                <el-table-column prop="PeriodDate" label="活动时间" width="160"> </el-table-column>
                <el-table-column prop="Url" label="展示时间" width="300">
                  <template slot-scope="{ row }">
                    {{ row.ShowStartTime }}~{{ row.ShowEndTime }}
                  </template>
                </el-table-column>
                <el-table-column prop="PlaySeconds" label="播放时长(秒)" width="120">
                </el-table-column>
                <el-table-column prop="Order" label="权重">
                  <template slot="header" slot-scope="scope">
                    权重
                    <el-tooltip class="item" effect="dark" content="权重数字越大优先级越高" placement="top">
                      <i class="el-icon-question"></i>
                    </el-tooltip>
                  </template>
                </el-table-column>
                <el-table-column label="操作">
                  <template slot-scope="{ row, $index }">
                    <!-- <span v-if="$index > 0" @click="moveIndex($index, $index - 1)" class="icontb"><i
                        class="el-icon-top"></i></span>
                    <span class="icontb" @click="moveIndex($index, $index + 1)"
                      v-if="activityList.length != 1 && $index != activityList.length - 1"><i
                        class="el-icon-bottom"></i></span> -->
                    <el-button type="text" size="small" @click="editActivity(row)">编辑</el-button>
                    <el-button type="text" size="small" @click="delActivity(row, $index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" plain size="medium" @click="handleStep(6)">下一步<i
                  class="el-icon-arrow-right el-icon--right"></i></el-button>
            </el-col>
          </el-row>

          <el-dialog title="添加活动" :visible.sync="activityDialogVisible" width="40%">
            <el-form label-position="right" ref="activityForm" label-width="100px" style="width: 90%"
              :model="activityForm">
              <el-form-item label="选择活动" prop="ID" :rules="{ required: true, message: '请选择活动', trigger: 'blur' }">
                <el-select v-model="activityForm.ID" filterable remote :loading="loading" @change="selectHui"
                  placeholder="请输入优惠名称">
                  <el-option v-for="item in searchHuiList" :key="item.ID" :label="item.Name" :value="item.ID">
                  </el-option>
                </el-select>
              </el-form-item>
              <el-form-item label="名称" prop="Name" :rules="{ required: true, message: '请输入活动名称', trigger: 'blur' }">
                <el-input v-model="activityForm.Name"> </el-input>
              </el-form-item>
              <el-form-item label="分类" prop="Category" :rules="{ required: true, message: '请输入分类', trigger: 'blur' }">
                <el-input v-model="activityForm.Category"> </el-input>
              </el-form-item>
              <el-form-item label="活动时间" prop="PeriodDate"
                :rules="{ required: true, message: '请输入活动时间', trigger: 'blur' }">
                <el-input v-model="activityForm.PeriodDate"> </el-input>
              </el-form-item>

              <el-form-item label="活动图片" prop="Photo" :rules="{ required: true, message: '请上传图片', trigger: 'blur' }">
                <el-col :span="20">
                  <custom-upload :height="320" :width="560" :ShowSty="{
                      width: 280,
                      height: 160
                    }" fKey="Photo" :tipwidth="50" v-model="activityForm"></custom-upload>
                </el-col>
              </el-form-item>

              <el-form-item label="展示日期" prop="ShowStartTime"
                :rules="{ required: true, message: '请选择展示日期', trigger: 'blur' }">
                <custom-date-time v-model="activityForm" beginKey="ShowStartTime"
                  endKey="ShowEndTime"></custom-date-time>
              </el-form-item>
              <el-form-item label="播放时长" prop="PlaySeconds"
                :rules="{ required: true, message: '请输入播放时长', trigger: 'blur' }">
                <el-input placeholder="请输入播放时长" v-model.number="activityForm.PlaySeconds">
                  <template slot="append">秒</template>
                </el-input>
              </el-form-item>
              <el-form-item label="权重" prop="Order" :rules="{ required: true, message: '请输入权重', trigger: 'blur' }">
                <el-input placeholder="请输入权重" v-model.number="activityForm.Order"> </el-input>
              </el-form-item>
            </el-form>
            <span slot="footer" class="dialog-footer">
              <el-button @click="activityDialogVisible = false">取 消</el-button>
              <el-button type="primary" @click="saveActivity">保 存</el-button>
            </span>
          </el-dialog>
        </div>
        <div v-if="activeStep == 6">
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" size="small" icon="el-icon-plus" @click="addPopUp()">添加</el-button>
              <span style="padding-left: 30px; padding-right: 10px">是否开启轮播</span>
              <el-switch @change="switchChange" :active-value="1" :inactive-value="0"
                v-model="RotationList[activeStep]"></el-switch>
            </el-col>
          </el-row>

          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-table :data="popUpList" border>
                <el-table-column prop="Photo" label="图片" width="180">
                  <template slot-scope="{ row }">
                    <el-image :src="formatImgUrl(row.Photo, 100, 100)" :preview-src-list="formatImgPreview(row.Photo)"
                      class="avatar" />
                  </template>
                </el-table-column>
                <el-table-column prop="Name" label="名称" width="180"> </el-table-column>
                <el-table-column prop="Url" label="跳转链接"> </el-table-column>
                <el-table-column prop="Url" label="展示时间" width="300">
                  <template slot-scope="{ row }">
                    {{ row.ShowStartTime }}~{{ row.ShowEndTime }}
                  </template>
                </el-table-column>
                <el-table-column prop="PlaySeconds" label="播放时长(秒)" width="120">
                </el-table-column>
                <el-table-column prop="Order" label="权重">
                  <template slot="header" slot-scope="scope">
                    权重
                    <el-tooltip class="item" effect="dark" content="权重数字越大优先级越高" placement="top">
                      <i class="el-icon-question"></i>
                    </el-tooltip> </template></el-table-column>
                <el-table-column label="操作">
                  <template slot-scope="{ row, $index }">
                    <!-- <span v-if="$index > 0" @click="moveIndex($index, $index - 1)" class="icontb"><i
                        class="el-icon-top"></i></span>
                    <span class="icontb" @click="moveIndex($index, $index + 1)"
                      v-if="popUpList.length != 1 && $index != popUpList.length - 1"><i
                        class="el-icon-bottom"></i></span> -->
                    <el-button type="text" size="small" @click="editPopUp(row)">编辑</el-button>
                    <el-button type="text" size="small" @click="delPopUp(row, $index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" plain size="medium" @click="handleStep(7)">下一步<i
                  class="el-icon-arrow-right el-icon--right"></i></el-button>
            </el-col>
          </el-row>

          <el-dialog title="商场活动" :visible.sync="popUpDialogVisible" width="40%">
            <el-form label-position="right" ref="popUpForm" label-width="100px" style="width: 90%" :model="popUpForm">
              <el-form-item label="名称" prop="Name" :rules="{ required: true, message: '请输入活动名称', trigger: 'blur' }">
                <el-input v-model="popUpForm.Name"> </el-input>
              </el-form-item>
              <el-form-item label="跳转链接" prop="Url" :rules="{ required: true, message: '请输入跳转链接', trigger: 'blur' }">
                <el-input v-model="popUpForm.Url"> </el-input>
              </el-form-item>
              <el-form-item label="图片" prop="Photo" :rules="{ required: true, message: '请上传图片', trigger: 'blur' }">
                <el-col :span="20">
                  <custom-upload :height="400" :width="400" :ShowSty="{
                      width: 200,
                      height: 200
                    }" fKey="Photo" :tipwidth="50" v-model="popUpForm"></custom-upload>
                </el-col>
              </el-form-item>

              <el-form-item label="展示日期" prop="ShowStartTime"
                :rules="{ required: true, message: '请选择展示日期', trigger: 'blur' }">
                <custom-date-time v-model="popUpForm" beginKey="ShowStartTime" endKey="ShowEndTime"></custom-date-time>
              </el-form-item>
              <el-form-item label="播放时长" prop="PlaySeconds"
                :rules="{ required: true, message: '请输入播放时长', trigger: 'blur' }">
                <el-input placeholder="请输入播放时长" v-model.number="popUpForm.PlaySeconds">
                  <template slot="append">秒</template>
                </el-input>
              </el-form-item>
              <el-form-item label="权重" prop="Order" :rules="{ required: true, message: '请输入权重', trigger: 'blur' }">
                <el-input placeholder="请输入权重" v-model.number="popUpForm.Order"> </el-input>
              </el-form-item>
            </el-form>
            <span slot="footer" class="dialog-footer">
              <el-button @click="popUpDialogVisible = false">取 消</el-button>
              <el-button type="primary" @click="savePopUp">保 存</el-button>
            </span>
          </el-dialog>
        </div>
        <div v-if="activeStep == 7">
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" size="small" icon="el-icon-plus" @click="addSuperShop()">添加</el-button>
              <span style="padding-left: 30px; padding-right: 10px">是否开启轮播</span>
              <el-switch @change="switchChange" :active-value="1" :inactive-value="0"
                v-model="RotationList[activeStep]"></el-switch>
            </el-col>
          </el-row>

          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-table :data="superShopList" border>
                <el-table-column prop="ID" label="商户ID" width="100"> </el-table-column>
                <el-table-column prop="Photo" label="图片" width="160">
                  <template slot-scope="{ row }">
                    <el-image :src="formatImgUrl(row.Photo, 100, 100)" :preview-src-list="formatImgPreview(row.Photo)"
                      class="avatar" />
                  </template>
                </el-table-column>
                <el-table-column prop="Name" label="名称"> </el-table-column>
                <el-table-column prop="EnName" label="英文名称"> </el-table-column>
                <el-table-column prop="Position" label="铺位" width="120"> </el-table-column>
                <el-table-column prop="Url" label="展示时间" width="300">
                  <template slot-scope="{ row }">
                    {{ row.ShowStartTime }}~{{ row.ShowEndTime }}
                  </template>
                </el-table-column>
                <el-table-column prop="PlaySeconds" label="播放时长(秒)" width="120">
                </el-table-column>
                <el-table-column prop="Order" label="权重">
                  <template slot="header" slot-scope="scope">
                    权重
                    <el-tooltip class="item" effect="dark" content="权重数字越大优先级越高" placement="top">
                      <i class="el-icon-question"></i>
                    </el-tooltip> </template></el-table-column>
                <el-table-column label="操作">
                  <template slot-scope="{ row, $index }">
                    <!-- <span v-if="$index > 0" @click="moveIndex($index, $index - 1)" class="icontb"><i
                        class="el-icon-top"></i></span>
                    <span class="icontb" @click="moveIndex($index, $index + 1)"
                      v-if="superShopList.length != 1 && $index != superShopList.length - 1"><i
                        class="el-icon-bottom"></i></span> -->
                    <el-button type="text" size="small" @click="editSuperShop(row)">编辑</el-button>
                    <el-button type="text" size="small" @click="delSuperShop(row, $index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" plain size="medium" @click="handleStep(8)">下一步<i
                  class="el-icon-arrow-right el-icon--right"></i></el-button>
            </el-col>
          </el-row>

          <el-dialog title="星店商户" :visible.sync="superShopDialogVisible" width="40%">
            <el-form label-position="right" ref="superShopForm" label-width="100px" style="width: 90%"
              :model="superShopForm">
              <el-form-item label="选择商户" prop="ID" :rules="{ required: true, message: '请选择商户', trigger: 'blur' }">
                <el-select v-model="superShopForm.ID" filterable remote :remote-method="searchRemoteShop"
                  :loading="loading" @change="selectShop" value-key="ID" placeholder="请输入商户名称">
                  <el-option v-for="item in searchShopList" :key="item.ID" :label="item.Name" :value="item.ID">
                  </el-option>
                </el-select>
              </el-form-item>
              <el-form-item label="名称" prop="Name" :rules="{ required: true, message: '请输入名称', trigger: 'blur' }">
                <el-input v-model="superShopForm.Name"> </el-input>
              </el-form-item>
              <el-form-item label="英文名称" prop="EnName">
                <el-input v-model="superShopForm.EnName"> </el-input>
              </el-form-item>
              <el-form-item label="商户楼层" prop="Position"
                :rules="{ required: true, message: '请输入商户楼层', trigger: 'blur' }">
                <el-input v-model="superShopForm.Position"> </el-input>
              </el-form-item>
              <el-form-item label="图片" prop="Photo" :rules="{ required: true, message: '请上传图片', trigger: 'blur' }">
                <el-col :span="20">
                  <custom-upload :height="400" :width="400" :ShowSty="{
                      width: 200,
                      height: 200
                    }" fKey="Photo" :tipwidth="50" v-model="superShopForm"></custom-upload>
                </el-col>
              </el-form-item>
              <el-form-item label="展示日期" prop="ShowStartTime"
                :rules="{ required: true, message: '请选择展示日期', trigger: 'blur' }">
                <custom-date-time v-model="superShopForm" beginKey="ShowStartTime"
                  endKey="ShowEndTime"></custom-date-time>
              </el-form-item>
              <el-form-item label="播放时长" prop="PlaySeconds"
                :rules="{ required: true, message: '请输入播放时长', trigger: 'blur' }">
                <el-input placeholder="请输入播放时长" v-model.number="superShopForm.PlaySeconds">
                  <template slot="append">秒</template>
                </el-input>
              </el-form-item>
              <el-form-item label="权重" prop="Order" :rules="{ required: true, message: '请输入权重', trigger: 'blur' }">
                <el-input placeholder="请输入权重" v-model.number="superShopForm.Order"> </el-input>
              </el-form-item>
            </el-form>
            <span slot="footer" class="dialog-footer">
              <el-button @click="superShopDialogVisible = false">取 消</el-button>
              <el-button type="primary" @click="saveSuperShop">保 存</el-button>
            </span>
          </el-dialog>
        </div>
        <div v-if="activeStep == 8">
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" size="small" icon="el-icon-plus" @click="addFocusPhoto()">添加</el-button>
              <span style="padding-left: 30px; padding-right: 10px">是否开启轮播</span>
              <el-switch @change="switchChange" :active-value="1" :inactive-value="0"
                v-model="RotationList[activeStep]"></el-switch>
            </el-col>
          </el-row>

          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-table :data="IGoActivityList" border>
                <el-table-column prop="Photo" label="图片" width="180">
                  <template slot-scope="{ row }">
                    <el-image v-if="row.Photo.indexOf('mp4') == -1" :src="row.Photo"
                      :preview-src-list="formatImgPreview(row.Photo)" class="avatar" />
                    <el-image v-else-if="row.CoverPhoto" :src="formatImgUrl(row.CoverPhoto, 100, 100)"
                      :preview-src-list="formatImgPreview(row.CoverPhoto)" class="avatar" />
                    <video v-else :src="row.Photo" class="avatar-file" controls="controls">
                      您的浏览器不支持视频播放
                    </video>
                  </template>
                </el-table-column>
                <el-table-column prop="Name" label="名称" width="180"> </el-table-column>
                <el-table-column prop="Url" label="跳转链接"> </el-table-column>
                <el-table-column prop="Url" label="展示时间" width="300">
                  <template slot-scope="{ row }">
                    {{ row.ShowStartTime }}~{{ row.ShowEndTime }}
                  </template>
                </el-table-column>
                <el-table-column prop="PlaySeconds" label="播放时长(秒)" width="120">
                </el-table-column>
                <el-table-column prop="Order" label="权重" width="100">
                  <template slot="header" slot-scope="scope">
                    权重
                    <el-tooltip class="item" effect="dark" content="权重数字越大优先级越高" placement="top">
                      <i class="el-icon-question"></i>
                    </el-tooltip> </template></el-table-column>
                <el-table-column label="操作">
                  <template slot-scope="{ row, $index }">
                    <!-- <span v-if="$index > 0" @click="moveIndex($index, $index - 1)" class="icontb"><i
                        class="el-icon-top"></i></span>
                    <span class="icontb" @click="moveIndex($index, $index + 1)"
                      v-if="foucsPhotos.length != 1 && $index != foucsPhotos.length - 1"><i
                        class="el-icon-bottom"></i></span> -->
                    <el-button type="text" size="small" @click="editFoucsPhoto(row)">编辑</el-button>
                    <el-button type="text" size="small" @click="delFoucsPhoto(row, $index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-button type="primary" plain size="medium" @click="handleStep(2)">下一步<i
                  class="el-icon-arrow-right el-icon--right"></i></el-button>
            </el-col>
          </el-row>
        </div>
        <!-- <div v-if="activeStep == 811">
          <el-row>
            <el-col :span="3">&nbsp;</el-col>
            <el-col :span="18">
              <el-form label-position="right" ref="iGOForm" label-width="100px" style="width: 90%" :model="iGOForm">
                <el-form-item label="名称" prop="Name" :rules="{ required: true, message: '请输入名称', trigger: 'blur' }">
                  <el-input v-model="iGOForm.Name"> </el-input>
                </el-form-item>
                <el-form-item label="跳转链接" prop="Url" :rules="{ required: true, message: '请输入跳转链接', trigger: 'blur' }">
                  <el-input v-model="iGOForm.Url"> </el-input>
                </el-form-item>
                <el-form-item label="图片" prop="Photo" :rules="{ required: true, message: '请上传图片', trigger: 'blur' }">
                  <el-col :span="20">
                    <custom-upload :height="0" :width="750" :ShowSty="{
                      width: 200,
                      height: 100
                    }" :checkTip="'请上传宽为750px的图片'" fKey="Photo" v-model="iGOForm"></custom-upload>
                  </el-col>
                </el-form-item>
                <el-form-item>
                  <el-button type="primary" size="medium" @click="saveIGOForm">保 存</el-button>
                </el-form-item>
              </el-form>
            </el-col>
          </el-row>
        </div> -->
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import customUpload2 from "@/components/customUpload";
import customUpload from "@/components/customUpload/customCropper";
import customDateTime from "@/components/customDateTimeV2";
import { formatImgUrl } from "@/utils";
import { UpFile } from "@/api/upload";
import {
  EditFocusPhoto,
  SortFoucsPhoto,
  DeleteFoucsPhoto,
  HomePage,
  EditTopicActivity,
  EditIGO,
  EditGift,
  SortItem,
  DeleteItem,
  EditShop,
  EditHui,
  Rotation
} from "@/api/ifs-api";
import { SearchGift, SearchShop, SearchPromotion } from "@/api/custom";

export default {
  components: {
    customUpload,
    customUpload2,
    customDateTime
  },
  data() {
    return {
      stepTitles: [
        "轮播图",
        "主题活动",
        "积分享礼",
        "优享好物",
        "味蕾尝鲜",
        "星潮活动",
        "商场活动",
        "星店速递",
        "iGO配置"
      ],
      activeStep: 0,
      foucsPhotos: [],
      foucsPhotoDialogVisible: false,
      foucsPhotoForm: { Photo: null, CoverPhoto: null },
      TopicActivityList: [],
      topicActivityForm: { Photo: null },
      giftList: [],
      giftDialogVisible: false,
      loading: false,
      giftForm: { ID: null, Photo: null },
      searchGiftList: [],
      IGoActivityList: [],
      iGOForm: { Photo: null },
      foodShopList: [],
      foodShopDialogVisible: false,
      foodShopForm: { ID: null, Photo: null },
      searchShopList: [],
      superShopList: [],
      superShopDialogVisible: false,
      superShopForm: { ID: null, Photo: null, EnName: null },
      popUpList: [],
      popUpDialogVisible: false,
      popUpForm: { Photo: null },
      huiList: [],
      huiDialogVisible: false,
      searchHuiList: [],
      huiForm: { Photo: null, RemainCount: null },
      activityList: [],
      activityDialogVisible: false,
      activityForm: { Photo: null, PeriodDate: null, Category: null },
      upFileList: [],
      RotationList: [0, 0, 0, 0, 0, 0, 0, 0, 0]
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    HomePage({}).then(res => {
      if (res.m == 1 && res.d != null) {
        if (res.d.FocusPhotoList != null) {
          this.foucsPhotos = res.d.FocusPhotoList;
        }
        if (res.d.TopicActivityList) {
          this.TopicActivityList = res.d.TopicActivityList;
        }
        if (res.d.TopicActivity) {
          this.topicActivityForm = res.d.TopicActivity;
        }
        if (res.d.GiftList) {
          this.giftList = res.d.GiftList;
        }
        if (res.d.IGoActivityList) {
          this.IGoActivityList = res.d.IGoActivityList;
        }
        if (res.d.RotationList != null && res.d.RotationList.length > 0) {
          this.RotationList = res.d.RotationList;
        } else {
          this.RotationList = [1, 1, 1, 1, 1, 1, 1, 1, 1];
        }

        if (res.d.IGoActivity) {
          this.iGOForm = res.d.IGoActivity;
        }
        if (res.d.FoodShopList) {
          this.foodShopList = res.d.FoodShopList;
        }
        if (res.d.SuperShopList) {
          this.superShopList = res.d.SuperShopList;
        }
        if (res.d.PopUpList) {
          this.popUpList = res.d.PopUpList;
        }
        if (res.d.HuiList) {
          this.huiList = res.d.HuiList;
        }
        if (res.d.ActivityList) {
          this.activityList = res.d.ActivityList;
        }
      }
    });
  },
  methods: {
    switchChange(e) {
      var rotationList = this.RotationList;
      rotationList[this.activeStep] = e;
      Rotation({ RotationList: rotationList }).then(res => {});
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    formatImgPreview(path) {
      if (path.indexOf("http") != -1) {
        return [path];
      }
      return [formatImgUrl(path, 0, 0)];
    },
    handleStep(next) {
      this.activeStep = next;
    },

    addFocusPhoto() {
      this.foucsPhotoForm = {
        Photo: null,
        ShowStartTime: null,
        ShowEndTime: null,
        PlaySeconds: 1,
        Order: 0
      };
      this.foucsPhotoDialogVisible = true;
    },
    editFoucsPhoto(row) {
      if (row.ShowStartTime.indexOf("0001") != -1) {
        row.ShowStartTime = null;
        row.ShowEndTime = null;
      }
      this.foucsPhotoForm = Object.assign({}, row);

      this.foucsPhotoDialogVisible = true;
    },
    moveIndex(from, to) {
      console.log(from, to);
      if (this.activeStep == 0) {
        var foucsPhotos = [...this.foucsPhotos];
        foucsPhotos.splice(to, 0, ...foucsPhotos.splice(from, 1));
        this.foucsPhotos = foucsPhotos;
        SortFoucsPhoto({ FocusPhotoList: foucsPhotos, BussinessType: this.activeStep }).then(
          res => {}
        );
      } else if (this.activeStep == 2) {
        var gifts = [...this.giftList];
        gifts.splice(to, 0, ...gifts.splice(from, 1));
        this.giftList = gifts;
        // 修改索引
        SortItem({ FocusPhotoList: gifts, BussinessType: this.activeStep }).then(res => {});
      } else if (this.activeStep == 4) {
        var foodShopList = [...this.foodShopList];
        foodShopList.splice(to, 0, ...foodShopList.splice(from, 1));
        this.foodShopList = foodShopList;
        // 修改索引
        SortItem({ FocusPhotoList: foodShopList, BussinessType: this.activeStep }).then(res => {});
      } else if (this.activeStep == 7) {
        var superShopList = [...this.superShopList];
        superShopList.splice(to, 0, ...superShopList.splice(from, 1));
        this.superShopList = superShopList;
        // 修改索引
        SortItem({ FocusPhotoList: superShopList, BussinessType: this.activeStep }).then(res => {});
      } else if (this.activeStep == 3) {
        var huiList = [...this.huiList];
        huiList.splice(to, 0, ...huiList.splice(from, 1));
        this.huiList = huiList;
        // 修改索引
        SortItem({ FocusPhotoList: huiList, BussinessType: this.activeStep }).then(res => {});
      } else if (this.activeStep == 5) {
        var activityList = [...this.activityList];
        activityList.splice(to, 0, ...activityList.splice(from, 1));
        this.activityList = activityList;
        // 修改索引
        SortItem({ FocusPhotoList: activityList, BussinessType: this.activeStep }).then(res => {});
      } else if (this.activeStep == 6) {
        var popUpList = [...this.popUpList];
        popUpList.splice(to, 0, ...popUpList.splice(from, 1));
        this.popUpList = popUpList;
        // 修改索引
        SortItem({ FocusPhotoList: popUpList, BussinessType: this.activeStep }).then(res => {});
      }
    },
    delFoucsPhoto(row, index) {
      DeleteFoucsPhoto({ FocusPhotoID: row.ID, BussinessType: this.activeStep }).then(res => {
        if (res.m == 1) {
          this.$message({
            type: "success",
            message: "删除成功"
          });
          if (this.activeStep == 0) {
            this.foucsPhotos.splice(index, 1);
          } else if (this.activeStep == 1) {
            this.TopicActivityList.splice(index, 1);
          } else if (this.activeStep == 8) {
            this.IGoActivityList.splice(index, 1);
          }
        } else {
          this.$message.error(res.e);
        }
      });
    },

    saveFoucsPhoto() {
      this.$refs["foucsPhotoForm"].validate(valid => {
        if (valid) {
          var subForm = this.foucsPhotoForm;
          subForm.BussinessType = this.activeStep;
          // 保存
          EditFocusPhoto(subForm).then(res => {
            if (res.m == 1) {
              this.$message({
                type: "success",
                message: "保存成功"
              });
              this.foucsPhotoDialogVisible = false;
              this.foucsPhotoForm = { Photo: null };
              if (this.activeStep == 0) this.foucsPhotos = res.d;
              else if (this.activeStep == 1) this.TopicActivityList = res.d;
              else if (this.activeStep == 8) this.IGoActivityList = res.d;
            } else {
              this.$message.error(res.e);
            }
          });
        }
      });
    },
    saveTopicActivity() {
      this.$refs["topicActivityForm"].validate(valid => {
        if (valid) {
          console.log(this.topicActivityForm);
          // 保存
          EditTopicActivity(this.topicActivityForm).then(res => {
            if (res.m == 1) {
              this.$message({
                type: "success",
                message: "保存成功"
              });
            } else {
              this.$message.error(res.e);
            }
          });
        }
      });
    },
    searchRemoteGift(query, gid) {
      this.loading = true;
      console.log(typeof gid);
      SearchGift({ KeyWord: query, GiftID: gid }).then(res => {
        if (res.m == 1 && res.d) {
          this.searchGiftList = res.d;
        } else {
          this.searchGiftList = [];
        }
        this.loading = false;
      });
    },
    selectGift(giftId) {
      console.log("change", this.searchGiftList);
      var selectGift = this.searchGiftList.filter(e => e.ID == giftId)[0];
      this.giftForm = Object.assign(this.giftForm, selectGift);
    },
    saveGiftInfo() {
      this.$refs["giftForm"].validate(valid => {
        if (valid) {
          console.log(this.giftForm);
          // 保存
          EditGift(this.giftForm).then(res => {
            if (res.m == 1) {
              this.$message({
                type: "success",
                message: "保存成功"
              });
              this.giftDialogVisible = false;
              this.giftForm = {
                ID: null,
                Name: null,
                Bonus: null,
                Photo: null,
                CouponNameStrs: null
              };
              this.giftList = res.d;
            } else {
              this.$message.error(res.e);
            }
          });
        }
      });
    },
    addGift() {
      this.giftForm = {
        ID: null,
        Name: null,
        Bonus: null,
        Photo: null,
        CouponNameStrs: null,
        ShowStartTime: null,
        ShowEndTime: null,
        PlaySeconds: 1,
        Order: 0
      };
      this.searchRemoteGift("");
      this.giftDialogVisible = true;
    },
    editGiftInfo(row) {
      if (row.ShowStartTime && row.ShowStartTime.indexOf("0001") != -1) {
        row.ShowStartTime = null;
        row.ShowEndTime = null;
      }
      var curr_row = Object.assign({}, row);
      curr_row.ID = parseInt(row.ID);
      console.log(curr_row);
      this.searchRemoteGift(curr_row.Name, curr_row.ID);
      this.giftForm = curr_row;
      this.giftDialogVisible = true;
    },
    delGiftInfo(row, index) {
      DeleteItem({ FocusPhotoID: row.ID, BussinessType: this.activeStep }).then(res => {
        if (res.m == 1) {
          this.$message({
            type: "success",
            message: "删除成功"
          });
          this.giftList.splice(index, 1);
        } else {
          this.$message.error(res.e);
        }
      });
    },
    saveIGOForm() {
      this.$refs["iGOForm"].validate(valid => {
        if (valid) {
          console.log(this.iGOForm);
          // 保存
          EditIGO(this.iGOForm).then(res => {
            if (res.m == 1) {
              this.$message({
                type: "success",
                message: "保存成功"
              });
            } else {
              this.$message.error(res.e);
            }
          });
        }
      });
    },
    /**餐饮商户 开始*/
    searchRemoteShop(query, gid) {
      this.loading = true;
      console.log(typeof gid);
      SearchShop({ KeyWord: query, ShopID: gid, ShopType: this.activeStep }).then(res => {
        if (res.m == 1 && res.d) {
          this.searchShopList = res.d;
        } else {
          this.searchShopList = [];
        }
        this.loading = false;
      });
    },
    selectShop(shopId) {
      var selectShop = this.searchShopList.filter(e => e.ID == shopId)[0];
      delete selectShop.ID;
      selectShop.ShowStartTime = null;
      selectShop.ShowEndTime = null;
      if (this.activeStep == 4) {
        this.foodShopForm = Object.assign(this.foodShopForm, selectShop);
      } else {
        this.superShopForm = Object.assign(this.superShopForm, selectShop);
      }
    },
    saveFoodShop() {
      this.$refs["foodShopForm"].validate(valid => {
        if (valid) {
          console.log(this.foodShopForm);
          this.foodShopForm.BussinessType = this.activeStep;
          // 保存
          EditShop(this.foodShopForm).then(res => {
            if (res.m == 1) {
              this.$message({
                type: "success",
                message: "保存成功"
              });
              this.foodShopDialogVisible = false;
              this.foodShopForm = { Photo: null };
              this.foodShopList = res.d;
            } else {
              this.$message.error(res.e);
            }
          });
        }
      });
    },
    addFoodShop() {
      this.foodShopForm = {
        ID: null,
        Photo: null,
        Position: null,
        Name: "",
        ShowStartTime: null,
        ShowEndTime: null,
        PlaySeconds: 1,
        Order: 0
      };
      //this.searchRemoteShop("");
      this.foodShopDialogVisible = true;
    },
    editFoodShop(row) {
      if (row.ShowStartTime && row.ShowStartTime.indexOf("0001") != -1) {
        row.ShowStartTime = null;
        row.ShowEndTime = null;
      }
      var curr_row = Object.assign({}, row);

      console.log(curr_row);
      //this.searchRemoteShop(curr_row.Name, curr_row.ID);
      this.foodShopForm = curr_row;
      this.foodShopDialogVisible = true;
    },
    delFoodShop(row, index) {
      DeleteItem({ FocusPhotoID: row.ID, BussinessType: this.activeStep }).then(res => {
        if (res.m == 1) {
          this.$message({
            type: "success",
            message: "删除成功"
          });
          this.foodShopList.splice(index, 1);
        } else {
          this.$message.error(res.e);
        }
      });
    },
    /**餐饮商户 结束 */

    /**星店商户 开始*/
    saveSuperShop() {
      this.$refs["superShopForm"].validate(valid => {
        if (valid) {
          console.log(this.superShopForm);
          this.superShopForm.BussinessType = this.activeStep;
          // 保存
          EditShop(this.superShopForm).then(res => {
            if (res.m == 1) {
              this.$message({
                type: "success",
                message: "保存成功"
              });
              this.superShopDialogVisible = false;
              this.superShopForm = { Photo: null };
              this.superShopList = res.d;
            } else {
              this.$message.error(res.e);
            }
          });
        }
      });
    },
    addSuperShop() {
      this.superShopForm = {
        ID: null,
        Photo: null,
        Position: null,
        Name: "",
        EnName: null,
        ShowStartTime: null,
        ShowEndTime: null,
        PlaySeconds: 1,
        Order: 0
      };
      this.searchRemoteShop("");
      this.superShopDialogVisible = true;
    },
    editSuperShop(row) {
      if (row.ShowStartTime && row.ShowStartTime.indexOf("0001") != -1) {
        row.ShowStartTime = null;
        row.ShowEndTime = null;
      }
      var curr_row = Object.assign({}, row);
      console.log(curr_row);
      this.searchRemoteShop(curr_row.Name, curr_row.ID);
      this.superShopForm = curr_row;
      this.superShopDialogVisible = true;
    },
    delSuperShop(row, index) {
      DeleteItem({ FocusPhotoID: row.ID, BussinessType: this.activeStep }).then(res => {
        if (res.m == 1) {
          this.$message({
            type: "success",
            message: "删除成功"
          });
          this.superShopList.splice(index, 1);
        } else {
          this.$message.error(res.e);
        }
      });
    },
    /**星店商户 结束 */
    /**优享好物 开始 */
    searchRemoteActivity(query, gid) {
      this.loading = true;
      console.log(typeof gid);
      SearchPromotion({ KeyWord: query, SearchType: this.activeStep == 3 ? 2 : 1 }).then(res => {
        if (res.m == 1 && res.d) {
          this.searchHuiList = res.d;
        } else {
          this.searchHuiList = [];
        }
        this.loading = false;
      });
    },
    selectHui(huiId) {
      var selectHui = this.searchHuiList.filter(e => e.ID == huiId)[0];
      delete selectHui.ID;
      selectHui.ShowStartTime = null;
      selectHui.ShowEndTime = null;
      if (this.activeStep == 3) {
        this.huiForm = Object.assign(this.huiForm, selectHui);
      } else {
        this.activityForm = Object.assign(this.activityForm, selectHui);
      }
    },
    addHui() {
      this.huiForm = {
        Photo: null,
        RemainCount: null,
        ShowStartTime: null,
        ShowEndTime: null,
        PlaySeconds: 1,
        Order: 0
      };
      this.searchRemoteActivity();
      this.huiDialogVisible = true;
    },
    editHui(row) {
      this.searchRemoteActivity();
      if (row.ShowStartTime && row.ShowStartTime.indexOf("0001") != -1) {
        row.ShowStartTime = null;
        row.ShowEndTime = null;
      }
      this.huiForm = Object.assign({}, row);
      this.huiDialogVisible = true;
    },
    delHui(row, index) {
      DeleteItem({ FocusPhotoID: row.ID, BussinessType: this.activeStep }).then(res => {
        if (res.m == 1) {
          this.$message({
            type: "success",
            message: "删除成功"
          });
          this.huiList.splice(index, 1);
        } else {
          this.$message.error(res.e);
        }
      });
    },
    saveHui() {
      this.$refs["huiForm"].validate(valid => {
        if (valid) {
          console.log(this.huiForm);
          this.huiForm.BussinessType = this.activeStep;
          // 保存
          EditHui(this.huiForm).then(res => {
            if (res.m == 1) {
              this.$message({
                type: "success",
                message: "保存成功"
              });
              this.huiDialogVisible = false;
              this.huiForm = { Photo: null };
              this.huiList = res.d;
            } else {
              this.$message.error(res.e);
            }
          });
        }
      });
    },
    /**优享好物 结束 */
    /**商场活动 开始 */
    addPopUp() {
      this.popUpForm = {
        Photo: null,
        ShowStartTime: null,
        ShowEndTime: null,
        PlaySeconds: 1,
        Order: 0
      };
      this.popUpDialogVisible = true;
    },
    editPopUp(row) {
      if (row.ShowStartTime && row.ShowStartTime.indexOf("0001") != -1) {
        row.ShowStartTime = null;
        row.ShowEndTime = null;
      }
      this.popUpForm = Object.assign({}, row);
      this.popUpDialogVisible = true;
    },
    delPopUp(row, index) {
      DeleteItem({ FocusPhotoID: row.ID, BussinessType: this.activeStep }).then(res => {
        if (res.m == 1) {
          this.$message({
            type: "success",
            message: "删除成功"
          });
          this.popUpList.splice(index, 1);
        } else {
          this.$message.error(res.e);
        }
      });
    },
    savePopUp() {
      this.$refs["popUpForm"].validate(valid => {
        if (valid) {
          console.log(this.popUpForm);
          this.popUpForm.BussinessType = this.activeStep;
          // 保存
          EditFocusPhoto(this.popUpForm).then(res => {
            if (res.m == 1) {
              this.$message({
                type: "success",
                message: "保存成功"
              });
              this.popUpDialogVisible = false;
              this.popUpForm = { Photo: null };
              this.popUpList = res.d;
            } else {
              this.$message.error(res.e);
            }
          });
        }
      });
    },
    /**商场活动 结束 */

    /**星潮活动 开始 */
    addActivity() {
      this.activityForm = {
        Photo: null,
        PeriodDate: null,
        Category: null,
        ShowStartTime: null,
        ShowEndTime: null,
        PlaySeconds: 1,
        Order: 0
      };
      this.searchRemoteActivity();
      this.activityDialogVisible = true;
    },
    editActivity(row) {
      if (row.ShowStartTime && row.ShowStartTime.indexOf("0001") != -1) {
        row.ShowStartTime = null;
        row.ShowEndTime = null;
      }
      this.searchRemoteActivity();
      this.activityForm = Object.assign({}, row);
      this.activityDialogVisible = true;
    },
    delActivity(row, index) {
      DeleteItem({ FocusPhotoID: row.ID, BussinessType: this.activeStep }).then(res => {
        if (res.m == 1) {
          this.$message({
            type: "success",
            message: "删除成功"
          });
          this.activityList.splice(index, 1);
        } else {
          this.$message.error(res.e);
        }
      });
    },
    saveActivity() {
      this.$refs["activityForm"].validate(valid => {
        if (valid) {
          console.log(this.huiForm);
          this.activityForm.BussinessType = this.activeStep;
          // 保存
          EditHui(this.activityForm).then(res => {
            if (res.m == 1) {
              this.$message({
                type: "success",
                message: "保存成功"
              });
              this.activityDialogVisible = false;
              this.activityForm = { Photo: null };
              this.activityList = res.d;
            } else {
              this.$message.error(res.e);
            }
          });
        }
      });
    },
    /**星潮活动 结束 */

    /**文件上传 开始*/
    beforeUpload(file) {
      debugger;
      console.log(file);
      const isLtXM = file.size / (1024 * 1024) < 20; //最大10M
      var type = file.type.split("/")[1];
      var target = type.toUpperCase();
      if (
        target != "JPEG" &&
        target != "JPG" &&
        target != "PNG" &&
        target != "GIF" &&
        target != "MP4"
      ) {
        this.$message.error("上传文件类型不对！");
        return false;
      }
      if (!isLtXM) {
        this.$message.error(`上传图片大小不能超过20M!`);
        return false;
      }
      return true;
    },
    async uploadFile(data) {
      debugger;
      console.log(data);
      let formData = new FormData();
      formData.append("file", data.file);
      var result = await UpFile(formData);
      console.log("上传成功-", result);
      if (result.m != 1) {
        this.$message.error(`上传失败,` + result.e);
      } else {
        this.foucsPhotoForm.Photo = result.d;
      }
    }
    /**文件上传 结束 */
  }
};
</script>


<style scoped>
.mg-box {
  padding-top: 22px !important;
}

.step_content {
  width: 100%;
  padding-top: 40px;
}

.el-row {
  margin-bottom: 10px;

  &:last-child {
    margin-bottom: 0;
  }
}

.icontb {
  cursor: pointer;
  color: #409eff;
  padding-right: 4px;
}

.stepCss {
  cursor: pointer;
}

.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}

.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}

.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 178px;
  height: 178px;
  line-height: 178px;
  text-align: center;
  border: 1px dashed #d9d9d9;
}

.avatar-file {
  width: 178px;
  height: 178px;
  display: block;
}

.el-upload__tip {
  color: #f56c6c;
}
</style>