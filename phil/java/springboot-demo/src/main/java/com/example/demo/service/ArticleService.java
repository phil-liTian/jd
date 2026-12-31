package com.example.demo.service;

import com.example.demo.entity.Article;
import com.example.demo.dto.ArticleDTO;

import java.util.List;

public interface ArticleService {

    Article create(ArticleDTO dto);

    List<Article> listAll();

    Article getById(String id);

    Article update(ArticleDTO dto);

    void deleteById(String id);
}
