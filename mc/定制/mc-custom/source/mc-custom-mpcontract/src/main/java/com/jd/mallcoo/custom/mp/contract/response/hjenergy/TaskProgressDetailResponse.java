package com.jd.mallcoo.custom.mp.contract.response.hjenergy;

import com.jd.mallcoo.custom.common.enums.hj.TaskClassificationEnum;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class TaskProgressDetailResponse extends TaskProgressResponse {

    @ApiModelProperty(value = "任务分类")
    private Integer taskClassification;

    @ApiModelProperty(value = "任务分类描述")
    private String taskClassificationDes;

    @ApiModelProperty(value = "达成值描述")
    private String achievementValueDes;

//    /**
//     * 示例图片
//     */
//    @ApiModelProperty(value = "示例图片")
//    private String sampleImage;

    @ApiModelProperty(value = "参考照片")
    private String referencePhoto;

    /**
     * 参考照片
     */
    @ApiModelProperty(value = "参考照片列表")
    private List<String> referencePhotoList;

    public List<String> getReferencePhotoList() {
        return referencePhotoList;
    }

    public void setReferencePhotoList(List<String> referencePhotoList) {
        this.referencePhotoList = referencePhotoList;
    }

    public String getReferencePhoto() {
        return referencePhoto;
    }

    public void setReferencePhoto(String referencePhoto) {
        this.referencePhoto = referencePhoto;
    }
//
//    public String getSampleImage() {
//        return sampleImage;
//    }
//
//    public void setSampleImage(String sampleImage) {
//        this.sampleImage = sampleImage;
//    }

    public Integer getTaskClassification() {
        return taskClassification;
    }

    public void setTaskClassification(Integer taskClassification) {
        this.taskClassification = taskClassification;
        if(taskClassification != null){
            this.taskClassificationDes = TaskClassificationEnum.getDesc(taskClassification);
        }
    }

    public String getTaskClassificationDes() {
        return taskClassificationDes;
    }

    public void setTaskClassificationDes(String taskClassificationDes) {
        this.taskClassificationDes = taskClassificationDes;
    }

    public String getAchievementValueDes() {
        return achievementValueDes;
    }

    public void setAchievementValueDes(String achievementValueDes) {
        this.achievementValueDes = achievementValueDes;
    }
}
