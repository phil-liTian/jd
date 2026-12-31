package com.jd.mallcoo.mp.mp.core.business;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.AppTemplete;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Block;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Variable;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.ImgConstraint;
import org.springframework.stereotype.Component;

@Component
public class PhotoHelper {

    public int getPhotoDisplayWidth(AppTemplete template, int blockIndex, int[] displayHeight) {
        int displayWidth = 0;
        displayHeight[0] = 0;

        if (template != null && template.getRowConfig() != null && template.getRowConfig().getBlocks() != null
            && blockIndex < template.getRowConfig().getBlocks().size()) {
            Block block = template.getRowConfig().getBlocks().get(blockIndex);
            if (block != null && block.getVariables() != null) {
                for (Variable vari : block.getVariables()) {
                    if (vari.getVarType() != null && vari.getVarType() == 4 && vari.getImgConstraint() != null) {
                        displayWidth = vari.getImgConstraint().getDisplayWidth() != null ? vari.getImgConstraint().getDisplayWidth() : 0;
                        displayHeight[0] = vari.getImgConstraint().getDisplayHeight() != null ? vari.getImgConstraint().getDisplayHeight() : 0;
                        break;
                    }
                }
            }
        }

        return displayWidth;
    }

    public ImgConstraint createImgConstraint(Integer whType, Integer width, Integer height,
                                                  Integer sugWidth, Integer sugHeight,
                                                  Integer displayWidth, Integer displayHeight, Double size) {
        ImgConstraint imgConstraint = new ImgConstraint();
        imgConstraint.setWhType(whType);
        imgConstraint.setWidth(width);
        imgConstraint.setHeight(height);
        imgConstraint.setSugWidth(sugWidth);
        imgConstraint.setSugHeight(sugHeight);
        imgConstraint.setDisplayWidth(displayWidth);
        imgConstraint.setDisplayHeight(displayHeight);
        imgConstraint.setSize(size);
        return imgConstraint;
    }

    public ImgConstraint createSimpleImgConstraint(Integer whType, Integer displayWidth, Integer displayHeight, Double size) {
        ImgConstraint imgConstraint = new ImgConstraint();
        imgConstraint.setWhType(whType);
        imgConstraint.setDisplayWidth(displayWidth);
        imgConstraint.setDisplayHeight(displayHeight);
        imgConstraint.setSize(size);
        return imgConstraint;
    }

    public boolean hasNull(Object... objs) {
        for (Object obj : objs) {
            if (obj == null) {
                return true;
            }
        }
        return false;
    }
}