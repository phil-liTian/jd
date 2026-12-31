package com.jd.mallcoo.crm.service;

import com.jd.mallcoo.crm.pojo.AppKey;
import com.jd.mallcoo.crm.repository.AppKeyRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class AppKeyService {

    @Autowired
    private AppKeyRepository appKeyRepo;

    public AppKey getByPublicKey(String publicKey) {
        return appKeyRepo.getByPublicKey(publicKey);
    }
}
