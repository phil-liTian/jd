package com.example.demo.service.impl;

import com.example.demo.common.exception.ResourceNotFoundException;
import com.example.demo.dto.ArticleDTO;
import com.example.demo.entity.Article;
import com.example.demo.mapstruct.ArticleMapper;
import com.example.demo.repository.ArticleRepository;
import com.example.demo.service.ArticleService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.List;

@Service
public class ArticleServiceImpl implements ArticleService {

    @Autowired
    private ArticleRepository articleRepository;

    @Autowired
    private ArticleMapper articleMapper;

    @Override
    public Article create(ArticleDTO dto) {
        Article article = articleMapper.toEntity(dto);
        article.setCreatedAt(LocalDateTime.now());
        return articleRepository.save(article);
    }

    @Override
    public List<Article> listAll() {
        return articleRepository.findAll();
    }

    @Override
    public Article getById(String id) {
        return articleRepository.findById(id)
                .orElseThrow(() -> new ResourceNotFoundException("Article not found: " + id));
    }

    @Override
    public Article update(ArticleDTO dto) {
        Article existing = getById(dto.getId());
        existing.setTitle(dto.getTitle());
        existing.setContent(dto.getContent());
        existing.setAuthorName(dto.getAuthorName());
        existing.setTags(dto.getTags());
        return articleRepository.save(existing);
    }

    @Override
    public void deleteById(String id) {
        getById(id);
        articleRepository.deleteById(id);
    }
}
