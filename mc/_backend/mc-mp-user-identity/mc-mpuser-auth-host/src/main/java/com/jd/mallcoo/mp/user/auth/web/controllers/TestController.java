package com.jd.mallcoo.mp.user.auth.web.controllers;

import com.jd.mallcoo.mp.user.service.SenghuoService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.cache.annotation.Cacheable;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/test")
public class TestController {

   @Autowired
   private SenghuoService senghuoService;
   @RequestMapping(value = "/invoke", method = {RequestMethod.GET, RequestMethod.POST})
   public String supplierUserInsert() {
      senghuoService.sendTodo();
      return "OK";
   }



   @Cacheable(cacheManager = "CacheManager",value = "TestCacheCache",key = "'TestCacheCache'", unless = "#result == null")
   @RequestMapping(value = "/TestCache", method = {RequestMethod.GET, RequestMethod.POST})
   public String TestCache() {
      return "OK";
   }
}
