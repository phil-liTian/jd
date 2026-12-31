package com.jd.mallcoo.mp.user.common;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

/**
 * 系统部署模式
 *
 * @auth  xyy
 */
@Component
public class DeployModel {

   /**
    * 系统部署模式
    */
   private static String deployModel;
   @Value("${deployModel}")
   public void setDeployModel(String model) {
      deployModel = model;
   }

   /**
    * 是否线下环境
    */
   public static boolean isLocal() {
      return deployModel.equals("Local");
   }
}
