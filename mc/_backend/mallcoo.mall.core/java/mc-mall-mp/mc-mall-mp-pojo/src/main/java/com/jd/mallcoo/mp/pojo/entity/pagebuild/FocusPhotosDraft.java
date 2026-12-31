package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * FocusPhotos草稿
 * 对应C#: FocusPhotosDraft
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "FocusPhotosDraft")
public class FocusPhotosDraft extends FocusPhotos implements IDraft {
}
